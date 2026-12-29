using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Shared Christmas palette + wardrobe card illustrations. The on-cat
// accessory renderer (Wardrobe.cs) uses the same palette and motifs so the
// Studio cards and the real 3D kitten read as one set.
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
    // The cape is muted forest-green corduroy; the argyle diamonds keep the
    // brighter festive green above.
    public static readonly Color CorduroyHi = Color.FromArgb(82, 139, 105);
    public static readonly Color Corduroy = Color.FromArgb(49, 99, 74);
    public static readonly Color CorduroyDeep = Color.FromArgb(24, 64, 48);
    // The scarf is a deeper wine red than the brighter hat/tie trims.
    public static readonly Color ScarfRed = Color.FromArgb(158, 35, 51);
    public static readonly Color ScarfDeep = Color.FromArgb(84, 14, 26);
    public static readonly Color ScarfHi = Color.FromArgb(214, 88, 104);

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

    static GraphicsPath Wobble(float cx, float cy, float rx, float ry, float phase, float wobble)
    {
        var p = new GraphicsPath();
        const int steps = 48;
        var pts = new PointF[steps];
        for (int i = 0; i < steps; i++)
        {
            double a = i * Math.PI * 2.0 / steps;
            float k = 1f + wobble * (float)Math.Sin(a * 13.0 + phase);
            pts[i] = new PointF(cx + (float)Math.Cos(a) * rx * k, cy + (float)Math.Sin(a) * ry * k);
        }
        p.AddPolygon(pts);
        return p;
    }

    static PointF Bez(PointF a, PointF b, PointF c, PointF d, float t)
    {
        float u = 1f - t;
        return new PointF(
            u * u * u * a.X + 3 * u * u * t * b.X + 3 * u * t * t * c.X + t * t * t * d.X,
            u * u * u * a.Y + 3 * u * u * t * b.Y + 3 * u * t * t * c.Y + t * t * t * d.Y);
    }

    static PointF[] BezSamples(PointF a, PointF b, PointF c, PointF d, int steps)
    {
        var pts = new PointF[steps + 1];
        for (int i = 0; i <= steps; i++) pts[i] = Bez(a, b, c, d, i / (float)steps);
        return pts;
    }

    static PointF[] ArcSamples(PointF a, PointF b, PointF c, PointF d, int steps)
    {
        return BezSamples(a, b, c, d, steps);
    }

    static PointF[] Combine(PointF[] first, PointF[] second)
    {
        var pts = new PointF[first.Length + second.Length - 1];
        Array.Copy(first, pts, first.Length);
        Array.Copy(second, 1, pts, first.Length, second.Length - 1);
        return pts;
    }

    static PointF[] WavePoints(PointF[] points, float amp, float waves, float phase)
    {
        int n = points.Length;
        var result = new PointF[n];
        var length = new float[n];
        for (int i = 1; i < n; i++)
        {
            float dx = points[i].X - points[i - 1].X, dy = points[i].Y - points[i - 1].Y;
            length[i] = length[i - 1] + (float)Math.Sqrt(dx * dx + dy * dy);
        }
        float total = Math.Max(.01f, length[n - 1]);
        for (int i = 0; i < n; i++)
        {
            PointF a = points[Math.Max(0, i - 1)], b = points[Math.Min(n - 1, i + 1)];
            float tx = b.X - a.X, ty = b.Y - a.Y;
            float len = (float)Math.Sqrt(tx * tx + ty * ty);
            if (len < .001f) len = 1f;
            float offset = (float)Math.Sin(phase + Math.PI * 2.0 * waves * length[i] / total) * amp;
            result[i] = new PointF(points[i].X - ty / len * offset, points[i].Y + tx / len * offset);
        }
        return result;
    }

    static void DrawWave(Graphics g, PointF[] points, float amp, float waves, float phase, float width, Color color, Color highlight, float alpha)
    {
        PointF[] wave = WavePoints(points, amp, waves, phase);
        using (var dark = new Pen(A(Outline, alpha * .92f), width + .8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawLines(dark, wave);
        using (var pen = new Pen(A(color, alpha), width) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawLines(pen, wave);
        using (var hi = new Pen(A(highlight, alpha * .52f), Math.Max(.45f, width * .28f)) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawLines(hi, wave);
    }

    static void DrawArgyle(Graphics g, RectangleF bounds, float halfW, float halfH, float offsetX, float offsetY, float alpha)
    {
        // Caller clips to the garment panel before calling.
        int iy0 = (int)Math.Floor((bounds.Top - offsetY) / halfH) - 1;
        int iy1 = (int)Math.Ceiling((bounds.Bottom - offsetY) / halfH) + 1;
        int ix0 = (int)Math.Floor((bounds.Left - offsetX) / (halfW * 2f)) - 2;
        int ix1 = (int)Math.Ceiling((bounds.Right - offsetX) / (halfW * 2f)) + 2;
        for (int iy = iy0; iy <= iy1; iy++)
        {
            float cy = offsetY + iy * halfH;
            for (int ix = ix0; ix <= ix1; ix++)
            {
                float cx = offsetX + ix * halfW * 2f + ((iy & 1) != 0 ? halfW : 0f);
                int kind = ((ix + iy) % 3 + 3) % 3;
                if (kind == 2) continue;
                Color col = kind == 0 ? Red : Green;
                using (var br = new SolidBrush(A(col, alpha * .97f)))
                    g.FillPolygon(br, new[]
                    {
                        new PointF(cx, cy - halfH), new PointF(cx + halfW, cy),
                        new PointF(cx, cy + halfH), new PointF(cx - halfW, cy)
                    });
            }
        }
        float slope = halfH / halfW;
        using (var gold = new Pen(A(Gold, alpha * .95f), .85f))
        {
            gold.DashPattern = new[] { 2.1f, 1.45f };
            float x0 = bounds.Left - 24, x1 = bounds.Right + 24;
            int k0 = (int)Math.Floor((bounds.Top - offsetY) / (2f * halfH)) - 3;
            int k1 = (int)Math.Ceiling((bounds.Bottom - offsetY) / (2f * halfH)) + 3;
            for (int k = k0; k <= k1; k++)
            {
                float b = offsetY + (2 * k + 1) * halfH;
                g.DrawLine(gold, x0, b + slope * (x0 - offsetX), x1, b + slope * (x1 - offsetX));
                g.DrawLine(gold, x0, b - slope * (x0 - offsetX), x1, b - slope * (x1 - offsetX));
            }
        }
    }

    static void DrawPom(Graphics g, float cx, float cy, float r, Color top, Color bottom, float alpha, float outlineWidth = 1.7f)
    {
        for (int i = 0; i < 9; i++)
        {
            double a = i * Math.PI * 2.0 / 9.0 + .12;
            float rr = r * (i % 2 == 0 ? .35f : .29f);
            float x = cx + (float)(Math.Cos(a) * r * .84), y = cy + (float)(Math.Sin(a) * r * .84);
            using (var bp = Blob(x, y, rr, rr))
            using (var br = new SolidBrush(A(top, alpha))) g.FillPath(br, bp);
        }
        using (var p = Blob(cx, cy, r, r))
        {
            GradFill(g, p, top, bottom, 90f, alpha);
            using (var pen = OutPen(outlineWidth, alpha)) g.DrawPath(pen, p);
        }
        using (var fibre = new Pen(A(bottom, alpha * .34f), Math.Max(.45f, r * .085f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        using (var light = new Pen(A(Cream, alpha * .20f), Math.Max(.45f, r * .085f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int i = 0; i < 8; i++)
            {
                double a = -2.55 + i * .70;
                float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
                g.DrawLine(i % 2 == 0 ? light : fibre,
                    cx + ux * r * .18f, cy + uy * r * .18f,
                    cx + ux * r * .70f + uy * r * .10f, cy + uy * r * .70f - ux * r * .10f);
            }
        }
        using (var hp = new Pen(A(Color.White, alpha * .78f), Math.Max(.55f, r * .13f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawArc(hp, cx - r * .55f, cy - r * .64f, r * 1.1f, r * 1.1f, 198f, 78f);
    }

    static void DrawSnap(Graphics g, float x, float y, float r, float alpha)
    {
        using (var bp = Blob(x, y, r, r))
        {
            GradFill(g, bp, Color.FromArgb(255, 253, 247), Color.FromArgb(220, 210, 195), 90f, alpha);
            using (var pen = OutPen(.9f, alpha)) g.DrawPath(pen, bp);
        }
    }

    // ------------------------------------------------------------------ icons
    public static void DrawHatIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        float s = Math.Min(r.Width / 66f, r.Height / 96f);
        if (s <= .01f) return;
        var st = g.Save();
        g.TranslateTransform(r.X + r.Width * .5f, r.Y + r.Height * .5f + 16.5f * s);
        g.ScaleTransform(s, s);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var inner = Wobble(0, 2.5f, 12.6f, 12.2f, 0, 0))
        using (var outer = Wobble(0, 2.5f, 17.7f, 17.3f, .35f, .020f))
        {
            using (var hood = new GraphicsPath())
            {
                hood.AddBezier(-17, 25, -22, 23, -25, 18, -27, 11);
                hood.AddBezier(-27, 11, -28, 3, -29, -5, -29, -13);
                hood.AddBezier(-29, -13, -29, -21, -29, -28, -27, -34);
                hood.AddBezier(-27, -34, -26, -39, -22, -44, -17, -48);
                hood.AddBezier(-17, -48, -12, -52, -6, -55, -1, -56);
                hood.AddBezier(-1, -56, 3, -57, 6, -56, 9, -52);
                hood.AddBezier(9, -52, 14, -48, 19, -43, 22, -37);
                hood.AddBezier(22, -37, 25, -32, 27, -24, 27, -16);
                hood.AddBezier(27, -16, 28, -8, 27, 0, 27, 7);
                hood.AddBezier(27, 7, 26, 14, 24, 20, 20, 25);
                hood.AddBezier(20, 25, 17, 28, 12, 30, 7, 30);
                hood.AddBezier(7, 30, 2, 31, -5, 30, -10, 29);
                hood.AddBezier(-10, 29, -13, 28, -15, 27, -17, 25);
                hood.CloseFigure();
                var hs = g.Save();
                g.SetClip(hood, CombineMode.Intersect);
                g.SetClip(inner, CombineMode.Exclude);
                GradFill(g, hood, RedHi, RedDeep, 80f, alpha);
                using (var rib = new Pen(A(RedDeep, alpha * .44f), 1.15f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    for (int i = 0; i < 9; i++)
                    {
                        float u = (i - 4) / 4f;
                        float x = u * 23f, xt = u * 10f + 1.5f;
                        g.DrawBezier(rib, xt, -51, x * .94f + u * 2.5f, -20, x, 0, x * .86f, 23);
                    }
                }
                using (var band = new GraphicsPath())
                {
                    band.AddBezier(-31, 17, -19, 23, 19, 23, 31, 17);
                    band.AddLine(31, 17, 31, 40);
                    band.AddLine(31, 40, -31, 40);
                    band.AddLine(-31, 40, -31, 17);
                    band.CloseFigure();
                    GradFill(g, band, Red, Color.FromArgb(138, 25, 35), 90f, alpha);
                    using (var rib = new Pen(A(RedDeep, alpha * .60f), 1.05f))
                    {
                        for (int i = 0; i < 13; i++)
                        {
                            float x = -24 + i * 4.0f;
                            g.DrawBezier(rib, x * .95f, 18.8f, x, 21, x, 25, x * .9f, 33);
                        }
                    }
                    using (var seam = new Pen(A(RedDeep, alpha * .82f), 1.25f))
                        g.DrawBezier(seam, -26, 18.3f, -16, 23.2f, 16, 23.2f, 26, 18.3f);
                }
                using (var hi = new Pen(A(Color.FromArgb(255, 200, 190), alpha * .56f), 2.1f) { StartCap = LineCap.Round })
                    g.DrawBezier(hi, -19, 13, -25, -8, -21, -32, -9, -47);
                using (var sh = new SolidBrush(Color.FromArgb((int)(30 * alpha), 70, 14, 22)))
                {
                    g.FillEllipse(sh, -33, -20, 10, 45);
                    g.FillEllipse(sh, 17, -22, 13, 47);
                }
                using (var pen = OutPen(2.1f, alpha)) g.DrawPath(pen, hood);
                g.Restore(hs);
            }

            var rs = g.Save();
            g.SetClip(outer, CombineMode.Intersect);
            g.SetClip(inner, CombineMode.Exclude);
            GradFill(g, outer, Color.FromArgb(255, 253, 247), Color.FromArgb(232, 219, 201), 90f, alpha);
            for (int i = 0; i < 28; i++)
            {
                double a = i * Math.PI * 2.0 / 28.0;
                float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
                using (var pen = new Pen(A(CreamShade, alpha * (i % 2 == 0 ? .95f : .72f)), i % 2 == 0 ? 1.3f : .95f))
                    g.DrawLine(pen, ux * 12.0f, 2.5f + uy * 11.6f, ux * 17.9f, 2.5f + uy * 17.5f);
                if (i % 2 == 1)
                    using (var hiPen = new Pen(A(Color.White, alpha * .80f), .95f))
                        g.DrawLine(hiPen, ux * 12.0f + 2.0f, 2.5f + uy * 11.6f, ux * 17.9f + 2.0f, 2.5f + uy * 17.5f);
            }
            for (int i = 0; i < 20; i++)
            {
                double a = i * Math.PI * 2.0 / 20.0 + .07;
                float bx = (float)Math.Cos(a) * 17.0f, by = 2.5f + (float)Math.Sin(a) * 16.6f;
                float rr = 2.25f + .4f * (float)Math.Sin(i * 2.1);
                using (var br = new SolidBrush(A(i % 3 == 0 ? Color.FromArgb(255, 252, 245) : Color.FromArgb(242, 231, 215), alpha)))
                    g.FillEllipse(br, bx - rr, by - rr, rr * 2, rr * 2);
            }
            using (var hp = new Pen(A(Color.White, alpha * .9f), 1.9f))
                g.DrawEllipse(hp, -14.8f, 2.5f - 14.6f, 29.6f, 29.2f);
            using (var pen = OutPen(2.1f, alpha)) g.DrawPath(pen, outer);
            g.Restore(rs);
            using (var pen = OutPen(1.55f, alpha)) g.DrawPath(pen, inner);
            using (var sh = new Pen(Color.FromArgb((int)(70 * alpha), 44, 28, 22), 2.4f))
                g.DrawArc(sh, -11.6f, 2.5f - 10.7f, 23.2f, 21.4f, 24f, 112f);

            using (var cuff = new GraphicsPath())
            {
                cuff.AddEllipse(-1, -55.5f, 9, 7);
                GradFill(g, cuff, Red, RedDeep, 90f, alpha);
                using (var pen = OutPen(1.5f, alpha)) g.DrawPath(pen, cuff);
            }
            DrawPom(g, 3.5f, -56.5f, 6.2f, Cream, CreamShade, alpha, 1.8f);
        }

        g.Restore(st);
    }

    public static void DrawTieIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        float s = Math.Min(r.Width / 84f, r.Height / 80f);
        if (s <= .01f) return;
        var st = g.Save();
        g.TranslateTransform(r.X + r.Width * .5f, r.Y + r.Height * .48f);
        g.ScaleTransform(s, s);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Argyle inner band, peeking above the corduroy collar.
        using (var creamPen = new Pen(A(Cream, alpha), 7.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        using (var edge = new Pen(A(Outline, alpha * .95f), 9.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawBezier(edge, -27, -15, -20, -30, 20, -30, 27, -15);
            g.DrawBezier(creamPen, -27, -15, -20, -30, 20, -30, 27, -15);
            PointF a = new PointF(-27, -15), b = new PointF(-20, -30), c = new PointF(20, -30), d = new PointF(27, -15);
            for (int i = 0; i < 6; i++)
            {
                PointF p = Bez(a, b, c, d, .13f + i * .148f);
                Color col = i % 2 == 0 ? Red : Green;
                using (var br = new SolidBrush(A(col, alpha)))
                    g.FillPolygon(br, new[]
                    {
                        new PointF(p.X, p.Y - 3.1f), new PointF(p.X + 2.3f, p.Y),
                        new PointF(p.X, p.Y + 3.1f), new PointF(p.X - 2.3f, p.Y)
                    });
            }
            using (var gold = new Pen(A(Gold, alpha * .92f), .8f))
                g.DrawBezier(gold, -27, -13.3f, -20, -28.3f, 20, -28.3f, 27, -13.3f);
        }

        // Corduroy collar band.
        using (var edge = new Pen(A(Outline, alpha), 15.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        using (var body = new Pen(A(Corduroy, alpha), 12.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        {
            g.DrawBezier(edge, -34, -6, -27, -25, 27, -25, 34, -6);
            g.DrawBezier(body, -34, -6, -27, -25, 27, -25, 34, -6);
            PointF a = new PointF(-34, -6), b = new PointF(-27, -25), c = new PointF(27, -25), d = new PointF(34, -6);
            for (int i = 1; i < 28; i++)
            {
                float t = i / 28f;
                PointF p = Bez(a, b, c, d, t);
                PointF p0 = Bez(a, b, c, d, t - .004f), p1 = Bez(a, b, c, d, t + .004f);
                float tx = p1.X - p0.X, ty = p1.Y - p0.Y;
                float len = (float)Math.Sqrt(tx * tx + ty * ty);
                if (len < .001f) len = 1f;
                float nx = -ty / len, ny = tx / len;
                using (var rib = new Pen(A(CorduroyDeep, alpha * .60f), .95f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(rib, p.X - nx * 5.0f, p.Y - ny * 5.0f, p.X + nx * 5.0f, p.Y + ny * 5.0f);
                if (i % 2 == 0)
                    using (var hi = new Pen(A(CorduroyHi, alpha * .36f), .65f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawLine(hi, p.X - nx * 4.5f + 1.4f, p.Y - ny * 4.5f, p.X + nx * 4.5f + 1.4f, p.Y + ny * 4.5f);
            }
            // Red ric-rac along the lower edge of the collar band.
            PointF[] baseEdge = new PointF[19];
            for (int i = 0; i < baseEdge.Length; i++)
            {
                PointF p = Bez(a, b, c, d, .04f + i * .92f / (baseEdge.Length - 1));
                baseEdge[i] = new PointF(p.X, p.Y + 4.4f);
            }
            DrawWave(g, baseEdge, .7f, 8.5f, .2f, 1.7f, Red, RedHi, alpha);
            using (var hi = new Pen(A(Color.FromArgb(255, 224, 224), alpha * .28f), 1.15f) { StartCap = LineCap.Round })
                g.DrawBezier(hi, -28, -12, -21, -27, 21, -27, 28, -12);
        }

        // Argyle blade.
        using (var blade = new GraphicsPath())
        {
            blade.AddBezier(-4.8f, 4.0f, -6.8f, 12, -10.4f, 20, -11.2f, 25.5f);
            blade.AddBezier(-11.2f, 25.5f, -11.0f, 32, -5.0f, 38, 0, 41.0f);
            blade.AddBezier(0, 41.0f, 5.0f, 38, 11.0f, 32, 11.2f, 25.5f);
            blade.AddBezier(11.2f, 25.5f, 10.4f, 20, 6.8f, 12, 4.8f, 4.0f);
            blade.CloseFigure();
            GradFill(g, blade, Cream, Color.FromArgb(230, 219, 199), 90f, alpha);
            var bs = g.Save();
            g.SetClip(blade, CombineMode.Intersect);
            DrawArgyle(g, new RectangleF(-14, 3, 28, 40), 5.3f, 6.0f, .8f, 2.2f, alpha);
            using (var fold = new Pen(A(Color.FromArgb(150, 112, 88), alpha * .56f), 1.2f) { StartCap = LineCap.Round })
                g.DrawBezier(fold, 1.5f, 8, 3.8f, 18, 2.2f, 30, 0, 39);
            using (var hi = new Pen(A(Color.White, alpha * .5f), 1.4f) { StartCap = LineCap.Round })
                g.DrawBezier(hi, -4.0f, 7, -7.6f, 16, -9.0f, 24, -8.3f, 30);
            g.Restore(bs);
            using (var pen = OutPen(2.1f, alpha)) g.DrawPath(pen, blade);
        }

        // Green pointed cape wings with red ric-rac and pom-poms.
        for (int sign = -1; sign <= 1; sign += 2)
        {
            var ws = g.Save();
            g.ScaleTransform(sign, 1f);
            using (var wing = new GraphicsPath())
            {
                wing.AddBezier(3.0f, 2.5f, 9, -1.0f, 24, -1.2f, 33.0f, 1.5f);
                wing.AddBezier(33.0f, 1.5f, 36.2f, 4.2f, 38.0f, 9.2f, 35.7f, 13.6f);
                wing.AddBezier(35.7f, 13.6f, 30.0f, 12.2f, 23.0f, 8.6f, 15.0f, 6.8f);
                wing.AddBezier(15.0f, 6.8f, 9.5f, 5.4f, 5.2f, 4.3f, 3.0f, 2.5f);
                wing.CloseFigure();
                GradFill(g, wing, CorduroyHi, CorduroyDeep, 84f, alpha);
                var cs = g.Save();
                g.SetClip(wing, CombineMode.Intersect);
                for (int i = 0; i < 12; i++)
                {
                    float x = 4.5f + i * 2.8f;
                    using (var rib = new Pen(A(CorduroyDeep, alpha * .60f), .95f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawBezier(rib, x * .86f, 1.0f, x * .94f, 4.0f, x, 7.5f, x * 1.06f, 12.8f);
                    if (i % 2 == 0)
                        using (var hi = new Pen(A(CorduroyHi, alpha * .36f), .68f) { StartCap = LineCap.Round })
                            g.DrawBezier(hi, x * .86f + .7f, 1.0f, x * .94f + .7f, 4.0f, x + .7f, 7.5f, x * 1.06f + .7f, 12.8f);
                }
                PointF[] edge = Combine(
                    ArcSamples(new PointF(34.8f, 2.3f), new PointF(37.5f, 6.9f), new PointF(38.3f, 11.7f), new PointF(35.8f, 14.1f), 10),
                    ArcSamples(new PointF(35.8f, 14.1f), new PointF(28.8f, 12.7f), new PointF(18.6f, 7.8f), new PointF(5.0f, 4.8f), 14));
                DrawWave(g, edge, 1.05f, 5.2f, .3f, 2.0f, Red, RedHi, alpha);
                using (var hi = new Pen(A(Color.White, alpha * .32f), 1.2f) { StartCap = LineCap.Round })
                    g.DrawBezier(hi, 6.0f, 1.0f, 14.0f, -.2f, 26.0f, -.1f, 32.1f, 1.6f);
                g.Restore(cs);
                using (var pen = OutPen(2.0f, alpha)) g.DrawPath(pen, wing);
            }
            g.Restore(ws);
        }
        DrawPom(g, -36.9f, 14.1f, 4.3f, RedHi, Berry, alpha, 1.8f);
        DrawPom(g, 36.9f, 14.1f, 4.3f, RedHi, Berry, alpha, 1.8f);

        // Argyle knot.
        using (var knot = new GraphicsPath())
        {
            knot.AddBezier(-6.8f, 1.8f, -4.0f, .4f, 4.0f, .4f, 6.8f, 1.8f);
            knot.AddBezier(6.8f, 1.8f, 8.8f, 4.5f, 8.6f, 8.5f, 6.5f, 11.2f);
            knot.AddBezier(6.5f, 11.2f, 2.7f, 12.4f, -2.7f, 12.4f, -6.5f, 11.2f);
            knot.AddBezier(-6.5f, 11.2f, -8.6f, 8.5f, -8.8f, 4.5f, -6.8f, 1.8f);
            knot.CloseFigure();
            GradFill(g, knot, Cream, CreamShade, 90f, alpha);
            var ks = g.Save();
            g.SetClip(knot, CombineMode.Intersect);
            DrawArgyle(g, new RectangleF(-10, 0, 20, 13), 4.4f, 4.4f, -.8f, -.7f, alpha);
            using (var hi = new Pen(A(Color.White, alpha * .58f), 1.5f) { StartCap = LineCap.Round })
                g.DrawBezier(hi, -5.2f, 3.2f, -2.2f, 2.0f, 2.6f, 1.9f, 5.2f, 3.2f);
            g.Restore(ks);
            using (var pen = OutPen(2.1f, alpha)) g.DrawPath(pen, knot);
        }

        g.Restore(st);
    }

    public static void DrawScarfIcon(Graphics g, RectangleF r, float alpha = 1f)
    {
        float s = Math.Min(r.Width / 74f, r.Height / 86f);
        if (s <= .01f) return;
        var st = g.Save();
        g.TranslateTransform(r.X + r.Width * .5f - 2.0f * s, r.Y + r.Height * .5f - 6.0f * s);
        g.ScaleTransform(s, s);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Knitted neck loop with a dark inner opening.
        using (var outer = Blob(0, -10, 29f, 18f))
        using (var inner = Blob(0, -13, 16.5f, 8.0f))
        {
            GradFill(g, outer, ScarfRed, ScarfDeep, 90f, alpha);
            // Ribbed wool around the loop.
            for (int i = 0; i < 26; i++)
            {
                double a = i * Math.PI * 2.0 / 26.0;
                float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
                float ix = ux * 16.3f, iy = -13 + uy * 7.8f;
                float ox = ux * 28.6f, oy = -10 + uy * 17.6f;
                using (var rib = new Pen(A(ScarfDeep, alpha * (i % 2 == 0 ? .68f : .45f)), i % 2 == 0 ? 1.5f : 1.0f))
                    g.DrawLine(rib, ix, iy, ox, oy);
                if (i % 3 == 0)
                    using (var hi = new Pen(A(ScarfHi, alpha * .34f), .9f))
                        g.DrawLine(hi, ix + 1.2f, iy, ox + 1.2f, oy);
            }
            GradFill(g, inner, Color.FromArgb(67, 11, 20), Color.FromArgb(40, 7, 12), 90f, alpha);
            using (var pen = OutPen(1.9f, alpha)) g.DrawPath(pen, outer);
            using (var pen = OutPen(1.45f, alpha)) g.DrawPath(pen, inner);
        }

        // Thick front roll of the cowl.
        using (var edge = new Pen(A(Outline, alpha), 14.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        using (var roll = new Pen(A(ScarfRed, alpha), 11.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        {
            g.DrawBezier(edge, -30, -4, -25, 8, -10, 12, 0, 12);
            g.DrawBezier(edge, 0, 12, 10, 12, 25, 8, 30, -4);
            g.DrawBezier(roll, -30, -4, -25, 8, -10, 12, 0, 12);
            g.DrawBezier(roll, 0, 12, 10, 12, 25, 8, 30, -4);
            using (var shade = new Pen(A(ScarfDeep, alpha * .58f), 2.8f) { StartCap = LineCap.Round })
            {
                g.DrawBezier(shade, -26, 2, -20, 10, -8, 14.5f, 0, 14.5f);
                g.DrawBezier(shade, 0, 14.5f, 8, 14.5f, 20, 10, 26, 2);
            }
            using (var hi = new Pen(A(ScarfHi, alpha * .56f), 2.0f) { StartCap = LineCap.Round })
            {
                g.DrawBezier(hi, -26, -7, -21, 3, -9, 7.2f, 0, 7.2f);
                g.DrawBezier(hi, 0, 7.2f, 9, 7.2f, 21, 3, 26, -7);
            }
            // Chunky ribs across the front roll.
            for (int i = 0; i < 15; i++)
            {
                double a = Math.PI * (i / 14.0);
                float x = (float)Math.Cos(a) * 25.2f;
                float y = 4.5f + (float)Math.Sin(a) * 7.2f;
                using (var rib = new Pen(A(ScarfDeep, alpha * .62f), 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(rib, x, y - 4.7f, x, y + 4.7f);
                if (i % 2 == 0)
                    using (var hi = new Pen(A(ScarfHi, alpha * .35f), .8f) { StartCap = LineCap.Round })
                        g.DrawLine(hi, x + 1.5f, y - 4.3f, x + 1.5f, y + 4.3f);
            }
        }

        // Square-ended ribbed tail.
        using (var tail = new GraphicsPath())
        {
            tail.AddBezier(-2.0f, 7.0f, -5.2f, 15, -7.0f, 26, -7.6f, 38.0f);
            tail.AddBezier(-7.6f, 38.0f, -3.0f, 40.5f, 5.5f, 41.0f, 11.6f, 39.4f);
            tail.AddBezier(11.6f, 39.4f, 12.6f, 29, 10.5f, 17, 6.2f, 7.0f);
            tail.CloseFigure();
            GradFill(g, tail, ScarfHi, ScarfDeep, 95f, alpha);
            var ts = g.Save();
            g.SetClip(tail, CombineMode.Intersect);
            for (int i = 0; i < 6; i++)
            {
                float u = i / 5f;
                float xt = -.2f + u * 6.0f, xb = -4.8f + u * 15.0f;
                using (var rib = new Pen(A(ScarfDeep, alpha * .70f), 1.55f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawBezier(rib, xt, 9.0f, xt - .6f, 17, xb - .6f, 29, xb, 40.0f);
                if (i < 5)
                    using (var hi = new Pen(A(ScarfHi, alpha * .38f), .85f) { StartCap = LineCap.Round })
                        g.DrawBezier(hi, xt + .9f, 10.0f, xt + .2f, 17.5f, xb + .1f, 29.3f, xb + .8f, 39.2f);
            }
            using (var hem = new Pen(A(ScarfDeep, alpha * .88f), 1.7f))
                g.DrawBezier(hem, -6.8f, 36.7f, -2.2f, 38.8f, 5.8f, 39.2f, 11.0f, 38.0f);
            using (var hemHi = new Pen(A(ScarfHi, alpha * .50f), .95f))
                g.DrawBezier(hemHi, -6.0f, 35.6f, -1.7f, 37.6f, 5.4f, 38.0f, 10.1f, 36.8f);
            g.Restore(ts);
            using (var pen = OutPen(2.0f, alpha)) g.DrawPath(pen, tail);
        }

        // Large matching pom-pom attached at the knot's left side.
        using (var cord = new Pen(A(ScarfDeep, alpha * .96f), 2.3f) { StartCap = LineCap.Round })
            g.DrawBezier(cord, -7.2f, 10.5f, -9.8f, 12.0f, -11.5f, 13.4f, -12.4f, 14.8f);
        DrawPom(g, -14.2f, 14.6f, 8.1f, ScarfHi, ScarfDeep, alpha, 1.9f);

        // Wrapped knot over the loop and tail root.
        using (var knot = new GraphicsPath())
        {
            knot.AddBezier(-8.2f, 3.2f, -3.6f, 1.6f, 5.2f, 2.0f, 9.2f, 4.2f);
            knot.AddBezier(9.2f, 4.2f, 11.0f, 6.0f, 10.6f, 9.8f, 8.4f, 11.8f);
            knot.AddBezier(8.4f, 11.8f, 3.2f, 13.0f, -4.0f, 12.4f, -7.8f, 10.8f);
            knot.AddBezier(-7.8f, 10.8f, -9.4f, 8.2f, -9.4f, 5.2f, -8.2f, 3.2f);
            knot.CloseFigure();
            GradFill(g, knot, ScarfRed, ScarfDeep, 95f, alpha);
            var ks = g.Save();
            g.SetClip(knot, CombineMode.Intersect);
            for (int i = 0; i < 6; i++)
            {
                float u = (i - .5f) / 5.5f;
                float xt = -1.4f + u * 9.0f, xb = -6.0f + u * 14.0f;
                using (var rib = new Pen(A(ScarfDeep, alpha * .72f), 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawBezier(rib, xt, 1.5f, xt + .6f, 5.0f, xt + .5f, 8.4f, xb, 13.0f);
                if (i < 5)
                    using (var hi = new Pen(A(ScarfHi, alpha * .42f), .85f) { StartCap = LineCap.Round })
                        g.DrawBezier(hi, xt + .9f, 1.7f, xt + 1.5f, 5.0f, xt + 1.4f, 8.4f, xb + .9f, 12.6f);
            }
            using (var hi = new Pen(A(ScarfHi, alpha * .65f), 1.7f) { StartCap = LineCap.Round })
                g.DrawBezier(hi, -6.8f, 4.2f, -2.0f, 3.0f, 3.6f, 3.2f, 7.4f, 4.8f);
            g.Restore(ks);
            using (var pen = OutPen(2.05f, alpha)) g.DrawPath(pen, knot);
        }

        g.Restore(st);
    }
}
