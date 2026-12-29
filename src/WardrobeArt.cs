using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// Shared Christmas palette and wardrobe card icons. The tie card restores the
// model-rendered illustration used in the promo reel; the scarf card uses the
// supplied transparent cutout; the hat card keeps its simple vector drawing.
internal static class WardrobeArt
{
    public static readonly Color Red = Color.FromArgb(193, 22, 33);
    public static readonly Color RedDeep = Color.FromArgb(160, 29, 42);
    public static readonly Color RedHi = Color.FromArgb(242, 60, 66);
    public static readonly Color Green = Color.FromArgb(45, 137, 78);
    public static readonly Color GreenDeep = Color.FromArgb(27, 92, 52);
    public static readonly Color GreenHi = Color.FromArgb(94, 174, 113);
    public static readonly Color Cream = Color.FromArgb(255, 248, 236);
    public static readonly Color CreamShade = Color.FromArgb(220, 207, 188);
    public static readonly Color Gold = Color.FromArgb(231, 194, 102);
    public static readonly Color Outline = Color.FromArgb(74, 47, 39);
    public static readonly Color Berry = Color.FromArgb(178, 25, 40);
    // The cape is muted forest-green corduroy; the argyle diamonds keep the
    // brighter festive green above.
    public static readonly Color CorduroyHi = Color.FromArgb(82, 139, 105);
    public static readonly Color Corduroy = Color.FromArgb(49, 99, 74);
    public static readonly Color CorduroyDeep = Color.FromArgb(24, 64, 48);
    // The scarf is a deeper wine red than the brighter hat/tie trims.
    public static readonly Color ScarfRed = Color.FromArgb(133, 20, 46);
    public static readonly Color ScarfDeep = Color.FromArgb(69, 7, 22);
    public static readonly Color ScarfHi = Color.FromArgb(178, 53, 80);

    static Bitmap scarfCutout;

    public static Color A(Color c, float alpha)
    {
        int a = (int)Math.Round(Math.Max(0, Math.Min(1, alpha)) * c.A);
        return Color.FromArgb(a, c.R, c.G, c.B);
    }

    static Pen OutPen(float width, float alpha = 1f)
    {
        return new Pen(A(Outline, alpha), width) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
    }

    static void GradFill(Graphics g, GraphicsPath path, Color top, Color bottom, float angle, float alpha = 1f)
    {
        RectangleF b = path.GetBounds();
        if (b.Width < 1f) b.Width = 2f;
        if (b.Height < 1f) b.Height = 2f;
        using (var br = new LinearGradientBrush(b, A(top, alpha), A(bottom, alpha), angle)) g.FillPath(br, path);
    }

    static void Pom(Graphics g, float cx, float cy, float radius, Color fill, float alpha)
    {
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(cx - radius, cy - radius, radius * 2f, radius * 2f);
            using (var b = new SolidBrush(A(fill, alpha))) g.FillPath(b, p);
            using (var pen = OutPen(2.7f, alpha)) g.DrawPath(pen, p);
        }
    }

    static GraphicsPath Pill(float x, float y, float width, float height)
    {
        var p = new GraphicsPath();
        float d = height;
        p.AddArc(x, y, d, d, 90f, 180f);
        p.AddArc(x + width - d, y, d, d, 270f, 180f);
        p.CloseFigure();
        return p;
    }

    static Bitmap LoadCutout(string resourceName)
    {
        using (var stream = typeof(WardrobeArt).Assembly.GetManifestResourceStream(resourceName))
        {
            if (stream == null) throw new InvalidOperationException("Missing wardrobe icon resource: " + resourceName);
            using (var source = new Bitmap(stream)) return new Bitmap(source);
        }
    }

    static Bitmap ScarfCutout
    {
        get
        {
            if (scarfCutout == null) scarfCutout = LoadCutout("wardrobe-scarf.png");
            return scarfCutout;
        }
    }

    static void DrawCutout(Graphics g, Bitmap bitmap, RectangleF r, float alpha)
    {
        if (alpha <= .001f) return;
        float scale = Math.Min(r.Width / bitmap.Width, r.Height / bitmap.Height);
        float w = bitmap.Width * scale, h = bitmap.Height * scale;
        var dest = new RectangleF(r.X + (r.Width - w) * .5f, r.Y + (r.Height - h) * .5f, w, h);
        var oldInterpolation = g.InterpolationMode;
        var oldPixelOffset = g.PixelOffsetMode;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        try
        {
            if (alpha >= .999f)
            {
                g.DrawImage(bitmap, dest);
            }
            else
            {
                using (var attrs = new ImageAttributes())
                {
                    attrs.SetColorMatrix(new ColorMatrix { Matrix33 = alpha });
                    g.DrawImage(bitmap,
                        new Rectangle((int)Math.Round(dest.X), (int)Math.Round(dest.Y), (int)Math.Round(dest.Width), (int)Math.Round(dest.Height)),
                        0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, attrs);
                }
            }
        }
        finally
        {
            g.InterpolationMode = oldInterpolation;
            g.PixelOffsetMode = oldPixelOffset;
        }
    }

    // Promo-reel illustration: argyle neck loop plus the actual model-drawn
    // corduroy cape, red scalloped trim, poms and argyle tie.
    public static void DrawTieIcon(Graphics g, RectangleF r)
    {
        var st = g.Save();
        float scale = Math.Min(r.Width / 72, r.Height / 70);
        g.TranslateTransform(r.X + r.Width / 2, r.Y + r.Height / 2 - 4 * scale);
        g.ScaleTransform(scale, scale);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var loop = new GraphicsPath())
        {
            loop.AddEllipse(-28, -27, 56, 32);
            loop.AddEllipse(-21, -16, 42, 15);
            GradFill(g, loop, CreamShade, Cream, 90);
            var clip = g.Save();
            g.SetClip(loop, CombineMode.Intersect);
            Cat.WArgyle(g, loop.GetBounds(), 5, 5, 1, -21);
            g.Restore(clip);
            using (var pen = OutPen(1.3f)) g.DrawPath(pen, loop);
        }
        Cat.DrawTieFront(g);
        g.Restore(st);
    }

    // Reference cutout: wine cowl, fluffy pom on the left and one wide square tail.
    public static void DrawScarfIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        DrawCutout(g, ScarfCutout, r, alpha);
    }

    // Card illustration: one classic curved Santa hat with a fluffy cream
    // brim, pom-pom and just two knit fold lines.
    public static void DrawHatIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        if (alpha <= .001f) return;
        float s = Math.Min(r.Width / 88f, r.Height / 78f);
        if (s <= .01f) return;
        var st = g.Save();
        g.TranslateTransform(r.X + r.Width * .5f, r.Y + r.Height * .5f);
        g.ScaleTransform(s, s);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TranslateTransform(-2.7f, 6.5f);

        using (var cap = new GraphicsPath())
        {
            cap.AddBezier(-34f, 12f, -34f, -6f, -28f, -24f, -17f, -34f);
            cap.AddBezier(-17f, -34f, -10f, -40f, -2f, -41f, 4f, -38f);
            cap.AddBezier(4f, -38f, 14f, -35f, 22f, -28f, 29f, -23f);
            cap.AddBezier(29f, -23f, 33f, -21f, 35f, -16f, 32f, -12f);
            cap.AddBezier(32f, -12f, 30f, -9f, 26f, -8f, 25f, -4f);
            cap.AddBezier(25f, -4f, 25f, 1f, 27f, 7f, 30f, 12f);
            cap.CloseFigure();
            using (var b = new SolidBrush(A(Red, alpha))) g.FillPath(b, cap);
            var clip = g.Save();
            g.SetClip(cap, CombineMode.Intersect);
            using (var fold = new Pen(A(RedDeep, alpha * .52f), 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawBezier(fold, -10f, 7f, -15f, -4f, -14f, -18f, -8f, -29f);
                g.DrawBezier(fold, 8f, 7f, 7f, -2f, 11f, -13f, 17f, -23f);
            }
            g.Restore(clip);
            using (var pen = OutPen(3f, alpha)) g.DrawPath(pen, cap);
        }

        using (var brim = Pill(-38f, 6f, 70f, 22f))
        {
            using (var b = new SolidBrush(A(Cream, alpha))) g.FillPath(b, brim);
            using (var pen = OutPen(3f, alpha)) g.DrawPath(pen, brim);
        }
        using (var fluff = new Pen(A(CreamShade, alpha * .9f), 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawBezier(fluff, -27f, 15f, -28f, 18f, -28f, 21f, -26f, 23f);
            g.DrawBezier(fluff, -8f, 15f, -9f, 18f, -9f, 21f, -7f, 23f);
            g.DrawBezier(fluff, 11f, 15f, 10f, 18f, 10f, 21f, 12f, 23f);
        }
        Pom(g, 35f, -19f, 8.3f, Cream, alpha);
        using (var curl = new Pen(A(CreamShade, alpha * .9f), 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawBezier(curl, 31f, -20f, 34f, -16f, 38f, -17f, 39f, -21f);
        g.Restore(st);
    }
}
