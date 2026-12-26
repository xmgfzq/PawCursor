using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Editable Huang Wuyi markings. Only coat 14 reads these. The base pattern
// (black head/back, white blaze/chest, shading) stays in Fur.cs, but every
// overlay shape is editable: position, size, rotation, colour and layer order.
internal enum SpotKind
{
    Face = 0,     // X=tx, Y=ty, RX/RY=radii, Rot around the face normal
    Body = 1,     // X=u, Y=high, Z=side, RX/RY/RZ=radii, Rot in the u/side plane
    LegBack = 2,  // Leg, X=t, Y=angle around leg (deg), Z=distance factor, RX=radius
    LegDot = 3,   // Leg, X=t, Y=angle around leg (deg), Z=distance factor, RX=radius
    Paw = 4       // Leg, X/Y/Z=local paw center, RX/RY/RZ=radii, Rot in local X/Y
}

internal sealed class FurSpot
{
    // Same value as the Huang Wuyi dark fur (Marks[14]) so the default spots
    // and the default eye masks stay pixel-identical to the old hard-coded look.
    public const int DefaultColor = unchecked((int)0xFF1D181A);

    public string Id = "";
    public string Name = "";
    public SpotKind Kind;
    public int Leg;
    public bool Enabled = true;
    public double X, Y, Z;
    public double RX, RY, RZ;
    public double EdgeIn = 1.18, EdgeOut = .52;
    public bool Wave;
    public string Link = "";
    public double Rot;                 // degrees; Face/Body/Paw only
    public int Color = DefaultColor;   // ARGB
    public int FollowEye;              // 0 none, 1 cat-left eye, 2 cat-right eye

    public FurSpot Clone()
    {
        return (FurSpot)MemberwiseClone();
    }
}

// The mouth is a face overlay, not one of the elliptical spots above. Offsets
// are in face coordinates (X: +cat-left, Y: +up); a negative Y moves it down.
internal sealed class MouthStyle
{
    public bool Enabled = true;
    public double X;
    public double Y = SpotStore.MouthDefaultY;
    public double Width = 1;
    public double Height = 1;

    public MouthStyle Clone()
    {
        return (MouthStyle)MemberwiseClone();
    }
}

internal static class SpotStore
{
    public const string Header = "# PawCursor Huang Wuyi spots v2";
    public const int DefaultColor = FurSpot.DefaultColor;
    public const double MouthDefaultY = -2.2;

    // Default leg placement, matching the old hard-coded radial vectors:
    //   back patches: radial = -facing + outer*0.38, distance 0.93*r
    //   right near-paw dot: radial = facing*0.85 + outer*0.35, distance 0.94*r
    public static readonly double LegBackAngle = Math.Atan2(.38, 1.0) * 180.0 / Math.PI;
    public const double LegBackDistance = .93;
    public static readonly double LegDotAngle = Math.Atan2(.35, -.85) * 180.0 / Math.PI;
    public const double LegDotDistance = .94;

    static List<FurSpot> current;
    static List<FurSpot> editing;
    static MouthStyle currentMouth;
    static MouthStyle editingMouth;
    static DateTime lastWriteStamp = DateTime.MinValue;
    static DateTime lastPollUtc = DateTime.MinValue;

    public static string ConfigPath
    {
        get
        {
            // Test/isolated-preview hook. Normal runs always use LocalAppData.
            string custom = Environment.GetEnvironmentVariable("PAWCURSOR_SPOTS_FILE");
            if (!String.IsNullOrEmpty(custom)) return custom;
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PawCursor", "spots.txt");
        }
    }

    // Fur.cs always reads Active. While the editor is open, Active is its live
    // working list (so the app previews edits immediately); closing without
    // saving clears it and falls back to the last committed list.
    public static List<FurSpot> Active
    {
        get
        {
            EnsureLoaded();
            return editing ?? current;
        }
    }

    public static MouthStyle ActiveMouth
    {
        get
        {
            EnsureLoaded();
            return editingMouth ?? currentMouth;
        }
    }

    public static bool IsEditing
    {
        get { return editing != null; }
    }

    public static MouthStyle MouthDefaults()
    {
        // The current approved look hides the mouth (it sat too close to the
        // nose spots). It can be re-enabled and moved in the standalone editor.
        return new MouthStyle { Enabled = false, X = 0, Y = MouthDefaultY, Width = 1, Height = 1 };
    }

    public static MouthStyle CloneMouth(MouthStyle mouth)
    {
        return mouth == null ? MouthDefaults() : mouth.Clone();
    }

    static DateTime Stamp()
    {
        try
        {
            string path = ConfigPath;
            return File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue;
        }
        catch (Exception)
        {
            return DateTime.MinValue;
        }
    }

    public static void EnsureLoaded()
    {
        if (current != null && currentMouth != null) return;
        LoadFromDisk(out current, out currentMouth);
        lastWriteStamp = Stamp();
        lastPollUtc = DateTime.UtcNow;
    }

    // The standalone editor writes spots.txt while PawCursor may already be
    // running. The desktop loop calls this a few times per second so a save in
    // the editor appears on the cat without restarting (and deleting the file
    // restores the baked defaults). Editing is never active in the main app.
    public static void PollExternalChange()
    {
        EnsureLoaded();
        if (editing != null) return;
        DateTime now = DateTime.UtcNow;
        if ((now - lastPollUtc).TotalMilliseconds < 300) return;
        lastPollUtc = now;
        DateTime stamp = Stamp();
        if (stamp != lastWriteStamp)
        {
            lastWriteStamp = stamp;
            LoadFromDisk(out current, out currentMouth);
        }
    }

    public static List<FurSpot> Clone(IEnumerable<FurSpot> source)
    {
        var list = new List<FurSpot>();
        if (source == null) return list;
        foreach (FurSpot s in source)
            if (s != null) list.Add(s.Clone());
        return list;
    }

    static List<FurSpot> DefaultEyeMasks()
    {
        // Baked current look: the masks are bigger, tilted and slightly lower
        // than the v1 defaults, and still follow each eye.
        return new List<FurSpot>
        {
            new FurSpot { Id = "face.mask.left", Name = "眼罩·左", Kind = SpotKind.Face, X = 10.31, Y = 2.87, RX = 7.0, RY = 7.5, Rot = 22.71, Color = DefaultColor, FollowEye = 1 },
            new FurSpot { Id = "face.mask.right", Name = "眼罩·右", Kind = SpotKind.Face, X = -10.31, Y = 2.87, RX = 7.0, RY = 7.5, Rot = -22.71, Color = DefaultColor, FollowEye = 2 }
        };
    }

    // Baked Huang Wuyi look: this is the appearance edited with the standalone
    // spot editor (bigger tilted eye masks, raised nose spots, dark forehead
    // patches, moved belly/paw patches and extra foreleg dots; mouth hidden).
    // A fresh install needs no spots.txt.
    public static List<FurSpot> Defaults()
    {
        var list = new List<FurSpot>();
        list.AddRange(DefaultEyeMasks());
        list.Add(new FurSpot { Id = "face.nose.upper", Name = "鼻斑·上", Kind = SpotKind.Face, X = 1.75, Y = -0.99, RX = 1.25, RY = 1.45 });
        list.Add(new FurSpot { Id = "face.nose.lower", Name = "鼻斑·下", Kind = SpotKind.Face, X = 2.19, Y = -2.93, RX = 1.80, RY = 1.12 });
        list.Add(new FurSpot { Id = "face.nose.bridge.upper", Name = "鼻桥·上", Kind = SpotKind.Face, X = 1.06, Y = -1.22, RX = .78, RY = .93, Link = "face.nose.upper" });
        list.Add(new FurSpot { Id = "face.nose.bridge.lower", Name = "鼻桥·下", Kind = SpotKind.Face, X = 1.25, Y = -1.40, RX = .88, RY = .90, Link = "face.nose.lower" });

        list.Add(new FurSpot { Id = "body.belly.main", Name = "腹斑·主", Kind = SpotKind.Body, X = .79, Y = -13.5, Z = -2.28, RX = .30, RY = 3.4, RZ = 4.6, EdgeIn = 1.18, EdgeOut = .52, Wave = true });
        list.Add(new FurSpot { Id = "body.belly.lobe", Name = "腹斑·侧", Kind = SpotKind.Body, X = .62, Y = -15.5, Z = -2.0, RX = .20, RY = 4.0, RZ = 3.5, EdgeIn = 1.20, EdgeOut = .55, Wave = false });

        list.Add(new FurSpot { Id = "leg0.back", Name = "左前腿后斑", Kind = SpotKind.LegBack, Leg = 0, X = .45, Y = LegBackAngle, Z = LegBackDistance, RX = 3.3 });
        list.Add(new FurSpot { Id = "leg1.back", Name = "右前腿后斑", Kind = SpotKind.LegBack, Leg = 1, X = .45, Y = LegBackAngle, Z = LegBackDistance, RX = 3.3 });
        list.Add(new FurSpot { Id = "leg1.dot", Name = "右前腿近爪点", Kind = SpotKind.LegDot, Leg = 1, X = .84, Y = -156.59, Z = .94, RX = 1.35 });
        list.Add(new FurSpot { Id = "paw1.patch", Name = "右前爪大斑", Kind = SpotKind.Paw, Leg = 1, X = -1.86, Y = -.5, Z = 1.8, RX = 4.2, RY = 3.5, RZ = 6.0 });
        list.Add(new FurSpot { Id = "leg0.dot", Name = "左前腿近爪点", Kind = SpotKind.LegDot, Leg = 0, X = .68, Y = -132.04, Z = .94, RX = 1.0 });

        // Dark forehead patches (tilted ellipses over the crown / brows).
        list.Add(new FurSpot { Id = "face.forehead.1", Name = "额斑·1", Kind = SpotKind.Face, X = -7.0, Y = 9.87, RX = 1.2, RY = .8, Rot = 87.91 });
        list.Add(new FurSpot { Id = "face.forehead.2", Name = "额斑·2", Kind = SpotKind.Face, X = -6.39, Y = 10.26, RX = 1.5, RY = .8, Rot = 52.21 });
        list.Add(new FurSpot { Id = "face.forehead.3", Name = "额斑·3", Kind = SpotKind.Face, X = -1.83, Y = 12.24, RX = 1.5, RY = 1.2, Rot = 71.49 });
        list.Add(new FurSpot { Id = "face.forehead.4", Name = "额斑·4", Kind = SpotKind.Face, X = 5.93, Y = 9.41, RX = 1.5, RY = .8, Rot = 69.15 });
        list.Add(new FurSpot { Id = "face.forehead.5", Name = "额斑·5", Kind = SpotKind.Face, X = 6.97, Y = 10.41, RX = 1.2, RY = .8, Rot = 132.12 });
        list.Add(new FurSpot { Id = "face.forehead.6", Name = "额斑·6", Kind = SpotKind.Face, X = 5.0, Y = 10.86, RX = 1.2, RY = .8, Rot = 116.61 });
        return list;
    }

    public static List<FurSpot> BeginEdit()
    {
        EnsureLoaded();
        if (editing == null) editing = Clone(current);
        if (editingMouth == null) editingMouth = CloneMouth(currentMouth);
        return editing;
    }

    public static void EndEdit()
    {
        editing = null;
        editingMouth = null;
    }

    public static void SetWorking(List<FurSpot> spots)
    {
        EnsureLoaded();
        editing = spots;
        if (editing == null) editing = Defaults();
        if (editingMouth == null) editingMouth = CloneMouth(currentMouth);
    }

    public static void ResetMouthWorking()
    {
        EnsureLoaded();
        if (editing == null) editing = Clone(current);
        editingMouth = MouthDefaults();
    }

    // Persist the working list and mouth and make them the live committed data.
    // The editor stays in "editing" mode so further changes still preview live.
    public static bool SaveWorking()
    {
        EnsureLoaded();
        if (editing == null) return false;
        MouthStyle mouth = editingMouth ?? MouthDefaults();
        if (!WriteToDisk(editing, mouth)) return false;
        current = Clone(editing);
        currentMouth = CloneMouth(mouth);
        lastWriteStamp = Stamp();
        return true;
    }

    public static void ReloadFromDisk()
    {
        editing = null;
        editingMouth = null;
        LoadFromDisk(out current, out currentMouth);
        lastWriteStamp = Stamp();
    }

    static void LoadFromDisk(out List<FurSpot> spots, out MouthStyle mouth)
    {
        try
        {
            string path = ConfigPath;
            if (!File.Exists(path))
            {
                spots = Defaults();
                mouth = MouthDefaults();
                return;
            }
            string[] lines = File.ReadAllLines(path);
            bool declared = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string row = lines[i] == null ? "" : lines[i].Trim();
                if (row == Header || row.StartsWith("@mouth|", StringComparison.Ordinal)) { declared = true; break; }
            }
            ParseConfig(lines, out spots, out mouth);
            // A v2 file with every shape deleted is a valid empty overlay set,
            // not a broken file: keep it instead of silently restoring defaults.
            if (spots.Count > 0 || declared) return;
        }
        catch (Exception)
        {
            // A broken or unreadable spots file falls back to the defaults.
        }
        spots = Defaults();
        mouth = MouthDefaults();
    }

    static bool WriteToDisk(List<FurSpot> spots, MouthStyle mouth)
    {
        try
        {
            string path = ConfigPath;
            string dir = Path.GetDirectoryName(path);
            if (!String.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, Serialize(spots, mouth), new UTF8Encoding(false));
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    static string Num(double value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    static string Clean(string text)
    {
        if (String.IsNullOrEmpty(text)) return "";
        return text.Replace('|', '/').Replace('\r', ' ').Replace('\n', ' ').Trim();
    }

    public static string ColorHex(int argb)
    {
        int a = (argb >> 24) & 255, r = (argb >> 16) & 255, g = (argb >> 8) & 255, b = argb & 255;
        if (a == 255) return "#" + r.ToString("X2", CultureInfo.InvariantCulture) + g.ToString("X2", CultureInfo.InvariantCulture) + b.ToString("X2", CultureInfo.InvariantCulture);
        return "#" + a.ToString("X2", CultureInfo.InvariantCulture) + r.ToString("X2", CultureInfo.InvariantCulture) + g.ToString("X2", CultureInfo.InvariantCulture) + b.ToString("X2", CultureInfo.InvariantCulture);
    }

    static int HexDigit(char c)
    {
        if (c >= '0' && c <= '9') return c - '0';
        if (c >= 'a' && c <= 'f') return c - 'a' + 10;
        if (c >= 'A' && c <= 'F') return c - 'A' + 10;
        return -1;
    }

    static bool TryHex(string text, out int value)
    {
        value = 0;
        if (String.IsNullOrEmpty(text)) return false;
        int start = 0;
        if (text[0] == '#') start = 1;
        else if (text.Length > 2 && text[0] == '0' && (text[1] == 'x' || text[1] == 'X')) start = 2;
        string hex = text.Substring(start).Trim();
        if (hex.Length != 6 && hex.Length != 8) return false;
        int parsed = 0;
        for (int i = 0; i < hex.Length; i++)
        {
            int d = HexDigit(hex[i]);
            if (d < 0) return false;
            parsed = (parsed << 4) | d;
        }
        if (hex.Length == 6) value = unchecked((int)0xFF000000) | parsed;
        else value = unchecked((int)parsed);
        return true;
    }

    static bool TryColor(string text, out int argb)
    {
        if (TryHex(text, out argb)) return true;
        argb = DefaultColor;
        return false;
    }

    public static string Serialize(IEnumerable<FurSpot> spots)
    {
        return Serialize(spots, MouthDefaults());
    }

    public static string Serialize(IEnumerable<FurSpot> spots, MouthStyle mouth)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Header);
        sb.AppendLine("# id|kind|leg|enabled|x|y|z|rx|ry|rz|edgeIn|edgeOut|wave|link|name|rot|color|followEye");
        sb.AppendLine("# @mouth|enabled|x|y|width|height (negative Y moves the mouth down)");
        if (mouth == null) mouth = MouthDefaults();
        sb.Append("@mouth|").Append(mouth.Enabled ? '1' : '0').Append('|');
        sb.Append(Num(mouth.X)).Append('|').Append(Num(mouth.Y)).Append('|');
        sb.Append(Num(mouth.Width)).Append('|').AppendLine(Num(mouth.Height));
        if (spots != null)
        {
            foreach (FurSpot s in spots)
            {
                if (s == null) continue;
                sb.Append(Clean(s.Id)).Append('|');
                sb.Append(s.Kind.ToString()).Append('|');
                sb.Append(s.Leg).Append('|');
                sb.Append(s.Enabled ? '1' : '0').Append('|');
                sb.Append(Num(s.X)).Append('|');
                sb.Append(Num(s.Y)).Append('|');
                sb.Append(Num(s.Z)).Append('|');
                sb.Append(Num(s.RX)).Append('|');
                sb.Append(Num(s.RY)).Append('|');
                sb.Append(Num(s.RZ)).Append('|');
                sb.Append(Num(s.EdgeIn)).Append('|');
                sb.Append(Num(s.EdgeOut)).Append('|');
                sb.Append(s.Wave ? '1' : '0').Append('|');
                sb.Append(Clean(s.Link)).Append('|');
                sb.Append(Clean(s.Name)).Append('|');
                sb.Append(Num(s.Rot)).Append('|');
                sb.Append(ColorHex(s.Color)).Append('|');
                sb.AppendLine(s.FollowEye.ToString(CultureInfo.InvariantCulture));
            }
        }
        return sb.ToString();
    }

    static bool TryDouble(string text, out double value)
    {
        return Double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && !Double.IsNaN(value) && !Double.IsInfinity(value);
    }

    static void ParseConfig(IEnumerable<string> lines, out List<FurSpot> list, out MouthStyle mouth)
    {
        list = new List<FurSpot>();
        mouth = MouthDefaults();
        if (lines == null) return;
        bool legacyFile = false;
        foreach (string line in lines)
        {
            if (String.IsNullOrEmpty(line)) continue;
            string row = line.Trim();
            if (row.Length == 0 || row[0] == '#') continue;
            if (row.StartsWith("@mouth|", StringComparison.Ordinal))
            {
                string[] mp = row.Split('|');
                MouthStyle m = MouthDefaults();
                if (mp.Length > 1) m.Enabled = mp[1].Trim() != "0";
                double v;
                if (mp.Length > 2 && TryDouble(mp[2], out v)) m.X = v;
                if (mp.Length > 3 && TryDouble(mp[3], out v)) m.Y = v;
                if (mp.Length > 4 && TryDouble(mp[4], out v)) m.Width = Math.Max(.2, Math.Min(3, v));
                if (mp.Length > 5 && TryDouble(mp[5], out v)) m.Height = Math.Max(.2, Math.Min(3, v));
                mouth = m;
                continue;
            }
            string[] parts = row.Split('|');
            if (parts.Length < 15) continue;
            bool legacyLine = parts.Length < 16;
            if (legacyLine) legacyFile = true;
            FurSpot s = new FurSpot();
            s.Id = parts[0].Trim();
            if (s.Id.Length == 0) continue;
            switch (parts[1].Trim().ToLowerInvariant())
            {
                case "face": s.Kind = SpotKind.Face; break;
                case "body": s.Kind = SpotKind.Body; break;
                case "legback": s.Kind = SpotKind.LegBack; break;
                case "legdot": s.Kind = SpotKind.LegDot; break;
                case "paw": s.Kind = SpotKind.Paw; break;
                default: continue;
            }
            int leg, wave, follow;
            if (!Int32.TryParse(parts[2], out leg)) leg = 0;
            s.Leg = leg == 1 ? 1 : 0;
            s.Enabled = parts[3].Trim() != "0";
            if (!TryDouble(parts[4], out s.X) || !TryDouble(parts[5], out s.Y) || !TryDouble(parts[6], out s.Z) ||
                !TryDouble(parts[7], out s.RX) || !TryDouble(parts[8], out s.RY) || !TryDouble(parts[9], out s.RZ))
                continue;
            if (!TryDouble(parts[10], out s.EdgeIn)) s.EdgeIn = 1.18;
            if (!TryDouble(parts[11], out s.EdgeOut)) s.EdgeOut = .52;
            if (!Int32.TryParse(parts[12], out wave)) wave = 0;
            s.Wave = wave != 0;
            s.Link = parts[13].Trim();
            s.Name = parts[14].Trim();
            if (s.Name.Length == 0) s.Name = s.Id;
            if (parts.Length > 15 && TryDouble(parts[15], out s.Rot))
            {
                if (s.Rot < -360 || s.Rot > 360 || Double.IsNaN(s.Rot)) s.Rot = 0;
            }
            else s.Rot = 0;
            int col;
            if (parts.Length > 16 && TryColor(parts[16], out col)) s.Color = col;
            else s.Color = DefaultColor;
            if (parts.Length > 17 && Int32.TryParse(parts[17], out follow)) s.FollowEye = Math.Max(0, Math.Min(2, follow));
            else s.FollowEye = 0;

            if (s.Kind == SpotKind.Face || s.Kind == SpotKind.Body || s.Kind == SpotKind.Paw)
            {
                s.RX = Math.Max(.01, s.RX);
                s.RY = Math.Max(.01, s.RY);
                if (s.Kind != SpotKind.Face) s.RZ = Math.Max(.01, s.RZ);
            }
            else
            {
                s.RX = Math.Max(.05, s.RX);
                s.X = Math.Max(0, Math.Min(1, s.X));
                if (legacyLine)
                {
                    // v1 only stored t and radius. Recover the old radial
                    // placement as angle + distance so v1 files look unchanged.
                    // v1's dot always used sideDir = tang x facing (cat-left/right
                    // relative): front+inner on the right leg, front+outer on the
                    // left leg. Preserve that placement in the new angle system.
                    if (s.Kind == SpotKind.LegBack) { s.Y = LegBackAngle; s.Z = LegBackDistance; }
                    else { s.Y = s.Leg == 1 ? -LegDotAngle : LegDotAngle; s.Z = LegDotDistance; }
                }
                else
                {
                    s.Y = Math.Max(-720, Math.Min(720, s.Y));
                    s.Z = Math.Max(.05, Math.Min(1.6, s.Z));
                }
            }
            list.Add(s);
        }
        // v1 files had no editable eye masks; add the two defaults so old saved
        // configurations keep the approved black masks. A v2 file may omit them
        // deliberately (the user deleted the masks), so leave v2 alone.
        if (legacyFile)
        {
            bool hasMask = false;
            for (int i = 0; i < list.Count; i++)
                if (list[i].FollowEye != 0 || list[i].Id.StartsWith("face.mask.", StringComparison.Ordinal)) { hasMask = true; break; }
            if (!hasMask) list.InsertRange(0, DefaultEyeMasks());
        }
    }

    public static List<FurSpot> Parse(IEnumerable<string> lines)
    {
        List<FurSpot> list;
        MouthStyle mouth;
        ParseConfig(lines, out list, out mouth);
        return list;
    }

    public static List<FurSpot> Parse(IEnumerable<string> lines, out MouthStyle mouth)
    {
        List<FurSpot> list;
        ParseConfig(lines, out list, out mouth);
        return list;
    }

    // A fresh, visible shape for the editor's "+" buttons. Names and ids stay
    // unique; the caller can immediately select and drag it.
    public static FurSpot NewSpot(SpotKind kind, int leg)
    {
        EnsureLoaded();
        string prefix;
        string label;
        switch (kind)
        {
            case SpotKind.Body: prefix = "custom.body"; label = "新身斑"; break;
            case SpotKind.LegBack: prefix = "custom.legback"; label = "新腿后斑"; break;
            case SpotKind.LegDot: prefix = "custom.legdot"; label = "新近爪点"; break;
            case SpotKind.Paw: prefix = "custom.paw"; label = "新爪斑"; break;
            default: prefix = "custom.face"; label = "新脸斑"; break;
        }
        List<FurSpot> pool = editing ?? current ?? Defaults();
        int number = 1;
        string id;
        while (true)
        {
            id = prefix + "." + number.ToString(CultureInfo.InvariantCulture);
            bool used = false;
            foreach (FurSpot s in pool)
                if (s != null && s.Id == id) { used = true; break; }
            if (!used) break;
            number++;
        }
        var spot = new FurSpot { Id = id, Name = label + " " + number.ToString(CultureInfo.InvariantCulture), Kind = kind, Enabled = true, Leg = leg == 1 ? 1 : 0 };
        switch (kind)
        {
            case SpotKind.Body:
                spot.X = .40; spot.Y = -13.0; spot.Z = 3.0; spot.RX = .12; spot.RY = 2.8; spot.RZ = 2.8;
                break;
            case SpotKind.LegBack:
                spot.X = .60; spot.Y = 35; spot.Z = LegBackDistance; spot.RX = 3.0;
                break;
            case SpotKind.LegDot:
                spot.X = .82; spot.Y = leg == 1 ? -LegDotAngle : LegDotAngle; spot.Z = LegDotDistance; spot.RX = 1.3;
                break;
            case SpotKind.Paw:
                spot.X = 0; spot.Y = 1.7; spot.Z = 1.8; spot.RX = 3.4; spot.RY = 2.8; spot.RZ = 4.0;
                break;
            default:
                spot.X = 5.0; spot.Y = -4.5; spot.RX = 1.2; spot.RY = .8;
                break;
        }
        return spot;
    }
}
