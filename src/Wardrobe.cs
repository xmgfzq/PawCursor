using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Huang Wuyi's Christmas wardrobe, drawn as billboard overlays anchored to the
// 3D-projected head / neck. Only coat 14 (Huang Wuyi) wears these; tie + scarf
// are mutually exclusive while the Santa hat is independent.
internal sealed partial class Cat
{
    void DrawWardrobe(Graphics g)
    {
        if (coat != HuangWuyi) return;
        if (p.hat) DrawSantaHat(g);
        if (p.accessory == 1) DrawTieSet(g);
        else if (p.accessory == 2) DrawScarf(g);
    }

    static Pen WPen(Color c, float width)
    {
        return new Pen(c, width) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
    }

    static void WFill(Graphics g, GraphicsPath path, Color top, Color bottom, float angle)
    {
        RectangleF b = path.GetBounds();
        if (b.Width < 1f) b.Width = 2f;
        if (b.Height < 1f) b.Height = 2f;
        using (var br = new LinearGradientBrush(b, top, bottom, angle)) g.FillPath(br, path);
    }

    static void WOutline(Graphics g, GraphicsPath path, float width)
    {
        using (var pen = WPen(WardrobeArt.A(WardrobeArt.Outline, 0.96f), width)) g.DrawPath(pen, path);
    }

    static void WPom(Graphics g, float cx, float cy, float r)
    {
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(cx - r, cy - r, r * 2, r * 2);
            WFill(g, path, WardrobeArt.Cream, WardrobeArt.CreamShade, 90f);
            WOutline(g, path, 1.25f);
        }
        for (int i = 0; i < 5; i++)
        {
            double a = -Math.PI * .88 + i * (Math.PI * 1.76 / 4.0);
            float x = cx + (float)(Math.Cos(a) * r * .82), y = cy + (float)(Math.Sin(a) * r * .82);
            float rr = r * .34f;
            using (var br = new SolidBrush(WardrobeArt.Cream)) g.FillEllipse(br, x - rr, y - rr, rr * 2, rr * 2);
        }
        using (var hi = WPen(WardrobeArt.A(Color.White, .8f), Math.Max(.55f, r * .15f)))
            g.DrawArc(hi, cx - r * .56f, cy - r * .62f, r * 1.12f, r * 1.12f, 195f, 88f);
    }

    void WHolly(Graphics g, float cx, float cy, float s)
    {
        using (var leaf = new GraphicsPath())
        {
            leaf.AddBezier(cx - 1.4f * s, cy + 1.1f * s, cx - 7.5f * s, cy - 1.4f * s, cx - 7f * s, cy - 5.7f * s, cx - .9f * s, cy - 3f * s);
            leaf.AddBezier(cx - .9f * s, cy - 3f * s, cx + 3.3f * s, cy - 6.1f * s, cx + 5.2f * s, cy - 2.8f * s, cx + 1.4f * s, cy - .2f * s);
            leaf.CloseFigure();
            WFill(g, leaf, WardrobeArt.GreenHi, WardrobeArt.GreenDeep, 60f);
            WOutline(g, leaf, 1.05f);
        }
        using (var leaf = new GraphicsPath())
        {
            leaf.AddBezier(cx + .8f * s, cy + 1.3f * s, cx + 6.6f * s, cy + .5f * s, cx + 7.7f * s, cy - 4f * s, cx + 2.1f * s, cy - 3f * s);
            leaf.AddBezier(cx + 2.1f * s, cy - 3f * s, cx - 1.7f * s, cy - 5.8f * s, cx - 4f * s, cy - 1.9f * s, cx - .4f * s, cy + .1f * s);
            leaf.CloseFigure();
            WFill(g, leaf, WardrobeArt.Green, WardrobeArt.GreenDeep, 100f);
            WOutline(g, leaf, 1.05f);
        }
        for (int i = 0; i < 2; i++)
        {
            float bx = cx + (i == 0 ? 3.3f : -1.1f) * s, by = cy + (i == 0 ? 2.0f : 2.2f) * s, br = (i == 0 ? 2.5f : 2.1f) * s;
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(bx - br, by - br, br * 2, br * 2);
                WFill(g, path, WardrobeArt.RedHi, WardrobeArt.Berry, 90f);
                WOutline(g, path, 1f);
            }
        }
    }

    // ------------------------------------------------------------ Santa hat
    void DrawSantaHat(Graphics g)
    {
        double hs = headSize;
        V anchor = head + face.Project(0, 11.8 * hs, 0.8 * hs);
        float tilt = (float)(Math.Atan2(face.up.x, -face.up.y) * 57.2958);
        tilt = Math.Max(-26f, Math.Min(26f, tilt));
        float hscale = (float)(0.68 * Math.Max(.86, hs));
        var st = g.Save();
        g.TranslateTransform((float)anchor.x, (float)anchor.y);
        g.RotateTransform(tilt);
        g.ScaleTransform(hscale, hscale);

        // Soft contact shade on the forehead under the brim.
        using (var shade = new SolidBrush(Color.FromArgb(34, 50, 34, 28)))
            g.FillEllipse(shade, -19, 4, 38, 9);

        // Floppy red cone.
        var cone = new GraphicsPath();
        cone.AddBezier(-19, 1, -22, -10, -13, -24, -8, -32);
        cone.AddBezier(-8, -32, 2, -29, 14, -13, 21, 1);
        cone.CloseFigure();
        WFill(g, cone, WardrobeArt.RedHi, WardrobeArt.RedDeep, 75f);
        WOutline(g, cone, 1.55f);
        using (var fold = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .78f), 1.35f))
        {
            g.DrawBezier(fold, -2, -26, -8, -14, -8, -5, -5, 3);
            g.DrawBezier(fold, 7, -14, 10, -7, 11, 0, 10, 3);
        }
        using (var hi = WPen(WardrobeArt.A(Color.FromArgb(255, 192, 184), .62f), 1.7f))
            g.DrawBezier(hi, -13, -3, -14, -12, -10, -21, -7, -26);
        using (var knit = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .46f), .85f))
        {
            for (int i = 0; i < 4; i++) g.DrawArc(knit, -15 + i * 4.4f, -7 + i * 2f, 4.8f, 6.4f, 205, 120);
            for (int i = 0; i < 3; i++) g.DrawArc(knit, 3 + i * 3.7f, -7 + i * 2.3f, 4f, 5.6f, 210, 105);
        }

        // White fluffy brim.
        var brim = new GraphicsPath();
        brim.AddBezier(-30, 3, -32, -3, -20, -6, -10, -4);
        brim.AddBezier(-10, -4, 1, -8, 15, -6, 21, -2);
        brim.AddBezier(21, -2, 31, -2, 32, 7, 22, 10);
        brim.AddBezier(22, 10, 14, 14, 6, 10, 1, 11);
        brim.AddBezier(1, 11, -9, 15, -18, 10, -23, 10);
        brim.AddBezier(-23, 10, -28, 9, -30, 7, -30, 3);
        brim.CloseFigure();
        WFill(g, brim, WardrobeArt.Cream, WardrobeArt.CreamShade, 90f);
        WOutline(g, brim, 1.55f);
        using (var rib = WPen(WardrobeArt.A(WardrobeArt.CreamShade, .92f), .95f))
        {
            for (int i = 0; i < 9; i++)
            {
                float x = -22 + i * 5.6f;
                g.DrawLine(rib, x, -1.6f + Math.Abs(x) * .05f, x - 1.1f, 9.2f - Math.Abs(x) * .045f);
            }
        }
        using (var hi = WPen(WardrobeArt.A(Color.White, .88f), 1.35f))
            g.DrawBezier(hi, -20, 1.2f, -10, -1.2f, 3, -1.4f, 16, 1.1f);

        WPom(g, -9, -34, 6.2f);
        WHolly(g, 17, 2.5f, 1.25f);

        g.Restore(st);
    }

    // ---------------------------------------------------- argyle tie + cape
    void DrawTieSet(Graphics g)
    {
        double facing = body.nose.z;
        if (facing < -0.10 || p.tuck > .45 || Math.Abs(p.roll) > 1.05) return;
        V nb = V.Mix(chest, head, .36) + body.Project(0, -2.5, 9.0);
        float tilt = (float)(Math.Atan2(face.up.x, -face.up.y) * 57.2958);
        tilt = Math.Max(-22f, Math.Min(22f, tilt * .55f)) + (float)(Math.Sin(beat * 1.25) * 1.1);
        float sx = (float)Math.Max(.68, Math.Min(1.0, .68 + .32 * Math.Max(0, facing)));
        var st = g.Save();
        g.TranslateTransform((float)nb.x, (float)nb.y);
        g.RotateTransform(tilt);
        g.ScaleTransform(sx * .62f, .62f);

        // Soft shade where the collar meets the chest.
        using (var shade = new SolidBrush(Color.FromArgb(38, 48, 32, 26)))
            g.FillEllipse(shade, -23, -3, 46, 13);

        // Red ribbed inner collar.
        var collar = new GraphicsPath();
        collar.AddBezier(-19, -7, -10, -12, 10, -12, 19, -7);
        collar.AddLine(19, -7, 18, 1);
        collar.AddBezier(18, 1, 9, -3, -9, -3, -18, 1);
        collar.CloseFigure();
        WFill(g, collar, WardrobeArt.RedHi, WardrobeArt.RedDeep, 90f);
        WOutline(g, collar, 1.35f);
        using (var rib = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .58f), .85f))
        {
            for (int i = 0; i < 8; i++) g.DrawLine(rib, -15 + i * 4.3f, -8.6f + Math.Abs(i - 3.5f) * .7f, -15 + i * 4.3f, -.2f);
        }

        // Green ruffled cape / shoulder piece.
        var cape = new GraphicsPath();
        cape.AddBezier(-27, -5, -16, -11, 16, -11, 27, -5);
        cape.AddBezier(27, -5, 33, 1, 29, 9, 22, 9);
        cape.AddBezier(22, 9, 15, 14, 8, 9, 2, 11);
        cape.AddBezier(2, 11, -6, 15, -13, 10, -20, 11);
        cape.AddBezier(-20, 11, -28, 12, -33, 4, -27, -5);
        cape.CloseFigure();
        WFill(g, cape, WardrobeArt.GreenHi, WardrobeArt.GreenDeep, 80f);
        WOutline(g, cape, 1.5f);
        using (var rib = WPen(WardrobeArt.A(WardrobeArt.GreenDeep, .5f), .9f))
        {
            for (int i = 0; i < 10; i++)
            {
                float x = -21 + i * 4.6f;
                g.DrawLine(rib, x, -7 + Math.Abs(i - 4.5f) * .55f, x - 1.0f, 8 - Math.Abs(i - 4.5f) * .3f);
            }
        }
        using (var scallop = WPen(WardrobeArt.A(WardrobeArt.Red, .98f), 2.5f))
        {
            g.DrawBezier(scallop, -27, -5, -33, 4, -26, 11, -20, 11);
            g.DrawBezier(scallop, -20, 11, -12, 8, -7, 15, 2, 11);
            g.DrawBezier(scallop, 2, 11, 9, 8, 16, 14, 22, 9);
            g.DrawBezier(scallop, 22, 9, 30, 8, 33, 1, 27, -5);
        }
        using (var sheen = WPen(WardrobeArt.A(Color.White, .38f), 1.25f))
            g.DrawBezier(sheen, -20, -5.5f, -10, -9, 7, -9.6f, 20, -5.6f);

        // Little red pom-poms at the cape ends.
        WPom(g, -29, 7.5f, 4.8f);
        WPom(g, 29, 6.5f, 4.8f);

        // Argyle blade.
        var blade = new GraphicsPath();
        blade.AddLine(-5.6f, 7, 5.6f, 7);
        blade.AddLine(5.6f, 7, 9.4f, 28);
        blade.AddLine(9.4f, 28, 0, 46);
        blade.AddLine(0, 46, -9.4f, 28);
        blade.AddLine(-9.4f, 28, -5.6f, 7);
        blade.CloseFigure();
        WFill(g, blade, Color.FromArgb(255, 252, 244), Color.FromArgb(231, 220, 201), 90f);
        var bs = g.Save();
        g.SetClip(blade, CombineMode.Intersect);
        float D = 12.2f;
        for (int iy = -1; iy <= 4; iy++)
        {
            for (int ix = -2; ix <= 2; ix++)
            {
                float cx = ix * D + (iy % 2 == 0 ? 0 : D * .5f), cy = 8 + iy * D * .72f;
                int kind = ((ix + iy) % 3 + 3) % 3;
                Color col = kind == 0 ? WardrobeArt.Green : kind == 1 ? WardrobeArt.Red : Color.FromArgb(252, 247, 236);
                using (var d = new GraphicsPath())
                {
                    d.AddPolygon(new[] { new PointF(cx, cy - D * .62f), new PointF(cx + D * .62f, cy), new PointF(cx, cy + D * .62f), new PointF(cx - D * .62f, cy) });
                    using (var br = new SolidBrush(col)) g.FillPath(br, d);
                }
            }
        }
        using (var gold = WPen(WardrobeArt.A(WardrobeArt.Gold, .92f), .85f))
        {
            for (int k = -6; k <= 6; k++)
            {
                g.DrawLine(gold, -15, 5 + k * 7.5f, 15, 5 + k * 7.5f + 24);
                g.DrawLine(gold, 15, 5 + k * 7.5f, -15, 5 + k * 7.5f + 24);
            }
        }
        g.Restore(bs);
        WOutline(g, blade, 1.5f);
        using (var fold = WPen(WardrobeArt.A(Color.FromArgb(150, 118, 90), .66f), 1f))
            g.DrawBezier(fold, 2.4f, 10, 4.2f, 21, 2.3f, 35, 0, 44);
        using (var edge = WPen(WardrobeArt.A(Color.White, .5f), 1.05f))
            g.DrawLine(edge, -4.7f, 9.5f, -8, 27);

        // Knot.
        var knot = new GraphicsPath();
        knot.AddBezier(-8, 1, -6.5f, -5.5f, 7, -6.2f, 8.6f, 0.5f);
        knot.AddLine(8.6f, 0.5f, 6.5f, 8);
        knot.AddLine(6.5f, 8, -5.8f, 8.5f);
        knot.AddLine(-5.8f, 8.5f, -8, 1);
        knot.CloseFigure();
        WFill(g, knot, WardrobeArt.Cream, WardrobeArt.CreamShade, 90f);
        var ks = g.Save();
        g.SetClip(knot, CombineMode.Intersect);
        using (var gd = new SolidBrush(WardrobeArt.Green)) g.FillPolygon(gd, new[] { new PointF(-10, 0), new PointF(-2, -7), new PointF(1.5f, 8), new PointF(-7, 9) });
        using (var rd = new SolidBrush(WardrobeArt.Red)) g.FillPolygon(rd, new[] { new PointF(0, -7), new PointF(10, 0), new PointF(7, 9), new PointF(-.5f, 3) });
        using (var gold = WPen(WardrobeArt.A(WardrobeArt.Gold, .9f), .85f)) { g.DrawLine(gold, -9, 1.5f, 9, -4); g.DrawLine(gold, -6, -5, 7.5f, 6.5f); }
        g.Restore(ks);
        WOutline(g, knot, 1.5f);
        using (var hi = WPen(WardrobeArt.A(Color.White, .5f), 1.15f))
            g.DrawBezier(hi, -5, -2.6f, -2, -4.2f, 2.5f, -4.4f, 5, -2.8f);

        WPom(g, 16.5f, 7.2f, 3.7f);
        g.Restore(st);
    }

    // ------------------------------------------------------------ red scarf
    void DrawScarf(Graphics g)
    {
        double facing = body.nose.z;
        V nb = V.Mix(chest, head, .34) + body.Project(0, -2.5, 8.5);
        float tilt = (float)(Math.Atan2(face.up.x, -face.up.y) * 57.2958);
        tilt = Math.Max(-20f, Math.Min(20f, tilt * .55f));
        var st = g.Save();
        g.TranslateTransform((float)nb.x, (float)nb.y);
        g.RotateTransform(tilt);
        g.ScaleTransform(.58f, .58f);

        double sway = Math.Sin(beat * 1.45) * 1.3f;
        bool showTail = facing > -0.15 && p.tuck <= .45 && Math.Abs(p.roll) < 1.05;

        if (showTail)
        {
            // Long chunky knit tail hanging in front.
            var tail = new GraphicsPath();
            tail.AddBezier(7, 4, (float)(13 + sway * .6), 15, (float)(17 + sway * 1.5), 31, (float)(16 + sway * 1.8), 41);
            tail.AddBezier((float)(16 + sway * 1.8), 41, (float)(23 + sway * 1.8), 44, (float)(20 + sway * 1.8), 51, (float)(12 + sway * 1.6), 48);
            tail.AddBezier((float)(12 + sway * 1.6), 48, 5, 37, 1.5f, 20, 0, 8);
            tail.CloseFigure();
            WFill(g, tail, WardrobeArt.RedHi, WardrobeArt.RedDeep, 95f);
            WOutline(g, tail, 1.55f);
            var ts = g.Save();
            g.SetClip(tail, CombineMode.Intersect);
            using (var rib = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .55f), 1.15f))
            {
                for (int i = 0; i < 8; i++)
                    g.DrawArc(rib, 1 + i * 1.45f, 12 + i * 4.4f, 15, 6.5f, 195, 150);
            }
            using (var hi = WPen(WardrobeArt.A(Color.FromArgb(255, 162, 164), .52f), 1.55f))
                g.DrawBezier(hi, 9, 13, (float)(13 + sway * .8), 23, (float)(15 + sway * 1.4), 34, (float)(15 + sway * 1.6), 43);
            g.Restore(ts);
            using (var fringe = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .96f), 1.7f))
            {
                for (int i = 0; i < 4; i++)
                    g.DrawBezier(fringe, 8 + i * 2.7f, (float)(45.5f + sway * 1.6f), 8 + i * 2.9f, 50, 7 + i * 3f, 52, 9 + i * 2.9f, 54.5f);
            }
            // Tiny cream snowflake tag.
            using (var tag = new GraphicsPath())
            {
                tag.AddEllipse(11.3f, 33.2f, 7.6f, 7.6f);
                using (var br = new SolidBrush(WardrobeArt.Cream)) g.FillPath(br, tag);
                using (var pen = WPen(WardrobeArt.A(WardrobeArt.Outline, .8f), 1f)) g.DrawPath(pen, tag);
            }
            using (var snow = WPen(WardrobeArt.A(WardrobeArt.GreenDeep, .95f), .95f))
            {
                g.DrawLine(snow, 15.1f, 34.4f, 15.1f, 39.7f);
                g.DrawLine(snow, 12.6f, 37.0f, 17.6f, 37.0f);
            }
        }

        // Thick rolled neck loop: outline, body, lower shade, highlight, knit ribs.
        Action<Pen, float, float> loop = delegate(Pen pen, float dy, float wobble)
        {
            g.DrawBezier(pen, -27, -5 + dy, -26, 8 + dy, -15, 14 + dy + wobble, -3, 11 + dy + wobble);
            g.DrawBezier(pen, -3, 11 + dy + wobble, 10, 17 + dy - wobble, 24, 11 + dy, 28, -4 + dy);
        };
        using (var outer = WPen(WardrobeArt.A(WardrobeArt.Outline, .96f), 16.5f)) loop(outer, 0, 1.2f);
        using (var bodyPen = WPen(WardrobeArt.Red, 13.4f)) loop(bodyPen, 0, 1.2f);
        using (var shade = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .7f), 3.7f)) loop(shade, 3.7f, 1.2f);
        using (var hi = WPen(WardrobeArt.A(WardrobeArt.RedHi, .82f), 2.8f)) loop(hi, -3.0f, 1.2f);
        using (var rib = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .56f), 1.05f))
        {
            for (int i = 0; i < 13; i++)
            {
                double u = i / 12.0;
                float x = -24 + (float)(u * 51);
                float yc = 8f - (float)(Math.Pow(Math.Abs(u - .52) * 2.0, 1.8) * 8.0);
                g.DrawLine(rib, x, yc - 4.2f, x + .9f, yc + 4.4f);
            }
        }
        using (var sheen = WPen(WardrobeArt.A(Color.White, .34f), 1.15f))
            g.DrawBezier(sheen, -21, 0.5f, -13, 7.2f, -3, 7.2f, 7, 9.4f);

        g.Restore(st);
    }
}
