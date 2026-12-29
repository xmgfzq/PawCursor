using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("PawCursor")]
[assembly: System.Reflection.AssemblyProduct("PawCursor")]
[assembly: System.Reflection.AssemblyVersion("1.8.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.8.0.0")]

partial class DesktopCat : Form
{
    [StructLayout(LayoutKind.Sequential)]
    struct CursorState
    {
        public int size, flags; public IntPtr cursor; public Point pos;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Header
    {
        public int size, width, height;
        public short planes, depth;
        public int format, length, x, y, used, important;
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Blend
    {
        public byte op, flags, opacity, alpha;
    }
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    const int CursorShowing = 0x0001; // CURSOR_SHOWING from GetCursorInfo
    [DllImport("user32.dll")] static extern bool GetCursorInfo(ref CursorState c);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Point pt, int mode);
    [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m, int type, out uint x, out uint y);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc, ref Header info, uint usage, out IntPtr pixels, IntPtr file, int offset);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("user32.dll", SetLastError = true)] static extern bool UpdateLayeredWindow(IntPtr window, IntPtr target, ref Point topLeft, ref Size size, IntPtr dc, ref Point source, uint key, ref Blend blend, uint mode);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr window, IntPtr z, int x, int y, int w, int h, uint flags);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);
    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x08000000;
            return p;
        }
    }
    protected override bool ShowWithoutActivation
    {
        get
        {
            return true;
        }
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0xff)
            ReadWheel(m.LParam);
        if (m.Msg == 0x0312)
        {
            int id = m.WParam.ToInt32();
            if (id == 1) { ToggleStudio(); return; }
            if (id == 2) { TogglePause(); return; }
        }
        if (m.Msg == 0x84)
        {
            m.Result = new IntPtr(-1);
            return;
        }
        base.WndProc(ref m);
    }
    IntPtr dc, dib, dibPixels, previous, monitor;
    Bitmap bitmap;
    Graphics bmpGraphics;
    readonly byte[] rawBuf = new byte[64];
    // Fresh installs also start on the small size, matching the Huang Wuyi
    // look shipped in the release screenshots.
    int side, selected = 0;
    Rectangle area;
    float scale, dpi = 1;
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    readonly EventWaitHandle quit;
    readonly NotifyIcon tray = new NotifyIcon();
    readonly StudioWindow studio = new StudioWindow();
    readonly LaserOverlay laserOverlay = new LaserOverlay();
    readonly Icon icon;
    readonly bool test;
    bool hotkeyRegistered, firstRun;
    [StructLayout(LayoutKind.Sequential)]
    struct Device
    {
        public ushort page, usage; public uint flags; public IntPtr target;
    }
    [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(Device[] dev, uint n, uint size);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr h, uint command, byte[] data, ref uint size, uint header);
    void ReadWheel(IntPtr h)
    {
        uint offset = (uint)(8 + 2 * IntPtr.Size), len = 64;
        uint read = GetRawInputData(h, 0x10000003, rawBuf, ref len, offset);
        if (read == UInt32.MaxValue || read < offset + 8 || len > 64 || rawBuf[0] != 0)
            return;
        int pos = (int)offset + 4;
        if ((BitConverter.ToUInt16(rawBuf, pos) & 0x400) != 0)
        {
            wheel -= BitConverter.ToInt16(rawBuf, pos + 2);
            if (!test && timer.Interval > 10) timer.Interval = 10;
        }
    }

    static readonly string[] coats = { "黑猫", "橘猫", "白猫 · 灰心", "三花", "美短 · 银虎斑", "狸花", "暹罗猫", "奶牛猫", "布偶猫", "英短蓝猫", "金渐层", "银渐层", "德文 · 纯黑", "德文 · 左眼罩", "黄五一" };
    static readonly string[] actions = { "idle", "walk", "run", "pawLeft", "pawRight", "pawBoth", "stretch", "loading", "roll", "meow", "purr360", "spinFall", "sit", "lieDown", "sleep", "wake" };
    static readonly int[] levels = { 0, 15, 35, 65, 100 };
    readonly Effects effects;
    readonly HashSet<string> seen = new HashSet<string>();
    readonly string config = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PawCursor", "settings.txt");
    static readonly int TestFrames = 512 + 24 * coats.Length;
    // Release defaults mirror the author's daily setup (Huang Wuyi small,
    // Playful, capture-hide on, auto-start on, 35% volume) so a clean install
    // behaves like the published 1.6 build; every item remains editable.
    bool paused, ready, drawing, started, yarn = true, hideFromCapture = true, laserTrail = true, toyReaction = true, outline = true, autoStart = true;
    readonly CursorHideWatch cursorWatch = new CursorHideWatch();
    bool away, hasPointer;
    Point lastPointer, awayTarget;
    Rectangle awayArea;
    int awaySide;
    // Fresh installs (no settings.txt) start on Huang Wuyi (coat 14), so the
    // downloaded release shows the baked Huang Wuyi look immediately.
    int coat = 14, lang, cursorToy, wheel, count, priorButtons, priorVol;
    string customCursorPath = "";
    double last, raise, lastVolume = -1;
    Point anchor;
    bool dragging;
    string demo = "";
    class Input
    {
        public Point pointer;
        public int press, raw, scroll, volume, toy;
        public bool grab, busy, reset, toyReaction;
        public bool leftHeld, dragging, precision, menu, noPointer, textCursor;
        public string demo;
        public double time, dt;
    }
    class Pose
    {
        public Point origin;
        public string state;
        public int hit;
        public bool voice;
        public string motionCue;
        public PointF? ball;
    }
    StudioWindow.State BuildStudioState(float monitorDpi)
    {
        return new StudioWindow.State
        {
            Coat = coat,
            Size = selected,
            VolumeIndex = Math.Max(0, Array.IndexOf(levels, effects.Volume)),
            Lang = lang,
            CursorToy = cursorToy,
            Yarn = yarn,
            HideFromCapture = hideFromCapture,
            Outline = outline,
            AutoStart = autoStart,
            Spot = spot,
            Pin = pin,
            Distance = distance,
            PauseKey = pauseKey,
            ReducedMotion = reducedMotion,
            HideFullscreen = hideFullscreen,
            StudioShortcut = studioShortcut,
            MiddleShortcut = middleShortcut,
            FindSpace = findSpace,
            LaserTrail = laserTrail,
            ToyReaction = toyReaction,
            CustomCursorPath = customCursorPath,
            Accessory = accessory,
            Hat = hat,
            Paused = paused,
            Dpi = monitorDpi,
            Version = UpdateVersionText,
            UpdateState = updateState,
            UpdateVersion = updatePending != null ? updatePending.VersionText : ""
        };
    }
    bool ApplyAutoStart(bool enabled)
    {
        // --test uses synthetic input and must never write the registry.
        if (test) return true;
        return AutoStartRegistration.Apply(Application.ExecutablePath, enabled);
    }
    void ToggleAutoStart()
    {
        bool wanted = !autoStart;
        if (ApplyAutoStart(wanted))
        {
            autoStart = wanted;
            SaveOptions();
        }
        else if (!test)
        {
            // Keep the switch and the saved value honest if the Run key could
            // not be changed (locked-down policy, missing profile, etc.).
            MessageBox.Show(studio, Locale.Get(lang).AutoStartFailed, "PawCursor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        SyncStudio();
    }
    void ApplyCaptureAffinity()
    {
        if (test || !IsHandleCreated) return;
        // WDA_EXCLUDEFROMCAPTURE (0x11) hides the overlay from screenshots/recordings on Win10 2004+ & Win11.
        // Never fall back to WDA_MONITOR (0x01) which would paint a black box in captures.
        SetWindowDisplayAffinity(Handle, hideFromCapture ? 0x11u : 0x00u);
        laserOverlay.SetCaptureHide(hideFromCapture);
    }
    void ApplyCursorToy()
    {
        if (test) return;
        if (paused || cursorToy == CursorToys.Default)
        {
            CursorToys.Restore();
            laserOverlay.HideOverlay();
            return;
        }
        if (!CursorToys.Apply(cursorToy, customCursorPath, test))
        {
            cursorToy = CursorToys.Default;
            CursorToys.Restore();
            laserOverlay.HideOverlay();
        }
        else if (cursorToy != CursorToys.Laser || !laserTrail)
        {
            laserOverlay.HideOverlay();
        }
    }
    void PickCustomCursor()
    {
        if (test) return;
        bool wasTop = studio.TopMost;
        try
        {
            studio.TopMost = false;
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = Locale.Get(lang).CursorDialogTitle;
                dlg.Filter = "Cursor / Image (*.cur;*.ico;*.png)|*.cur;*.ico;*.png|All Files (*.*)|*.*";
                dlg.CheckFileExists = true;
                if (!String.IsNullOrEmpty(customCursorPath) && Directory.Exists(Path.GetDirectoryName(customCursorPath)))
                    dlg.InitialDirectory = Path.GetDirectoryName(customCursorPath);
                if (dlg.ShowDialog(studio) == DialogResult.OK)
                {
                    customCursorPath = dlg.FileName;
                    cursorToy = CursorToys.Custom;
                    ApplyCursorToy();
                    SaveOptions();
                    SyncStudio();
                }
            }
        }
        finally
        {
            if (!studio.IsDisposed) studio.TopMost = wasTop;
        }
    }
    void SyncStudio()
    {
        tray.Text = Locale.Get(lang).TrayText;
        studio.SyncState(BuildStudioState(dpi));
    }
    void ToggleStudio()
    {
        if (test || IsDisposed) return;
        if (studio.Visible)
        {
            studio.HidePanel();
            return;
        }
        Point pt = Cursor.Position;
        IntPtr mon = MonitorFromPoint(pt, 2);
        uint dx, dy;
        float monDpi = GetDpiForMonitor(mon, 0, out dx, out dy) == 0 ? dx / 96f : 1f;
        Rectangle work = Screen.FromPoint(pt).WorkingArea;
        studio.OpenNear(pt, work, BuildStudioState(monDpi));
        OnStudioShown();
    }
    void SaveOptions()
    {
        if (test)
            return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(config));
            // First 11 fields keep the 1.5.4 meaning (outline at 9, auto-start
            // at 10); the 2.2 guide/comfort fields are appended so old files
            // stay valid. Field 21 is the extended schema version.
            string line1 = String.Join(",", coat, selected, effects.Volume, yarn ? 1 : 0, lang,
                hideFromCapture ? 1 : 0, cursorToy, laserTrail ? 1 : 0, toyReaction ? 1 : 0,
                outline ? 1 : 0, autoStart ? 1 : 0,
                spot, pin.X, pin.Y, distance, pauseKey, middleShortcut ? 1 : 0,
                reducedMotion ? 1 : 0, hideFullscreen ? 1 : 0, studioShortcut ? 1 : 0,
                findSpace ? 1 : 0, 2, accessory, hat ? 1 : 0);
            string body = String.IsNullOrEmpty(customCursorPath) ? line1 : line1 + Environment.NewLine + customCursorPath;
            File.WriteAllText(config, body);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
    void LoadOptions()
    {
        int volume = 35;
        lang = Locale.Detect();
        firstRun = !test && !File.Exists(config);
        string source = config;
        if (!File.Exists(source))
        {
            string dir = Path.GetDirectoryName(config);
            string prev = Path.Combine(dir, "options-independent.txt");
            string legacy = Path.Combine(dir, "options.txt");
            if (File.Exists(prev))
                source = prev;
            else if (File.Exists(legacy))
                source = legacy;
        }
        // Both fresh installs and upgraded 1.5.4 settings start on Playful,
        // the close-following behaviour the author uses daily. Smart is opt-in
        // from the Interact settings page.
        spot = Partner.Playful;
        if (!test && File.Exists(source))
        {
            try
            {
                string[] lines = File.ReadAllLines(source);
                if (lines.Length > 0)
                {
                    int[] values = Array.ConvertAll(lines[0].Split(','), int.Parse);
                    if (values.Length >= 4 && values[0] >= 0 && values[0] < coats.Length && values[1] >= 0 && values[1] < 3 && Array.IndexOf(levels, values[2]) >= 0)
                    {
                        coat = values[0];
                        selected = values[1];
                        volume = values[2];
                        yarn = values[3] != 0;
                        if (source == config && values.Length >= 5 && values[4] >= 0 && values[4] < Locale.Count)
                            lang = values[4];
                        if (source == config && values.Length >= 6)
                            hideFromCapture = values[5] != 0;
                        if (source == config && values.Length >= 7 && values[6] >= 0 && values[6] < CursorToys.Count)
                            cursorToy = values[6];
                        if (source == config && values.Length >= 8)
                            laserTrail = values[7] != 0;
                        if (source == config && values.Length >= 9)
                            toyReaction = values[8] != 0;
                        if (source == config && values.Length >= 10)
                            outline = values[9] != 0;
                        // 11th value: launch at Windows startup. Old 10-value
                        // settings files keep the default (off).
                        if (source == config && values.Length >= 11)
                            autoStart = values[10] != 0;
                        // Extended schema (field 21 == 2): 2.2 companion guide,
                        // placement, comfort and shortcut settings.
                        if (source == config && values.Length >= 22 && values[21] == 2)
                        {
                            if (values[11] >= Partner.Playful && values[11] <= Partner.Custom)
                                spot = values[11];
                            int px = values[12], py = values[13];
                            if (Math.Abs((long)px) <= 1000000 && Math.Abs((long)py) <= 1000000)
                                pin = new Point(px, py);
                            if (values[14] >= 0 && values[14] <= 2) distance = values[14];
                            if (values[15] >= 0 && values[15] <= 2) pauseKey = values[15];
                            middleShortcut = values[16] != 0;
                            reducedMotion = values[17] != 0;
                            hideFullscreen = values[18] != 0;
                            studioShortcut = values[19] != 0;
                            findSpace = values[20] != 0;
                            // 1.8 wardrobe fields appended after the 22-field
                            // schema; field 21 stays 2 so 1.7.x can read back
                            // the companion fields and simply ignore these.
                            if (values.Length >= 23 && values[22] >= 0 && values[22] <= 2)
                                accessory = values[22];
                            if (values.Length >= 24)
                                hat = values[23] != 0;
                        }
                    }
                    if (source == config && lines.Length >= 2)
                    {
                        string p = lines[1].Trim();
                        if (File.Exists(p)) customCursorPath = p;
                        else if (cursorToy == CursorToys.Custom) cursorToy = CursorToys.Default;
                    }
                    else if (cursorToy == CursorToys.Custom)
                    {
                        cursorToy = CursorToys.Default;
                    }
                }
            }
            catch (Exception) {/* Invalid or unavailable settings use defaults. */}
        }
        effects.SetVolume(volume);
        tray.Text = Locale.Get(lang).TrayText;
    }
    DesktopCat(EventWaitHandle stop, bool testing)
    {
        test = testing;
        quit = stop;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        Bounds = new Rectangle(-20000, -20000, 1, 1);
        AutoScaleMode = AutoScaleMode.None;
        Text = "PawCursor";
        icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        tray.Icon = icon;
        tray.MouseUp += delegate(object s, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
                ToggleStudio();
        };
        tray.DoubleClick += delegate
        {
            Close();
        };

        effects = new Effects(test);
        studio.CoatPicked += id =>
        {
            coat = id;
            SaveOptions();
            SyncStudio();
        };
        studio.CursorPicked += id =>
        {
            cursorToy = id;
            ApplyCursorToy();
            SaveOptions();
            SyncStudio();
        };
        studio.CustomCursorRequested += delegate
        {
            PickCustomCursor();
        };
        studio.LaserTrailToggled += delegate
        {
            laserTrail = !laserTrail;
            if (!laserTrail) laserOverlay.HideOverlay();
            SaveOptions();
            SyncStudio();
        };
        studio.ToyReactionToggled += delegate
        {
            toyReaction = !toyReaction;
            SaveOptions();
            SyncStudio();
        };
        studio.ActionPicked += act =>
        {
            if (!paused) demo = act;
        };
        studio.SizePicked += id =>
        {
            selected = id;
            ready = false;
            SaveOptions();
            SyncStudio();
        };
        studio.VolumePicked += idx =>
        {
            effects.SetVolume(levels[idx]);
            SaveOptions();
            SyncStudio();
            if (!paused && idx != 0)
                demo = "meow";
        };
        studio.YarnToggled += delegate
        {
            yarn = !yarn;
            SaveOptions();
            SyncStudio();
        };
        studio.OutlineToggled += delegate
        {
            outline = !outline;
            SaveOptions();
            SyncStudio();
        };
        studio.CaptureHideToggled += delegate
        {
            hideFromCapture = !hideFromCapture;
            ApplyCaptureAffinity();
            SaveOptions();
            SyncStudio();
        };
        studio.AutoStartToggled += delegate
        {
            ToggleAutoStart();
        };
        studio.LangPicked += id =>
        {
            lang = id;
            SaveOptions();
            SyncStudio();
        };
        studio.PauseToggled += delegate
        {
            TogglePause();
        };
        studio.SpotPicked += target =>
        {
            if (target >= 0) pin = Cursor.Position;
            spot = target;
            guide.Forget();
            SaveOptions();
            SyncStudio();
        };
        studio.PinPicked += point =>
        {
            pin = point;
            spot = Partner.Custom;
            guide.Forget();
            SaveOptions();
            SyncStudio();
        };
        studio.DistancePicked += id =>
        {
            distance = id;
            guide.Distance = distance;
            guide.Forget();
            SaveOptions();
            SyncStudio();
        };
        studio.ReducedToggled += delegate
        {
            reducedMotion = !reducedMotion;
            guide.Forget();
            SaveOptions();
            SyncStudio();
        };
        studio.FullscreenToggled += delegate
        {
            hideFullscreen = !hideFullscreen;
            checkScreenAt = 0;
            SaveOptions();
            SyncStudio();
        };
        studio.PauseKeyPicked += id =>
        {
            pauseKey = id;
            ClearShortcuts();
            RegisterShortcut();
            SaveOptions();
            SyncStudio();
        };
        studio.StudioShortcutToggled += delegate
        {
            studioShortcut = !studioShortcut;
            ClearShortcuts();
            RegisterShortcut();
            SaveOptions();
            SyncStudio();
        };
        studio.MiddleShortcutToggled += delegate
        {
            middleShortcut = !middleShortcut;
            SaveOptions();
            SyncStudio();
        };
        studio.FindSpaceToggled += delegate
        {
            findSpace = !findSpace;
            SaveOptions();
            SyncStudio();
        };
        studio.UpdateClicked += delegate { OnUpdateClicked(); };
        studio.WardrobePicked += delegate(int id)
        {
            if (id == 0) { accessory = 0; hat = false; }
            else if (id == 1) accessory = accessory == 1 ? 0 : 1;
            else if (id == 2) accessory = accessory == 2 ? 0 : 2;
            else if (id == 3) hat = !hat;
            SaveOptions();
            SyncStudio();
        };
        studio.QuitRequested += delegate
        {
            Close();
        };
        LoadOptions();
        tray.Visible = !test;
        timer.Interval = 10;
        timer.Tick += Tick;
        Shown += Start;
        FormClosed += delegate
        {
            CursorToys.Restore();
            laserOverlay.HideOverlay();
            EndRenderer();
        };
    }
    async void Start(object sender, EventArgs args)
    {
        try
        {
            if (!test)
            {
                RegisterRawInputDevices(new[] { new Device { page = 1, usage = 2, flags = 0x100, target = Handle } }, 1, (uint)Marshal.SizeOf(typeof(Device)));
                RegisterShortcut();
                ApplyCaptureAffinity();
                ApplyCursorToy();
                // Reconcile HKCU Run with the saved setting once per launch,
                // so a moved executable or stale entry is repaired. Never runs
                // under --test, where ApplyAutoStart is a no-op.
                ApplyAutoStart(autoStart);
            }
            timer.Start();
            await BeginRenderer();
            started = true;
            if (firstRun)
            {
                SaveOptions();
                ToggleStudio();
            }
        }
        catch (Exception ex) { Fail(ex); }
    }
    void Fail(Exception ex)
    {
        if (IsDisposed)
            return;
        timer.Stop();
        count = -1;
        if (test)
            Console.Error.WriteLine(ex);
        else
            MessageBox.Show(ex.Message, "PawCursor");
        Close();
    }
    void Release()
    {
        if (bmpGraphics != null)
        {
            bmpGraphics.Dispose();
            bmpGraphics = null;
        }
        if (bitmap != null)
        {
            bitmap.Dispose();
            bitmap = null;
        }
        if (dc != IntPtr.Zero)
        {
            SelectObject(dc, previous);
            DeleteObject(dib);
            DeleteDC(dc);
            dc = IntPtr.Zero;
        }
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CursorToys.Restore();
            ClearShortcuts();
            timer.Dispose();
            effects.Dispose();
            tray.Visible = false;
            tray.Dispose();
            studio.Dispose();
            laserOverlay.Dispose();
            icon.Dispose();
            Release();
        }
        base.Dispose(disposing);
    }
    void CreateSurface()
    {
        scale = new[] { .7f, 1.16f, 1.54f }[selected];
        int n = Math.Min(960, (int)Math.Ceiling(216 * scale * dpi));
        if (n == side)
            return;
        Release();
        side = n;
        dc = CreateCompatibleDC(IntPtr.Zero);
        var h = new Header { size = 40, width = n, height = -n, planes = 1, depth = 32 };
        dib = CreateDIBSection(dc, ref h, 0, out dibPixels, IntPtr.Zero, 0);
        if (dib == IntPtr.Zero)
            throw new Win32Exception();
        previous = SelectObject(dc, dib);
        bitmap = new Bitmap(n, n, n * 4, PixelFormat.Format32bppPArgb, dibPixels);
        bmpGraphics = Graphics.FromImage(bitmap);
        bmpGraphics.SmoothingMode = SmoothingMode.AntiAlias;
        bmpGraphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
        bmpGraphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }
    unsafe void ClearDib()
    {
        if (dibPixels == IntPtr.Zero || side <= 0) return;
        int total = side * side;
        long* p = (long*)dibPixels;
        int quads = total >> 1;
        while (quads >= 8)
        {
            p[0] = 0; p[1] = 0; p[2] = 0; p[3] = 0;
            p[4] = 0; p[5] = 0; p[6] = 0; p[7] = 0;
            p += 8; quads -= 8;
        }
        while (quads-- > 0) *p++ = 0;
        if ((total & 1) != 0) *(int*)p = 0;
    }


    static bool Down(int button)
    {
        return GetAsyncKeyState(button) < 0;
    }
    Input Sample(CursorState cursor)
    {
        double now = clock.Elapsed.TotalSeconds;
        var input = new Input { pointer = cursor.pos, time = now, dt = Math.Max(.001, Math.Min(now - last, .06)), demo = demo, toy = cursorToy, toyReaction = toyReaction };
        demo = "";
        last = now;
        if (test)
        {
            input.time = 1 + count * .04;
            input.dt = .04;
            int tx = count <= 14 ? 200 + count * 8 : count < 30 ? 312 + (int)Math.Round((count - 14) * 21.125) : 650;
            input.pointer = new Point(tx, 410);
            if (count >= 262 && count < 292)
                input.pointer.X = 570 + (int)Math.Round(70 * Math.Sin((count - 262) * 1.05));
            input.press = count == 65 ? 1 : count == 84 ? 2 : count == 105 ? 3 : 0;
            input.scroll = count == 126 ? 120 : 0;
            if (count == 157)
                coat = 1;
            if (count == 330)
                input.demo = "spinFall";
            if (count == 37 || count == 345 || count == 467)
                input.volume = 1;
            input.grab = count >= 437 && count < 463;
            input.busy = count >= 482 && count < 502;
            if (count >= 512)
            {
                int index = count - 512;
                coat = (index / 24) % coats.Length;
                input.reset = index % 24 == 0;
                if (index % 24 == 2)
                    input.demo = "sit";
            }
            return input;
        }
        int buttons = (Down(1) ? 1 : 0) | (Down(2) ? 2 : 0) | (Down(4) ? 4 : 0);
        int edge = buttons & ~priorButtons;
        priorButtons = buttons;
        if (middleShortcut && (edge & 4) != 0 && Down(0x12)) // Alt + Middle-Click opens Studio
        {
            ToggleStudio();
            wheel = 0;
            return input;
        }
        if ((edge & 1) != 0)
            anchor = cursor.pos;
        if ((buttons & 1) == 0)
            dragging = false;
        else if (Math.Abs(cursor.pos.X - anchor.X) + Math.Abs(cursor.pos.Y - anchor.Y) > 9 * dpi)
            dragging = true;
        bool overStudio = studio.Visible && studio.Bounds.Contains(cursor.pos);
        if (!overStudio)
        {
            input.raw = edge;
            input.press = edge >= 3 ? 3 : edge;
            input.grab = dragging && yarn;
            input.scroll = wheel;
            input.leftHeld = (buttons & 1) != 0;
            input.dragging = dragging;
            input.precision = IsPrecise(cursor.cursor, dragging);
        }
        input.menu = systemMenu;
        input.textCursor = cursor.cursor == Cursors.IBeam.Handle;
        wheel = 0;
        input.busy = cursor.cursor == Cursors.WaitCursor.Handle || cursor.cursor == Cursors.AppStarting.Handle;
        int vol = Down(0xAF) ? 1 : Down(0xAE) ? -1 : Down(0xAD) ? -2 : 0;
        if (vol != 0 && (priorVol != vol || now - lastVolume > .28))
        {
            input.volume = vol;
            lastVolume = now;
        }
        priorVol = vol;
        return input;
    }
    void BeginAway()
    {
        double unit = scale * dpi;
        double sprite = side > 0 ? side : Math.Min(960, Math.Ceiling(216 * unit));
        // Kitten.x/y are relative to the virtual screen; use absolute screen
        // coordinates to pick the nearest horizontal edge of the whole desktop.
        awayTarget = CursorLure.OffscreenTarget(area, area.X + kitten.x, area.Y + kitten.y, unit, sprite);
        awayArea = area;
        awaySide = side;
    }
    void UpdateCursorLure(ref Input input, Point pointer, bool showing, bool wasReady)
    {
        bool wasAway = away;
        // Reset the debounce timers on the first frame after startup, pause,
        // resume or a size change, but keep an existing away state.
        away = cursorWatch.Step(showing, input.dt, !wasReady);
        if (away && (!wasAway || awayArea != area || awaySide != side))
            BeginAway();
        if (away)
        {
            // A stationary lure just beyond the edge keeps the cat outside. The
            // hidden pointer's buttons/wheel/volume keys must not make it swat
            // or roll at an invisible target; normal input resumes on return.
            input.pointer = awayTarget;
            input.press = 0;
            input.raw = 0;
            input.scroll = 0;
            input.grab = false;
            input.volume = 0;
            input.leftHeld = false;
            input.dragging = false;
            input.precision = false;
            input.menu = false;
            input.noPointer = false;
            // A hidden pointer moving to another monitor must not reset the cat
            // back onto the lure target mid-run.
            if (wasReady) input.reset = false;
        }
        else
        {
            input.pointer = pointer;
        }
    }
    async void Tick(object sender, EventArgs args)
    {
        if (quit.WaitOne(0))
        {
            Close();
            return;
        }
        if (!started)
        {
            if (clock.Elapsed.TotalSeconds > 25)
                Fail(new TimeoutException(Locale.Get(lang).Timeout));
            return;
        }
        if (!test) InspectGui();
        if (paused || drawing)
            return;
        drawing = true;
        try
        {
            // A save in the standalone spot editor should show up on the cat
            // without restarting PawCursor.
            SpotStore.PollExternalChange();
            var cursor = new CursorState { size = Marshal.SizeOf(typeof(CursorState)) };
            // Some applications hide the system pointer while typing or during
            // playback. Instead of blinking the overlay away, briefly confirm
            // the hide and then let the kitten chase a lure just off the virtual
            // screen; when the pointer is visibly back for a moment, it runs in
            // again. --test keeps using synthetic input and skips all of this.
            bool cursorInfo = GetCursorInfo(ref cursor);
            bool cursorShowing = cursorInfo && (cursor.flags & CursorShowing) != 0;
            Point pointer = cursor.pos;
            if (cursorInfo)
            {
                lastPointer = cursor.pos;
                hasPointer = true;
            }
            else if (hasPointer)
            {
                pointer = lastPointer;
            }
            cursor.pos = pointer;
            var input = Sample(cursor);
            // The guide places the cat inside the working area of the pointer's
            // (or pinned) monitor. --test keeps the virtual-screen frame used by
            // the synthetic regression frames.
            var role = Role;
            bool wasReady = ready;
            bool reset = !ready || RefreshWorkArea(role, test ? input.pointer : pointer);
            input.reset = reset;
            if (reset)
            {
                CreateSurface();
                guide.Reset();
            }
            ready = true;
            if (!test)
            {
                bool fullscreenNow = PollFullscreen();
                if (fullscreenNow)
                {
                    // Fullscreen auto-hide uses the same animated run-out/run-in
                    // as the hidden-pointer lure instead of snapping the window
                    // away: the companion runs off the edge, waits there, and
                    // runs back in when the fullscreen app releases the screen.
                    if (!fullscreenAway)
                    {
                        fullscreenAway = true;
                        away = false;
                        cursorWatch.Reset();
                        guide.Forget();
                        BeginAway();
                        laserOverlay.HideOverlay();
                    }
                    input.pointer = awayTarget;
                    input.press = input.raw = input.scroll = input.volume = 0;
                    input.grab = input.leftHeld = input.dragging = input.precision = false;
                    input.menu = input.busy = input.noPointer = false;
                }
                else
                {
                    if (fullscreenAway)
                    {
                        fullscreenAway = false;
                        guide.Forget();
                    }
                    // Hidden-cursor run-out/return is an original 1.5.4 feature
                    // and stays active in every companion mode (Park/Reduce
                    // included). Fullscreen auto-hide and hidden-pointer run-out
                    // are independent; when both conditions hold, the fullscreen
                    // branch above wins and this one resumes after it ends.
                    UpdateCursorLure(ref input, pointer, cursorShowing, wasReady);
                    input.noPointer = !cursorShowing && !away;
                    if (away)
                    {
                        input.raw = 0; input.leftHeld = false; input.dragging = false;
                        input.precision = false; input.menu = false; input.grab = false; input.busy = false;
                    }
                    else if (!cursorShowing)
                    {
                        input.press = input.raw = input.scroll = input.volume = 0;
                        input.leftHeld = input.dragging = input.grab = input.busy = input.precision = false;
                    }
                }
            }
            Pose pose = await Render(input);
            if (IsDisposed || paused || !ready)
                return;
            if (!fullscreenAway && (test || away || guide.Audible))
                effects.Step(pose.state, input.time, coat == 1, pose.hit, pose.voice, pose.motionCue);
            else
                effects.Stop();
            bool laserActive = !test && !paused && !away && !fullscreenAway && cursorShowing && !reducedMotion &&
                !fullscreen && cursorToy == CursorToys.Laser && laserTrail;
            if (!test)
                laserOverlay.Step(pointer, input.time, dpi, laserActive, hideFromCapture);
            bool calm = (pose.state == "idle" || pose.state == "sit") && input.press == 0 && input.scroll == 0 && !input.grab;
            timer.Interval = test ? 1 : laserActive ? 10 : pose.state == "sleep" ? 48 : calm ? 22 : 10;
            if (!test && input.time > raise && !studio.Visible && pose.state != "roll")
            {
                SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 0x13);
                raise = input.time + 3.0;
            }
            var size = new Size(side, side);
            var src = Point.Empty;
            var blend = new Blend { opacity = (byte)(test ? 0 : 255), alpha = 1 };
            if (!UpdateLayeredWindow(Handle, IntPtr.Zero, ref pose.origin, ref size, dc, ref src, 0, ref blend, 2))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            if (!Visible)
                Show();
            if (test)
                VerifyFrame(pose);
            if (++count == TestFrames && test)
            {
                foreach (string key in actions)
                if (!seen.Contains(key))
                    throw new InvalidDataException("Missing action " + key);
                if (!seen.Contains("yarn"))
                    throw new InvalidDataException("No yarn");
                if (!seen.Contains("queued"))
                    throw new InvalidDataException("Lost a volume event during a fall");
                foreach (string name in Effects.Names)
                if (!effects.Tested.Contains(name))
                    throw new InvalidDataException("Missing cue " + name);
                foreach (int level in levels)
                    effects.SetVolume(level);
                MotionChecks.Verify();
                GuideChecks.Verify();
                Locale.VerifyAll(coats.Length, 12);
                for (int toyId = 0; toyId < CursorToys.Custom; toyId++)
                {
                    int hx, hy;
                    using (var cb = CursorToys.RenderCursorBitmap(toyId, 48, out hx, out hy))
                    {
                        int alphaCount = 0;
                        for (int px = 0; px < cb.Width; px += 2)
                            for (int py = 0; py < cb.Height; py += 2)
                                if (cb.GetPixel(px, py).A > 120) alphaCount++;
                        if (alphaCount < 16 || hx < 0 || hx >= cb.Width || hy < 0 || hy >= cb.Height)
                            throw new InvalidDataException("Cursor toy bitmap invalid: " + toyId);
                    }
                }
                float[] testDpis = { 1f, 1.25f, 1.5f, 1.75f, 2f };
                for (int id = 0; id < Locale.Count; id++)
                {
                    using (var snap = studio.Snapshot(new StudioWindow.State { Coat = id % coats.Length, Size = 1, VolumeIndex = 2, Lang = id, CursorToy = (id + 1) % CursorToys.Custom, Yarn = true, HideFromCapture = true, Outline = true, LaserTrail = true, ToyReaction = true, Dpi = testDpis[id] }, id % 4, id % 2 == 1))
                    {
                        if (snap.Width < 700 || snap.GetPixel(snap.Width / 2, snap.Height / 2).A < 200)
                            throw new InvalidDataException("StudioWindow render failed for locale " + id);
                    }
                }
                // Interact page: companion modes, placement/pin, distance,
                // comfort toggles and the pause shortcut, in all 5 languages.
                string studioOut = Environment.GetEnvironmentVariable("PAWCURSOR_TEST_STUDIO");
                if (!String.IsNullOrEmpty(studioOut) && !Directory.Exists(studioOut)) studioOut = null;
                for (int id = 0; id < Locale.Count; id++)
                {
                    foreach (bool alt in new[] { false, true })
                    {
                        var st = new StudioWindow.State
                        {
                            Coat = 14, Size = 0, VolumeIndex = 2, Lang = id, CursorToy = 0,
                            Yarn = true, HideFromCapture = true, Outline = true, AutoStart = true,
                            LaserTrail = true, ToyReaction = true, Dpi = testDpis[id],
                            Spot = alt ? Partner.Custom : Partner.Smart,
                            Pin = new Point(-1440, 576), Distance = alt ? 2 : 0,
                            PauseKey = alt ? 2 : 1, MiddleShortcut = true, StudioShortcut = true,
                            ReducedMotion = alt, HideFullscreen = alt,
                            Version = "1.8.0", UpdateState = alt ? 2 : 0, UpdateVersion = "1.8.1"
                        };
                        using (var snap = studio.Snapshot(st, 3, alt))
                        {
                            if (snap.Width < 700 || snap.GetPixel(snap.Width / 2, snap.Height / 2).A < 200)
                                throw new InvalidDataException("StudioWindow interact render failed for locale " + id);
                            if (studioOut != null)
                                snap.Save(Path.Combine(studioOut, "interact-" + id + (alt ? "-alt" : "") + ".png"), ImageFormat.Png);
                        }
                    }
                }
                // Wardrobe drawer: Huang Wuyi gets a fourth "Wardrobe" button
                // under the stage that opens the accessory drawer. Other coats
                // must keep the normal three quick chips.
                string[] wardrobeModes = { "-tie", "-scarf", "-scarfhat" };
                for (int id = 0; id < Locale.Count; id++)
                {
                    for (int mode = 0; mode < 3; mode++)
                    {
                        bool scarf = mode >= 1;
                        var st = new StudioWindow.State
                        {
                            Coat = 14, Size = 0, VolumeIndex = 2, Lang = id, CursorToy = 0,
                            Yarn = true, HideFromCapture = true, Outline = true, AutoStart = true,
                            LaserTrail = true, ToyReaction = true, Dpi = testDpis[id], Spot = Partner.Playful,
                            Version = "1.8.0", Accessory = scarf ? 2 : 1, Hat = mode != 1
                        };
                        using (var snap = studio.Snapshot(st, 0, mode == 2, true))
                        {
                            if (snap.Width < 700 || snap.GetPixel(snap.Width / 2, snap.Height / 2).A < 200)
                                throw new InvalidDataException("StudioWindow wardrobe render failed for locale " + id);
                            if (studioOut != null)
                                snap.Save(Path.Combine(studioOut, "wardrobe-" + id + wardrobeModes[mode] + ".png"), ImageFormat.Png);
                        }
                    }
                }
                using (var snap = studio.Snapshot(new StudioWindow.State
                {
                    Coat = 0, Size = 1, VolumeIndex = 2, Lang = 0, CursorToy = 0, Yarn = true,
                    HideFromCapture = true, Outline = true, LaserTrail = true, ToyReaction = true,
                    Dpi = 1f, Version = "1.8.0", Accessory = 2, Hat = true
                }, 0, false))
                {
                    if (snap.Width < 700 || snap.GetPixel(snap.Width / 2, snap.Height / 2).A < 200)
                        throw new InvalidDataException("StudioWindow wardrobe locked render failed");
                    if (studioOut != null)
                        snap.Save(Path.Combine(studioOut, "wardrobe-locked.png"), ImageFormat.Png);
                }
                // Optional visual sheets: 360-degree wardrobe passes and a set
                // of common actions from the front and side. Test-only output.
                WardrobeChecks.Verify();
                string wardrobeOut = Environment.GetEnvironmentVariable("PAWCURSOR_TEST_WARDROBE");
                if (!String.IsNullOrEmpty(wardrobeOut)) WardrobeChecks.Export(wardrobeOut);
                // Settings page: all five locales at their DPI, with the startup
                // toggle both off and on. Everything must fit the 732x520 logical
                // window (1098x780 at 150% DPI).
                for (int id = 0; id < Locale.Count; id++)
                {
                    using (var snap = studio.Snapshot(new StudioWindow.State { Coat = 0, Size = 1, VolumeIndex = 2, Lang = id, CursorToy = 0, Yarn = true, HideFromCapture = true, Outline = true, LaserTrail = true, ToyReaction = true, AutoStart = id % 2 == 1, Dpi = testDpis[id] }, 3, id % 2 == 0))
                    {
                        if (snap.Width < 700 || snap.GetPixel(snap.Width / 2, snap.Height / 2).A < 200)
                            throw new InvalidDataException("StudioWindow settings render failed for locale " + id);
                    }
                }
                // The coat grid / mini icons must render for every coat, including
                // the local Devon and Huang Wuyi entries.
                for (int c = 0; c < coats.Length; c++)
                {
                    using (var snap = studio.Snapshot(new StudioWindow.State { Coat = c, Size = 1, VolumeIndex = 2, Lang = 0, CursorToy = 0, Yarn = true, HideFromCapture = true, Outline = (c % 2) == 0, LaserTrail = true, ToyReaction = true, Dpi = 1f }, 0, false))
                    {
                        if (snap.Width < 700 || snap.GetPixel(snap.Width / 2, snap.Height / 2).A < 200)
                            throw new InvalidDataException("StudioWindow coat render failed for coat " + c);
                    }
                }
                Close();
            }
        }
        catch (Exception ex) { Fail(ex); }
        finally { drawing = false; }
    }
    void VerifyFrame(Pose pose)
    {
        int expected = count == 69 ? 1 : count == 88 ? 2 : count == 110 ? 3 : 0;
        if (count >= 65 && count < 126 && pose.hit != expected)
            throw new InvalidDataException("Unexpected paw contact at frame " + count + ", got " + pose.hit);
        if (seen.Add(pose.state))
            Console.WriteLine(count + " " + pose.state);
        if (pose.ball.HasValue)
            seen.Add("yarn");
        if (count > 345 && count < 437 && pose.voice)
            seen.Add("queued");
        if (count >= 512 && (count - 512) % 24 == 22)
        {
            int painted = 0;
            for (int x = 0; x < side; x += 3)
            for (int y = 0; y < side; y += 3)
            if (bitmap.GetPixel(x, y).A > 200)
                painted++;
            if (painted < 90)
                throw new InvalidDataException("Empty coat " + coat);
        }
        string dir = Environment.GetEnvironmentVariable("PAWCURSOR_TEST_FRAMES");
        if (!String.IsNullOrEmpty(dir) && Directory.Exists(dir))
        {
            bitmap.Save(Path.Combine(dir, count.ToString("D3") + ".png"), ImageFormat.Png);
        }
    }
    [STAThread]
    static int Main(string[] args)
    {
        // The freshly downloaded update runs this handoff: wait for the old
        // process, replace the old exe, start it again.
        if (args.Length >= 2 && args[0] == "--apply-update")
        {
            int oldPid = 0;
            if (args.Length >= 3) Int32.TryParse(args[2], out oldPid);
            return UpdateApplier.Run(args[1], oldPid);
        }
        bool test = args.Length == 1 && args[0] == "--test";
        try
        {
            try
            {
                SetProcessDpiAwarenessContext(new IntPtr(-4));
            }
            catch (EntryPointNotFoundException) { SetProcessDPIAware(); }
            const string quitName = @"Local\PawCursor.Desktop.Exit";
            EventWaitHandle quit = null;
            if (test)
            {
                bool testCreated;
                quit = new EventWaitHandle(false, EventResetMode.AutoReset, null, out testCreated);
            }
            else
            {
                // If an older instance is already running, ask it to exit, wait
                // for it to release the named event, then take over in THIS new
                // process. (Previously the new process signalled the old one and
                // immediately returned, so launching the new exe while the old
                // one was running closed both.)
                for (int attempt = 0; attempt < 4 && quit == null; attempt++)
                {
                    bool mine;
                    var handle = new EventWaitHandle(false, EventResetMode.AutoReset, quitName, out mine);
                    if (mine)
                    {
                        quit = handle;
                        break;
                    }
                    handle.Set();
                    handle.Dispose();
                    DateTime until = DateTime.UtcNow.AddSeconds(8);
                    while (DateTime.UtcNow < until)
                    {
                        bool exists;
                        try
                        {
                            using (var probe = EventWaitHandle.OpenExisting(quitName)) { exists = true; }
                        }
                        catch (WaitHandleCannotBeOpenedException) { exists = false; }
                        if (!exists) break;
                        Thread.Sleep(100);
                    }
                }
                if (quit == null) return 0;
            }
            using (quit)
            {
                Application.EnableVisualStyles();
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                using (var app = new DesktopCat(quit, test))
                {
                    Application.Run(app);
                    if (test && app.count != TestFrames)
                        return 2;
                }
            }
            return 0;
        }
        catch (Exception ex)
        {
            if (test)
                Console.Error.WriteLine(ex);
            else
                MessageBox.Show(ex.Message, "PawCursor");
            return 1;
        }
        finally
        {
            CursorToys.Restore();
        }
    }
}

// Debounces raw GetCursorInfo visibility. A hidden pointer must stay hidden
// for HideDelay before the kitten is lured off-screen; it must stay visible
// for ShowDelay before the kitten is allowed to come back. Brief hide/show
// flips (fullscreen transitions, typing, playback controls) do nothing.
internal sealed class CursorHideWatch
{
    public const double HideDelay = .40;
    public const double ShowDelay = .22;
    double hiddenFor, visibleFor;
    public bool Away { get; private set; }

    public void Reset()
    {
        hiddenFor = visibleFor = 0;
        Away = false;
    }

    // fresh restarts both timers without clearing Away (used after pause,
    // resume or a recreated surface).
    public bool Step(bool visible, double dt, bool fresh = false)
    {
        if (fresh)
        {
            hiddenFor = 0;
            visibleFor = 0;
        }
        if (dt > 0)
        {
            if (visible)
            {
                hiddenFor = 0;
                if (Away)
                {
                    visibleFor += dt;
                    if (visibleFor >= ShowDelay)
                    {
                        Away = false;
                        visibleFor = 0;
                    }
                }
                else visibleFor = 0;
            }
            else
            {
                visibleFor = 0;
                if (!Away)
                {
                    hiddenFor += dt;
                    if (hiddenFor >= HideDelay)
                    {
                        Away = true;
                        hiddenFor = 0;
                    }
                }
            }
        }
        return Away;
    }
}

// Places the off-screen lure far enough past the virtual screen edge that the
// kitten's whole square render surface settles outside. The kitten rests up to
// RestRadius (max 54, see Kitten.cs) behind its target, and the sprite is side
// pixels wide, so gap = 54*unit + side/2 + 60 covers the Kitten settle plus
// rounding/gait overshoot. The target keeps the cat's current height (clamped
// inside the desktop) so it runs horizontally off the nearest side.
internal static class CursorLure
{
    public const double MaxRestRadius = 54.0;
    public const double EdgeClearance = 60.0;

    public static Point OffscreenTarget(Rectangle area, double catScreenX, double catScreenY, double unit, double side)
    {
        if (area.Width <= 0 || area.Height <= 0)
            return new Point((int)Math.Round(catScreenX), (int)Math.Round(catScreenY));
        if (unit <= 0) unit = 1;
        if (side <= 0) side = Math.Min(960.0, Math.Ceiling(216.0 * unit));
        double gap = MaxRestRadius * unit + side * .5 + EdgeClearance;
        bool left = catScreenX < area.Left + area.Width * .5;
        double pad = Math.Min(96.0, Math.Max(24.0, area.Height * .12));
        double low = area.Top + pad, high = area.Bottom - pad;
        double y = high < low ? area.Top + area.Height * .5 : Math.Max(low, Math.Min(high, catScreenY));
        return new Point((int)Math.Round(left ? area.Left - gap : area.Right + gap), (int)Math.Round(y));
    }
}

// HKCU\...\Run entry for the current executable. Other Run values are never
// touched. Every registry failure is reported as false so the UI can keep the
// saved setting honest instead of crashing. Callers must skip this under --test.
internal static class AutoStartRegistration
{
    public const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string ValueName = "PawCursor";

    public static string Command(string executablePath)
    {
        if (String.IsNullOrEmpty(executablePath) || executablePath.IndexOf('"') >= 0)
            return null;
        // No arguments: the registered command is exactly the quoted exe path,
        // so flags used for a one-off launch (for example --test) never leak in.
        return "\"" + executablePath + "\"";
    }

    public static bool Apply(string executablePath, bool enabled)
    {
        try
        {
            if (enabled)
            {
                string command = Command(executablePath);
                if (command == null) return false;
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (key == null) return false;
                    string existing = key.GetValue(ValueName) as string;
                    if (!String.Equals(existing, command, StringComparison.Ordinal))
                        key.SetValue(ValueName, command, RegistryValueKind.String);
                }
            }
            else
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key != null)
                        key.DeleteValue(ValueName, false);
                }
            }
            return true;
        }
        catch (Exception)
        {
            // UnauthorizedAccessException / SecurityException / IOException and
            // malformed registry views all fail soft; the setting is unchanged.
            return false;
        }
    }
}
