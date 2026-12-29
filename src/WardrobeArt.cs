using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Shared Christmas palette + small wardrobe card illustrations. The on-cat
// accessory renderer (Wardrobe.cs) uses the same colours and motifs so the
// Studio icons and the real 3D kitten read as one set.
internal static class WardrobeArt
{
    public static readonly Color Red = Color.FromArgb(214, 48, 60);
    public static readonly Color RedDeep = Color.FromArgb(160, 29, 42);
    public static readonly Color RedHi = Color.FromArgb(243, 104, 110);
    public static readonly Color Green = Color.FromArgb(45, 137, 78);
    public static readonly Color GreenDeep = Color.FromArgb(27, 92, 52);
    public static readonly Color GreenHi = Color.FromArgb(94, 174, 113);
    public static readonly Color Cream = Color.FromArgb(255, 248, 236);
    public static readonly Color CreamShade = Color.FromArgb(220, 207, 188);
    public static readonly Color Gold = Color.FromArgb(231, 194, 102);
    public static readonly Color Outline = Color.FromArgb(74, 47, 39);
    public static readonly Color Berry = Color.FromArgb(178, 25, 40);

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

    static GraphicsPath Blob(float cx, float cy, float rx, float ry)
    {
        var p = new GraphicsPath();
        p.AddEllipse(cx - rx, cy - ry, rx * 2, ry * 2);
        return p;
    }

    static void DrawPom(Graphics g, float cx, float cy, float r, float alpha, float outlineWidth = 1.7f)
    {
        using (var p = Blob(cx, cy, r, r))
        {
            GradFill(g, p, Cream, CreamShade, 90f, alpha);
            using (var pen = OutPen(outlineWidth, alpha)) g.DrawPath(pen, p);
        }
        // Little fluffy bumps around the edge.
        for (int i = 0; i < 5; i++)
        {
            double a = -Math.PI * .86 + i * (Math.PI * 1.72 / 4.0);
            float x = cx + (float)(Math.Cos(a) * r * .82), y = cy + (float)(Math.Sin(a) * r * .82);
            float rr = r * .34f;
            using (var p = Blob(x, y, rr, rr))
            using (var br = new SolidBrush(A(Cream, alpha))) g.FillPath(br, p);
        }
        using (var hp = new Pen(A(Color.White, alpha * .85f), Math.Max(.7f, r * .14f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawArc(hp, cx - r * .55f, cy - r * .62f, r * 1.1f, r * 1.1f, 195f, 90f);
    }

    static void DrawHolly(Graphics g, float cx, float cy, float s, float alpha)
    {
        var leaf = new GraphicsPath();
        leaf.AddBezier(cx - 1.5f * s, cy + 1.2f * s, cx - 8f * s, cy - 1.5f * s, cx - 7.5f * s, cy - 6f * s, cx - 1.0f * s, cy - 3.2f * s);
        leaf.AddBezier(cx - 1.0f * s, cy - 3.2f * s, cx + 3.5f * s, cy - 6.5f * s, cx + 5.5f * s, cy - 3f * s, cx + 1.5f * s, cy - .2f * s);
        leaf.CloseFigure();
        using (leaf)
        {
            GradFill(g, leaf, GreenHi, GreenDeep, 60f, alpha);
            using (var pen = OutPen(1.3f, alpha)) g.DrawPath(pen, leaf);
        }
        var leaf2 = new GraphicsPath();
        leaf2.AddBezier(cx + .8f * s, cy + 1.4f * s, cx + 7f * s, cy + .5f * s, cx + 8.2f * s, cy - 4.2f * s, cx + 2.2f * s, cy - 3.2f * s);
        leaf2.AddBezier(cx + 2.2f * s, cy - 3.2f * s, cx - 1.8f * s, cy - 6.2f * s, cx - 4.2f * s, cy - 2.0f * s, cx - .4f * s, cy + .1f * s);
        leaf2.CloseFigure();
        using (leaf2)
        {
            GradFill(g, leaf2, Green, GreenDeep, 100f, alpha);
            using (var pen = OutPen(1.3f, alpha)) g.DrawPath(pen, leaf2);
        }
        using (var bp = Blob(cx + 3.6f * s, cy + 2.2f * s, 2.7f * s, 2.7f * s))
        {
            GradFill(g, bp, RedHi, Berry, 90f, alpha);
            using (var pen = OutPen(1.2f, alpha)) g.DrawPath(pen, bp);
        }
        using (var bp = Blob(cx - 1.2f * s, cy + 2.4f * s, 2.3f * s, 2.3f * s))
        {
            GradFill(g, bp, Red, Berry, 90f, alpha);
            using (var pen = OutPen(1.2f, alpha)) g.DrawPath(pen, bp);
        }
    }

    // ---------------------------------------------------------------- icons
    public static void DrawHatIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        float s = Math.Min(r.Width / 86f, r.Height / 78f);
        if (s <= 0.01f) return;
        var st = g.Save();
        g.TranslateTransform(r.X + r.Width * .5f, r.Y + r.Height * .56f);
        g.ScaleTransform(s, s);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Floppy red cone.
        var cone = new GraphicsPath();
        cone.AddBezier(-25, 8, -28, -7, -17, -24, -11, -32);
        cone.AddBezier(-11, -32, 2, -28, 17, -8, 27, 8);
        cone.CloseFigure();
        GradFill(g, cone, RedHi, RedDeep, 75f, alpha);
        using (var pen = OutPen(1.9f, alpha)) g.DrawPath(pen, cone);
        using (var fold = new Pen(A(RedDeep, alpha * .8f), 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawBezier(fold, -3, -26, -10, -14, -10, -4, -7, 7);
            g.DrawBezier(fold, 8, -15, 12, -8, 14, 0, 13, 7);
        }
        using (var hi = new Pen(A(Color.FromArgb(255, 190, 180), alpha * .65f), 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawBezier(hi, -16, -4, -18, -13, -13, -22, -9, -27);
        // Tiny knit stitches.
        using (var knit = new Pen(A(RedDeep, alpha * .5f), 1.1f))
        {
            for (int i = 0; i < 4; i++)
                g.DrawArc(knit, -19 + i * 5.5f, -7 + i * 2.4f, 6, 8, 205, 120);
            for (int i = 0; i < 3; i++)
                g.DrawArc(knit, 4 + i * 4.6f, -7 + i * 2.8f, 5, 7, 210, 105);
        }

        // White fluffy brim with a soft lower shadow.
        var brim = new GraphicsPath();
        brim.AddBezier(-37, 9, -39, 1, -24, -4, -12, -1);
        brim.AddBezier(-12, -1, 2, -6, 19, -4, 26, 2);
        brim.AddBezier(26, 2, 38, 3, 39, 14, 27, 17);
        brim.AddBezier(27, 17, 17, 22, 7, 18, 0, 19);
        brim.AddBezier(0, 19, -12, 23, -23, 18, -29, 18);
        brim.AddBezier(-29, 18, -35, 17, -37, 13, -37, 9);
        brim.CloseFigure();
        GradFill(g, brim, Cream, CreamShade, 90f, alpha);
        using (var pen = OutPen(1.9f, alpha)) g.DrawPath(pen, brim);
        using (var rib = new Pen(A(CreamShade, alpha * .95f), 1.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int i = 0; i < 9; i++)
            {
                float x = -28 + i * 7f;
                g.DrawLine(rib, x, 3.5f + Math.Abs(x) * .035f, x - 1.4f, 15.5f - Math.Abs(x) * .04f);
            }
        }
        using (var hi = new Pen(A(Color.White, alpha * .9f), 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawBezier(hi, -26, 5, -13, 2, 4, 2, 20, 5);

        // White pom-pom at the tip.
        DrawPom(g, -12, -30, 7.4f, alpha, 1.8f);
        // Holly sprig at the brim.
        DrawHolly(g, 24, 7, 1.55f, alpha);

        g.Restore(st);
    }

    public static void DrawTieIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        float s = Math.Min(r.Width / 92f, r.Height / 88f);
        if (s <= 0.01f) return;
        var st = g.Save();
        g.TranslateTransform(r.X + r.Width * .5f, r.Y + r.Height * .46f);
        g.ScaleTransform(s, s);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Red ribbed inner collar.
        var collar = new GraphicsPath();
        collar.AddBezier(-29, -23, -15, -32, 15, -32, 29, -23);
        collar.AddLine(29, -15, -29, -15);
        collar.CloseFigure();
        GradFill(g, collar, RedHi, RedDeep, 90f, alpha);
        using (var pen = OutPen(1.8f, alpha)) g.DrawPath(pen, collar);
        using (var rib = new Pen(A(RedDeep, alpha * .6f), 1.1f))
        {
            for (int i = 0; i < 9; i++) g.DrawLine(rib, -24 + i * 6f, -27 + Math.Abs(i - 4) * .9f, -24 + i * 6f, -17);
        }

        // Green ruffled cape with red scalloped edge.
        var cape = new GraphicsPath();
        cape.AddBezier(-35, -16, -22, -25, 22, -25, 35, -16);
        cape.AddBezier(35, -16, 41, -6, 35, 3, 28, 4);
        cape.AddBezier(28, 4, 19, 11, 11, 5, 3, 8);
        cape.AddBezier(3, 8, -7, 12, -16, 6, -24, 8);
        cape.AddBezier(-24, 8, -34, 10, -40, 0, -35, -16);
        cape.CloseFigure();
        GradFill(g, cape, GreenHi, GreenDeep, 80f, alpha);
        using (var pen = OutPen(1.9f, alpha)) g.DrawPath(pen, cape);
        using (var rib = new Pen(A(GreenDeep, alpha * .55f), 1.15f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int i = 0; i < 10; i++)
            {
                float x = -27 + i * 6f;
                g.DrawLine(rib, x, -18 + Math.Abs(i - 4.5f) * .7f, x - 1.2f, 4 - Math.Abs(i - 4.5f) * .35f);
            }
        }
        using (var scallop = new Pen(A(Red, alpha), 3.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawBezier(scallop, -35, -16, -41, 2, -31, 9, -24, 8);
            g.DrawBezier(scallop, -24, 8, -14, 5, -8, 12, 3, 8);
            g.DrawBezier(scallop, 3, 8, 12, 4, 20, 11, 28, 4);
            g.DrawBezier(scallop, 28, 4, 37, 1, 41, -7, 35, -16);
        }
        using (var sheen = new Pen(A(Color.White, alpha * .45f), 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawBezier(sheen, -26, -14, -14, -20, 8, -21, 25, -15);

        // Red pom-poms at the cape corners and one near the tie.
        DrawPom(g, -35, 5, 6.2f, alpha, 1.7f);
        DrawPom(g, 35, 3, 6.2f, alpha, 1.7f);
        DrawPom(g, 20, 9, 4.8f, alpha, 1.6f);

        // Argyle tie blade.
        var blade = new GraphicsPath();
        blade.AddLine(-6.5f, 2, 6.5f, 2);
        blade.AddLine(6.5f, 2, 11.5f, 26);
        blade.AddLine(11.5f, 26, 0, 45);
        blade.AddLine(0, 45, -11.5f, 26);
        blade.AddLine(-11.5f, 26, -6.5f, 2);
        blade.CloseFigure();
        GradFill(g, blade, Color.FromArgb(255, 252, 244), Color.FromArgb(232, 221, 203), 90f, alpha);
        var bs = g.Save();
        g.SetClip(blade, CombineMode.Intersect);
        // Big argyle diamonds: green / red / cream + gold trace lines.
        float D = 14.5f;
        for (int iy = -1; iy <= 4; iy++)
        {
            for (int ix = -2; ix <= 2; ix++)
            {
                float cx = ix * D + (iy % 2 == 0 ? 0 : D * .5f), cy = 3 + iy * D * .72f;
                int kind = ((ix + iy) % 3 + 3) % 3;
                Color col = kind == 0 ? Green : kind == 1 ? Red : Color.FromArgb(252, 247, 236);
                var d = new GraphicsPath();
                d.AddPolygon(new[] { new PointF(cx, cy - D * .62f), new PointF(cx + D * .62f, cy), new PointF(cx, cy + D * .62f), new PointF(cx - D * .62f, cy) });
                using (d) using (var br = new SolidBrush(A(col, alpha))) g.FillPath(br, d);
            }
        }
        using (var gold = new Pen(A(Gold, alpha * .95f), 1.05f))
        {
            for (int k = -6; k <= 6; k++)
            {
                g.DrawLine(gold, -18, 2 + k * 9f, 18, 2 + k * 9f + 26);
                g.DrawLine(gold, 18, 2 + k * 9f, -18, 2 + k * 9f + 26);
            }
        }
        g.Restore(bs);
        using (var pen = OutPen(1.9f, alpha)) g.DrawPath(pen, blade);
        using (var fold = new Pen(A(Color.FromArgb(150, 120, 95), alpha * .7f), 1.2f) { StartCap = LineCap.Round })
            g.DrawBezier(fold, 3, 6, 5, 18, 3, 34, 0, 42);
        using (var edge = new Pen(A(Color.White, alpha * .55f), 1.3f) { StartCap = LineCap.Round })
            g.DrawLine(edge, -5.5f, 5, -9.5f, 25);

        // Knot.
        var knot = new GraphicsPath();
        knot.AddBezier(-10, -8, -8, -16, 9, -17, 11, -8);
        knot.AddLine(11, -8, 8, 3);
        knot.AddLine(8, 3, -7, 4);
        knot.AddLine(-7, 4, -10, -8);
        knot.CloseFigure();
        GradFill(g, knot, Cream, CreamShade, 90f, alpha);
        var ks = g.Save();
        g.SetClip(knot, CombineMode.Intersect);
        using (var gd = new SolidBrush(A(Green, alpha))) g.FillPolygon(gd, new[] { new PointF(-12, -10), new PointF(-2, -18), new PointF(2, -2), new PointF(-8, 4) });
        using (var rd = new SolidBrush(A(Red, alpha))) g.FillPolygon(rd, new[] { new PointF(1, -18), new PointF(12, -8), new PointF(8, 4), new PointF(0, -3) });
        using (var gold = new Pen(A(Gold, alpha * .9f), 1.1f)) { g.DrawLine(gold, -11, -6, 11, -12); g.DrawLine(gold, -8, -14, 9, 1); }
        g.Restore(ks);
        using (var pen = OutPen(1.9f, alpha)) g.DrawPath(pen, knot);
        using (var hi = new Pen(A(Color.White, alpha * .55f), 1.5f) { StartCap = LineCap.Round })
            g.DrawBezier(hi, -6, -12, -2, -14, 3, -14, 6, -12);

        g.Restore(st);
    }

    public static void DrawScarfIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        float s = Math.Min(r.Width / 92f, r.Height / 88f);
        if (s <= 0.01f) return;
        var st = g.Save();
        g.TranslateTransform(r.X + r.Width * .5f, r.Y + r.Height * .46f);
        g.ScaleTransform(s, s);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Hanging tail first (behind the neck loop).
        var tail = new GraphicsPath();
        tail.AddBezier(7, 6, 14, 16, 19, 35, 18, 48);
        tail.AddBezier(18, 48, 26, 52, 22, 58, 13, 54);
        tail.AddBezier(13, 54, 6, 42, 2, 22, 0, 10);
        tail.CloseFigure();
        GradFill(g, tail, RedHi, RedDeep, 95f, alpha);
        using (var pen = OutPen(2f, alpha)) g.DrawPath(pen, tail);
        var ts = g.Save();
        g.SetClip(tail, CombineMode.Intersect);
        using (var rib = new Pen(A(RedDeep, alpha * .62f), 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int i = 0; i < 8; i++)
                g.DrawArc(rib, 1 + i * 1.7f, 14 + i * 5f, 18, 8, 195, 150);
        }
        using (var hi = new Pen(A(Color.FromArgb(255, 160, 160), alpha * .55f), 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawBezier(hi, 10, 15, 15, 25, 18, 37, 18, 46);
        g.Restore(ts);
        // Fringe.
        using (var f = new Pen(A(RedDeep, alpha), 2.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int i = 0; i < 4; i++)
                g.DrawBezier(f, 8 + i * 3.2f, 51 + i * .4f, 8 + i * 3.4f, 56, 7 + i * 3.5f, 58, 9 + i * 3.4f, 61);
        }

        // Thick rolled neck loop (outline, body, shade, highlight, ribs).
        Action<Pen, float, float> loop = delegate(Pen pen, float dy, float wobble)
        {
            g.DrawBezier(pen, -34, -8 + dy, -33, 8 + dy, -17, 16 + dy + wobble, -3, 13 + dy);
            g.DrawBezier(pen, -3, 13 + dy, 11, 21 + dy - wobble, 29, 14 + dy, 35, -3 + dy);
        };
        using (var outer = new Pen(A(Outline, alpha), 19f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) loop(outer, 0, 1.5f);
        using (var body = new Pen(A(Red, alpha), 15.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) loop(body, 0, 1.5f);
        using (var shade = new Pen(A(RedDeep, alpha * .7f), 4.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) loop(shade, 4.2f, 1.5f);
        using (var hi = new Pen(A(RedHi, alpha * .85f), 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) loop(hi, -3.4f, 1.5f);
        // Knit ribs across the loop.
        using (var rib = new Pen(A(RedDeep, alpha * .58f), 1.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int i = 0; i < 13; i++)
            {
                double u = i / 12.0;
                float x = -30 + (float)(u * 63);
                float yc = 9f - (float)(Math.Pow(Math.Abs(u - .52) * 2.0, 1.8) * 9.0);
                g.DrawLine(rib, x, yc - 5f, x + 1.1f, yc + 5.2f);
            }
        }
        // Small cream snowflake tag on the tail.
        using (var tag = Blob(14, 38, 4.4f, 4.4f))
        {
            using (var br = new SolidBrush(A(Cream, alpha))) g.FillPath(br, tag);
            using (var pen = new Pen(A(Outline, alpha * .85f), 1.2f)) g.DrawPath(pen, tag);
            using (var snow = new Pen(A(GreenDeep, alpha), 1.1f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(snow, 14, 34.5f, 14, 41.5f);
                g.DrawLine(snow, 10.6f, 38, 17.4f, 38);
            }
        }

        g.Restore(st);
    }
}
