using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

// Quiet update support: the Studio title bar only shows a low-contrast
// "v1.7.0 · 检查更新" text. Checking is opt-in silent (once per 24h, only when
// Studio is opened), downloads are verified against the release SHA-256, and
// the new binary replaces the old one through a tiny --apply-update handoff.

internal sealed class UpdateRelease
{
    public string Tag, VersionText, HtmlUrl, DownloadUrl, Digest;
    public Version Version;
    public long Size;
}

internal sealed class UpdateCache
{
    public DateTime CheckedAt;
    public UpdateRelease Release;
}

internal static class UpdateService
{
    public const string Repo = "xmgfzq/PawCursor";
    const string DefaultFeed = "https://api.github.com/repos/xmgfzq/PawCursor/releases?per_page=30";
    const string DownloadPrefix = "https://github.com/xmgfzq/PawCursor/releases/download/";
    public const double CacheHours = 24;

    static UpdateService()
    {
        try { ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12; }
        catch (Exception) { }
    }

    public static Version CurrentVersion
    {
        get
        {
            Version v = typeof(UpdateService).Assembly.GetName().Version;
            return v ?? new Version(1, 0, 0);
        }
    }

    public static string CurrentVersionText
    {
        get { Version v = CurrentVersion; return v.Major + "." + v.Minor + "." + Math.Max(0, v.Build); }
    }

    // A local feed may be supplied for offline QA; production always talks to
    // the official GitHub repository above.
    public static string FeedUrl
    {
        get
        {
            string o = Environment.GetEnvironmentVariable("PAWCURSOR_UPDATE_FEED");
            return String.IsNullOrEmpty(o) ? DefaultFeed : o;
        }
    }

    static bool TestFeed { get { return !String.IsNullOrEmpty(Environment.GetEnvironmentVariable("PAWCURSOR_UPDATE_FEED")); } }

    public static string UserAgent { get { return "PawCursor/" + CurrentVersionText; } }

    public static string CachePath
    {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PawCursor", "update-cache.txt"); }
    }

    static string GetString(Dictionary<string, object> d, string key)
    {
        object o;
        if (d == null || !d.TryGetValue(key, out o) || o == null) return "";
        return Convert.ToString(o) ?? "";
    }

    static bool GetBool(Dictionary<string, object> d, string key)
    {
        object o;
        if (d == null || !d.TryGetValue(key, out o) || o == null) return false;
        try { return Convert.ToBoolean(o); }
        catch (Exception) { return false; }
    }

    public static Version ParseTag(string tag)
    {
        if (String.IsNullOrEmpty(tag)) return null;
        Match m = Regex.Match(tag.Trim(), @"^v?(\d+)\.(\d+)\.(\d+)(?:$|[-+])", RegexOptions.IgnoreCase);
        if (!m.Success) return null;
        int a, b, c;
        if (!Int32.TryParse(m.Groups[1].Value, out a) || !Int32.TryParse(m.Groups[2].Value, out b) || !Int32.TryParse(m.Groups[3].Value, out c)) return null;
        return new Version(a, b, c);
    }

    static string NormalizeDigest(string digest)
    {
        if (String.IsNullOrEmpty(digest)) return "";
        string d = digest.Trim();
        if (d.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) d = d.Substring(7);
        d = d.Trim().ToLowerInvariant();
        if (d.Length != 64) return "";
        for (int i = 0; i < d.Length; i++)
            if (!((d[i] >= '0' && d[i] <= '9') || (d[i] >= 'a' && d[i] <= 'f'))) return "";
        return d;
    }

    static string Sha256File(string path)
    {
        using (var sha = SHA256.Create())
        using (var fs = File.OpenRead(path))
            return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant();
    }

    static string HttpGet(string url)
    {
        Exception last = null;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = UserAgent;
                req.Accept = "application/vnd.github+json";
                req.Timeout = 15000;
                req.ReadWriteTimeout = 15000;
                req.AllowAutoRedirect = true;
                req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var s = resp.GetResponseStream())
                using (var r = new StreamReader(s, Encoding.UTF8))
                    return r.ReadToEnd();
            }
            catch (Exception ex) { last = ex; Thread.Sleep(700); }
        }
        throw last ?? new IOException("update request failed");
    }

    public static List<UpdateRelease> ParseReleases(string json)
    {
        var list = new List<UpdateRelease>();
        if (String.IsNullOrEmpty(json)) return list;
        var ser = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };
        var root = ser.DeserializeObject(json) as object[];
        if (root == null) return list;
        foreach (object item in root)
        {
            var rel = item as Dictionary<string, object>;
            if (rel == null) continue;
            if (GetBool(rel, "draft") || GetBool(rel, "prerelease")) continue;
            string tag = GetString(rel, "tag_name");
            Version ver = ParseTag(tag);
            if (ver == null) continue;
            var assets = rel["assets"] as object[];
            if (assets == null) continue;
            string exeUrl = "", exeDigest = "", sumsUrl = "";
            long exeSize = 0;
            foreach (object a in assets)
            {
                var ad = a as Dictionary<string, object>;
                if (ad == null) continue;
                string name = GetString(ad, "name");
                if (String.Equals(name, "PawCursor.exe", StringComparison.OrdinalIgnoreCase))
                {
                    exeUrl = GetString(ad, "browser_download_url");
                    exeDigest = NormalizeDigest(GetString(ad, "digest"));
                    long.TryParse(GetString(ad, "size"), out exeSize);
                }
                else if (String.Equals(name, "SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase))
                    sumsUrl = GetString(ad, "browser_download_url");
            }
            if (String.IsNullOrEmpty(exeUrl)) continue; // macOS / Linux releases have no PawCursor.exe
            if (!TestFeed && !exeUrl.StartsWith(DownloadPrefix, StringComparison.OrdinalIgnoreCase)) continue;
            if (String.IsNullOrEmpty(exeDigest) && !String.IsNullOrEmpty(sumsUrl))
            {
                try
                {
                    if (TestFeed || sumsUrl.StartsWith(DownloadPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        string sums = HttpGet(sumsUrl);
                        foreach (string line in sums.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            string[] p = line.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                            if (p.Length >= 2 && String.Equals(p[1].TrimStart('*'), "PawCursor.exe", StringComparison.OrdinalIgnoreCase))
                            {
                                exeDigest = NormalizeDigest(p[0]);
                                break;
                            }
                        }
                    }
                }
                catch (Exception) { }
            }
            if (String.IsNullOrEmpty(exeDigest)) continue; // never run an unverified binary
            list.Add(new UpdateRelease
            {
                Tag = tag,
                Version = ver,
                VersionText = ver.Major + "." + ver.Minor + "." + Math.Max(0, ver.Build),
                HtmlUrl = GetString(rel, "html_url"),
                DownloadUrl = exeUrl,
                Digest = exeDigest,
                Size = exeSize
            });
        }
        return list;
    }

    public static UpdateRelease PickLatest(List<UpdateRelease> releases)
    {
        UpdateRelease best = null;
        foreach (UpdateRelease r in releases)
            if (best == null || r.Version > best.Version) best = r;
        return best;
    }

    public static UpdateRelease CheckLatest()
    {
        return PickLatest(ParseReleases(HttpGet(FeedUrl)));
    }

    public static UpdateCache ReadCache()
    {
        try
        {
            if (!File.Exists(CachePath)) return null;
            string line = File.ReadAllText(CachePath, Encoding.UTF8).Trim();
            string[] p = line.Split('|');
            if (p.Length < 7) return null;
            long unix;
            if (!Int64.TryParse(p[0], out unix)) return null;
            Version ver = ParseTag(p[2]);
            if (ver == null) return null;
            string digest = NormalizeDigest(p[5]);
            if (String.IsNullOrEmpty(digest)) return null;
            long size = 0; Int64.TryParse(p[6], out size);
            var rel = new UpdateRelease
            {
                Tag = p[1], Version = ver, VersionText = p[2], HtmlUrl = p[3], DownloadUrl = p[4], Digest = digest, Size = size
            };
            return new UpdateCache { CheckedAt = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(unix), Release = rel };
        }
        catch (Exception) { return null; }
    }

    public static void WriteCache(UpdateRelease rel)
    {
        if (rel == null) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CachePath));
            long unix = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
            string line = String.Join("|", unix.ToString(), rel.Tag, rel.VersionText, rel.HtmlUrl ?? "", rel.DownloadUrl ?? "", rel.Digest ?? "", rel.Size.ToString());
            File.WriteAllText(CachePath, line, new UTF8Encoding(false));
        }
        catch (Exception) { }
    }

    public static string VerifyFile(string path, string digest)
    {
        string expected = NormalizeDigest(digest);
        if (String.IsNullOrEmpty(expected)) throw new InvalidDataException("missing SHA-256 digest");
        string actual = Sha256File(path);
        if (!String.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("SHA-256 mismatch");
        return actual;
    }

    public static void DownloadVerified(UpdateRelease rel, string dest)
    {
        if (rel == null) throw new InvalidDataException("no update");
        string expected = NormalizeDigest(rel.Digest);
        if (String.IsNullOrEmpty(expected)) throw new InvalidDataException("missing SHA-256 digest");
        if (!TestFeed && !rel.DownloadUrl.StartsWith(DownloadPrefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("unexpected download host");
        if (rel.Size > 20 * 1024 * 1024) throw new InvalidDataException("update too large");
        string dir = Path.GetDirectoryName(dest);
        if (!String.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        string part = dest + ".part";
        Exception last = null;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                if (File.Exists(part)) File.Delete(part);
                var req = (HttpWebRequest)WebRequest.Create(rel.DownloadUrl);
                req.UserAgent = UserAgent;
                req.Timeout = 20000;
                req.ReadWriteTimeout = 30000;
                req.AllowAutoRedirect = true;
                long total = 0;
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var s = resp.GetResponseStream())
                using (var fs = File.Create(part))
                {
                    var buf = new byte[65536];
                    int n;
                    while ((n = s.Read(buf, 0, buf.Length)) > 0)
                    {
                        total += n;
                        if (total > 20 * 1024 * 1024) throw new InvalidDataException("update too large");
                        fs.Write(buf, 0, n);
                    }
                }
                UpdateService.VerifyFile(part, rel.Digest);
                if (File.Exists(dest)) File.Delete(dest);
                File.Move(part, dest);
                return;
            }
            catch (Exception ex)
            {
                last = ex;
                try { if (File.Exists(part)) File.Delete(part); } catch (Exception) { }
                Thread.Sleep(800);
            }
        }
        throw last ?? new IOException("update download failed");
    }
}

// Runs inside the freshly downloaded binary: wait for the old process to exit,
// replace the old exe in place, then start it again. Settings live outside the
// exe, so nothing else needs moving.
internal static class UpdateApplier
{
    public static int Run(string targetExe, int oldPid)
    {
        try
        {
            if (String.IsNullOrEmpty(targetExe)) return 2;
            if (oldPid > 0)
            {
                try
                {
                    using (var old = Process.GetProcessById(oldPid)) old.WaitForExit(15000);
                }
                catch (Exception) { }
            }
            try
            {
                using (var quit = EventWaitHandle.OpenExisting(@"Local\PawCursor.Desktop.Exit")) quit.Set();
            }
            catch (Exception) { }
            string self = Application.ExecutablePath;
            bool replaced = false;
            for (int i = 0; i < 60 && !replaced; i++)
            {
                try
                {
                    File.Copy(self, targetExe, true);
                    replaced = true;
                }
                catch (Exception)
                {
                    Thread.Sleep(250);
                }
            }
            if (!replaced)
            {
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = self, UseShellExecute = true });
                    MessageBox.Show(Locale.Get(Locale.Detect()).UpdateWriteFailed, "PawCursor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception) { }
                return 3;
            }
            try
            {
                var psi = new ProcessStartInfo { FileName = targetExe, WorkingDirectory = Path.GetDirectoryName(targetExe) ?? "" };
                if (!String.IsNullOrEmpty(psi.WorkingDirectory)) psi.WorkingDirectory = Path.GetDirectoryName(targetExe);
                Process.Start(psi);
                return 0;
            }
            catch (Exception)
            {
                try { Process.Start(new ProcessStartInfo { FileName = self, UseShellExecute = true }); } catch (Exception) { }
                return 4;
            }
        }
        catch (Exception)
        {
            return 5;
        }
    }
}

// Offline regression checks for release parsing, version comparison and hash
// verification. Network access is never used during --test.
internal static class UpdateChecks
{
    public static void Verify()
    {
        const string json = @"[
          {""tag_name"":""v2.2.0-huangwuyi-linux"",""draft"":false,""prerelease"":false,""html_url"":""https://github.com/xmgfzq/PawCursor/releases/tag/v2.2.0-huangwuyi-linux"",""assets"":[{""name"":""pawcursor_2.2.0_amd64.deb"",""browser_download_url"":""https://example.invalid/x.deb"",""size"":123}]},
          {""tag_name"":""v1.7.1-huangwuyi"",""draft"":false,""prerelease"":false,""html_url"":""https://github.com/xmgfzq/PawCursor/releases/tag/v1.7.1-huangwuyi"",""assets"":[{""name"":""PawCursor.exe"",""browser_download_url"":""https://github.com/xmgfzq/PawCursor/releases/download/v1.7.1-huangwuyi/PawCursor.exe"",""digest"":""sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"",""size"":900000}]},
          {""tag_name"":""v1.7.2-huangwuyi"",""draft"":true,""prerelease"":false,""html_url"":"""",""assets"":[{""name"":""PawCursor.exe"",""browser_download_url"":""https://example.invalid/PawCursor.exe"",""digest"":""sha256:bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"",""size"":900000}]},
          {""tag_name"":""v1.6.1-huangwuyi"",""draft"":false,""prerelease"":false,""html_url"":""https://github.com/xmgfzq/PawCursor/releases/tag/v1.6.1-huangwuyi"",""assets"":[{""name"":""PawCursor.exe"",""browser_download_url"":""https://github.com/xmgfzq/PawCursor/releases/download/v1.6.1-huangwuyi/PawCursor.exe"",""digest"":""sha256:cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc"",""size"":901632}]}
        ]";
        var releases = UpdateService.ParseReleases(json);
        if (releases.Count != 2) throw new InvalidDataException("update parser should keep only verified Windows releases, got " + releases.Count);
        UpdateRelease r = UpdateService.PickLatest(releases);
        if (r == null || r.VersionText != "1.7.1" || r.Tag != "v1.7.1-huangwuyi") throw new InvalidDataException("update parser picked the wrong release");
        if (r.Digest != new String('a', 64)) throw new InvalidDataException("update digest not preserved");
        if (UpdateService.ParseTag("v1.7.10-huangwuyi") <= UpdateService.ParseTag("v1.7.9-huangwuyi")) throw new InvalidDataException("update version order broken");
        if (UpdateService.ParseTag("v2.2.0-huangwuyi-linux") == null) throw new InvalidDataException("update tag parse broken");
        string tmp = Path.Combine(Path.GetTempPath(), "pawcursor-update-check-" + Environment.TickCount + ".tmp");
        try
        {
            File.WriteAllBytes(tmp, new byte[] { 1, 2, 3, 4, 5 });
            string hash = UpdateService.VerifyFile(tmp, "sha256:" + Sha256Bytes(new byte[] { 1, 2, 3, 4, 5 }));
            if (hash.Length != 64) throw new InvalidDataException("update hash length");
            bool rejected = false;
            try { UpdateService.VerifyFile(tmp, "sha256:" + new String('0', 64)); }
            catch (InvalidDataException) { rejected = true; }
            if (!rejected) throw new InvalidDataException("update hash mismatch was accepted");
        }
        finally { try { File.Delete(tmp); } catch (Exception) { } }
    }

    static string Sha256Bytes(byte[] data)
    {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
    }
}
