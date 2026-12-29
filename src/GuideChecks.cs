using System;
using System.Drawing;
using System.IO;
using Pocket;

// Focused regression checks for the 2.2 companion guide ported into the 1.5.4
// custom engine. Synthetic input only: never moves the system cursor, injects
// clicks or reads the screen.
internal static class GuideChecks
{
    sealed class Trial
    {
        public readonly Partner Role;
        public readonly float Scale;
        public readonly RectangleF Area;
        public readonly int Hz;
        public readonly DesktopGuide Guide = new DesktopGuide();
        public readonly Kitten Cat = new Kitten();
        public int Time;
        public Vec Here { get { return new Vec(Cat.x + Area.Left, Cat.y + Area.Top); } }
        public Trial(Partner role, float dpi, int hz)
        {
            Role = role; Scale = dpi; Hz = hz;
            Area = new RectangleF(-1440 * dpi, -171 * dpi, 1440 * dpi, 852 * dpi);
        }
        public Vec At(double x, double y) { return new Vec(Area.Left + x * Scale, Area.Top + y * Scale); }
        public void Step(Vec mouse) { Step(mouse, new FrameInput()); }
        public void Step(Vec mouse, FrameInput f)
        {
            f.reset = Time == 0;
            f.time = 1 + Time / (double)Hz;
            f.dt = 1.0 / Hz;
            f.x = mouse.X; f.y = mouse.Y;
            f.unit = Role.CatScale * Scale;
            f.width = Area.Width; f.height = Area.Height;
            f.demo = "";
            Vec old = Time == 0 ? new Vec() : Here;
            Guide.Cat(Cat, Role, Area, Scale, f);
            Assert(Guide.Alpha == 255, "unexpected fade");
            Assert(Area.Contains((float)Here.X, (float)Here.Y), "left work area");
            if (Time > 0)
            {
                double max = (Here - old).Length / Scale;
                Assert(max < 1 + 2700.0 / Hz, "teleport " + max);
            }
            Time++;
        }
        public void Wait(Vec p, double sec)
        {
            for (int i = 0; i < (int)Math.Round(sec * Hz); i++) Step(p);
        }
        public bool Clear(Vec p)
        {
            return !Guide.Footprint.IntersectsWith(new RectangleF(
                (float)p.X - 16 * Scale, (float)p.Y - 16 * Scale, 32 * Scale, 32 * Scale));
        }
        public void Assert(bool ok, string why)
        {
            if (!ok) throw new InvalidDataException(why + " role " + Role.Spot + " @" + Scale + " " + Hz + " Hz frame " + Time);
        }
    }

    static Partner Role(int spot, int size, int distance)
    {
        var p = Partner.New(0);
        p.Size = size; p.Spot = spot;
        return p;
    }

    static void IdleRest()
    {
        // Sitting must hold on all four sides of the pointer. Side-on, the
        // projected rest gap is larger than the follow threshold; the old rise
        // condition immediately stood the cat back up.
        foreach (Vec offset in new[] { new Vec(-420, 0), new Vec(420, 0), new Vec(0, -260), new Vec(0, 260) })
        {
            var t = new Trial(Role(Partner.Playful, 1, 0), 1, 60);
            Vec home = t.At(720, 430);
            Vec far = home + offset;
            t.Wait(home, .6);
            for (int i = 1; i <= 54; i++) t.Step(home + offset * (i / 54.0));
            int rises = 0, sitFrames = 0;
            string last = t.Cat.state;
            for (int i = 0; i < 4 * 60; i++)
            {
                t.Step(far);
                string now = t.Cat.state;
                if (now == "rise" && last != "rise") rises++;
                if (now == "sit") sitFrames++;
                last = now;
            }
            string where = offset.X + "," + offset.Y;
            t.Assert(rises == 0, "idle rest at " + where + " bounced into rise " + rises + " times");
            t.Assert(sitFrames >= 60, "idle rest at " + where + " never held a sit (" + sitFrames + " frames)");
            t.Assert(t.Cat.state == "sit", "idle rest at " + where + " did not stay seated (" + t.Cat.state + ")");
            if (offset.X == 0) continue;
            // Moving the pointer away must still make the seated cat rise and follow.
            Vec seat = t.Here, away = far + offset * .57;
            bool rose = false;
            for (int i = 1; i <= 60; i++)
            {
                t.Step(far + (away - far) * (i / 60.0));
                if (t.Cat.state == "rise") rose = true;
            }
            for (int i = 0; i < 60; i++)
            {
                t.Step(away);
                if (t.Cat.state == "rise") rose = true;
            }
            t.Assert(rose, "seated side rest did not rise when the pointer moved away");
            t.Assert((t.Here - seat).Length > 80, "seated side rest did not follow the pointer");
        }
    }

    static void FlickAfterRest()
    {
        foreach (int hz in new[] { 30, 60, 120 })
        foreach (int sign in new[] { -1, 1 })
        foreach (double seconds in new[] { .15, .96 })
        for (int phase = 0; phase < 6; phase++)
        {
            var play = new MousePlay();
            var start = new Vec(350, 188);
            var foot = new Vec(290, 172);
            int pause = (int)Math.Round((2 + phase * .029) * hz);
            int frames = (int)Math.Round(seconds * hz);
            bool flick = false;
            for (int i = -pause; i <= frames; i++)
            {
                var p = start + new Vec(sign * 307 * Math.Max(0, i) / (double)frames, 0);
                bool fell = play.Push(p, foot, 1.56, 1, (i + pause) / (double)hz, true);
                if (fell) throw new InvalidDataException("straight move became a circle");
                flick |= play.Flick;
            }
            if (flick != (seconds < .36))
                throw new InvalidDataException("flick after pause " + hz + " / " + phase + " / " + seconds);
        }
    }

    static void Selection()
    {
        var t = new Trial(Role(Partner.Smart, 1, 0), 1, 60);
        t.Guide.Distance = 0;
        Vec start = t.At(490, 360);
        t.Wait(start, 2);
        Vec dragStart = t.Here;
        for (int i = 0; i < 125; i++)
        {
            bool drag = i > 5 && i < 55;
            t.Step(start + new Vec(6 * Math.Max(0, Math.Min(49, i - 5)), 0),
                new FrameInput { press = i == 0 ? 1 : 0, leftHeld = i < 55, dragging = drag });
            t.Assert(t.Cat.hit == 0 && !t.Cat.ball, "drag generated a tap or yarn");
        }
        Vec p = start + new Vec(294, 0);
        t.Assert((t.Here - dragStart).Length > 70, "cat stayed frozen while text was dragged");
        t.Assert((t.Here - p).Length > 65, "cat came too close to the dragged selection");
        int hits = 0;
        for (int i = 0; i < 70; i++)
        {
            t.Step(p, new FrameInput { press = i == 0 ? 1 : 0 });
            if (t.Cat.hit == 1) hits++;
        }
        t.Assert(hits == 1, "short click after drag not restored");
    }

    static void PlayfulBehavior()
    {
        // Dragging over text in Playful must not fire the press-time swat; it
        // first hops about a body length away, then follows and pushes the yarn
        // ball from there so the hand/selection stays visible.
        var t = new Trial(Role(Partner.Playful, 1, 0), 1, 60);
        Vec start = t.At(500, 400);
        t.Wait(start, 2);
        Vec before = t.Here;
        double dragGap = 0;
        Vec dragAt = before, dragPoint = start;
        bool dragHopSeen = false;
        double maxDragLift = 0;
        for (int i = 0; i < 80; i++)
        {
            bool drag = i > 5;
            Vec p = start + new Vec(6 * Math.Max(0, Math.Min(49, i - 5)), 0);
            t.Step(p, new FrameInput { press = i == 0 ? 1 : 0, leftHeld = i < 55, dragging = drag, grab = drag, textCursor = true });
            t.Assert(t.Cat.hit == 0, "Playful text drag swatted");
            if (drag && i < 55)
            {
                t.Assert(t.Cat.ball, "Playful text drag lost the yarn ball");
                if (i == 50) { dragGap = (t.Here - p).Length; dragAt = t.Here; dragPoint = p; }
                if (t.Cat.Hopping) { dragHopSeen = true; maxDragLift = Math.Max(maxDragLift, t.Cat.HopLift); }
            }
        }
        t.Assert(dragHopSeen && maxDragLift > 10, "Playful text drag had no visible jump animation");
        t.Assert((t.Here - before).Length > 80, "Playful text drag did not follow");
        t.Assert(dragGap > 80, "Playful text drag did not hop a body length away (gap " + dragGap.ToString("F1") + ")");
        t.Assert(dragAt.Y < dragPoint.Y - 20, "horizontal drag should hop to the line above when there is room");

        // Near the top edge the hop must go below the pointer (away from edge).
        var e = new Trial(Role(Partner.Playful, 1, 0), 1, 60);
        Vec ep = new Vec(e.Area.Left + 400 * e.Scale, e.Area.Top + 70 * e.Scale);
        e.Wait(ep, 2);
        Vec eEnd = ep;
        for (int i = 0; i < 60; i++)
        {
            bool drag = i > 5;
            eEnd = ep + new Vec(4 * Math.Max(0, Math.Min(40, i - 5)), 0);
            e.Step(eEnd, new FrameInput { press = i == 0 ? 1 : 0, leftHeld = i < 55, dragging = drag, grab = drag, textCursor = true });
        }
        e.Assert(e.Here.Y > eEnd.Y + 20, "near top edge the cat should hop below the drag");

        // Near the left edge, a vertical drag must hop to the right.
        var l = new Trial(Role(Partner.Playful, 1, 0), 1, 60);
        Vec lp = new Vec(l.Area.Left + 70 * l.Scale, l.Area.Top + 400 * l.Scale);
        l.Wait(lp, 2);
        Vec lEnd = lp;
        for (int i = 0; i < 60; i++)
        {
            bool drag = i > 5;
            lEnd = lp + new Vec(0, 4 * Math.Max(0, Math.Min(40, i - 5)));
            l.Step(lEnd, new FrameInput { press = i == 0 ? 1 : 0, leftHeld = i < 55, dragging = drag, grab = drag, textCursor = true });
        }
        l.Assert(l.Here.X > lEnd.X + 20, "near left edge a vertical drag should hop to the right");

        // A short pointer move in Playful now starts following promptly (26px)
        // instead of waiting for the old 96px sit-watch threshold.
        var f = new Trial(Role(Partner.Playful, 1, 0), 1, 60);
        Vec fp = f.At(500, 400);
        f.Wait(fp, 2);
        Vec fBefore = f.Here;
        Vec away = fp - f.Here;
        if (away.Length < 1) away = new Vec(1, 0);
        Vec fp2 = fp + away * (48 / away.Length);
        f.Wait(fp2, 1.2);
        f.Assert((f.Here - fBefore).Length > 20, "Playful did not follow a short move away from the cat");

        // Continuous scrolling: the cat keeps the roll pose and overlays a
        // quick hop every couple of turns, with no standing/wind-up pause.
        var w = new Trial(Role(Partner.Playful, 1, 0), 1, 60);
        Vec wp = w.At(700, 400);
        w.Wait(wp, 2);
        int hops = 0, nonRoll = 0, rollStarts = 0;
        bool rolling = false, hopping = false;
        double maxWheelLift = 0;
        for (int i = 0; i < 60 * 7; i++)
        {
            w.Step(wp, new FrameInput { scroll = i % 3 == 0 ? 120 : 0 });
            if (!rolling && w.Cat.state == "roll") rollStarts++;
            rolling = w.Cat.state == "roll";
            bool h = w.Cat.WheelHopping;
            if (h && !hopping) hops++;
            hopping = h;
            if (w.Cat.Hopping) maxWheelLift = Math.Max(maxWheelLift, w.Cat.HopLift);
            if (rollStarts > 0 && !rolling) nonRoll++;
        }
        w.Assert(hops >= 4, "continuous scroll only hopped " + hops + " times");
        w.Assert(maxWheelLift > 10, "scroll hops had no visible jump arc");
        w.Assert(nonRoll <= 8, "continuous scroll left the roll pose for " + nonRoll + " frames");

        // Slow circling around a Playful cat must keep it following, not freeze
        // it in place watching (that is the Smart-mode behavior).
        var c = new Trial(Role(Partner.Playful, 1, 0), 1, 60);
        Vec cp = c.At(500, 400);
        c.Wait(cp, 2);
        double cu = c.Role.CatScale;
        Vec center = c.Here - new Vec(0, 42 * cu);
        Vec cBefore = c.Here;
        for (int i = 0; i < 95; i++)
        {
            double a = 2 * Math.PI * i / 90.0;
            c.Step(center + new Vec(Math.Cos(a) * 68 * cu, Math.Sin(a) * 68 * cu));
            c.Assert(c.Cat.state != "spinFall", "one Playful circle triggered dizzy");
        }
        c.Assert((c.Here - cBefore).Length > 25, "Playful cat froze while the pointer circled it");
    }

    static void Orbit()
    {
        int hz = 60;
        double lap = 1.05;
        // One close lap must not trigger the dizzy fall.
        {
            var t = new Trial(Role(Partner.Smart, 1, 0), 1f, hz);
            Vec p = t.At(500, 400);
            t.Wait(p, 2.5);
            double u = t.Role.CatScale;
            Vec center = t.Here - new Vec(0, 42 * u);
            for (int i = 0; i < (int)(lap * hz); i++)
            {
                double a = 2 * Math.PI * (i / (double)hz) / lap;
                t.Step(center + new Vec(Math.Cos(a) * 82 * u, Math.Sin(a) * 82 * u));
                t.Assert(t.Cat.state != "spinFall", "one lap already triggered dizzy");
            }
        }
        // Three close laps around a stationary cat do trigger it.
        {
            var t = new Trial(Role(Partner.Smart, 1, 0), 1f, hz);
            Vec p = t.At(500, 400);
            t.Wait(p, 2.5);
            double u = t.Role.CatScale;
            Vec center = t.Here - new Vec(0, 42 * u);
            bool fell = false;
            for (int i = 0; i < (int)(4.2 * hz); i++)
            {
                double a = 2 * Math.PI * (i / (double)hz) / lap;
                t.Step(center + new Vec(Math.Cos(a) * 82 * u, Math.Sin(a) * 82 * u));
                if (t.Cat.state == "spinFall") { fell = true; break; }
            }
            t.Assert(fell, "three close laps did not make the cat dizzy");
        }
        // Three wide laps (the pointer is far from the cat) must not trigger it.
        {
            var t = new Trial(Role(Partner.Smart, 1, 0), 1f, hz);
            Vec p = t.At(500, 400);
            t.Wait(p, 2.5);
            double u = t.Role.CatScale;
            Vec center = t.Here - new Vec(0, 42 * u);
            for (int i = 0; i < (int)(3.3 * hz); i++)
            {
                double a = 2 * Math.PI * (i / (double)hz) / lap;
                t.Step(center + new Vec(Math.Cos(a) * 190 * u, Math.Sin(a) * 190 * u));
                t.Assert(t.Cat.state != "spinFall", "wide circle triggered dizzy");
            }
        }
    }

    static void ClickRelease()
    {
        var t = new Trial(Role(Partner.Smart, 1, 0), 1, 60);
        Vec p = t.At(751, 401);
        t.Wait(p, 2.7);
        int hits = 0;
        for (int i = 0; i < 90; i++)
        {
            bool down = i < 6;
            t.Step(p, new FrameInput { press = i == 0 ? 1 : 0, leftHeld = down });
            if (down) t.Assert(t.Cat.hit == 0 && t.Cat.state != "pawLeft", "left fired before release");
            if (t.Cat.hit == 1) hits++;
        }
        t.Assert(hits == 1, "left release did not swat");
    }

    static void Fixed()
    {
        foreach (int spot in new[] { 0, 1, 2, 3, 4 })
        {
            var role = Role(spot, 1, 0);
            role.Pin = new Point(-435, 373);
            var t = new Trial(role, 1.25f, 60);
            t.Step(t.At(49, 816));
            Vec first = t.Here;
            for (int i = 0; i < 220; i++)
            {
                Vec p = t.At(700 + Math.Cos(i * .1) * 600, 400 + Math.Sin(i * .09) * 370);
                t.Step(p, new FrameInput { scroll = i % 14 == 0 ? 120 : 0, press = i % 30 == 0 ? 1 : 0 });
                t.Assert((first - t.Here).Length < .25, "fixed feet drifted");
            }
        }
    }

    static void SmartOffice()
    {
        foreach (int distance in new[] { 0, 1, 2 })
        {
            var t = new Trial(Role(Partner.Smart, 1, distance), 1.5f, 60);
            t.Guide.Distance = distance;
            Vec p = t.At(861, 430);
            t.Wait(p, 3.5);
            Vec seat = t.Here;
            int rightPaw = 0, rolls = 0;
            bool rolling = false;
            for (int i = 0; i < 60 * 4; i++)
            {
                double time = i / 60.0;
                Vec pos = t.At(861 + Math.Sin(8 * time) * 7, 430 + Math.Cos(10 * time) * 4);
                if (time >= 2 && time < 3) pos = t.At(861 - (time - 2) * 550, 430);
                t.Step(pos, new FrameInput
                {
                    press = i == 0 ? 2 : i == 120 ? 1 : 0,
                    menu = i < 30,
                    scroll = time >= 1 && time < 2 && i % 4 == 0 ? 120 : 0,
                    dragging = time >= 2 && time < 3,
                    precision = time >= 2 && time < 3,
                    noPointer = time >= 3
                });
                if (t.Cat.hit == 2) rightPaw++;
                if (!rolling && t.Cat.state == "roll") rolls++;
                rolling = t.Cat.state == "roll";
                // During a text drag the cat now follows at a wider berth;
                // jitter, menu and scroll before the drag must still hold the
                // seat. The drag itself is checked after the loop.
                if (time < 2)
                    t.Assert((t.Here - seat).Length < 2.8 * t.Scale, "jitter, menu or scroll moved a resting pet");
            }
            t.Assert(rightPaw == 1 && rolls == 1, "expected a right swat and one wheel response");
            t.Assert((t.Here - seat).Length > 80 * t.Scale, "smart mode did not follow during text drag");
            Vec away = t.At(120, 170);
            t.Wait(away, 5);
            t.Assert((t.Here - seat).Length > 260 * t.Scale, "did not resume following");
            t.Assert(t.Clear(away), "covered click " + t.Guide.Footprint);
            if (distance == 2) t.Assert((t.Here - away).Length > 84 * t.Scale, "lost wide clearance");
            Vec under = t.Here - new Vec(0, 32 * t.Scale);
            t.Wait(under, 5);
            t.Assert(t.Clear(under), "did not step away from pointer");
        }
    }

    static void Reduce(){
        var t = new Trial(Role(Partner.Smart, 1, 0), 1, 60);
        Vec p = t.At(700, 402);
        t.Wait(p, 2);
        for (int i = 0; i < 120; i++)
        {
            t.Step(p, new FrameInput { press = i == 0 ? 1 : i == 30 ? 2 : 0, scroll = i == 60 ? 120 : 0, reduced = true });
            t.Assert(t.Cat.hit == 0 && t.Cat.state != "roll", "reduced mode reacted");
        }
    }

    public static void Verify()
    {
        IdleRest();
        FlickAfterRest();
        Selection();
        PlayfulBehavior();
        Orbit();
        ClickRelease();
        Fixed();
        SmartOffice();
        Reduce();
        Console.WriteLine("Guide: flick, Smart drag-follow, Playful drag/wheel/follow, 3-lap close orbit, release click, fixed pins, smart office and reduce motion OK.");
    }
}
