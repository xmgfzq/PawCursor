using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

// Quiet update orchestration for the Studio title-bar text.
// Nothing here runs unless Studio is opened; checks are cached for 24 hours.
partial class DesktopCat
{
    internal const int UpdateIdle = 0, UpdateChecking = 1, UpdateAvailable = 2, UpdateDownloading = 3,
        UpdateApplying = 4, UpdateLatest = 5, UpdateCheckFailed = 6, UpdateDownloadFailed = 7;

    int updateState = UpdateIdle;
    string updateVersion = "";
    UpdateRelease updatePending;
    bool updateBusy;

    string UpdateVersionText { get { return UpdateService.CurrentVersionText; } }

    void SyncUpdateStudio()
    {
        if (!test && !IsDisposed && studio != null && studio.Visible) SyncStudio();
    }

    // Called when Studio is opened (Alt+P / tray / first-run). Silent, once per
    // 24 hours, and only here: never while Studio stays closed, never on startup.
    void OnStudioShown()
    {
        if (test || IsDisposed || updateBusy) return;
        UpdateCache cached = UpdateService.ReadCache();
        if (cached != null && cached.Release != null &&
            (DateTime.UtcNow - cached.CheckedAt).TotalHours < UpdateService.CacheHours)
        {
            ApplyCachedUpdate(cached);
            return;
        }
        if (updateState == UpdateAvailable && updatePending != null)
        {
            SyncUpdateStudio();
            return;
        }
        StartUpdateCheck(false, updatePending != null);
    }

    void ApplyCachedUpdate(UpdateCache cached)
    {
        if (cached.Release.Version > UpdateService.CurrentVersion)
        {
            updatePending = cached.Release;
            updateVersion = cached.Release.VersionText;
            updateState = UpdateAvailable;
        }
        else
        {
            updatePending = null;
            updateVersion = "";
            updateState = UpdateIdle;
        }
        SyncUpdateStudio();
    }

    // The only clickable update affordance: the muted title-bar text.
    void OnUpdateClicked()
    {
        if (test || IsDisposed) return;
        if (updateBusy || updateState == UpdateChecking || updateState == UpdateDownloading || updateState == UpdateApplying) return;
        if (updateState == UpdateAvailable && updatePending != null)
        {
            BeginUpdateDownload();
            return;
        }
        StartUpdateCheck(true, updatePending != null);
    }

    void StartUpdateCheck(bool manual, bool keepAvailable)
    {
        if (updateBusy) return;
        updateBusy = true;
        if (manual)
        {
            updateState = UpdateChecking;
            SyncUpdateStudio();
        }
        Task.Run(delegate
        {
            UpdateRelease rel = null;
            Exception err = null;
            try { rel = UpdateService.CheckLatest(); }
            catch (Exception ex) { err = ex; }
            try
            {
                if (!IsDisposed)
                    BeginInvoke((Action)delegate { FinishUpdateCheck(rel, err, manual); });
            }
            catch (Exception) { }
        });
    }

    void FinishUpdateCheck(UpdateRelease rel, Exception err, bool manual)
    {
        updateBusy = false;
        if (err != null)
        {
            if (updatePending != null)
            {
                updateState = UpdateAvailable;
                SyncUpdateStudio();
            }
            else if (manual)
            {
                ShowUpdateNotice(UpdateCheckFailed);
            }
            else
            {
                updateState = UpdateIdle;
                SyncUpdateStudio();
            }
            return;
        }
        if (rel != null && rel.Version > UpdateService.CurrentVersion)
        {
            updatePending = rel;
            updateVersion = rel.VersionText;
            updateState = UpdateAvailable;
            UpdateService.WriteCache(rel);
            SyncUpdateStudio();
            return;
        }
        updatePending = null;
        updateVersion = "";
        if (rel != null) UpdateService.WriteCache(rel);
        if (manual) ShowUpdateNotice(UpdateLatest);
        else
        {
            updateState = UpdateIdle;
            SyncUpdateStudio();
        }
    }

    void ShowUpdateNotice(int notice)
    {
        int expected = notice;
        updateState = notice;
        SyncUpdateStudio();
        Task.Delay(4000).ContinueWith(delegate
        {
            try
            {
                if (!IsDisposed)
                    BeginInvoke((Action)delegate
                    {
                        if (updateState == expected)
                        {
                            updateState = updatePending != null ? UpdateAvailable : UpdateIdle;
                            SyncUpdateStudio();
                        }
                    });
            }
            catch (Exception) { }
        });
    }

    void BeginUpdateDownload()
    {
        if (updateBusy || updatePending == null) return;
        UpdateRelease rel = updatePending;
        updateBusy = true;
        updateState = UpdateDownloading;
        SyncUpdateStudio();
        string dir = Path.Combine(Path.GetDirectoryName(config), "update");
        string temp = Path.Combine(dir, "PawCursor-update.exe");
        Task.Run(delegate
        {
            Exception err = null;
            try { UpdateService.DownloadVerified(rel, temp); }
            catch (Exception ex) { err = ex; }
            try
            {
                if (!IsDisposed)
                    BeginInvoke((Action)delegate { FinishUpdateDownload(temp, err); });
            }
            catch (Exception) { }
        });
    }

    void FinishUpdateDownload(string temp, Exception err)
    {
        if (err != null)
        {
            updateBusy = false;
            ShowUpdateNotice(UpdateDownloadFailed);
            return;
        }
        updateState = UpdateApplying;
        SyncUpdateStudio();
        try
        {
            string args = "--apply-update \"" + Application.ExecutablePath + "\" " + Process.GetCurrentProcess().Id;
            Process.Start(new ProcessStartInfo { FileName = temp, Arguments = args, UseShellExecute = false });
            // The downloaded binary waits for this PID, replaces the old exe in
            // place and starts it again. Settings and the Run key stay intact.
            Close();
        }
        catch (Exception)
        {
            updateBusy = false;
            ShowUpdateNotice(UpdateDownloadFailed);
        }
    }
}
