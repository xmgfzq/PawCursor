using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

// PawCursor Studio — modern frameless control panel with a live 60fps 3D kitten stage.
// All fonts use GraphicsUnit.Pixel inside the DPI-scaled world transform so layout
// stays crisp and identical across 100%, 125%, 150%, 175% and 200% Windows DPI.
sealed class StudioWindow : Form
{
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    const float LogicalW = 732f, LogicalH = 520f;
    const float TitleH = 54f, LeftW = 280f;

    public sealed class State
    {
        public int Coat, Size, VolumeIndex, Lang, CursorToy;
        public bool Yarn, HideFromCapture, Paused, LaserTrail, ToyReaction, AutoStart;
        public bool Outline = true;
        public int Spot = -1, Distance, PauseKey = 1;
        public Point Pin;
        public bool ReducedMotion, HideFullscreen, StudioShortcut = true, MiddleShortcut = true, FindSpace;
        public string CustomCursorPath;
        public float Dpi;
        public string Version = "", UpdateVersion = "";
        public int UpdateState;
        public int Accessory; // 0 none, 1 tie set, 2 scarf
        public bool Hat;
    }

    public event Action<int> CoatPicked;
    public event Action<int> CursorPicked;
    public event Action CustomCursorRequested;
    public event Action LaserTrailToggled;
    public event Action ToyReactionToggled;
    public event Action<string> ActionPicked;
    public event Action<int> SizePicked;
    public event Action<int> VolumePicked;
    public event Action YarnToggled;
    public event Action CaptureHideToggled;
    public event Action AutoStartToggled;
    public event Action OutlineToggled;
    public event Action<int> LangPicked;
    public event Action PauseToggled;
    public event Action<int> SpotPicked;
    public event Action<Point> PinPicked;
    public event Action<int> DistancePicked;
    public event Action ReducedToggled;
    public event Action FullscreenToggled;
    public event Action<int> PauseKeyPicked;
    public event Action StudioShortcutToggled;
    public event Action MiddleShortcutToggled;
    public event Action FindSpaceToggled;
    public event Action QuitRequested;
    public event Action UpdateClicked;
    public event Action<int> WardrobePicked;

    struct HitZone
    {
        public RectangleF Rect;
        public string Tag;
        public int Index;
    }

    static readonly string[] ActionKeys =
    {
        "wash", "knead", "pounce", "meow",
        "pawLeft", "pawRight", "pawBoth", "roll",
        "purr360", "spinFall", "sleep", "wake"
    };
    static readonly string[] AllActionKeys =
    {
        "wash", "knead", "pounce", "meow",
        "pawLeft", "pawRight", "pawBoth", "roll",
        "purr360", "spinFall", "sleep", "wake",
        "pet", "startle", "earScratch", "peekBug", "stretch", "loading",
        "idle", "sit", "lieDown"
    };
    static readonly int[] VolLevels = { 0, 15, 35, 65, 100 };

    readonly Timer stageTimer = new Timer();
    readonly Stopwatch watch = Stopwatch.StartNew();
    readonly Kitten previewKitten = new Kitten();
    readonly List<HitZone> zones = new List<HitZone>();
    Cat previewCat;
    Bitmap customThumb;
    string customThumbPath = "";
    State current = new State { Dpi = 1f, LaserTrail = true, ToyReaction = true };

    float dpi = 1f;
    bool dark;
    int activeTab; // 0 = Coats, 1 = Cursor, 2 = Actions, 3 = Interact + Settings
    bool wardrobeOpen; // Huang Wuyi's wardrobe drawer, opened from the bottom button
    string hoverTag = "";
    int hoverIndex = -1;
    double lastTick;
    string queuedPreviewDemo = "";
    PointF stagePointer = new PointF(124, 158);
    bool stageReset = true;
    string currentActionLabel = "";
    double pinAt;

    public StudioWindow()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        AutoScaleMode = AutoScaleMode.None;
        KeyPreview = true;
        Text = "PawCursor Studio";

        stageTimer.Interval = 16;
        stageTimer.Tick += OnStageTick;
    }

    static bool DetectDarkTheme()
    {
        try
        {
            using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
            {
                if (key != null)
                {
                    object val = key.GetValue("AppsUseLightTheme");
                    if (val is int) return ((int)val) == 0;
                }
            }
        }
        catch (Exception) { }
        return false;
    }

    void ApplyDwmFrame()
    {
        if (!IsHandleCreated) return;
        try
        {
            int corner = 2; // DWMWCP_ROUND (Windows 11 native rounded corners + shadow)
            DwmSetWindowAttribute(Handle, 33, ref corner, sizeof(int));
            int border = dark ? 0x00464050 : 0x00C8BEB4;
            DwmSetWindowAttribute(Handle, 34, ref border, sizeof(int));
        }
        catch (Exception) { }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplyDwmFrame();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            stageTimer.Stop();
            stageTimer.Dispose();
            if (previewCat != null) { previewCat.Dispose(); previewCat = null; }
            if (customThumb != null) { customThumb.Dispose(); customThumb = null; }
        }
        base.Dispose(disposing);
    }

    void RefreshCustomThumb()
    {
        string p = current.CustomCursorPath ?? "";
        if (String.Equals(p, customThumbPath, StringComparison.OrdinalIgnoreCase)) return;
        customThumbPath = p;
        if (customThumb != null) { customThumb.Dispose(); customThumb = null; }
        if (!String.IsNullOrEmpty(p))
            customThumb = CursorToys.LoadCustomBitmap(p, 48);
    }

    public void SyncState(State s)
    {
        current = s;
        if (s.Coat != 14) wardrobeOpen = false;
        RefreshCustomThumb();
        if (Visible) Invalidate();
    }

    public void OpenNear(Point cursorScreen, Rectangle workArea, State s)
    {
        current = s;
        wardrobeOpen = false;
        RefreshCustomThumb();
        dark = DetectDarkTheme();
        dpi = Math.Max(1f, s.Dpi);
        int w = (int)Math.Ceiling(LogicalW * dpi);
        int h = (int)Math.Ceiling(LogicalH * dpi);
        Size = new Size(w, h);
        if (previewCat == null) previewCat = new Cat(2);

        int x = workArea.Left + (workArea.Width - w) / 2;
        int y = workArea.Top + (workArea.Height - h) / 2;
        int cx = cursorScreen.X - w / 2, cy = cursorScreen.Y - h / 2;
        int pad = (int)Math.Round(16 * dpi);
        x = Math.Max(workArea.Left + pad, Math.Min(workArea.Right - w - pad, (x + cx * 2) / 3));
        y = Math.Max(workArea.Top + pad, Math.Min(workArea.Bottom - h - pad, (y + cy * 2) / 3));
        Location = new Point(x, y);

        hoverTag = ""; hoverIndex = -1;
        stageReset = true;
        pinAt = 0;
        lastTick = watch.Elapsed.TotalSeconds;
        ApplyDwmFrame();
        if (!Visible) Show();
        Activate();
        stageTimer.Start();
        Invalidate();
    }

    public void HidePanel()
    {
        pinAt = 0;
        stageTimer.Stop();
        if (Visible) Hide();
    }

    void Locate(Point screenPoint)
    {
        pinAt = 0;
        if (PinPicked != null) PinPicked(screenPoint);
        Invalidate();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F2)
        {
            // Like 2.2, F2 captures the current pointer position while Studio
            // has focus; the "3s" button allows moving the pointer first.
            if (Visible) Locate(Cursor.Position);
            e.Handled = true;
            return;
        }
        if (e.KeyCode == Keys.Escape)
        {
            if (pinAt > 0) { pinAt = 0; Invalidate(); e.Handled = true; return; }
            HidePanel();
            e.Handled = true;
            return;
        }
        base.OnKeyDown(e);
    }

    void OnStageTick(object sender, EventArgs e)
    {
        if (!Visible) { stageTimer.Stop(); return; }
        double now = watch.Elapsed.TotalSeconds;
        double dt = Math.Max(.008, Math.Min(.05, now - lastTick));
        lastTick = now;
        if (pinAt > 0 && now >= pinAt) Locate(Cursor.Position);
        StepPreview(now, dt);
        Invalidate();
    }

    void StepPreview(double now, double dt)
    {
        var f = new FrameInput
        {
            time = now,
            dt = dt,
            x = stagePointer.X,
            y = stagePointer.Y,
            width = 240,
            height = 240,
            unit = 1.16,
            toy = current.CursorToy,
            toyReaction = current.ToyReaction,
            accessory = current.Accessory,
            hat = current.Hat,
            demo = queuedPreviewDemo,
            reset = stageReset
        };
        queuedPreviewDemo = "";
        stageReset = false;
        previewKitten.Step(f);
    }

    static GraphicsPath RoundedRect(RectangleF r, float radius)
    {
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    static void FillRound(Graphics g, RectangleF r, float radius, Color fill, Color border, float penW)
    {
        using (var path = RoundedRect(r, radius))
        {
            if (fill.A > 0) using (var br = new SolidBrush(fill)) g.FillPath(br, path);
            if (border.A > 0 && penW > 0) using (var pn = new Pen(border, penW)) g.DrawPath(pn, path);
        }
    }

    static void DrawMiniCat(Graphics g, float cx, float cy, float size, int coat)
    {
        Color[] furs = {
            Color.FromArgb(29,26,41), Color.FromArgb(255,157,73), Color.FromArgb(255,253,248), Color.FromArgb(255,241,216),
            Color.FromArgb(200,207,216), Color.FromArgb(192,144,107), Color.FromArgb(245,223,192), Color.FromArgb(255,253,249),
            Color.FromArgb(255,250,242), Color.FromArgb(118,130,150), Color.FromArgb(255,223,176), Color.FromArgb(247,249,252),
            Color.FromArgb(45,36,38), Color.FromArgb(255,248,240), Color.FromArgb(255,248,240)
        };
        Color[] marks = {
            Color.FromArgb(13,11,23), Color.FromArgb(193,91,39), Color.FromArgb(134,138,148), Color.FromArgb(50,43,55),
            Color.FromArgb(66,72,85), Color.FromArgb(77,48,39), Color.FromArgb(66,45,50), Color.FromArgb(34,31,43),
            Color.FromArgb(106,74,59), Color.FromArgb(82,93,112), Color.FromArgb(158,96,46), Color.FromArgb(117,127,144),
            Color.FromArgb(23,18,20), Color.FromArgb(46,36,37), Color.FromArgb(29,24,26)
        };
        Color[] eyes = {
            Color.FromArgb(255,204,83), Color.FromArgb(255,237,175), Color.FromArgb(85,200,197), Color.FromArgb(230,186,80),
            Color.FromArgb(175,212,92), Color.FromArgb(190,214,100), Color.FromArgb(93,202,250), Color.FromArgb(136,223,116),
            Color.FromArgb(72,176,250), Color.FromArgb(245,166,56), Color.FromArgb(90,214,124), Color.FromArgb(80,214,138),
            Color.FromArgb(255,211,94), Color.FromArgb(168,217,135), Color.FromArgb(169,221,134)
        };
        Color[] rims = {
            Color.FromArgb(244,244,240), Color.FromArgb(255,245,234), Color.FromArgb(130,124,145), Color.FromArgb(139,105,91),
            Color.FromArgb(88,98,114), Color.FromArgb(107,71,53), Color.FromArgb(137,103,96), Color.FromArgb(88,83,100),
            Color.FromArgb(139,112,100), Color.FromArgb(232,236,242), Color.FromArgb(142,99,64), Color.FromArgb(109,118,136),
            Color.FromArgb(76,61,58), Color.FromArgb(113,92,80), Color.FromArgb(91,74,67)
        };

        var st = g.Save();
        g.TranslateTransform(cx, cy);
        float s = size / 64f;
        g.ScaleTransform(s, s);
        g.TranslateTransform(-32f, -34f);

        Color fur = furs[coat], mark = marks[coat], eye = eyes[coat], rim = rims[coat];
        Color apricot = Color.FromArgb(244, 140, 69);
        Color earL = coat == 6 || coat == 3 || coat == 7 || coat == 8 ? mark : fur;
        Color earR = coat == 6 || coat == 7 || coat == 8 ? mark : coat == 3 ? apricot : fur;
        if (coat == 13) { earL = fur; earR = mark; }
        else if (coat == 14) { earL = mark; earR = mark; }

        PointF[] leftEar = { new PointF(15, 29), new PointF(14, 11), new PointF(28, 20) };
        PointF[] rightEar = { new PointF(49, 29), new PointF(50, 11), new PointF(36, 20) };
        // Devon Rex icons get noticeably larger ears; British Shorthairs smaller ones.
        float earSx = coat >= 12 ? 1.07f : coat >= 9 && coat <= 11 ? .87f : 1f;
        float earSy = coat >= 12 ? 1.24f : coat >= 9 && coat <= 11 ? .82f : 1f;
        if (earSx != 1f || earSy != 1f)
        {
            foreach (var pts in new[] { leftEar, rightEar })
                for (int k = 0; k < pts.Length; k++)
                    pts[k] = new PointF(32 + (pts[k].X - 32) * earSx, 29 + (pts[k].Y - 29) * earSy);
        }

        using (var rimPen = new Pen(rim, 3.2f) { LineJoin = LineJoin.Round })
        {
            using (var bL = new SolidBrush(earL)) { g.FillPolygon(bL, leftEar); g.DrawPolygon(rimPen, leftEar); }
            using (var bR = new SolidBrush(earR)) { g.FillPolygon(bR, rightEar); g.DrawPolygon(rimPen, rightEar); }
            using (var bF = new SolidBrush(fur)) { g.FillEllipse(bF, 12, 19, 40, 34); g.DrawEllipse(rimPen, 12, 19, 40, 34); }
        }
        using (var pink = new SolidBrush(Color.FromArgb(185, 255, 152, 162)))
        {
            g.FillPolygon(pink, new[] { new PointF(17.5f, 25), new PointF(16.8f, 15.5f), new PointF(25, 21.5f) });
            g.FillPolygon(pink, new[] { new PointF(46.5f, 25), new PointF(47.2f, 15.5f), new PointF(39, 21.5f) });
        }
        if (coat == 6)
        {
            using (var m = new SolidBrush(Color.FromArgb(236, mark)))
                g.FillEllipse(m, 18.5f, 27f, 27f, 19f);
        }
        else if (coat == 13)
        {
            using (var clip = new GraphicsPath())
            {
                clip.AddEllipse(12, 19, 40, 34);
                var st2 = g.Save();
                g.SetClip(clip, CombineMode.Intersect);
                using (var b1 = new SolidBrush(mark))
                    g.FillEllipse(b1, 31.5f, 11f, 27f, 29f);
                g.Restore(st2);
            }
        }
        else if (coat == 7 || coat == 8 || coat == 14)
        {
            using (var clip = new GraphicsPath())
            {
                clip.AddEllipse(12, 19, 40, 34);
                var st2 = g.Save();
                g.SetClip(clip, CombineMode.Intersect);
                using (var b1 = new SolidBrush(mark))
                {
                    // Classic parted tuxedo / Ragdoll / Huang Wuyi inverted-V mask
                    g.FillEllipse(b1, 7, 11, 26, 22);
                    g.FillEllipse(b1, 31, 11, 26, coat == 7 ? 23 : 22);
                }
                g.Restore(st2);
            }
        }
        else if (coat == 10 || coat == 11)
        {
            // Soft shaded crown mist for Golden / Silver Shaded
            using (var clip = new GraphicsPath())
            {
                clip.AddEllipse(12, 19, 40, 34);
                var st2 = g.Save();
                g.SetClip(clip, CombineMode.Intersect);
                using (var b1 = new LinearGradientBrush(new RectangleF(12, 18, 40, 18),
                    Color.FromArgb(155, mark), Color.FromArgb(0, mark), 90f))
                    g.FillRectangle(b1, 12, 18, 40, 18);
                g.Restore(st2);
            }
        }
        else if (coat == 3)
        {
            using (var clip = new GraphicsPath())
            {
                clip.AddEllipse(12, 19, 40, 34);
                var st2 = g.Save();
                g.SetClip(clip, CombineMode.Intersect);
                using (var b1 = new SolidBrush(mark)) g.FillEllipse(b1, 8, 13, 25, 22);
                using (var b2 = new SolidBrush(apricot)) g.FillEllipse(b2, 33, 13, 24, 21);
                g.Restore(st2);
            }
        }
        else if (coat == 2)
        {
            using (var h = new GraphicsPath())
            {
                h.AddBezier(32, 32, 26, 28, 25.5f, 22.5f, 29, 22.5f);
                h.AddBezier(29, 22.5f, 31, 22.5f, 32, 24.5f, 32, 25.5f);
                h.AddBezier(32, 25.5f, 32, 24.5f, 33, 22.5f, 35, 22.5f);
                h.AddBezier(35, 22.5f, 38.5f, 22.5f, 38, 28, 32, 32);
                using (var br = new SolidBrush(mark)) g.FillPath(br, h);
            }
        }
        else if (coat == 1 || coat == 4 || coat == 5)
        {
            using (var pen = new Pen(mark, 2.1f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(pen, 28.5f, 21, 29.5f, 27);
                g.DrawLine(pen, 32, 20, 32, 27);
                g.DrawLine(pen, 35.5f, 21, 34.5f, 27);
            }
        }
        using (var irisB = new SolidBrush(eye))
        using (var pupB = new SolidBrush(Color.FromArgb(22, 18, 30)))
        using (var hiB = new SolidBrush(Color.White))
        {
            g.FillEllipse(irisB, 19.2f, 30.8f, 9.6f, 9.6f);
            g.FillEllipse(irisB, 35.2f, 30.8f, 9.6f, 9.6f);
            g.FillEllipse(pupB, 20.8f, 32.4f, 6.4f, 6.4f);
            g.FillEllipse(pupB, 36.8f, 32.4f, 6.4f, 6.4f);
            g.FillEllipse(hiB, 21.6f, 32.8f, 2.8f, 2.8f);
            g.FillEllipse(hiB, 37.6f, 32.8f, 2.8f, 2.8f);
        }
        using (var bl = new SolidBrush(Color.FromArgb(125, 255, 138, 152)))
        {
            g.FillEllipse(bl, 15, 39.2f, 6.4f, 3.6f);
            g.FillEllipse(bl, 42.6f, 39.2f, 6.4f, 3.6f);
        }
        using (var nb = new SolidBrush(coat == 0 || coat == 6 ? Color.FromArgb(252, 166, 161) : coat == 7 || coat == 8 ? Color.FromArgb(242, 144, 152) : coat == 9 ? Color.FromArgb(67, 72, 87) : coat == 10 || coat == 11 ? Color.FromArgb(216, 112, 110) : coat == 13 ? Color.FromArgb(252, 166, 161) : coat == 14 ? Color.FromArgb(32, 27, 30) : Color.FromArgb(181, 101, 98)))
            g.FillPolygon(nb, new[] { new PointF(30, 39.2f), new PointF(34, 39.2f), new PointF(32, 41.6f) });
        if (coat == 14)
            using (var dot = new SolidBrush(mark))
                g.FillEllipse(dot, 35.0f, 38.4f, 2.6f, 2.1f);

        g.Restore(st);
    }

    static void DrawPawIcon(Graphics g, float x, float y, Color ink, float scale)
    {
        using (var br = new SolidBrush(ink))
        {
            g.FillEllipse(br, x - 4.8f * scale, y - 0.6f * scale, 9.6f * scale, 7.0f * scale);
            g.FillEllipse(br, x - 6.8f * scale, y - 5.6f * scale, 3.4f * scale, 4.0f * scale);
            g.FillEllipse(br, x - 1.8f * scale, y - 7.6f * scale, 3.6f * scale, 4.2f * scale);
            g.FillEllipse(br, x + 3.2f * scale, y - 5.6f * scale, 3.4f * scale, 4.0f * scale);
        }
    }

    void AddZone(RectangleF r, string tag, int index)
    {
        zones.Add(new HitZone { Rect = r, Tag = tag, Index = index });
    }

    bool IsHover(string tag, int index)
    {
        return hoverTag == tag && hoverIndex == index;
    }

    public void RenderTo(Graphics g, bool darkMode, bool recordZones)
    {
        if (recordZones) zones.Clear();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        Locale loc = Locale.Get(current.Lang);

        // Warm porcelain Light palette / Cozy obsidian Dark palette
        Color bg = darkMode ? Color.FromArgb(26, 25, 32) : Color.FromArgb(248, 246, 241);
        Color titleBg = darkMode ? Color.FromArgb(34, 32, 42) : Color.FromArgb(255, 253, 250);
        Color stagePane = darkMode ? Color.FromArgb(30, 28, 37) : Color.FromArgb(242, 239, 233);
        Color card = darkMode ? Color.FromArgb(40, 38, 49) : Color.FromArgb(255, 254, 252);
        Color cardHover = darkMode ? Color.FromArgb(52, 49, 64) : Color.FromArgb(255, 247, 239);
        Color border = darkMode ? Color.FromArgb(66, 62, 78) : Color.FromArgb(224, 217, 208);
        Color accent = darkMode ? Color.FromArgb(242, 152, 74) : Color.FromArgb(234, 126, 54);
        Color accentSoft = darkMode ? Color.FromArgb(66, 48, 38) : Color.FromArgb(255, 240, 224);
        Color ink = darkMode ? Color.FromArgb(242, 239, 236) : Color.FromArgb(44, 38, 35);
        Color muted = darkMode ? Color.FromArgb(164, 158, 174) : Color.FromArgb(120, 110, 102);
        Color danger = Color.FromArgb(222, 78, 78);

        using (var bgB = new SolidBrush(bg)) g.FillRectangle(bgB, 0, 0, LogicalW, LogicalH);

        // IMPORTANT: Every font uses GraphicsUnit.Pixel so it scales strictly once
        // via g.ScaleTransform(dpi, dpi), preventing GDI+ double-scaling on 125-200% DPI!
        using (var titleFont = new Font("Microsoft YaHei UI", 15f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var badgeFont = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var btnFont = new Font("Microsoft YaHei UI", 12.5f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var secFont = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var nameFont = new Font("Microsoft YaHei UI", 15f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var subFont = new Font("Microsoft YaHei UI", 12f, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var chipFont = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var tabFont = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var itemFont = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var noteFont = new Font("Microsoft YaHei UI", 11.5f, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var hintFont = new Font("Microsoft YaHei UI", 10.2f, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var inkB = new SolidBrush(ink))
        using (var mutedB = new SolidBrush(muted))
        using (var fmtL = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
        using (var fmtC = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
        using (var fmtR = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
        {
            // 1. Top Title Bar
            using (var tb = new SolidBrush(titleBg)) g.FillRectangle(tb, 0, 0, LogicalW, TitleH);
            using (var sep = new Pen(border, 1f)) g.DrawLine(sep, 0, TitleH, LogicalW, TitleH);

            DrawPawIcon(g, 26, TitleH * .5f + 1, accent, 1.1f);
            SizeF titleSz = g.MeasureString(loc.StudioTitle, titleFont);
            g.DrawString(loc.StudioTitle, titleFont, inkB, new RectangleF(44, 0, titleSz.Width + 12, TitleH), fmtL);

            // Alt+P badge placed dynamically right after measured title width (never overlaps or clips)
            float badgeX = 44 + titleSz.Width + 12;
            var badgeR = new RectangleF(badgeX, (TitleH - 22) * .5f, 52, 22);
            FillRound(g, badgeR, 7f, stagePane, border, 1f);
            g.DrawString("Alt+P", badgeFont, mutedB, badgeR, fmtC);

            // Pause/Resume pill button (auto-sized with generous padding)
            string pauseTxt = current.Paused ? loc.Resume : loc.Pause;
            float pauseW = Math.Max(92f, g.MeasureString(pauseTxt, btnFont).Width + 28f);
            var pauseR = new RectangleF(LogicalW - 56 - pauseW, (TitleH - 30) * .5f, pauseW, 30);
            bool pHov = IsHover("pause", 0);
            FillRound(g, pauseR, 15f, current.Paused ? accent : pHov ? cardHover : bg, current.Paused || pHov ? accent : border, 1.15f);
            using (var pb = new SolidBrush(current.Paused ? Color.White : ink))
                g.DrawString(pauseTxt, btnFont, pb, pauseR, fmtC);
            if (recordZones) AddZone(pauseR, "pause", 0);

            // Quiet update text: one muted line, no dot/badge/popup. Clicking it
            // checks for updates; when a newer release is known, clicking it
            // downloads, verifies and restarts into the new version.
            if (!String.IsNullOrEmpty(current.Version))
            {
                string body;
                switch (current.UpdateState)
                {
                    case 1: body = loc.UpdateChecking; break;
                    case 2: body = String.Format(loc.UpdateAvailable, current.UpdateVersion ?? ""); break;
                    case 3: body = String.Format(loc.UpdateDownloading, current.UpdateVersion ?? ""); break;
                    case 4: body = loc.UpdateApplying; break;
                    case 5: body = loc.UpdateLatest; break;
                    case 6: body = loc.UpdateCheckFailed; break;
                    case 7: body = loc.UpdateDownloadFailed; break;
                    default: body = loc.UpdateCheck; break;
                }
                string updateTxt = "v" + current.Version + " · " + body;
                float ux = badgeR.Right + 14, uRight = pauseR.X - 12;
                float avail = Math.Max(0, uRight - ux);
                if (avail > 30)
                {
                    SizeF usz = g.MeasureString(updateTxt, hintFont);
                    float uw = Math.Min(avail, usz.Width);
                    var ur = new RectangleF(uRight - uw, (TitleH - 24) * .5f, uw, 24);
                    bool uHov = IsHover("update", 0);
                    using (var ub = new SolidBrush(uHov ? ink : muted))
                    using (var ufmt = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                        g.DrawString(updateTxt, hintFont, ub, ur, ufmt);
                    if (recordZones) AddZone(ur, "update", 0);
                }
            }

            // Hide (X) button
            var closeR = new RectangleF(LogicalW - 44, (TitleH - 30) * .5f, 30, 30);
            bool cHov = IsHover("hide", 0);
            FillRound(g, closeR, 9f, cHov ? cardHover : Color.Transparent, cHov ? border : Color.Transparent, 1f);
            using (var cp = new Pen(cHov ? ink : muted, 1.7f) { StartCap = LineCap.Round })
            {
                g.DrawLine(cp, closeR.X + 9.5f, closeR.Y + 9.5f, closeR.Right - 9.5f, closeR.Bottom - 9.5f);
                g.DrawLine(cp, closeR.Right - 9.5f, closeR.Y + 9.5f, closeR.X + 9.5f, closeR.Bottom - 9.5f);
            }
            if (recordZones) AddZone(closeR, "hide", 0);

            // 2. Left Live Interactive Stage Pane
            using (var sp = new SolidBrush(stagePane)) g.FillRectangle(sp, 0, TitleH + 1, LeftW, LogicalH - TitleH - 1);
            using (var sep = new Pen(border, 1f)) g.DrawLine(sep, LeftW, TitleH, LeftW, LogicalH);

            float lx = 22, lwPane = LeftW - 44;
            g.DrawString(loc.StageTitle, secFont, mutedB, new RectangleF(lx, TitleH + 16, lwPane, 20), fmtL);

            // Live 3D Cat Stage Card
            var stageR = new RectangleF(lx, TitleH + 42, lwPane, 246);
            FillRound(g, stageR, 18f, card, border, 1.15f);
            if (recordZones) AddZone(stageR, "stage", 0);

            if (previewCat == null) previewCat = new Cat(2);
            if (stageReset) StepPreview(1.0, .016);
            using (var clip = RoundedRect(stageR, 18f))
            {
                var st = g.Save();
                g.SetClip(clip, CombineMode.Intersect);
                g.TranslateTransform(stageR.X + stageR.Width * .5f, stageR.Y + stageR.Height * .73f);
                g.ScaleTransform(1.24f, 1.24f);
                previewCat.Draw(g, current.Coat, previewKitten.pose, watch.Elapsed.TotalSeconds, current.Outline);
                g.Restore(st);
            }

            // Current Coat Name & Status
            g.DrawString(loc.Coats[current.Coat], nameFont, inkB, new RectangleF(lx, stageR.Bottom + 14, lwPane, 22), fmtC);
            string statusLine = !string.IsNullOrEmpty(currentActionLabel) ? currentActionLabel : (current.Paused ? loc.PausedNote : loc.RunningNote);
            g.DrawString(statusLine, subFont, mutedB, new RectangleF(lx, stageR.Bottom + 38, lwPane, 18), fmtC);

            // Quick slot under the stage. Huang Wuyi keeps the three demo chips
            // and gets a fourth Wardrobe button; other coats keep the original
            // three-chip row. The Wardrobe button opens the drawer on the right
            // and stays highlighted while it is open.
            float chipY = stageR.Bottom + 66, chipGap = 8f;
            bool huang = current.Coat == 14;
            bool showWardrobe = huang && wardrobeOpen;
            int chipCount = huang ? 4 : 3;
            float[] chipWs = new float[chipCount];
            if (huang)
            {
                // Give the entry button enough room for its localized label
                // without squeezing the three demo chips out of the row.
                float wardrobeW = Math.Max(51f, g.MeasureString(loc.TabWardrobe, chipFont).Width + 12f);
                wardrobeW = Math.Min(80f, wardrobeW);
                float quickW = (lwPane - chipGap * 3 - wardrobeW) / 3f;
                chipWs[0] = chipWs[1] = chipWs[2] = quickW;
                chipWs[3] = wardrobeW;
            }
            else
            {
                float w = (lwPane - chipGap * 2) / 3f;
                chipWs[0] = chipWs[1] = chipWs[2] = w;
            }
            float chipX = lx;
            for (int i = 0; i < chipCount; i++)
            {
                var cr = new RectangleF(chipX, chipY, chipWs[i], 32);
                chipX += chipWs[i] + chipGap;
                bool wardrobeBtn = huang && i == 3;
                string tag = wardrobeBtn ? "wardrobeToggle" : "quick";
                int index = wardrobeBtn ? 0 : i;
                bool hov = IsHover(tag, index);
                bool act = wardrobeBtn && showWardrobe;
                FillRound(g, cr, 10f, act ? accent : hov ? accentSoft : card, act || hov ? accent : border, act ? 0f : 1.1f);
                string label = wardrobeBtn ? loc.TabWardrobe : loc.QuickChips[i];
                using (var cb = new SolidBrush(act ? Color.White : hov ? accent : ink))
                {
                    Font labelFont = g.MeasureString(label, chipFont).Width <= cr.Width - 6 ? chipFont : hintFont;
                    g.DrawString(label, labelFont, cb, cr, fmtC);
                }
                if (recordZones) AddZone(cr, tag, index);
            }

            // Bottom Quit Button (power icon dynamically centered next to measured label)
            var quitR = new RectangleF(lx, LogicalH - 50, lwPane, 34);
            bool qHov = IsHover("quit", 0);
            FillRound(g, quitR, 11f, qHov ? danger : card, qHov ? danger : border, 1.1f);
            Color qInk = qHov ? Color.White : muted;
            SizeF qTextSz = g.MeasureString(loc.Quit, chipFont);
            float qGroupW = 18 + qTextSz.Width;
            float qStartX = quitR.X + (quitR.Width - qGroupW) * .5f;
            using (var qp = new Pen(qInk, 1.6f) { StartCap = LineCap.Round })
            {
                float qx = qStartX + 6, qy = quitR.Y + quitR.Height * .5f;
                g.DrawArc(qp, qx - 5, qy - 5, 10, 10, -55, 290);
                g.DrawLine(qp, qx, qy - 6.4f, qx, qy - 1);
            }
            using (var qb = new SolidBrush(qInk))
                g.DrawString(loc.Quit, chipFont, qb, new RectangleF(qStartX + 18, quitR.Y, qTextSz.Width + 4, quitR.Height), fmtL);
            if (recordZones) AddZone(quitR, "quit", 0);

            // 3. Right Tabbed Control Area (generous 24px side padding)
            float rx = LeftW + 24, rw = LogicalW - LeftW - 48;
            var tabBarR = new RectangleF(rx, TitleH + 18, rw, 40);
            FillRound(g, tabBarR, 13f, stagePane, border, 1f);

            string[] tabLabels = { loc.TabLook, loc.TabCursor, loc.TabActions, loc.TabInteract };
            float tabW = (rw - 8) / 4f;
            for (int i = 0; i < 4; i++)
            {
                var tr = new RectangleF(tabBarR.X + 4 + i * tabW, tabBarR.Y + 4, tabW, 32);
                bool active = !showWardrobe && activeTab == i, hov = IsHover("tab", i);
                if (active) FillRound(g, tr, 10f, accent, accent, 0);
                else if (hov) FillRound(g, tr, 10f, cardHover, Color.Transparent, 0);
                using (var tb = new SolidBrush(active ? Color.White : hov ? ink : muted))
                    g.DrawString(tabLabels[i], tabFont, tb, tr, fmtC);
                if (recordZones) AddZone(tr, "tab", i);
            }

            float contentY = tabBarR.Bottom + 14;

            if (showWardrobe)
            {
                // Wardrobe drawer, opened by the highlighted button under the
                // stage. It is not a tab; closing it returns to the active tab.
                float ax = rx + 16, aw = rw - 32;
                var panel = new RectangleF(rx, contentY - 2, rw, 386);
                FillRound(g, panel, 14f, card, border, 1.05f);
                g.DrawString(loc.WardrobeSection, secFont, mutedB, new RectangleF(ax, 132, aw, 20), fmtL);
                using (var wrap = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
                    g.DrawString(loc.WardrobeNote, hintFont, mutedB, new RectangleF(ax, 154, aw, 30), wrap);

                float cw = (aw - 16f) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    bool selected = i == 0 ? current.Accessory == 1 : i == 1 ? current.Accessory == 2 : current.Hat;
                    string tag = i == 0 ? "wardrobeTie" : i == 1 ? "wardrobeScarf" : "wardrobeHat";
                    string title = i == 0 ? loc.WardrobeTie : i == 1 ? loc.WardrobeScarf : loc.WardrobeHat;
                    string tip = i == 0 ? loc.WardrobeTieTip : i == 1 ? loc.WardrobeScarfTip : loc.WardrobeHatTip;
                    var cr = new RectangleF(ax + i * (cw + 8), 190, cw, 156);
                    bool hov = IsHover(tag, 0);
                    FillRound(g, cr, 12f, selected ? accentSoft : hov ? cardHover : stagePane, selected ? accent : hov ? accent : border, selected ? 1.55f : 1f);
                    var iconR = new RectangleF(cr.X + 10, cr.Y + 8, cr.Width - 20, 74);
                    if (i == 0) WardrobeArt.DrawTieIcon(g, iconR);
                    else if (i == 1) WardrobeArt.DrawScarfIcon(g, iconR);
                    else WardrobeArt.DrawHatIcon(g, iconR);
                    using (var tb = new SolidBrush(ink))
                        g.DrawString(title, noteFont, tb, new RectangleF(cr.X + 5, cr.Y + 86, cr.Width - 10, 20), fmtC);
                    using (var wrap = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
                        g.DrawString(tip, hintFont, mutedB, new RectangleF(cr.X + 8, cr.Y + 108, cr.Width - 16, 42), wrap);
                    if (recordZones) AddZone(cr, tag, 0);
                }

                // Current combination + clear-all.
                string[] parts = new string[2];
                int n = 0;
                if (current.Hat) parts[n++] = loc.WardrobeHat;
                if (current.Accessory == 1) parts[n++] = loc.WardrobeTie;
                else if (current.Accessory == 2) parts[n++] = loc.WardrobeScarf;
                string summary = loc.WardrobeCurrent + "：" + (n == 0 ? loc.WardrobeNone : String.Join(" + ", parts, 0, n));
                using (var wrap = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                    g.DrawString(summary, noteFont, inkB, new RectangleF(ax, 356, aw - 96, 28), wrap);
                bool hasAny = current.Hat || current.Accessory != 0;
                var clearR = new RectangleF(ax + aw - 86, 356, 86, 28);
                bool clearHov = hasAny && IsHover("wardrobeClear", 0);
                FillRound(g, clearR, 9f, clearHov ? cardHover : stagePane, clearHov ? accent : border, 1f);
                using (var cb = new SolidBrush(hasAny ? ink : muted))
                    g.DrawString(loc.WardrobeClear, hintFont, cb, clearR, fmtC);
                if (recordZones && hasAny) AddZone(clearR, "wardrobeClear", 0);

                using (var rule = new Pen(border, 1f)) g.DrawLine(rule, ax, 396, rx + rw - 16, 396);
                using (var wrap = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter })
                    g.DrawString(loc.WardrobeHint, hintFont, mutedB, new RectangleF(ax, 410, aw, 46), wrap);
            }
            else if (activeTab == 0)
            {
                // Tab 0: coat grid (15 coats in 3x5) + random & outline pills + size selector
                g.DrawString(loc.CoatSection, secFont, mutedB, new RectangleF(rx, contentY, rw * 0.5f, 20), fmtL);

                float randW = Math.Max(84f, g.MeasureString(loc.RandomCoat, noteFont).Width + 32f);
                var randR = new RectangleF(rx + rw - randW, contentY - 3, randW, 24);

                // Outlined / unoutlined cat rendering. Kept beside the coat picker
                // so the effect can be previewed immediately in the stage.
                float outlineW = Math.Max(78f, g.MeasureString(loc.OutlineLabel, noteFont).Width + 48f);
                var outlineR = new RectangleF(randR.X - 8f - outlineW, contentY - 3, outlineW, 24);
                bool oHov = IsHover("outline", 0);
                FillRound(g, outlineR, 8f, oHov ? accentSoft : stagePane, oHov ? accent : border, oHov ? 1.25f : 1f);
                var outlineSwitch = new RectangleF(outlineR.Right - 38f, outlineR.Y + 4f, 30f, 16f);
                FillRound(g, outlineSwitch, 8f, current.Outline ? accent : border, Color.Transparent, 0);
                float outlineKnobX = current.Outline ? outlineSwitch.Right - 14f : outlineSwitch.X + 2f;
                using (var okb = new SolidBrush(Color.White))
                    g.FillEllipse(okb, outlineKnobX, outlineSwitch.Y + 2f, 12f, 12f);
                using (var otb = new SolidBrush(oHov ? accent : ink))
                    g.DrawString(loc.OutlineLabel, noteFont, otb,
                        new RectangleF(outlineR.X + 9f, outlineR.Y, outlineR.Width - 45f, outlineR.Height), fmtL);
                if (recordZones) AddZone(outlineR, "outline", 0);

                bool rHov = IsHover("randomCoat", 0);
                FillRound(g, randR, 8f, rHov ? accentSoft : stagePane, rHov ? accent : border, rHov ? 1.25f : 1f);
                float dx = randR.X + 13, dy = randR.Y + randR.Height * .5f;
                Color dCol = rHov ? accent : muted;
                using (var dp = new Pen(dCol, 1.3f))
                using (var dr = RoundedRect(new RectangleF(dx - 5.5f, dy - 5.5f, 11, 11), 2.5f))
                    g.DrawPath(dp, dr);
                using (var db = new SolidBrush(dCol))
                {
                    g.FillEllipse(db, dx - 3.2f, dy - 3.2f, 2.0f, 2.0f);
                    g.FillEllipse(db, dx + 1.2f, dy - 3.2f, 2.0f, 2.0f);
                    g.FillEllipse(db, dx - 1.0f, dy - 1.0f, 2.0f, 2.0f);
                    g.FillEllipse(db, dx - 3.2f, dy + 1.2f, 2.0f, 2.0f);
                    g.FillEllipse(db, dx + 1.2f, dy + 1.2f, 2.0f, 2.0f);
                }
                using (var tb = new SolidBrush(rHov ? accent : muted))
                    g.DrawString(loc.RandomCoat, noteFont, tb, new RectangleF(randR.X + 24, randR.Y, randR.Width - 28, randR.Height), fmtL);
                if (recordZones) AddZone(randR, "randomCoat", 0);

                float cy = contentY + 26, cGap = 9f, rGap = 6f;
                float cw = (rw - cGap * 2f) / 3f, ch = 43f;
                using (var coatFont = new Font("Microsoft YaHei UI", 11.8f, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    for (int i = 0; i < loc.Coats.Length; i++)
                    {
                        int col = i % 3, row = i / 3;
                        var cr = new RectangleF(rx + col * (cw + cGap), cy + row * (ch + rGap), cw, ch);
                        bool sel = current.Coat == i, hov = IsHover("coat", i);
                        FillRound(g, cr, 12f, sel ? accentSoft : hov ? cardHover : card, sel ? accent : hov ? accent : border, sel ? 1.8f : 1.05f);
                        DrawMiniCat(g, cr.X + 21, cr.Y + ch * .5f, 26, i);
                        using (var tb = new SolidBrush(sel ? (darkMode ? Color.White : Color.FromArgb(148, 66, 18)) : ink))
                            g.DrawString(loc.Coats[i], coatFont, tb, new RectangleF(cr.X + 39, cr.Y, cr.Width - 43, ch), fmtL);
                        if (recordZones) AddZone(cr, "coat", i);
                    }
                }

                // Size Selector at bottom of Tab 0
                float sy = LogicalH - 86;
                using (var sep = new Pen(border, 1f)) g.DrawLine(sep, rx, sy - 12, rx + rw, sy - 12);
                g.DrawString(loc.SizeSection, secFont, mutedB, new RectangleF(rx, sy, rw, 20), fmtL);
                var sizeBarR = new RectangleF(rx, sy + 26, rw, 40);
                FillRound(g, sizeBarR, 12f, stagePane, border, 1f);
                float sw = (rw - 8) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    var sr = new RectangleF(sizeBarR.X + 4 + i * sw, sizeBarR.Y + 4, sw, 32);
                    bool sel = current.Size == i, hov = IsHover("size", i);
                    if (sel) FillRound(g, sr, 9f, accent, accent, 0);
                    else if (hov) FillRound(g, sr, 9f, cardHover, Color.Transparent, 0);
                    using (var sb = new SolidBrush(sel ? Color.White : ink))
                        g.DrawString(loc.Sizes[i], itemFont, sb, sr, fmtC);
                    if (recordZones) AddZone(sr, "size", i);
                }
            }
            else if (activeTab == 1)
            {
                // Tab 1: 7 Toy Cursors + Import Custom Image (2x4 symmetric grid) + 2 compact bottom toggles
                g.DrawString(loc.CursorSection, secFont, mutedB, new RectangleF(rx, contentY, rw * 0.5f, 20), fmtL);
                g.DrawString(loc.CursorSafeNote, noteFont, mutedB, new RectangleF(rx + rw * 0.45f, contentY, rw * 0.55f, 20), fmtR);

                float cy = contentY + 26, cGap = 12f, rGap = 11f;
                float cw = (rw - cGap) / 2f, ch = 53f;
                for (int i = 0; i < CursorToys.Count; i++)
                {
                    int col = i % 2, row = i / 2;
                    var cr = new RectangleF(rx + col * (cw + cGap), cy + row * (ch + rGap), cw, ch);
                    bool sel = current.CursorToy == i, hov = IsHover("cursor", i);
                    FillRound(g, cr, 13f, sel ? accentSoft : hov ? cardHover : card, sel ? accent : hov ? accent : border, sel ? 1.8f : 1.05f);
                    CursorToys.DrawToyIcon(g, new RectangleF(cr.X + 10, cr.Y + (ch - 32f) * .5f, 32f, 32f), i, darkMode, customThumb);
                    string label = loc.Cursors[i];
                    if (i == CursorToys.Custom && !String.IsNullOrEmpty(current.CustomCursorPath))
                        label = System.IO.Path.GetFileNameWithoutExtension(current.CustomCursorPath);
                    using (var tb = new SolidBrush(sel ? (darkMode ? Color.White : Color.FromArgb(148, 66, 18)) : ink))
                        g.DrawString(label, itemFont, tb, new RectangleF(cr.X + 48, cr.Y, cr.Width - 56, ch), fmtL);
                    if (recordZones) AddZone(cr, "cursor", i);
                }

                // 8th symmetric slot: Import custom .cur / .ico / .png file
                var impR = new RectangleF(rx + (cw + cGap), cy + 3 * (ch + rGap), cw, ch);
                bool iHov = IsHover("cursorImport", 0);
                FillRound(g, impR, 13f, iHov ? accentSoft : stagePane, iHov ? accent : border, iHov ? 1.5f : 1.05f);
                float ix = impR.X + 26, iy = impR.Y + ch * .5f;
                Color iCol = iHov ? accent : muted;
                using (var ip = new Pen(iCol, 1.7f) { StartCap = LineCap.Round, LineJoin = LineJoin.Round })
                using (var ir = RoundedRect(new RectangleF(ix - 9.5f, iy - 7.5f, 19, 15), 3.5f))
                {
                    g.DrawPath(ip, ir);
                    g.DrawLine(ip, ix, iy + 3.5f, ix, iy - 3.5f);
                    g.DrawLine(ip, ix - 3.5f, iy - 0.5f, ix, iy - 3.8f);
                    g.DrawLine(ip, ix + 3.5f, iy - 0.5f, ix, iy - 3.8f);
                }
                using (var tb = new SolidBrush(iHov ? accent : muted))
                    g.DrawString(loc.CursorImport, itemFont, tb, new RectangleF(impR.X + 48, impR.Y, impR.Width - 56, ch), fmtL);
                if (recordZones) AddZone(impR, "cursorImport", 0);

                // Bottom separator + 2 clean side-by-side toggle pills (Laser Trail + Cat Reaction)
                float sy = LogicalH - 84;
                using (var sep = new Pen(border, 1f)) g.DrawLine(sep, rx, sy - 14, rx + rw, sy - 14);
                float tw = (rw - 12f) / 2f;
                string[] tLabels = { loc.LaserTrailLabel, loc.ToyReactionLabel };
                string[] tTags = { "laserTrail", "toyReaction" };
                bool[] tVals = { current.LaserTrail, current.ToyReaction };
                for (int i = 0; i < 2; i++)
                {
                    var tr = new RectangleF(rx + i * (tw + 12f), sy + 4, tw, 46f);
                    bool hov = IsHover(tTags[i], 0);
                    FillRound(g, tr, 13f, hov ? cardHover : card, hov ? accent : border, 1.05f);
                    g.DrawString(tLabels[i], chipFont, inkB, new RectangleF(tr.X + 14, tr.Y, tr.Width - 68, tr.Height), fmtL);
                    var tog = new RectangleF(tr.Right - 48, tr.Y + 12, 38, 22);
                    FillRound(g, tog, 11f, tVals[i] ? accent : border, Color.Transparent, 0);
                    float kx = tVals[i] ? tog.Right - 19 : tog.X + 3;
                    using (var kb = new SolidBrush(Color.White))
                        g.FillEllipse(kb, kx, tog.Y + 3, 16, 16);
                    if (recordZones) AddZone(tr, tTags[i], 0);
                }
            }
            else if (activeTab == 2)
            {
                // Tab 2: complete action catalogue (3 cols x 7 rows): the 12
                // classic actions, the 6 hidden/ambient effects and 3 base
                // behaviours. Every card shows how it is triggered in real use.
                float ay = contentY, cGap = 8f, rGap = 5f;
                float aw = (rw - cGap * 2) / 3f, ah = 44f;
                for (int i = 0; i < AllActionKeys.Length; i++)
                {
                    int col = i % 3, row = i / 3;
                    var ar = new RectangleF(rx + col * (aw + cGap), ay + row * (ah + rGap), aw, ah);
                    bool hov = IsHover("action", i);
                    FillRound(g, ar, 11f, hov ? accentSoft : card, hov ? accent : border, hov ? 1.4f : 1.05f);
                    Color pCol = hov ? accent : muted;
                    using (var pb = new SolidBrush(pCol))
                        g.FillPolygon(pb, new[] { new PointF(ar.X + 8, ar.Y + 8), new PointF(ar.X + 8, ar.Y + 17), new PointF(ar.X + 15, ar.Y + 12.5f) });
                    string label = i < 12 ? loc.StudioActions[i] : i < 18 ? loc.MoreActions[i - 12] : loc.BaseActions[i - 18];
                    using (var tb = new SolidBrush(hov ? (darkMode ? Color.White : Color.FromArgb(148, 66, 18)) : ink))
                        g.DrawString(label, itemFont, tb, new RectangleF(ar.X + 21, ar.Y + 2, ar.Width - 27, 19), fmtL);
                    using (var hb = new SolidBrush(hov ? accent : muted))
                        g.DrawString(loc.ActionHints[i], hintFont, hb, new RectangleF(ar.X + 9, ar.Y + 21, ar.Width - 15, 17), fmtL);
                    if (recordZones) AddZone(ar, "action", i);
                }
                using (var footerFmt = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
                    g.DrawString(loc.ActionFootnote, hintFont, mutedB, new RectangleF(rx, 460f, rw, 56f), footerFmt);
            }
            else if (activeTab == 3)
            {
                // Tab 3: one compact settings panel at the original 732x520
                // size, grouped by purpose (companion / behavior+privacy /
                // sound+interface) instead of by legacy page.
                float ax = rx + 16, aw = rw - 32;
                float labelW = 116, controlX = ax + 122, controlW = aw - 122;
                var panel = new RectangleF(rx, contentY - 2, rw, 386);
                FillRound(g, panel, 14f, card, border, 1.05f);
                using (var rule = new Pen(border, 1f))
                {
                    g.DrawLine(rule, ax, 298, rx + rw - 16, 298);
                    g.DrawLine(rule, ax, 414, rx + rw - 16, 414);
                }

                // 1. Companion
                g.DrawString(loc.CompanionSection, secFont, mutedB, new RectangleF(ax, 132, aw, 18), fmtL);
                int selMode = current.Spot == Partner.Smart ? 0 : current.Spot == Partner.Playful ? 1 : 2;
                string[] modeLabels = { loc.ModeSmart, loc.ModePlay, loc.ModePark };
                float mw = (aw - 8f) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    var mr = new RectangleF(ax + i * (mw + 4), 154, mw, 26);
                    bool sel = selMode == i, hov = IsHover("mode", i);
                    FillRound(g, mr, 9f, sel ? accent : hov ? cardHover : stagePane, sel ? accent : hov ? accent : border, sel ? 0 : 1f);
                    using (var mb = new SolidBrush(sel ? Color.White : ink))
                        g.DrawString(modeLabels[i], chipFont, mb, mr, fmtC);
                    if (recordZones) AddZone(mr, "mode", i);
                }
                string modeTip = selMode == 0 ? loc.ModeSmartTip : selMode == 1 ? loc.ModePlayTip : loc.ModeParkTip;
                using (var wrap = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                    g.DrawString(modeTip, hintFont, mutedB, new RectangleF(ax + 2, 184, aw - 4, 24), wrap);

                g.DrawString(loc.FollowSpace, noteFont, mutedB, new RectangleF(ax, 212, labelW, 24), fmtL);
                float dw = (controlW - 8f) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    var dr2 = new RectangleF(controlX + i * (dw + 4), 212, dw, 24);
                    bool sel = current.Distance == i, hov = IsHover("distance", i);
                    FillRound(g, dr2, 8f, sel ? accentSoft : hov ? cardHover : stagePane, sel ? accent : hov ? accent : border, sel ? 1.6f : 1f);
                    using (var db = new SolidBrush(sel ? (darkMode ? Color.White : Color.FromArgb(148, 66, 18)) : ink))
                        g.DrawString(loc.Distances[i], noteFont, db, dr2, fmtC);
                    if (recordZones) AddZone(dr2, "distance", i);
                }

                g.DrawString(loc.PositionLabel, noteFont, mutedB, new RectangleF(ax, 240, labelW, 24), fmtL);
                float cw = (controlW - 16f) / 5f;
                for (int i = 0; i < 5; i++)
                {
                    var cr2 = new RectangleF(controlX + i * (cw + 4), 240, cw, 24);
                    bool sel = current.Spot == i, hov = IsHover("corner", i);
                    FillRound(g, cr2, 8f, sel ? accentSoft : hov ? cardHover : stagePane, sel ? accent : hov ? accent : border, sel ? 1.6f : 1f);
                    using (var cb = new SolidBrush(sel ? (darkMode ? Color.White : Color.FromArgb(148, 66, 18)) : ink))
                        g.DrawString(loc.Corners[i], hintFont, cb, cr2, fmtC);
                    if (recordZones) AddZone(cr2, "corner", i);
                }

                var pinR = new RectangleF(ax, 268, 108, 24);
                bool pinActive = pinAt > 0, pinHov = IsHover("pin", 0);
                FillRound(g, pinR, 8f, pinActive ? accentSoft : pinHov ? cardHover : stagePane, pinActive || pinHov ? accent : border, 1f);
                string pinLabel = loc.PinLater;
                if (pinActive)
                {
                    int sec = Math.Max(1, (int)Math.Ceiling(pinAt - watch.Elapsed.TotalSeconds));
                    pinLabel = pinLabel.Replace("3", sec.ToString());
                }
                using (var pb = new SolidBrush(pinActive ? (darkMode ? Color.White : Color.FromArgb(148, 66, 18)) : ink))
                    g.DrawString(pinLabel, hintFont, pb, pinR, fmtC);
                if (recordZones) AddZone(pinR, "pin", 0);
                using (var wrap = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                    g.DrawString(loc.PinShort, hintFont, mutedB, new RectangleF(pinR.Right + 8, 268, aw - 116, 24), wrap);

                // 2. Behavior & privacy
                g.DrawString(loc.FocusSection, secFont, mutedB, new RectangleF(ax, 306, aw, 18), fmtL);
                string[] focusLabels = { loc.ReduceLabel, loc.FullscreenLabel, loc.YarnLabel };
                string[] focusTags = { "reduce", "fullscreen", "yarn" };
                bool[] focusOn = { current.ReducedMotion, current.HideFullscreen, current.Yarn };
                float fw = (aw - 16f) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    var tr = new RectangleF(ax + i * (fw + 8), 328, fw, 24);
                    bool hov = IsHover(focusTags[i], 0);
                    FillRound(g, tr, 8f, hov ? cardHover : stagePane, hov ? accent : border, 1f);
                    using (var tb = new SolidBrush(ink))
                        g.DrawString(focusLabels[i], hintFont, tb, new RectangleF(tr.X + 9, tr.Y, tr.Width - 42, tr.Height), fmtL);
                    var sw2 = new RectangleF(tr.Right - 36, tr.Y + 5, 24, 14);
                    FillRound(g, sw2, 7f, focusOn[i] ? accent : border, Color.Transparent, 0);
                    float kx = focusOn[i] ? sw2.Right - 12 : sw2.X + 2;
                    using (var kb = new SolidBrush(Color.White)) g.FillEllipse(kb, kx, sw2.Y + 2, 10, 10);
                    if (recordZones) AddZone(tr, focusTags[i], 0);
                }

                bool[] privOn = { current.HideFromCapture, current.AutoStart };
                string[] privLabels = { loc.CaptureHideLabel, loc.AutoStartLabel };
                string[] privTags = { "captureHide", "autoStart" };
                float pvW = (aw - 8f) / 2f;
                for (int i = 0; i < 2; i++)
                {
                    var tr = new RectangleF(ax + i * (pvW + 8), 356, pvW, 24);
                    bool hov = IsHover(privTags[i], 0);
                    FillRound(g, tr, 8f, hov ? cardHover : stagePane, hov ? accent : border, 1f);
                    using (var tb = new SolidBrush(ink))
                        g.DrawString(privLabels[i], hintFont, tb, new RectangleF(tr.X + 9, tr.Y, tr.Width - 42, tr.Height), fmtL);
                    var sw2 = new RectangleF(tr.Right - 36, tr.Y + 5, 24, 14);
                    FillRound(g, sw2, 7f, privOn[i] ? accent : border, Color.Transparent, 0);
                    float kx = privOn[i] ? sw2.Right - 12 : sw2.X + 2;
                    using (var kb = new SolidBrush(Color.White)) g.FillEllipse(kb, kx, sw2.Y + 2, 10, 10);
                    if (recordZones) AddZone(tr, privTags[i], 0);
                }

                g.DrawString(loc.PauseKeyLabel, noteFont, mutedB, new RectangleF(ax, 384, labelW, 24), fmtL);
                float pw = (controlW - 8f) / 3f;
                for (int i = 0; i < 3; i++)
                {
                    var pr = new RectangleF(controlX + i * (pw + 4), 384, pw, 24);
                    bool sel = current.PauseKey == i, hov = IsHover("pauseKey", i);
                    FillRound(g, pr, 8f, sel ? accentSoft : hov ? cardHover : stagePane, sel ? accent : hov ? accent : border, sel ? 1.6f : 1f);
                    using (var pb = new SolidBrush(sel ? (darkMode ? Color.White : Color.FromArgb(148, 66, 18)) : ink))
                        g.DrawString(loc.PauseKeys[i], hintFont, pb, pr, fmtC);
                    if (recordZones) AddZone(pr, "pauseKey", i);
                }

                // 3. Sound & interface
                g.DrawString(loc.SoundGeneral, secFont, mutedB, new RectangleF(ax, 422, aw, 18), fmtL);
                string volText = VolLevels[current.VolumeIndex] == 0 ? loc.Mute : VolLevels[current.VolumeIndex] + "%";
                g.DrawString(volText, noteFont, inkB, new RectangleF(rx + rw - 68, 422, 52, 18), fmtR);
                g.DrawString(loc.VolumeSection, noteFont, mutedB, new RectangleF(ax, 444, labelW, 24), fmtL);
                float vw = (controlW - 16f) / 5f;
                for (int i = 0; i < 5; i++)
                {
                    var vr = new RectangleF(controlX + i * (vw + 4), 444, vw, 24);
                    bool sel = current.VolumeIndex == i, hov = IsHover("vol", i);
                    FillRound(g, vr, 8f, sel ? accent : hov ? cardHover : stagePane, sel ? accent : border, 1f);
                    string lbl = i == 0 ? loc.Mute : VolLevels[i] + "%";
                    using (var vb = new SolidBrush(sel ? Color.White : ink))
                        g.DrawString(lbl, hintFont, vb, vr, fmtC);
                    if (recordZones) AddZone(vr, "vol", i);
                }

                g.DrawString(loc.LanguageSection, noteFont, mutedB, new RectangleF(ax, 472, labelW, 24), fmtL);
                float lw2 = (controlW - 16f) / 5f;
                for (int i = 0; i < Locale.Count; i++)
                {
                    var lr = new RectangleF(controlX + i * (lw2 + 4), 472, lw2, 24);
                    bool sel = current.Lang == i, hov = IsHover("lang", i);
                    FillRound(g, lr, 8f, sel ? accent : hov ? cardHover : stagePane, sel ? accent : border, 1f);
                    using (var lb = new SolidBrush(sel ? Color.White : ink))
                        g.DrawString(Locale.NativeNames[i], hintFont, lb, lr, fmtC);
                    if (recordZones) AddZone(lr, "lang", i);
                }
            }
        }
        using (var outP = new Pen(border, 1f))
            g.DrawRectangle(outP, 0.5f, 0.5f, LogicalW - 1f, LogicalH - 1f);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.ScaleTransform(dpi, dpi);
        RenderTo(e.Graphics, dark, true);
    }

    bool FindZone(Point clientPt, out string tag, out int idx)
    {
        float lx = clientPt.X / dpi, ly = clientPt.Y / dpi;
        for (int i = zones.Count - 1; i >= 0; i--)
        {
            if (zones[i].Rect.Contains(lx, ly))
            {
                tag = zones[i].Tag;
                idx = zones[i].Index;
                return true;
            }
        }
        tag = ""; idx = -1;
        return false;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        string tag; int idx;
        FindZone(e.Location, out tag, out idx);
        if (tag == "stage")
        {
            float lx = e.X / dpi, ly = e.Y / dpi;
            stagePointer = new PointF(Math.Max(30, Math.Min(210, (lx - 22) * 1.05f)), Math.Max(40, Math.Min(210, (ly - (TitleH + 42)) * 1.05f)));
        }
        if (tag != hoverTag || idx != hoverIndex)
        {
            hoverTag = tag; hoverIndex = idx;
            Cursor = tag != "" && tag != "stage" ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (hoverTag != "") { hoverTag = ""; hoverIndex = -1; Invalidate(); }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        string tag; int idx;
        FindZone(e.Location, out tag, out idx);
        if (tag == "" && e.Y / dpi <= TitleH)
        {
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        string tag; int idx;
        if (!FindZone(e.Location, out tag, out idx)) return;

        Locale loc = Locale.Get(current.Lang);
        if (tag == "hide") { HidePanel(); return; }
        if (tag == "pause") { if (PauseToggled != null) PauseToggled(); return; }
        if (tag == "update") { if (UpdateClicked != null) UpdateClicked(); return; }
        if (tag == "wardrobeTie") { if (WardrobePicked != null) WardrobePicked(1); return; }
        if (tag == "wardrobeScarf") { if (WardrobePicked != null) WardrobePicked(2); return; }
        if (tag == "wardrobeHat") { if (WardrobePicked != null) WardrobePicked(3); return; }
        if (tag == "wardrobeClear") { if (WardrobePicked != null) WardrobePicked(0); return; }
        if (tag == "wardrobeToggle")
        {
            if (current.Coat == 14) { wardrobeOpen = !wardrobeOpen; Invalidate(); }
            return;
        }
        if (tag == "quit") { HidePanel(); if (QuitRequested != null) QuitRequested(); return; }
        if (tag == "tab")
        {
            wardrobeOpen = false;
            activeTab = idx;
            pinAt = 0;
            Invalidate();
            return;
        }
        if (tag == "mode")
        {
            int target = idx == 0 ? Partner.Smart : idx == 1 ? Partner.Playful :
                (current.Spot >= 0 ? current.Spot : 0);
            if (SpotPicked != null) SpotPicked(target);
            pinAt = 0;
            Invalidate();
            return;
        }
        if (tag == "corner")
        {
            // The first four choices are fixed corners; "Place freely" starts
            // the 3-second pointer capture, like 2.2's pin menu.
            if (idx == 4) { pinAt = watch.Elapsed.TotalSeconds + 3.0; Invalidate(); return; }
            if (SpotPicked != null) SpotPicked(idx);
            pinAt = 0;
            Invalidate();
            return;
        }
        if (tag == "distance")
        {
            if (DistancePicked != null) DistancePicked(idx);
            Invalidate();
            return;
        }
        if (tag == "pin")
        {
            if (pinAt > 0) { pinAt = 0; Invalidate(); }
            else { pinAt = watch.Elapsed.TotalSeconds + 3.0; Invalidate(); }
            return;
        }
        if (tag == "reduce")
        {
            if (ReducedToggled != null) ReducedToggled();
            return;
        }
        if (tag == "fullscreen")
        {
            if (FullscreenToggled != null) FullscreenToggled();
            return;
        }
        if (tag == "pauseKey")
        {
            if (PauseKeyPicked != null) PauseKeyPicked(idx);
            return;
        }
        if (tag == "stage") { queuedPreviewDemo = "pawLeft"; currentActionLabel = loc.StudioActions[4]; return; }
        if (tag == "coat") { wardrobeOpen = false; if (CoatPicked != null) CoatPicked(idx); currentActionLabel = ""; return; }
        if (tag == "outline") { if (OutlineToggled != null) OutlineToggled(); return; }
        if (tag == "randomCoat")
        {
            wardrobeOpen = false;
            int count = loc.Coats.Length;
            if (count < 1) return;
            int next = (current.Coat + 1 + new Random(Environment.TickCount).Next(Math.Max(1, count - 1))) % count;
            if (CoatPicked != null) CoatPicked(next);
            currentActionLabel = "";
            return;
        }
        if (tag == "size") { if (SizePicked != null) SizePicked(idx); return; }
        if (tag == "cursor")
        {
            if (idx == CursorToys.Custom && String.IsNullOrEmpty(current.CustomCursorPath))
            {
                if (CustomCursorRequested != null) CustomCursorRequested();
            }
            else if (CursorPicked != null) CursorPicked(idx);
            return;
        }
        if (tag == "cursorImport") { if (CustomCursorRequested != null) CustomCursorRequested(); return; }
        if (tag == "laserTrail") { if (LaserTrailToggled != null) LaserTrailToggled(); return; }
        if (tag == "toyReaction") { if (ToyReactionToggled != null) ToyReactionToggled(); return; }
        if (tag == "vol") { if (VolumePicked != null) VolumePicked(idx); return; }
        if (tag == "yarn") { if (YarnToggled != null) YarnToggled(); return; }
        if (tag == "captureHide") { if (CaptureHideToggled != null) CaptureHideToggled(); return; }
        if (tag == "autoStart") { if (AutoStartToggled != null) AutoStartToggled(); return; }
        if (tag == "lang") { if (LangPicked != null) LangPicked(idx); return; }
        if (tag == "quick" || tag == "action")
        {
            string key = tag == "quick" ? (idx == 2 ? "swats3" : ActionKeys[idx]) : AllActionKeys[idx];
            currentActionLabel = tag == "quick" ? loc.QuickChips[idx]
                : idx < 12 ? loc.StudioActions[idx]
                : idx < 18 ? loc.MoreActions[idx - 12]
                : loc.BaseActions[idx - 18];
            queuedPreviewDemo = key;
            if (ActionPicked != null) ActionPicked(key);
            Invalidate();
        }
    }

    // Headless render helper that sets REAL physical DPI on the bitmap (e.g. 144 DPI for 150%)
    // so automated tests catch any DPI-dependent font scaling glitches!
    public Bitmap Snapshot(State s, int tab, bool darkMode, bool wardrobePanel = false)
    {
        current = s;
        RefreshCustomThumb();
        activeTab = tab;
        wardrobeOpen = wardrobePanel && s.Coat == 14;
        hoverTag = ""; hoverIndex = -1;
        if (previewCat == null) previewCat = new Cat(2);
        stageReset = true;
        StepPreview(1.0, .016);
        float sc = Math.Max(1f, s.Dpi);
        var bmp = new Bitmap((int)Math.Ceiling(LogicalW * sc), (int)Math.Ceiling(LogicalH * sc), PixelFormat.Format32bppPArgb);
        bmp.SetResolution(96f * sc, 96f * sc);
        using (var g = Graphics.FromImage(bmp))
        {
            g.ScaleTransform(sc, sc);
            RenderTo(g, darkMode, false);
        }
        return bmp;
    }
}
