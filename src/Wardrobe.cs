using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal struct Drape
{
    readonly V a, b, c, d;
    public Drape(V[] points)
    {
        a = points[1]; b = points[2]; c = points[3]; d = points[4];
    }

    public V Direction(double t, V fallback)
    {
        double u = t*3;
        V v = u < 1 ? V.Mix(a, b-a, u) :
            u < 2 ? V.Mix(b-a, c-b, u-1) : V.Mix(c-b, d-c, u-2);
        return v.Unit(fallback);
    }

    public V End { get { return d; } }
}

// Integrate once per simulation step, independently of preview repaints.
internal sealed partial class Kitten
{
    // Four moving masses describe the centreline. Keep a value snapshot in
    // Posture so multiple renders of one tick never advance or share state.
    readonly V[] strand = new V[5], strandVelocity = new V[5];
    V lastDrive;
    bool strandReady;

    void StepStrand(ref Posture p, double dt, V drive)
    {
        if (p.accessory == 0) { strandReady = false; return; }
        bool scarf = p.accessory == 2;
        if (!strandReady || p.accessory != pose.accessory)
        {
            for (int i = 1; i <= 4; i++)
            {
                strandVelocity[i] = new V();
                strand[i] = new V(scarf ? .26*i : 0, -i, .09*i);
            }
            lastDrive = drive;
            strandReady = true;
        }
        Axes frame = Axes.Camera.Turn(p.yaw, p.pitch, p.roll);
        V gravity = frame.Inverse(Axes.Camera.up)*(-1);
        V impulse = (drive-lastDrive) / dt;
        lastDrive = drive;
        V force = gravity*94 + new V(
            Ease.Bound(-3.7*drive.x - .16*impulse.x, -65, 65),
            Ease.Bound(-14*drive.y, -27, 27),
            Ease.Bound(10 + 13*drive.y + .28*impulse.y, -15, 48));
        int count = Math.Max(1, (int)Math.Ceiling(dt*90));
        double h = dt/count;
        double damping = Math.Exp(-(scarf ? 8.2 : 6.7)*h);
        // Store velocities in units/second to allow changing refresh rates.
        for (int sub = 0; sub < count; sub++)
        {
            V old1 = strand[1], old2 = strand[2], old3 = strand[3], old4 = strand[4];
            for (int i = 1; i <= 4; i++)
            {
                V rest = new V(scarf ? .29*i : 0, -i, .08*i);
                V bend = (rest-strand[i])*((scarf ? 44 : 34)/i);
                strand[i] += strandVelocity[i]*(damping*h) + (force + bend)*(h*h);
            }
            // Position constraints allow bending and twisting without stretching.
            for (int pass = 0; pass < 3; pass++)
            for (int i = 4; i >= 1; i--)
            {
                V link = strand[i]-strand[i-1];
                V correction = (link-link.Unit(new V(0,-1,0)))*(i==1 ? 1 : .5);
                strand[i] -= correction;
                if (i>1) strand[i-1] += correction;
                strand[i].z = Math.Max(-.1, strand[i].z);
            }
            strandVelocity[1] = (strand[1]-old1)/h;
            strandVelocity[2] = (strand[2]-old2)/h;
            strandVelocity[3] = (strand[3]-old3)/h;
            strandVelocity[4] = (strand[4]-old4)/h;
        }
        p.drape = new Drape(strand);
    }

    V clothSpeed;
    void StepCloth(ref Posture p, double dt, bool reset)
    {
        p.cloth = new V();
        p.drape = new Drape();
        if (reset || (!p.hat && p.accessory == 0) || (!pose.hat && pose.accessory == 0))
        {
            strandReady = false;
            clothSpeed = new V();
            return;
        }
        double turn = Ease.Delta(p.yaw - pose.yaw) / dt;
        double nod = (p.look.y - pose.look.y) / dt;
        double lean = (p.head.x - pose.head.x) / dt;
        double rise = (p.chest.y + p.offset.y - pose.chest.y - pose.offset.y) / dt;
        double tilt = Ease.Delta(p.look.z - pose.look.z + p.roll - pose.roll) / dt;
        double step = Ease.Ramp(path.speed, 10, 130) * Ease.Osc(stride - .1);
        V target = new V(
            Ease.Bound(.25 * lean + 2.1 * turn + 1.4 * tilt + 4 * step - 7 * p.chestTilt + p.head.x, -11, 11),
            Ease.Bound(.013 * rise + .22 * nod, -1.6, 1.6),
            Ease.Bound(-.19 * lean - 1.4 * turn - 2.8 * tilt - 1.8 * step, -6, 6))
            * ((1 - Ease.Limit(p.snooze)) * (1 - Ease.Limit(p.tuck)));
        // Exact solution of a damped spring at 16 rad/s.
        V lag = pose.cloth - target;
        double decay = Math.Exp(-12 * dt), freq = Math.Sqrt(112);
        double c = Math.Cos(freq * dt), k = Math.Sin(freq * dt) / freq;
        p.cloth = target + (lag * (c + 12 * k) + clothSpeed * k) * decay;
        StepStrand(ref p, dt, target);
        clothSpeed = (clothSpeed * (c - 12 * k) - lag * (256 * k)) * decay;
    }
}

// Vector illustrations used only on the Studio cards.
internal sealed partial class Cat
{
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
        using (var pen = WPen(WardrobeArt.A(WardrobeArt.Outline, .96f), width)) g.DrawPath(pen, path);
    }

    static PointF[] WWavePoints(PointF[] points, float amp, float waves, float phase)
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
            float nx = -ty / len, ny = tx / len;
            float offset = (float)Math.Sin(phase + Math.PI * 2.0 * waves * length[i] / total) * amp;
            result[i] = new PointF(points[i].X + nx * offset, points[i].Y + ny * offset);
        }
        return result;
    }

    static PointF[] WArcSamples(PointF a, PointF b, PointF c, PointF d, int steps)
    {
        var pts = new PointF[steps + 1];
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps, u = 1f - t;
            float x = u * u * u * a.X + 3 * u * u * t * b.X + 3 * u * t * t * c.X + t * t * t * d.X;
            float y = u * u * u * a.Y + 3 * u * u * t * b.Y + 3 * u * t * t * c.Y + t * t * t * d.Y;
            pts[i] = new PointF(x, y);
        }
        return pts;
    }

    static PointF[] WCombine(PointF[] first, PointF[] second)
    {
        var pts = new PointF[first.Length + second.Length - 1];
        Array.Copy(first, pts, first.Length);
        Array.Copy(second, 1, pts, first.Length, second.Length - 1);
        return pts;
    }

    static void WWavy(Graphics g, PointF[] points, float amp, float waves, float phase, float width, Color color, Color highlight)
    {
        PointF[] wave = WWavePoints(points, amp, waves, phase);
        using (var dark = WPen(WardrobeArt.A(WardrobeArt.Outline, .92f), width + .8f)) g.DrawLines(dark, wave);
        using (var pen = WPen(color, width)) g.DrawLines(pen, wave);
        using (var hi = WPen(WardrobeArt.A(highlight, .55f), Math.Max(.45f, width * .28f))) g.DrawLines(hi, wave);
    }

    // Fluffy pom-pom with a coloured core. Used for the cream hood pom, the
    // red tie-wing pom-poms and the burgundy scarf pom.
    static void WPom(Graphics g, float cx, float cy, float r, Color top, Color bottom)
    {
        // A soft shadow underneath helps the ball sit on the fabric.
        using (var sh = new SolidBrush(Color.FromArgb(34, 45, 22, 22)))
            g.FillEllipse(sh, cx - r * 1.02f, cy - r * .50f, r * 2.04f, r * 1.8f);

        // Short irregular fibres break up the edge without a glossy highlight.
        using (var puff = WEllipse(cx, cy, r, r, .6f, .065f))
        using (var edge = WPen(WardrobeArt.A(WardrobeArt.Outline, .62f), .85f))
        using (var light = WPen(WardrobeArt.A(top, .82f), r * .1f))
        using (var dark = WPen(WardrobeArt.A(bottom, .53f), r * .08f))
        {
            WFill(g, puff, top, bottom, 62f);
            g.DrawPath(edge, puff);
            for (int i = 0; i < 38; i++)
            {
                double a = i * 2.4;
                float x = r * (float)Math.Cos(a), y = r * (float)Math.Sin(a);
                float reach = i % 3 == 0 ? .68f : 1.09f;
                g.DrawLine(i % 2 == 0 ? light : dark,
                    cx + x * (reach - .34f) - y * .12f, cy + y * (reach - .34f),
                    cx + x * reach, cy + y * reach);
            }
        }
    }

    static GraphicsPath WEllipse(float cx, float cy, float rx, float ry, float phase, float wobble)
    {
        var path = new GraphicsPath();
        const int steps = 56;
        var pts = new PointF[steps];
        for (int i = 0; i < steps; i++)
        {
            double a = i * Math.PI * 2.0 / steps;
            float k = 1f + wobble * (float)Math.Sin(a * 13.0 + phase);
            pts[i] = new PointF(cx + (float)Math.Cos(a) * rx * k, cy + (float)Math.Sin(a) * ry * k);
        }
        path.AddPolygon(pts);
        return path;
    }

    internal static void WArgyle(Graphics g, RectangleF bounds, float halfW, float halfH, float offsetX, float offsetY)
    {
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
                Color col = kind == 0 ? WardrobeArt.Red : kind == 1 ? WardrobeArt.Green : WardrobeArt.Cream;
                if (kind == 2) continue;
                using (var br = new SolidBrush(WardrobeArt.A(col, .96f)))
                    g.FillPolygon(br, new[]
                    {
                        new PointF(cx, cy - halfH), new PointF(cx + halfW, cy),
                        new PointF(cx, cy + halfH), new PointF(cx - halfW, cy)
                    });
            }
        }
        float slope = halfH / halfW;
        using (var gold = WPen(WardrobeArt.A(WardrobeArt.Gold, .92f), .82f))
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

    static GraphicsPath WHoodBody()
    {
        var p = new GraphicsPath();
        p.AddBezier(-29, 24, -39, 7, -37, -14, -25, -28);
        p.AddBezier(-25, -28, -15, -39, 0, -53, 7, -52);
        p.AddBezier(7, -52, 15, -51, 31, -27, 34, -12);
        p.AddBezier(34, -12, 38, 4, 33, 18, 30, 26);
        p.AddBezier(30, 26, 25, 36, -25, 36, -29, 24);
        p.CloseFigure();
        return p;
    }

    static GraphicsPath WHoodBand()
    {
        var p = new GraphicsPath();
        p.AddBezier(-44, 21, -27, 27, 27, 27, 44, 21);
        p.AddLine(44, 21, 44, 42);
        p.AddLine(44, 42, -44, 42);
        p.AddLine(-44, 42, -44, 21);
        p.CloseFigure();
        return p;
    }

    internal static void DrawHood(Graphics g, float ox, float oy, float openRx, float openRy, bool showOpening, float sway = 0, float bob = 0, float profile = 1)
    {
        GraphicsPath hole = showOpening ? WEllipse(ox, oy, openRx * profile, openRy * profile, 0f, 0f) : null;

        // Soft contact shadow on the neck under the hood.
        using (var shade = new SolidBrush(Color.FromArgb(36, 45, 29, 24)))
            g.FillEllipse(shade, -22, 26, 46, 10);

        // Red knitted dome, clipped around the face opening.
        using (var hood = WHoodBody())
        {
            var hs1 = g.Save();
            g.SetClip(hood, CombineMode.Intersect);
            if (showOpening) g.SetClip(hole, CombineMode.Exclude);
            WFill(g, hood, WardrobeArt.RedHi, WardrobeArt.RedDeep, 80f);

            using (var rib = WPen(Color.FromArgb(110, 116, 5, 20), 1.1f))
            using (var light = WPen(Color.FromArgb(80, 255, 175, 155), .85f))
            {
                for (int i = -12; i <= 12; i++)
                {
                    float x = i * 3.45f;
                    g.DrawBezier(rib, 7 + x * .12f, -52, x, -26, x * 1.15f, -5, x * .88f, 30);
                    g.DrawBezier(light, 6 + x * .12f, -52, x - 1, -26, x * 1.15f - 1, -5, x * .88f - 1, 30);
                }
            }

            // Ribbed lower neck skirt.
            using (var band = WHoodBand())
            {
                WFill(g, band, WardrobeArt.Red, Color.FromArgb(138, 25, 35), 90f);
                using (var rib = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .58f), .95f))
                {
                    for (int i = 0; i < 15; i++)
                    {
                        float x = -31 + i * 4.4f;
                        g.DrawBezier(rib, x * .95f, 23, x, 25, x, 29, x * .9f, 37);
                    }
                }
                using (var seam = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .8f), 1.15f))
                    g.DrawBezier(seam, -35, 22, -22, 28, 22, 28, 35, 22);
                using (var seamHi = WPen(WardrobeArt.A(Color.FromArgb(255, 180, 170), .36f), 1.0f))
                    g.DrawBezier(seamHi, -32, 22.5f, -19, 27.4f, 19, 27.4f, 32, 22.5f);
            }
            WOutline(g, hood, 1.55f);
            g.Restore(hs1);
        }

        // Thick cream knitted rim framing the face.
        if (showOpening)
        {
            var rimState = g.Save();
            g.TranslateTransform(ox, oy);
            g.ScaleTransform(profile, profile);
            g.TranslateTransform(-ox, -oy);
            using (var inner = WEllipse(ox, oy, openRx, openRy, 0f, 0f))
            using (var outer = WEllipse(ox, oy, openRx + 9f, openRy + 9f, .35f, .020f))
            {
                var rs = g.Save();
                g.SetClip(outer, CombineMode.Intersect);
                g.SetClip(inner, CombineMode.Exclude);
                WFill(g, outer, Color.FromArgb(255, 253, 247), Color.FromArgb(232, 219, 201), 90f);
                // Ribbed wool edging radiating between the hole and outer fluff.
                for (int i = 0; i < 34; i++)
                {
                    double a = i * Math.PI * 2.0 / 34.0;
                    float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
                    float x1 = ox + ux * openRx * .93f, y1 = oy + uy * openRy * .93f;
                    float x2 = ox + ux * (openRx + 10f), y2 = oy + uy * (openRy + 10f);
                    using (var pen = WPen(WardrobeArt.A(WardrobeArt.CreamShade, i % 2 == 0 ? .95f : .70f), i % 2 == 0 ? 1.25f : .85f))
                        g.DrawLine(pen, x1, y1, x2, y2);
                    if (i % 2 == 1)
                        using (var hi = WPen(WardrobeArt.A(Color.White, .82f), .95f))
                            g.DrawLine(hi, x1 + 1.8f, y1, x2 + 1.8f, y2);
                }
                g.Restore(rs);
                WOutline(g, outer, 1.1f);
                WOutline(g, inner, 1.5f);
                using (var sh = WPen(Color.FromArgb(66, 44, 28, 22), 2.4f))
                    g.DrawArc(sh, ox - openRx + 1.1f, oy - openRy + 1.1f, (openRx - 1.1f) * 2f, (openRy - 1.1f) * 2f, 24f, 112f);
            }
            g.Restore(rimState);
        }

        // Cream pom-pom sitting directly on the soft knitted point.
        WPom(g, 8f + sway, -50f + bob + sway * sway * .04f, 9.6f, WardrobeArt.Cream, WardrobeArt.CreamShade);

        if (hole != null) hole.Dispose();
    }

    // ------------------------------------------------------------- argyle tie set
    static void DrawTieBlade(Graphics g)
    {
        var blade = new GraphicsPath();
        blade.AddBezier(-4.3f, 4.0f, -6.6f, 11, -10.4f, 18, -11.2f, 22.5f);
        blade.AddBezier(-11.2f, 22.5f, -11.0f, 28, -5.0f, 33.3f, 0, 35.6f);
        blade.AddBezier(0, 35.6f, 5.0f, 33.3f, 11.0f, 28, 11.2f, 22.5f);
        blade.AddBezier(11.2f, 22.5f, 10.4f, 18, 6.6f, 11, 4.3f, 4.0f);
        blade.CloseFigure();
        WFill(g, blade, WardrobeArt.Cream, Color.FromArgb(230, 219, 199), 90f);
        var st = g.Save();
        g.SetClip(blade, CombineMode.Intersect);
        WArgyle(g, new RectangleF(-14, 3, 28, 35), 6.7f, 6.9f, .8f, 2.0f);
        // Gentle fabric fold down the middle and a warm inner edge.
        using (var fold = WPen(WardrobeArt.A(Color.FromArgb(150, 112, 88), .52f), 1.05f))
            g.DrawBezier(fold, 1.4f, 8, 3.6f, 16, 2.2f, 26, 0, 34.0f);
        using (var light = WPen(WardrobeArt.A(Color.White, .46f), 1.25f))
            g.DrawBezier(light, -3.8f, 7, -7.4f, 14, -9.0f, 21, -8.4f, 27);
        using (var sh = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .20f), 1.8f))
            g.DrawBezier(sh, 9.2f, 9, 11.7f, 19, 9.4f, 25, 5.0f, 32.0f);
        g.Restore(st);
        WOutline(g, blade, 1.55f);
        blade.Dispose();
    }

    static void DrawTieWing(Graphics g, int sign)
    {
        var st = g.Save();
        g.ScaleTransform(sign, 1f);
        var wing = new GraphicsPath();
        wing.AddBezier(4, -1, 10, -4, 19, -10, 24, -12);
        wing.AddBezier(24, -12, 28, -10, 32, 5, 30, 15);
        wing.AddBezier(30, 15, 22, 14, 10, 7, 4, -1);
        wing.CloseFigure();
        WFill(g, wing, WardrobeArt.CorduroyHi, WardrobeArt.CorduroyDeep, 84f);
        var cs = g.Save();
        g.SetClip(wing, CombineMode.Intersect);
        for (int i = 0; i < 12; i++)
        {
            float x = 4.5f + i * 2.8f;
            using (var rib = WPen(WardrobeArt.A(WardrobeArt.CorduroyDeep, .60f), .95f))
                g.DrawBezier(rib, x * .86f, -1.0f, x * .94f, 2.0f, x, 7.0f, x * 1.06f, 14.2f);
            if (i % 2 == 0)
                using (var ribHi = WPen(WardrobeArt.A(WardrobeArt.CorduroyHi, .36f), .64f))
                    g.DrawBezier(ribHi, x * .86f + .7f, -1.0f, x * .94f + .7f, 2.0f, x + .7f, 7.0f, x * 1.06f + .7f, 14.2f);
        }
        PointF[] edge = WCombine(
            WArcSamples(new PointF(24, -10), new PointF(27, -5), new PointF(29, 6), new PointF(28, 13), 22),
            WArcSamples(new PointF(28, 13), new PointF(21, 11), new PointF(10, 5), new PointF(6, -1), 22));
        WWavy(g, edge, 1f, 8f, .3f, 2.35f, WardrobeArt.Berry, WardrobeArt.Red);
        g.Restore(cs);
        WOutline(g, wing, 1.52f);
        wing.Dispose();
        g.Restore(st);
    }

    static void DrawTieKnot(Graphics g)
    {
        var knot = new GraphicsPath();
        knot.AddBezier(-6.5f, -3.2f, -3.8f, -4.6f, 3.8f, -4.6f, 6.5f, -3.2f);
        knot.AddBezier(6.5f, -3.2f, 8.4f, -.5f, 8.2f, 3.5f, 6.2f, 6.2f);
        knot.AddBezier(6.2f, 6.2f, 2.5f, 7.4f, -2.5f, 7.4f, -6.2f, 6.2f);
        knot.AddBezier(-6.2f, 6.2f, -8.2f, 3.5f, -8.4f, -.5f, -6.5f, -3.2f);
        knot.CloseFigure();
        WFill(g, knot, WardrobeArt.Cream, WardrobeArt.CreamShade, 90f);
        var ks = g.Save();
        g.SetClip(knot, CombineMode.Intersect);
        WArgyle(g, new RectangleF(-9, -5, 18, 13), 4.15f, 4.25f, -.8f, -3.8f);
        using (var sh = WPen(WardrobeArt.A(WardrobeArt.Outline, .24f), 1.4f))
            g.DrawBezier(sh, -7.8f, 2.6f, -3.0f, 5.2f, 3.0f, 5.2f, 7.8f, 2.8f);
        using (var hi = WPen(WardrobeArt.A(Color.White, .56f), 1.25f))
            g.DrawBezier(hi, -5.0f, -2.6f, -2.0f, -3.7f, 2.4f, -3.8f, 5.0f, -2.5f);
        g.Restore(ks);
        WOutline(g, knot, 1.55f);
        knot.Dispose();
    }

    internal static void DrawTieFront(Graphics g, float swing = 0, float length = 1)
    {
        var bladeState = g.Save();
        g.RotateTransform(swing);
        g.ScaleTransform(1f, 1.06f * length);
        DrawTieBlade(g);
        g.Restore(bladeState);
        DrawTieWing(g, -1);
        DrawTieWing(g, 1);
        WPom(g, -29f, 16f, 4.2f, WardrobeArt.RedHi, WardrobeArt.Berry);
        WPom(g, 29f, 16f, 4.2f, WardrobeArt.RedHi, WardrobeArt.Berry);
        DrawTieKnot(g);
    }

    // --------------------------------------------------------------- red scarf
    internal static void DrawScarfFront(Graphics g, float swing = 0, float length = 1)
    {
        var tailState = g.Save();
        g.RotateTransform(-13 + swing);
        g.ScaleTransform(.88f, 1.15f * length);
        // Single square-ended rib-knit tail.
        var tail = new GraphicsPath();
        tail.AddBezier(-2.0f, 2.0f, -5.2f, 8, -7.2f, 17, -8.0f, 27.2f);
        tail.AddBezier(-8.0f, 27.2f, -2.8f, 29.6f, 6.8f, 30.0f, 14.2f, 28.4f);
        tail.AddBezier(14.2f, 28.4f, 15.2f, 20, 12.4f, 10, 6.6f, 2.0f);
        tail.CloseFigure();
        WFill(g, tail, WardrobeArt.ScarfHi, WardrobeArt.ScarfDeep, 95f);
        var ts = g.Save();
        g.SetClip(tail, CombineMode.Intersect);
        for (int i = 0; i < 6; i++)
        {
            float u = i / 5f;
            float xt = -.4f + u * 6.4f, xb = -5.4f + u * 17.2f;
            using (var rib = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .68f), 1.5f))
                g.DrawBezier(rib, xt, 4.0f, xt - .6f, 11, xb - .6f, 21, xb, 28.4f);
            if (i < 5)
                using (var ribHi = WPen(WardrobeArt.A(WardrobeArt.ScarfHi, .40f), .85f))
                    g.DrawBezier(ribHi, xt + .95f, 5.0f, xt + .25f, 11.6f, xb + .1f, 21.3f, xb + .85f, 27.9f);
        }
        // Folded/hemmed square end: no fringe and no snowflake tag.
        using (var hem = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .86f), 1.5f))
            g.DrawBezier(hem, -7.2f, 25.3f, -2.3f, 27.5f, 6.8f, 27.9f, 13.7f, 26.4f);
        using (var hemHi = WPen(WardrobeArt.A(WardrobeArt.ScarfHi, .48f), .85f))
            g.DrawBezier(hemHi, -6.4f, 24.2f, -1.9f, 26.3f, 6.3f, 26.7f, 12.6f, 25.3f);
        using (var warm = WPen(WardrobeArt.A(WardrobeArt.ScarfHi, .55f), 1.55f))
            g.DrawBezier(warm, 2.4f, 6, -1.2f, 12, -3.2f, 21, -3.8f, 27.0f);
        g.Restore(ts);
        WOutline(g, tail, 1.55f);
        tail.Dispose();

        // Large matching pom-pom on the left side of the knot.
        g.Restore(tailState);
        using (var cord = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .96f), 2.0f))
            g.DrawBezier(cord, -7.2f, 5.0f, -10.2f, 6.5f, -12.2f, 8.0f, -13.2f, 9.6f);
        WPom(g, -15.6f - swing * .20f, 8.4f * length, 9.4f, WardrobeArt.ScarfHi, WardrobeArt.ScarfDeep);

        // Wrapped knot over the loop and tail root.
        var knotState = g.Save();
        g.ScaleTransform(1.13f, 1.4f);
        var knot = new GraphicsPath();
        knot.AddBezier(-8.0f, -1.8f, -3.5f, -3.4f, 5.0f, -3.0f, 9.0f, -.8f);
        knot.AddBezier(9.0f, -.8f, 10.8f, 1.0f, 10.4f, 4.8f, 8.2f, 6.8f);
        knot.AddBezier(8.2f, 6.8f, 3.0f, 8.0f, -4.0f, 7.4f, -7.6f, 5.8f);
        knot.AddBezier(-7.6f, 5.8f, -9.2f, 3.2f, -9.2f, .2f, -8.0f, -1.8f);
        knot.CloseFigure();
        WFill(g, knot, WardrobeArt.ScarfRed, WardrobeArt.ScarfDeep, 95f);
        var ks = g.Save();
        g.SetClip(knot, CombineMode.Intersect);
        for (int i = 0; i < 6; i++)
        {
            float u = (i - .5f) / 5.5f;
            float xt = -1.4f + u * 8.8f, xb = -5.8f + u * 13.8f;
            using (var rib = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .70f), 1.45f))
                g.DrawBezier(rib, xt, -3.5f, xt + .6f, 0, xt + .5f, 3.4f, xb, 8.0f);
            if (i < 5)
                using (var ribHi = WPen(WardrobeArt.A(WardrobeArt.ScarfHi, .40f), .78f))
                    g.DrawBezier(ribHi, xt + .85f, -3.3f, xt + 1.4f, 0, xt + 1.3f, 3.4f, xb + .85f, 7.6f);
        }
        using (var hi = WPen(WardrobeArt.A(WardrobeArt.ScarfHi, .62f), 1.5f))
            g.DrawBezier(hi, -6.6f, -0.8f, -2.0f, -2.0f, 3.4f, -1.8f, 7.1f, -0.2f);
        using (var fold = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .54f), 1.3f))
            g.DrawBezier(fold, -7.2f, 4.5f, -2.2f, 6.0f, 3.2f, 5.9f, 7.7f, 4.5f);
        g.Restore(ks);
        WOutline(g, knot, 1.58f);
        knot.Dispose();
        g.Restore(knotState);
    }

}
