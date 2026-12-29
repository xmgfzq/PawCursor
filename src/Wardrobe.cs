using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Huang Wuyi's Christmas wardrobe, drawn as depth-aware billboard overlays
// anchored to the 3D-projected head / neck. The neck bands follow the body's
// projected ring, while the hat hood follows the face frame and cuts a real
// face opening out of the red knit. Only coat 14 (Huang Wuyi) wears these;
// tie + scarf are mutually exclusive while the hat is independent.
internal sealed partial class Cat
{
    const int WBandSteps = 28;
    const float WTieScale = .60f, WScarfScale = .58f;

    void DrawWardrobe(Graphics g)
    {
        if (coat != HuangWuyi) return;
        // The hood sits above the neckwear; collars and scarf folds are drawn
        // afterwards so they naturally cover the bottom edge of the hood.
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
        using (var pen = WPen(WardrobeArt.A(WardrobeArt.Outline, .96f), width)) g.DrawPath(pen, path);
    }

    static GraphicsPath WPoly(PointF[] points)
    {
        var path = new GraphicsPath();
        path.AddPolygon(points);
        return path;
    }

    // GDI's y-down local frame: rotate a camera-space direction back into the
    // tilted head/body billboard frame.
    static PointF WLocal(V dir, double tilt)
    {
        double c = Math.Cos(tilt), s = Math.Sin(tilt);
        return new PointF((float)(dir.x * c + dir.y * s), (float)(-dir.x * s + dir.y * c));
    }

    static double WTilt(V up)
    {
        return Math.Atan2(up.x, -up.y);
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

        // Scalloped outer lobes make a woolly silhouette instead of a flat disc.
        for (int i = 0; i < 10; i++)
        {
            double a = i * Math.PI * 2.0 / 10.0 + .12;
            float rr = r * (i % 2 == 0 ? .36f : .30f);
            float x = cx + (float)(Math.Cos(a) * r * .84), y = cy + (float)(Math.Sin(a) * r * .84);
            using (var lobe = new GraphicsPath())
            using (var br = new SolidBrush(top))
            {
                lobe.AddEllipse(x - rr, y - rr, rr * 2, rr * 2);
                g.FillPath(br, lobe);
            }
        }
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(cx - r, cy - r, r * 2, r * 2);
            WFill(g, path, top, bottom, 90f);
            WOutline(g, path, 1.15f);
        }
        // Warm inner shadow and a few curved wool fibres.
        using (var shade = WPen(WardrobeArt.A(bottom, .42f), Math.Max(.55f, r * .15f)))
            g.DrawArc(shade, cx - r * .72f, cy - r * .38f, r * 1.44f, r * 1.2f, 28f, 112f);
        using (var fibreLight = WPen(WardrobeArt.A(WardrobeArt.Cream, .25f), Math.Max(.45f, r * .075f)))
        using (var fibreDark = WPen(WardrobeArt.A(bottom, .35f), Math.Max(.45f, r * .075f)))
        {
            for (int i = 0; i < 9; i++)
            {
                double a = -2.65 + i * .64;
                float ux = (float)Math.Cos(a), uy = (float)Math.Sin(a);
                PointF p1 = new PointF(cx + ux * r * .14f, cy + uy * r * .14f);
                PointF p2 = new PointF(cx + ux * r * .70f + uy * r * .10f, cy + uy * r * .70f - ux * r * .10f);
                g.DrawLine(i % 2 == 0 ? fibreLight : fibreDark, p1, p2);
            }
        }
        using (var hi = WPen(WardrobeArt.A(Color.White, .72f), Math.Max(.55f, r * .14f)))
            g.DrawArc(hi, cx - r * .55f, cy - r * .64f, r * 1.1f, r * 1.1f, 198f, 78f);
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

    static void WSnap(Graphics g, float x, float y, float r)
    {
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(x - r, y - r, r * 2, r * 2);
            using (var sh = new SolidBrush(Color.FromArgb(48, 48, 34, 29)))
                g.FillEllipse(sh, x - r + .35f, y - r + .75f, r * 2, r * 2);
            WFill(g, p, Color.FromArgb(255, 253, 247), Color.FromArgb(220, 210, 195), 90f);
            WOutline(g, p, .85f);
            using (var hi = WPen(Color.FromArgb(190, 255, 255, 255), Math.Max(.42f, r * .22f)))
                g.DrawArc(hi, x - r * .64f, y - r * .68f, r * 1.28f, r * 1.28f, 198f, 82f);
            using (var pin = new SolidBrush(Color.FromArgb(115, 130, 112, 97)))
                g.FillEllipse(pin, x - r * .16f, y - r * .16f, r * .32f, r * .32f);
        }
    }

    // Rotating diamond pattern, clipped by the caller. Diamond tiles share
    // edges, and the golden stitching follows the same diamond lattice.
    static void WArgyle(Graphics g, RectangleF bounds, float halfW, float halfH, float offsetX, float offsetY)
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

    // ------------------------------------------------------- projected neck band
    // The visible half of a neck ring is chosen in the body's own frame by
    // testing which side of the ellipse faces the orthographic camera.
    void WBuildBand(V center, double rx, double rz, double halfWidth, out PointF[] top, out PointF[] bottom, out PointF[] poly)
    {
        const int n = WBandSteps;
        V facingLocal = body.Inverse(new V(0, 0, 1));
        double theta0 = Math.Atan2(facingLocal.z, facingLocal.x);
        double a0 = theta0 - Math.PI * .5, a1 = theta0 + Math.PI * .5;
        V up = body.Project(0, 1, 0);
        top = new PointF[n + 1];
        bottom = new PointF[n + 1];
        poly = new PointF[(n + 1) * 2];
        for (int i = 0; i <= n; i++)
        {
            double a = a0 + (a1 - a0) * i / n;
            V p = center + body.Project(rx * Math.Cos(a), 0, rz * Math.Sin(a));
            top[i] = new PointF((float)(p.x + up.x * halfWidth), (float)(p.y + up.y * halfWidth));
            bottom[i] = new PointF((float)(p.x - up.x * halfWidth), (float)(p.y - up.y * halfWidth));
            poly[i] = top[i];
            poly[poly.Length - 1 - i] = bottom[i];
        }
    }

    PointF WRingPoint(V center, double rx, double rz, double angle, double yOffset)
    {
        V p = center + body.Project(rx * Math.Cos(angle), yOffset, rz * Math.Sin(angle));
        return new PointF((float)p.x, (float)p.y);
    }

    double WNearTheta()
    {
        V facingLocal = body.Inverse(new V(0, 0, 1));
        return Math.Atan2(facingLocal.z, facingLocal.x);
    }

    // --------------------------------------------------------------- Santa hood
    // The dome is deliberately tall and wide enough to swallow Huang Wuyi's
    // large Devon ears at every yaw (no ear tips leak outside the hood); its
    // lower edge still ends at the neck so the torso and neckwear stay visible.
    static GraphicsPath WHoodBody()
    {
        var p = new GraphicsPath();
        p.AddBezier(-21, 29, -27, 26, -31, 20, -33, 12);
        p.AddBezier(-33, 12, -35, 3, -36, -6, -36, -15);
        p.AddBezier(-36, -15, -37, -24, -37, -33, -35, -42);
        p.AddBezier(-35, -42, -34, -50, -30, -58, -23, -65);
        p.AddBezier(-23, -65, -17, -71, -8, -75, -1, -76);
        p.AddBezier(-1, -76, 4, -78, 9, -76, 13, -70);
        p.AddBezier(13, -70, 22, -64, 29, -57, 32, -49);
        p.AddBezier(32, -49, 35, -42, 37, -33, 37, -24);
        p.AddBezier(37, -24, 38, -15, 37, -5, 36, 3);
        p.AddBezier(36, 3, 35, 12, 33, 19, 29, 24);
        p.AddBezier(29, 24, 26, 28, 20, 31, 13, 32);
        p.AddBezier(13, 32, 6, 34, -5, 33, -12, 32);
        p.AddBezier(-12, 32, -16, 32, -19, 31, -21, 29);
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

    void DrawSantaHat(Graphics g)
    {
        double hs = headSize;
        double scale = .69 * Math.Max(.84, hs);
        double tilt = WTilt(face.up);
        V nose = face.nose;
        double facing = nose.z;
        float widthScale = (float)(.84 + .16 * Math.Abs(facing));
        PointF nl = WLocal(nose, tilt);

        var st = g.Save();
        g.TranslateTransform((float)head.x, (float)head.y);
        g.RotateTransform((float)(tilt * 57.2957795));
        g.ScaleTransform((float)(scale * widthScale), (float)scale);

        // Opening centre: slightly below the skull centre because the orthographic
        // camera looks down on the face; it also slides with the head's looks.
        float ox = nl.X * 22.8f / widthScale;
        float oy = 1.6f + nl.Y * 12.5f;
        float openRx = 18.4f * (float)Math.Sqrt(.20 + .80 * facing * facing);
        float openRy = 18.2f;
        bool showOpening = facing > -.04;
        GraphicsPath hole = showOpening ? WEllipse(ox, oy, openRx, openRy, 0f, 0f) : null;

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

            // Chunky vertical knit lines wrapping the dome.
            using (var rib = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .44f), 1.0f))
            {
                for (int i = 0; i < 11; i++)
                {
                    float u = (i - 5) / 5f;
                    float x = u * 33f, xt = u * 13f + 2f;
                    g.DrawBezier(rib, xt, -70, x * .94f + u * 3.0f, -32, x, -1, x * .86f, 27);
                }
            }
            using (var ribHi = WPen(WardrobeArt.A(Color.FromArgb(255, 198, 188), .30f), .85f))
            {
                for (int i = 0; i < 5; i++)
                {
                    float u = (i - 2) / 4.5f;
                    g.DrawBezier(ribHi, u * 12f - 1, -68, u * 30f - 2, -32, u * 31f - 2, -2, u * 28f - 2, 25);
                }
            }
            // Deep side shading and top-left sheen.
            using (var sh = new SolidBrush(Color.FromArgb(30, 70, 14, 22)))
            {
                g.FillEllipse(sh, -42, -27, 14, 60);
                g.FillEllipse(sh, 22, -31, 19, 64);
            }
            using (var hi = WPen(WardrobeArt.A(Color.FromArgb(255, 198, 189), .58f), 1.9f))
                g.DrawBezier(hi, -25, 16, -32, -14, -27, -46, -12, -67);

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
            using (var inner = WEllipse(ox, oy, openRx, openRy, 0f, 0f))
            using (var outer = WEllipse(ox, oy, openRx + 6.9f, openRy + 6.9f, .35f, .020f))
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
                    float x2 = ox + ux * (openRx + 7.5f), y2 = oy + uy * (openRy + 7.5f);
                    using (var pen = WPen(WardrobeArt.A(WardrobeArt.CreamShade, i % 2 == 0 ? .95f : .70f), i % 2 == 0 ? 1.25f : .85f))
                        g.DrawLine(pen, x1, y1, x2, y2);
                    if (i % 2 == 1)
                        using (var hi = WPen(WardrobeArt.A(Color.White, .82f), .95f))
                            g.DrawLine(hi, x1 + 1.8f, y1, x2 + 1.8f, y2);
                }
                // Small raised wool bumps along the outer ring.
                for (int i = 0; i < 24; i++)
                {
                    double a = i * Math.PI * 2.0 / 24.0 + .07;
                    float bx = ox + (float)Math.Cos(a) * (openRx + 6.6f), by = oy + (float)Math.Sin(a) * (openRy + 6.6f);
                    float r = 2.35f + .4f * (float)Math.Sin(i * 2.1);
                    using (var br = new SolidBrush(i % 3 == 0 ? Color.FromArgb(255, 253, 247) : Color.FromArgb(244, 233, 217)))
                        g.FillEllipse(br, bx - r, by - r, r * 2, r * 2);
                }
                using (var hi = WPen(WardrobeArt.A(Color.White, .92f), 1.9f))
                    g.DrawEllipse(hi, ox - openRx - 3.3f, oy - openRy - 3.4f, (openRx + 3.3f) * 2f, (openRy + 3.4f) * 2f);
                WOutline(g, outer, 1.9f);
                g.Restore(rs);
                WOutline(g, inner, 1.5f);
                using (var sh = WPen(Color.FromArgb(66, 44, 28, 22), 2.4f))
                    g.DrawArc(sh, ox - openRx + 1.1f, oy - openRy + 1.1f, (openRx - 1.1f) * 2f, (openRy - 1.1f) * 2f, 24f, 112f);
            }
        }

        // Cream pom-pom sitting directly on the soft knitted point.
        using (var cuff = new GraphicsPath())
        {
            cuff.AddEllipse(-1, -77, 12, 9);
            WFill(g, cuff, WardrobeArt.Red, WardrobeArt.RedDeep, 90f);
            WOutline(g, cuff, 1.35f);
        }
        WPom(g, 5.0f, -78.5f, 8.4f, WardrobeArt.Cream, WardrobeArt.CreamShade);

        if (hole != null) hole.Dispose();
        g.Restore(st);
    }

    // ------------------------------------------------------------- argyle tie set
    void DrawTieBand(Graphics g, V center, double rx, double rz, double halfWidth, bool argyle)
    {
        PointF[] top, bottom, poly;
        WBuildBand(center, rx, rz, halfWidth, out top, out bottom, out poly);
        using (var band = WPoly(poly))
        {
            if (argyle)
            {
                WFill(g, band, WardrobeArt.Cream, WardrobeArt.CreamShade, 90f);
                var st = g.Save();
                g.SetClip(band, CombineMode.Intersect);
                for (int i = 2; i < top.Length - 1; i += 2)
                {
                    float cx = (top[i].X + bottom[i].X) * .5f, cy = (top[i].Y + bottom[i].Y) * .5f;
                    int kind = (i / 2) % 3;
                    Color col = kind == 0 ? WardrobeArt.Red : kind == 1 ? WardrobeArt.Green : WardrobeArt.Cream;
                    using (var br = new SolidBrush(col))
                        g.FillPolygon(br, new[]
                        {
                            new PointF(cx, cy - (float)(halfWidth * 1.2)), new PointF(cx + 2.5f, cy),
                            new PointF(cx, cy + (float)(halfWidth * 1.2)), new PointF(cx - 2.5f, cy)
                        });
                }
                using (var gold = WPen(WardrobeArt.A(WardrobeArt.Gold, .88f), .65f))
                {
                    for (int i = 1; i < top.Length - 1; i += 2)
                    {
                        PointF a = new PointF((top[i].X + bottom[i].X) * .5f, (top[i].Y + bottom[i].Y) * .5f);
                        PointF b = new PointF((top[i + 1].X + bottom[i + 1].X) * .5f, (top[i + 1].Y + bottom[i + 1].Y) * .5f);
                        g.DrawLine(gold, a.X - 1.5f, a.Y, a.X + 1.5f, a.Y + 1.2f);
                        g.DrawLine(gold, b.X - 1.5f, b.Y, b.X + 1.5f, b.Y - 1.2f);
                    }
                }
                g.Restore(st);
                WOutline(g, band, 1.02f);
                return;
            }

            WFill(g, band, WardrobeArt.CorduroyHi, WardrobeArt.CorduroyDeep, 80f);
            var bs = g.Save();
            g.SetClip(band, CombineMode.Intersect);
            // Fine corduroy wales.
            for (int i = 1; i < top.Length - 1; i += 2)
            {
                using (var rib = WPen(WardrobeArt.A(WardrobeArt.CorduroyDeep, .58f), .95f))
                    g.DrawLine(rib, top[i].X, top[i].Y, bottom[i].X, bottom[i].Y);
                if (i + 1 < top.Length)
                {
                    using (var ribHi = WPen(WardrobeArt.A(WardrobeArt.CorduroyHi, .36f), .62f))
                        g.DrawLine(ribHi, top[i + 1].X - .6f, top[i + 1].Y, bottom[i + 1].X - .6f, bottom[i + 1].Y);
                }
            }
            // Fold shadow along the lower edge.
            V up = body.Project(0, 1, 0);
            using (var lower = WPen(WardrobeArt.A(WardrobeArt.CorduroyDeep, .60f), 2.0f))
                g.DrawLines(lower, bottom);
            // Raised red ric-rac following the near arc.
            var basePts = new PointF[bottom.Length];
            for (int i = 0; i < bottom.Length; i++)
                basePts[i] = new PointF(bottom[i].X + (float)up.x * 1.45f, bottom[i].Y + (float)up.y * 1.45f);
            WWavy(g, basePts, .78f, 9.5f, .2f, 1.75f, WardrobeArt.Red, WardrobeArt.RedHi);
            using (var hi = WPen(WardrobeArt.A(Color.White, .28f), .8f))
                g.DrawLines(hi, top);
            g.Restore(bs);
            WOutline(g, band, 1.5f);
        }
    }

    void DrawTieBackTab(Graphics g, V center, double rx, double rz, double halfWidth)
    {
        double th = WNearTheta();
        float spread = .34f;
        PointF tl = WRingPoint(center, rx - .3, rz - .2, th - spread, halfWidth + 1.25);
        PointF tr = WRingPoint(center, rx - .3, rz - .2, th + spread, halfWidth + 1.25);
        PointF br = WRingPoint(center, rx - .3, rz - .2, th + spread, -halfWidth - .35);
        PointF bl = WRingPoint(center, rx - .3, rz - .2, th - spread, -halfWidth - .35);
        using (var tab = WPoly(new[] { tl, tr, br, bl }))
        {
            RectangleF bounds = tab.GetBounds();
            WFill(g, tab, WardrobeArt.Cream, WardrobeArt.CreamShade, 90f);
            var st = g.Save();
            g.SetClip(tab, CombineMode.Intersect);
            WArgyle(g, bounds, 4.0f, 4.3f, bounds.X + 2.4f, bounds.Y + 2.2f);
            g.Restore(st);
            WOutline(g, tab, 1.2f);
            // Two cream snaps, like the closure tab in the reference photos.
            PointF a = WRingPoint(center, rx - .3, rz - .2, th - .13, halfWidth * .22);
            PointF b = WRingPoint(center, rx - .3, rz - .2, th + .13, halfWidth * .22);
            WSnap(g, a.X, a.Y, 1.45f);
            WSnap(g, b.X, b.Y, 1.45f);
        }
    }

    void DrawTieBlade(Graphics g)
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
        WArgyle(g, new RectangleF(-14, 3, 28, 35), 5.8f, 6.2f, .8f, 2.0f);
        // Gentle fabric fold down the middle and a warm inner edge.
        using (var fold = WPen(WardrobeArt.A(Color.FromArgb(150, 112, 88), .52f), 1.05f))
            g.DrawBezier(fold, 1.4f, 8, 3.6f, 16, 2.2f, 26, 0, 34.0f);
        using (var light = WPen(WardrobeArt.A(Color.White, .46f), 1.25f))
            g.DrawBezier(light, -3.8f, 7, -7.4f, 14, -9.0f, 21, -8.4f, 27);
        using (var sh = WPen(WardrobeArt.A(WardrobeArt.RedDeep, .20f), 1.8f))
            g.DrawBezier(sh, 9.2f, 9, 11.7f, 19, 9.4f, 25, 5.0f, 32.0f);
        g.Restore(st);
        WOutline(g, blade, 1.55f);
    }

    void DrawTieWing(Graphics g, int sign)
    {
        var st = g.Save();
        g.ScaleTransform(sign, 1f);
        var wing = new GraphicsPath();
        wing.AddBezier(3.0f, .5f, 9, -3.0f, 24, -3.2f, 33.0f, -.5f);
        wing.AddBezier(33.0f, -.5f, 36.2f, 2.2f, 38.0f, 7.6f, 35.7f, 14.0f);
        wing.AddBezier(35.7f, 14.0f, 29.0f, 12.8f, 21.0f, 9.2f, 13.0f, 6.8f);
        wing.AddBezier(13.0f, 6.8f, 8.0f, 4.8f, 4.8f, 2.8f, 3.0f, .5f);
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
            WArcSamples(new PointF(34.8f, .3f), new PointF(37.5f, 5.3f), new PointF(38.4f, 11.0f), new PointF(36.0f, 13.8f), 11),
            WArcSamples(new PointF(36.0f, 13.8f), new PointF(28.6f, 12.6f), new PointF(18.6f, 7.9f), new PointF(5.2f, 3.3f), 15));
        WWavy(g, edge, 1.05f, 5.2f, .3f, 2.0f, WardrobeArt.Red, WardrobeArt.RedHi);
        using (var hi = WPen(WardrobeArt.A(Color.White, .30f), 1.05f))
            g.DrawBezier(hi, 6.0f, -1.0f, 14.0f, -2.2f, 26.0f, -2.1f, 32.1f, -0.4f);
        g.Restore(cs);
        WOutline(g, wing, 1.52f);
        g.Restore(st);
    }

    void DrawTieKnot(Graphics g)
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
    }

    void DrawTieSet(Graphics g)
    {
        V center = V.Mix(chest, head, .40) + body.Project(0, -5.0, 2.0);
        const double rx = 14.0, rz = 11.4, halfW = 3.15;
        // Argyle inner collar peeks above the green corduroy band.
        DrawTieBand(g, center + body.Project(0, 4.0, -.4), rx - .35, rz - .3, 2.1, true);
        DrawTieBand(g, center, rx, rz, halfW, false);
        double facing = body.nose.z;
        if (facing < -.28 && p.tuck < .45 && Math.Abs(p.roll) < 1.05)
            DrawTieBackTab(g, center, rx, rz, halfW);

        // Knot, cape wings and blade hang from the anatomical front of the neck.
        bool lying = stand < .30 && p.hips.y < 23.0;
        if (facing < -.12 || lying || p.tuck > .45 || Math.Abs(p.roll) > 1.05) return;
        double tilt = WTilt(body.up);
        tilt = Math.Max(-.42, Math.Min(.42, tilt));
        double sx = .44 + .56 * Math.Sqrt(Math.Max(0, facing));
        V anchor = center + body.Project(0, -halfW + .3, rz + .2);
        var st = g.Save();
        g.TranslateTransform((float)anchor.x, (float)anchor.y);
        g.RotateTransform((float)(tilt * 57.2957795));
        g.ScaleTransform((float)(WTieScale * sx), WTieScale);

        DrawTieBlade(g);
        DrawTieWing(g, -1);
        DrawTieWing(g, 1);
        WPom(g, -36.9f, 13.6f, 4.3f, WardrobeArt.RedHi, WardrobeArt.Berry);
        WPom(g, 36.9f, 13.6f, 4.3f, WardrobeArt.RedHi, WardrobeArt.Berry);
        DrawTieKnot(g);
        g.Restore(st);
    }

    // --------------------------------------------------------------- red scarf
    void DrawScarfFold(Graphics g, V center, double rx, double rz, double halfWidth, Color top, Color bottom, Color highlight)
    {
        PointF[] tops, bottoms, poly;
        WBuildBand(center, rx, rz, halfWidth, out tops, out bottoms, out poly);
        using (var band = WPoly(poly))
        {
            WFill(g, band, top, bottom, 90f);
            var st = g.Save();
            g.SetClip(band, CombineMode.Intersect);
            // Chunky vertical knit ribs.
            for (int i = 1; i < tops.Length - 1; i += 2)
            {
                PointF a = tops[i], b = bottoms[i];
                PointF at = tops[Math.Min(tops.Length - 1, i + 1)], ap = tops[Math.Max(0, i - 1)];
                float tx = (at.X - ap.X) * .26f, ty = (at.Y - ap.Y) * .26f;
                using (var rib = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .64f), 1.35f))
                    g.DrawBezier(rib, a.X, a.Y, a.X + tx, a.Y + (b.Y - a.Y) * .34f, a.X + tx, a.Y + (b.Y - a.Y) * .72f, b.X, b.Y);
                if (i + 1 < tops.Length)
                {
                    PointF c = tops[i + 1], d = bottoms[i + 1];
                    using (var ribHi = WPen(WardrobeArt.A(highlight, .34f), .72f))
                        g.DrawLine(ribHi, c.X + tx * .35f, c.Y, d.X + tx * .35f, d.Y);
                }
            }
            // Rolled-hem shading and a knitted sheen along the upper lip.
            V up = body.Project(0, 1, 0);
            using (var low = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .58f), Math.Max(1.6f, (float)halfWidth * .62f)))
                g.DrawLines(low, bottoms);
            using (var hi = WPen(WardrobeArt.A(highlight, .56f), Math.Max(1.25f, (float)halfWidth * .40f)))
                g.DrawLines(hi, tops);
            using (var wrinkle = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .45f), .95f))
            {
                var pts = new PointF[tops.Length];
                for (int i = 0; i < tops.Length; i++)
                {
                    PointF mid = new PointF((tops[i].X + bottoms[i].X) * .5f, (tops[i].Y + bottoms[i].Y) * .5f);
                    pts[i] = new PointF(mid.X + (float)up.x * -0.8f, mid.Y + (float)up.y * -0.8f);
                }
                g.DrawLines(wrinkle, pts);
            }
            g.Restore(st);
            WOutline(g, band, 1.5f);
        }
    }

    void DrawScarfHang(Graphics g, V anchor)
    {
        double facing = body.nose.z;
        bool lying = stand < .30 && p.hips.y < 23.0;
        if (facing < -.12 || lying || p.tuck > .45 || Math.Abs(p.roll) > 1.05) return;
        double tilt = WTilt(body.up);
        tilt = Math.Max(-.40, Math.Min(.40, tilt));
        double sx = .42 + .58 * Math.Sqrt(Math.Max(0, facing));
        var st = g.Save();
        g.TranslateTransform((float)anchor.x, (float)anchor.y);
        g.RotateTransform((float)(tilt * 57.2957795));
        g.ScaleTransform((float)(WScarfScale * sx), WScarfScale);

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

        // Large matching pom-pom on the left side of the knot.
        using (var cord = WPen(WardrobeArt.A(WardrobeArt.ScarfDeep, .96f), 2.0f))
            g.DrawBezier(cord, -7.2f, 5.0f, -10.2f, 6.5f, -12.2f, 8.0f, -13.2f, 9.6f);
        WPom(g, -15.6f, 10.8f, 10.0f, WardrobeArt.ScarfHi, WardrobeArt.ScarfDeep);

        // Wrapped knot over the loop and tail root.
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
        g.Restore(st);
    }

    void DrawScarf(Graphics g)
    {
        V center = V.Mix(chest, head, .40) + body.Project(0, -6.0, 2.0);
        // Upper, darker fold behind the thick front roll.
        DrawScarfFold(g, center + body.Project(0, 1.5, -.4), 15.2, 12.8, 6.0,
            WardrobeArt.ScarfRed, WardrobeArt.ScarfDeep, WardrobeArt.ScarfHi);
        DrawScarfFold(g, center + body.Project(0, -.9, .4), 16.2, 13.6, 6.8,
            WardrobeArt.ScarfRed, WardrobeArt.ScarfDeep, WardrobeArt.ScarfHi);
        V anchor = center + body.Project(0, -4.3, 13.2);
        DrawScarfHang(g, anchor);
    }
}
