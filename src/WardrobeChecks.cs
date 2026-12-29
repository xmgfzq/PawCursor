using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

// Optional visual regression sheets for Huang Wuyi's wardrobe. --test only
// writes them when PAWCURSOR_TEST_WARDROBE names an existing output folder.
internal static class WardrobeChecks
{
    const int CellW = 310, CellH = 320, Header = 42;

    [StructLayout(LayoutKind.Sequential)]
    struct BitmapInfoHeader
    {
        public int size, width, height;
        public short planes, bitCount;
        public int compression, sizeImage, xPelsPerMeter, yPelsPerMeter, clrUsed, clrImportant;
    }

    [DllImport("gdi32.dll")]
    static extern IntPtr CreateDIBSection(IntPtr hdc, ref BitmapInfoHeader info, uint usage, out IntPtr bits, IntPtr file, uint offset);

    [DllImport("gdi32.dll")]
    static extern bool DeleteObject(IntPtr handle);

    static Bitmap Frame(Cat cat, int coat, Posture pose)
    {
        var bmp = new Bitmap(300, 330, PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            g.TranslateTransform(150, 275);
            g.ScaleTransform(1.5f, 1.5f);
            cat.Draw(g, coat, pose, .75, true);
        }
        return bmp;
    }

    // Same zero-copy surface + GDI+ overlay path used by the desktop pet.
    static Bitmap DirectFrame(Cat cat, int coat, Posture pose, int side = 360, float unit = 1.5f)
    {
        var header = new BitmapInfoHeader { size = 40, width = side, height = -side, planes = 1, bitCount = 32 };
        IntPtr bits;
        IntPtr handle = CreateDIBSection(IntPtr.Zero, ref header, 0, out bits, IntPtr.Zero, 0);
        if (handle == IntPtr.Zero || bits == IntPtr.Zero) throw new InvalidOperationException("CreateDIBSection failed");
        try
        {
            var zeros = new byte[side * side * 4];
            Marshal.Copy(zeros, 0, bits, zeros.Length);
            using (var surface = new Bitmap(side, side, side * 4, PixelFormat.Format32bppPArgb, bits))
            {
                using (var g = Graphics.FromImage(surface))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    cat.DrawDirect(bits, side, g, side * .5f, side * .80f, unit, coat, pose, .75, true);
                }
            }
            // Copy the finished DIB pixels into an independent managed bitmap
            // before releasing the GDI section handle.
            var raw = new byte[side * side * 4];
            Marshal.Copy(bits, raw, 0, raw.Length);
            var copy = new Bitmap(side, side, PixelFormat.Format32bppPArgb);
            var data = copy.LockBits(new Rectangle(0, 0, side, side), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            try { Marshal.Copy(raw, 0, data.Scan0, raw.Length); }
            finally { copy.UnlockBits(data); }
            return copy;
        }
        finally { DeleteObject(handle); }
    }

    static int ChangedPixels(Bitmap a, Bitmap b)
    {
        int changed = 0;
        for (int y = 0; y < a.Height; y++)
        for (int x = 0; x < a.Width; x++)
        {
            Color p = a.GetPixel(x, y), q = b.GetPixel(x, y);
            int d = Math.Abs(p.A - q.A) + Math.Abs(p.R - q.R) + Math.Abs(p.G - q.G) + Math.Abs(p.B - q.B);
            if (d > 28) changed++;
        }
        return changed;
    }

    // Regression coverage for the rendered wardrobe, independent of the
    // optional PNG sheets: every accessory must survive a full 360-degree turn,
    // and the locked non-HuangWuyi path must not add a single pixel.
    public static void Verify()
    {
        var yaws = new[] { 0, 45, 90, 135, 180, 225, 270, 315 };
        var accessories = new[] { 0, 1, 2, 1, 2 };
        var hats = new[] { true, false, false, true, true };
        var names = new[] { "hat", "tie", "scarf", "tie+hat", "scarf+hat" };
        using (var cat = new Cat(1))
        {
            cat.CheckWardrobeDepth();
            // Non-Huang Wuyi cats must remain completely unaffected.
            Posture plain = Moves.Idle(.32);
            plain.accessory = 0; plain.hat = false;
            Posture decorated = Moves.Idle(.32);
            decorated.accessory = 2; decorated.hat = true;
            using (var a = Frame(cat, 13, plain))
            using (var b = Frame(cat, 13, decorated))
            {
                if (ChangedPixels(a, b) != 0)
                    throw new InvalidDataException("Wardrobe leaked onto a non-HuangWuyi coat");
            }
            for (int y = 0; y < yaws.Length; y++)
            {
                Posture basePose = Moves.Idle(.32);
                basePose.accessory = 0; basePose.hat = false;
                basePose.yaw = yaws[y] * Math.PI / 180.0;
                using (var baseline = Frame(cat, 14, basePose))
                {
                    for (int i = 0; i < names.Length; i++)
                    {
                        Posture p = Moves.Idle(.32);
                        p.accessory = accessories[i];
                        p.hat = hats[i];
                        p.yaw = yaws[y] * Math.PI / 180.0;
                        using (var dressed = Frame(cat, 14, p))
                        {
                            int changed = ChangedPixels(baseline, dressed);
                            if (changed < 90 || changed > 38000)
                                throw new InvalidDataException("Wardrobe " + names[i] + " coverage " + yaws[y] + " deg was " + changed + " px");
                        }
                    }
                }
            }
            // Action poses with the fullest outfit must also draw cleanly.
            string[] poses = { "sit", "sleep", "roll", "pounce", "swat", "pet" };
            for (int i = 0; i < poses.Length; i++)
            {
                Posture p = Pose(poses[i]);
                p.accessory = 2; p.hat = true; p.yaw = i * .55;
                using (var snap = Frame(cat, 14, p))
                {
                    int visible = 0;
                    for (int y = 0; y < snap.Height; y += 2)
                    for (int x = 0; x < snap.Width; x += 2)
                        if (snap.GetPixel(x, y).A > 180) visible++;
                    if (visible < 300)
                        throw new InvalidDataException("Wardrobe action render vanished: " + poses[i]);
                }
            }
        }
    }

    static GraphicsPath RoundRect(RectangleF r, float radius)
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

    static Posture Pose(string name)
    {
        Posture p;
        switch (name)
        {
            case "sit": return Moves.Sit(.30, false);
            case "lie": return Moves.Settle(1.0);
            case "sleep": return Moves.Sleep(.40);
            case "roll": return Moves.Roll(.25);
            case "pounce": return Moves.Pounce(.55, 9.0);
            case "call":
                p = Moves.Sit(.32, false); Moves.Call(ref p, .45, 1.0); return p;
            case "wash": return Moves.Wash(.62);
            case "knead": return Moves.Knead(.55);
            case "swat":
                p = Moves.Idle(.32); Moves.Swat(ref p, 1, .20, .8, 0); return p;
            case "pet": return Moves.Pet(.60, .8, true);
            case "ear": return Moves.EarScratch(.45);
            case "bug": return Moves.PeekBug(.50);
            case "startle": return Moves.Startle(.32);
            case "walk": return Moves.Stride(false, .33, 1.0);
            case "run": return Moves.Stride(true, .33, 1.0);
            case "wake": return Moves.Wake(.48);
            default: return Moves.Idle(.32);
        }
    }

    static void Cell(Graphics g, RectangleF r, Cat cat, Posture pose, string label, double clock)
    {
        using (var path = RoundRect(r, 14f))
        {
            using (var fill = new LinearGradientBrush(r, Color.FromArgb(255, 253, 249), Color.FromArgb(236, 232, 225), 90f))
                g.FillPath(fill, path);
            using (var pen = new Pen(Color.FromArgb(220, 212, 202), 1f)) g.DrawPath(pen, path);
        }
        var oldClip = g.Clip;
        using (var path = RoundRect(r, 14f))
        {
            g.SetClip(path, CombineMode.Intersect);
            var st = g.Save();
            g.TranslateTransform(r.X + r.Width * .5f, r.Bottom - 45f);
            g.ScaleTransform(1.46f, 1.46f);
            cat.Draw(g, 14, pose, clock, true);
            g.Restore(st);
            g.Clip = oldClip;
        }
        using (var font = new Font("Segoe UI", 9.5f, FontStyle.Regular))
        using (var brush = new SolidBrush(Color.FromArgb(72, 58, 52)))
        using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            g.DrawString(label, font, brush, new RectangleF(r.X + 6, r.Bottom - 26, r.Width - 12, 20), fmt);
    }

    static void Sheet(string path, string title, string[] labels, int accessory, bool hat, int[] yaws, string[] poses)
    {
        int count = Math.Max(labels.Length, Math.Max(yaws.Length, poses.Length));
        int cols = 4, rows = (count + cols - 1) / cols;
        using (var bmp = new Bitmap(CellW * cols, Header + CellH * rows, PixelFormat.Format32bppPArgb))
        using (var g = Graphics.FromImage(bmp))
        using (var cat = new Cat(2))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(Color.FromArgb(245, 242, 237));
            using (var tf = new Font("Segoe UI", 14f, FontStyle.Bold))
            using (var tb = new SolidBrush(Color.FromArgb(55, 43, 38)))
                g.DrawString(title, tf, tb, new PointF(14, 9));
            for (int i = 0; i < count; i++)
            {
                Posture p = poses.Length > i ? Pose(poses[i]) : Moves.Idle(.32);
                if (yaws.Length > i) p.yaw = yaws[i] * Math.PI / 180.0;
                p.accessory = accessory;
                p.hat = hat;
                var r = new RectangleF((i % cols) * CellW + 6, Header + (i / cols) * CellH + 6, CellW - 12, CellH - 12);
                Cell(g, r, cat, p, labels[i], .65 + i * .07);
            }
            bmp.Save(path, ImageFormat.Png);
        }
    }

    public static void Export(string dir)
    {
        Directory.CreateDirectory(dir);
        using (var sheet = new Bitmap(900, 470))
        using (var canvas = Graphics.FromImage(sheet))
        using (var model = new Cat(2))
        {
            canvas.Clear(Color.FromArgb(248, 244, 238));
            for (int i = 0; i < 3; i++)
            {
                var pose = Moves.Idle(.32);
                pose.accessory = i == 2 ? 0 : i + 1;
                pose.hat = i == 2;
                using (var frame = DirectFrame(model, 14, pose, 480, 2.25f))
                    canvas.DrawImageUnscaled(frame, 300 * i - 90, -86);
                var icon = new RectangleF(300 * i + 72, 324, 156, 130);
                if (i == 0) WardrobeArt.DrawTieIcon(canvas, icon);
                else if (i == 1) WardrobeArt.DrawScarfIcon(canvas, icon);
                else WardrobeArt.DrawHatIcon(canvas, icon);
            }
            sheet.Save(Path.Combine(dir, "fitting.png"), ImageFormat.Png);
        }
        int[] yaws = { 0, 45, 90, 135, 180, 225, 270, 315 };
        string[] turns = { "front 0", "front-right 45", "right 90", "back-right 135", "back 180", "back-left 225", "left 270", "front-left 315" };
        string[] none = new string[1];
        Sheet(Path.Combine(dir, "orient-none.png"), "Huang Wuyi - no wardrobe - 360 degree turn", turns, 0, false, yaws, none);
        Sheet(Path.Combine(dir, "orient-hat.png"), "Huang Wuyi - Santa hood - 360 degree turn", turns, 0, true, yaws, none);
        Sheet(Path.Combine(dir, "orient-tie.png"), "Huang Wuyi - tie set - 360 degree turn", turns, 1, false, yaws, none);
        Sheet(Path.Combine(dir, "orient-tiehat.png"), "Huang Wuyi - tie set + hat - 360 degree turn", turns, 1, true, yaws, none);
        Sheet(Path.Combine(dir, "orient-scarf.png"), "Huang Wuyi - scarf - 360 degree turn", turns, 2, false, yaws, none);
        Sheet(Path.Combine(dir, "orient-scarfhat.png"), "Huang Wuyi - scarf + hat - 360 degree turn", turns, 2, true, yaws, none);

        string[] actionNames = { "idle", "sit", "lie", "sleep", "roll", "pounce", "call", "wash", "knead", "swat", "pet", "ear", "bug", "startle", "walk", "run" };
        string[] actionLabels = { "idle", "sit", "lie down", "sleep", "roll", "pounce", "call", "wash face", "knead", "swat", "pet", "ear scratch", "peek bug", "startle", "walk", "run" };
        int[] front = new int[actionNames.Length];
        Sheet(Path.Combine(dir, "actions-hat.png"), "Huang Wuyi - hat - front action pass", actionLabels, 0, true, front, actionNames);
        Sheet(Path.Combine(dir, "actions-tiehat.png"), "Huang Wuyi - tie set + hat - front action pass", actionLabels, 1, true, front, actionNames);
        Sheet(Path.Combine(dir, "actions-scarfhat.png"), "Huang Wuyi - scarf + hat - front action pass", actionLabels, 2, true, front, actionNames);

        int[] sideYaws = new int[actionNames.Length];
        for (int i = 0; i < sideYaws.Length; i++) sideYaws[i] = 90;
        Sheet(Path.Combine(dir, "actions-tie-side.png"), "Huang Wuyi - tie set - side action pass", actionLabels, 1, false, sideYaws, actionNames);
        Sheet(Path.Combine(dir, "actions-scarf-side.png"), "Huang Wuyi - scarf - side action pass", actionLabels, 2, false, sideYaws, actionNames);
        Sheet(Path.Combine(dir, "actions-hat-side.png"), "Huang Wuyi - hat - side action pass", actionLabels, 0, true, sideYaws, actionNames);

        // Desktop DrawDirect pass, composited onto a light neutral card.
        using (var directSheet = new Bitmap(3 * 330, 2 * 330, PixelFormat.Format32bppPArgb))
        using (var g = Graphics.FromImage(directSheet))
        using (var cat = new Cat(2))
        using (var font = new Font("Segoe UI", 9.5f, FontStyle.Regular))
        using (var brush = new SolidBrush(Color.FromArgb(72, 58, 52)))
        using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        {
            g.Clear(Color.FromArgb(246, 243, 238));
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            Posture[] poses = { Moves.Idle(.32), Moves.Idle(.32), Moves.Idle(.32), Moves.Sit(.30, false), Moves.Sleep(.40), Moves.Pounce(.55, 9.0) };
            int[] acc = { 1, 2, 0, 1, 2, 1 };
            bool[] hats = { true, true, true, true, true, true };
            float[] yaw = { 0f, 0f, (float)Math.PI, 0f, 0f, 0f };
            string[] captions = { "desktop direct: tie + hat", "desktop direct: scarf + hat", "desktop direct: hat, back", "desktop direct: sit", "desktop direct: sleep", "desktop direct: pounce" };
            for (int i = 0; i < poses.Length; i++)
            {
                Posture p = poses[i];
                p.accessory = acc[i]; p.hat = hats[i]; p.yaw = yaw[i];
                using (var frame = DirectFrame(cat, 14, p))
                {
                    int x = (i % 3) * 330, y = (i / 3) * 330;
                    using (var card = new SolidBrush(Color.FromArgb(255, 253, 249)))
                        g.FillRectangle(card, new Rectangle(x + 6, y + 6, 318, 318));
                    g.DrawImage(frame, x + 5, y + 5, 320, 320);
                    g.DrawString(captions[i], font, brush, new RectangleF(x + 10, y + 298, 310, 20), fmt);
                }
            }
            directSheet.Save(Path.Combine(dir, "desktop-direct.png"), ImageFormat.Png);
        }
        // Larger desktop-direct close-up used for local documentation.
        Posture frontPose = Moves.Idle(.32);
        frontPose.accessory = 1; frontPose.hat = true;
        using (var cat2 = new Cat(2))
        using (var frame = DirectFrame(cat2, 14, frontPose, 480, 2.25f))
        using (var doc = new Bitmap(480, 440, PixelFormat.Format32bppPArgb))
        using (var dg = Graphics.FromImage(doc))
        {
            dg.Clear(Color.FromArgb(247, 244, 239));
            dg.InterpolationMode = InterpolationMode.HighQualityBicubic;
            dg.DrawImage(frame, new RectangleF(0, 0, 480, 440), new RectangleF(0, 20, 480, 440), GraphicsUnit.Pixel);
            doc.Save(Path.Combine(dir, "desktop-front.png"), ImageFormat.Png);
        }
    }
}

internal sealed partial class Cat
{
    // Inspect the same depth samples used by Studio and the desktop before
    // antialiasing. The tail in this pose crosses the centre of the red hood.
    internal void CheckWardrobeDepth()
    {
        coat = HuangWuyi;
        p = Moves.Idle(.32);
        p.yaw = Math.PI;
        p.hat = true;
        p.accessory = 1;
        Clear();
        Solve();
        Build();
        int overlap = 0;
        for (int i = 0; i < Segments; i++)
        {
            V q = tail[i];
            if (Math.Abs(q.x-head.x) > 14 || Math.Abs(q.y-head.y) > 15 || q.z <= head.z+22) continue;
            int index = (int)((q.y+Y0)*samples)*w + (int)((q.x+X0)*samples);
            if (parts[index] < Tail || parts[index] >= Hood)
                throw new InvalidDataException("Rear tail hidden behind hood");
            overlap++;
        }
        if (overlap == 0) throw new InvalidDataException("Missing rear tail overlap fixture");
        // Build() alone does not mark the dirty rectangle for the next Clear.
        dirtyX0 = xMin; dirtyX1 = xMax; dirtyY0 = yMin; dirtyY1 = yMax;
        for (int item = 1; item <= 2; item++)
        for (int frame = 0; frame <= 108; frame++)
        {
            p = Moves.Stumble(frame / 108.0);
            p.hat = true;
            p.accessory = item;
            Clear();
            Solve();
            Build();
            for (int i = 1; i <= Links; i++)
                if (!((clothPath[i]-clothPath[i-1]).Length <= ((item == 1 ? TieLength : ScarfLength) + .01)/Links))
                    throw new InvalidDataException("Detached clothing during fall at " + frame);
            dirtyX0 = xMin; dirtyX1 = xMax; dirtyY0 = yMin; dirtyY1 = yMax;
        }
    }
}
