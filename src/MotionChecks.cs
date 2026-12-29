using System;
using System.Drawing;
using System.IO;

// Exercise the normal desktop rules too. The short --test showcase uses
// fastRest, which intentionally skips hover behavior and autonomous play.
internal static class MotionChecks
{
    static void Require(bool valid, int hz, string message)
    {
        if (!valid)
            throw new InvalidDataException("Motion at " + hz + " Hz: " + message);
    }

    // The cursor stops early in a long chase. Sitting, dozing and the busy
    // cursor pose must all wait for the kitten to arrive and come to rest.
    static void CheckArrival(int hz, bool busy, bool redirect, bool wake)
    {
        var cat = new Kitten();
        // Leave time for the optional grooming animation before sleep.
        int settleFrames = (wake ? 17 : 3) * hz;
        bool ran = false;
        int quiet = 0;
        for (int i = -settleFrames; i < 12 * hz; i++)
        {
            bool turn = redirect && i >= hz;
            var sample = new FrameInput
            {
                time = 1 + (i + settleFrames) / (double)hz, dt = 1.0 / hz,
                reset = i == -settleFrames, width = 3840, height = 2160, unit = 1.16,
                x = i < 0 ? 130 : turn ? 260 : 3580, y = i < 0 ? 130 : 1980,
                busy = busy && i >= 0, demo = ""
            };
            double x = cat.x, y = cat.y;
            if (i == 0)
                Require(cat.state == (wake ? "sleep" : "sit"), hz, "chase must start at rest");
            cat.Step(sample);
            if (i < 0) continue;
            double step = Math.Abs(cat.x - x) + Math.Abs(cat.y - y);
            if (i == 0 || cat.state == "rise" || cat.state == "wake")
                Require(step < .01, hz, "moved before standing up");
            ran |= cat.state == "run";
            bool resting = cat.state == "sit" || cat.state == "loading" ||
                cat.state == "lieDown" || cat.state == "sleep";
            if (resting)
            {
                double gap = Pursuit.Visible(cat.path.cursor - cat.path.center);
                Require(gap < 58 && !cat.path.pivoting, hz, "rested before reaching the pointer");
                Require(step < .01, hz, "sliding at rest");
            }
            quiet = cat.state == (busy ? "loading" : "sit") ? quiet + 1 : 0;
            if (quiet >= hz) break;
        }
        Require(ran && quiet >= hz, hz, "long chase did not finish at rest");
    }

    static void CheckGrooming(int hz)
    {
        using (var model = new Cat(2))
        {
            foreach (string demo in new[] { "wash", "knead", "switch" })
            {
                var cat = new Kitten();
                bool left = false, right = false, brushed = false;
                for (int i = -2 * hz; i < 3 * hz; i++)
                {
                    string command = i == 0 ? (demo == "switch" ? "wash" : demo) : "";
                    if (demo == "switch" && i == (int)(.82 * hz)) command = "knead";
                    cat.Step(new FrameInput {
                        time = 3 + (double)i / hz, dt = 1.0 / hz, reset = i == -2 * hz,
                        width = 240, height = 240, unit = 1.16, x = 124, y = 158, demo = command
                    });
                    if (i < 0) continue;
                    Posture pose = cat.pose;
                    bool knead = cat.state == "knead";
                    Require(model.PawsClear(pose, knead) && model.PawsClear(pose.Mirror(), knead),
                        hz, demo + " paw overlap at frame " + i);
                    left |= knead && pose.fl.y > 5 && pose.fr.y < 1;
                    right |= knead && pose.fr.y > 5 && pose.fl.y < 1;
                    brushed |= cat.state == "wash" && pose.fl.y > 48;
                }
                if (demo == "wash") Require(brushed, hz, "missing cheek wipe");
                if (demo == "knead") Require(left && right, hz, "missing alternating presses");
            }
        }
    }

    // Exercise the same commands as Studio, starting upright and seated.
    // During sleep the kitten deliberately folds its wrists under its chest.
    static void CheckStudioActions(int hz)
    {
        using (var model = new Cat(2))
        foreach (int start in new[] { hz / 2, 2 * hz })
        foreach (string demo in new[] { "pounce", "meow", "pawLeft", "pawRight", "pawBoth",
            "roll", "purr360", "spinFall", "sleep", "wake", "swats3",
            "pet", "startle", "earScratch", "peekBug", "stretch", "loading", "idle", "sit" })
        {
            var cat = new Kitten();
            bool seen = false, woke = false;
            int hits = 0;
            double peakSwing = 0;
            for (int i = -start; i < (demo == "sleep" ? 8 : 4) * hz; i++)
            {
                cat.Step(new FrameInput {
                    time = 3 + (double)i / hz, dt = 1.0 / hz, reset = i == -start,
                    accessory = start == hz / 2 ? 1 : 2, hat = true,
                    width = 240, height = 240, unit = 1.16, x = 124, y = 158, demo = i == 0 ? demo : ""
                });
                if (i < 0) continue;
                double swing = cat.pose.cloth.Length;
                Require(cat.pose.drape.End.Length < 4.25, hz, demo + " cloth constraint diverged");
                Require(swing < 16, hz, demo + " unstable wardrobe motion");
                peakSwing = Math.Max(peakSwing, swing);
                if (cat.hit != 0) hits = 10 * hits + cat.hit;
                seen |= cat.state == demo;
                woke |= cat.state == "wake";
                bool upright = cat.state != "sleep" && cat.state != "wake" && cat.state != "lieDown";
                Require(model.PawsClear(cat.pose, upright) && model.PawsClear(cat.pose.Mirror(), upright),
                    hz, demo + " paw overlap at frame " + i);
                if (demo == "swats3" && i >= 2 * hz) break;
                if (seen && cat.state != demo && (demo != "sleep" || (woke && cat.state != "wake"))) break;
            }
            Require(demo == "swats3" ? hits == 123 : seen, hz, demo + " did not play");
            if (demo == "purr360" || demo == "spinFall")
                Require(peakSwing > .5, hz, demo + " wardrobe stayed rigid");
            if (demo == "sleep") Require(woke, hz, "preview skipped waking up");
        }

        // Requests made mid-roll or mid-tumble used to be silently lost.
        foreach (string first in new[] { "roll", "purr360", "spinFall", "wash", "knead", "sleep" })
        {
            var cat = new Kitten();
            int hits = 0;
            for (int i = -hz; i < 3 * hz; i++)
            {
                cat.Step(new FrameInput {
                    time = 2 + (double)i / hz, dt = 1.0 / hz, reset = i == -hz,
                    width = 240, height = 240, unit = 1.16, x = 124, y = 158,
                    demo = i == 0 ? first : i == hz / 3 ? "swats3" : ""
                });
                if (cat.hit != 0) hits = 10 * hits + cat.hit;
            }
            Require(hits == 123, hz, first + " interrupted triple swat");
        }
    }

    // The auto-start Run entry must be exactly the quoted executable and must
    // never pick up one-off launch flags such as --test. Registry writes are
    // deliberately not exercised here: --test must not touch the registry.
    static void CheckAutoStartCommand()
    {
        if (AutoStartRegistration.RunKey != @"Software\Microsoft\Windows\CurrentVersion\Run")
            throw new InvalidDataException("Auto-start: unexpected Run key");
        if (AutoStartRegistration.ValueName != "PawCursor")
            throw new InvalidDataException("Auto-start: unexpected value name");
        string exe = @"C:\Program Files\PawCursor\PawCursor.exe";
        if (AutoStartRegistration.Command(exe) != "\"" + exe + "\"")
            throw new InvalidDataException("Auto-start: executable path is not quoted");
        if (AutoStartRegistration.Command("") != null ||
            AutoStartRegistration.Command(null) != null ||
            AutoStartRegistration.Command("C:\\bad\"path.exe") != null)
            throw new InvalidDataException("Auto-start: invalid path accepted");
    }

    // The lure must sit far enough past the virtual screen edge that the whole
    // kitten sprite (including a settling rest radius of up to 54) is outside.
    static void CheckCursorLureTargets()
    {
        double[] scales = { .7, 1.16, 1.54 };
        double[] dpis = { 1, 1.25, 1.5, 2, 3 };
        Rectangle[] areas =
        {
            new Rectangle(0, 0, 1920, 1080),
            new Rectangle(-1920, 0, 3840, 1080),
            new Rectangle(0, -200, 2560, 1440),
            new Rectangle(0, 0, 800, 600)
        };
        foreach (double scale in scales)
        foreach (double dpi in dpis)
        {
            double unit = scale * dpi;
            double side = Math.Min(960, Math.Ceiling(216 * unit));
            foreach (Rectangle area in areas)
            {
                double[] xs = { area.Left + 5, area.Left + area.Width * .5, area.Right - 5 };
                double[] ys = { area.Top + 5, area.Top + area.Height * .5, area.Bottom - 5 };
                foreach (double x in xs)
                foreach (double y in ys)
                {
                    Point target = CursorLure.OffscreenTarget(area, x, y, unit, side);
                    bool left = x < area.Left + area.Width * .5;
                    double worstCenter = left
                        ? target.X + CursorLure.MaxRestRadius * unit
                        : target.X - CursorLure.MaxRestRadius * unit;
                    double windowLeft = worstCenter - side * .5;
                    double windowRight = worstCenter + side * .5;
                    bool outside = left ? windowRight <= area.Left : windowLeft >= area.Right;
                    if (!outside)
                        throw new InvalidDataException("Auto-hide: lure leaves the kitten on screen at " +
                            scale + "x" + dpi + " in " + area);
                    if (target.Y < area.Top || target.Y > area.Bottom)
                        throw new InvalidDataException("Auto-hide: lure target left the vertical desktop range");
                }
            }
        }
    }

    static void CheckCursorHideWatch(int hz)
    {
        double dt = 1.0 / hz;
        // A short hide (typing, a fullscreen transition) must not lure the cat.
        var watch = new CursorHideWatch();
        int brief = (int)Math.Floor(.35 * hz);
        for (int i = 0; i < brief; i++)
            Require(!watch.Step(false, dt), hz, "auto-hide started before the debounce");
        Require(!watch.Step(true, dt), hz, "auto-hide survived the pointer coming back");
        Require(!watch.Away, hz, "auto-hide stayed armed after a brief hide");

        // A sustained hide does lure it, no earlier than HideDelay.
        int hidden = 0;
        while (!watch.Away && hidden < hz * 2)
        {
            watch.Step(false, dt);
            hidden++;
        }
        Require(watch.Away, hz, "auto-hide never started");
        Require(hidden * dt >= CursorHideWatch.HideDelay - 1e-9, hz, "auto-hide started too early");

        // Visibility shorter than ShowDelay is ignored, even if it then hides.
        int blip = 0;
        while (blip * dt + dt < CursorHideWatch.ShowDelay - .02)
        {
            Require(watch.Step(true, dt), hz, "auto-hide let the kitten back too early");
            blip++;
        }
        Require(watch.Away, hz, "auto-hide released on a visibility blip");
        Require(watch.Step(false, dt), hz, "auto-hide released when the pointer hid again");

        // Stable visibility brings the kitten back, no earlier than ShowDelay.
        int shown = 0;
        while (watch.Away && shown < hz * 2)
        {
            watch.Step(true, dt);
            shown++;
        }
        Require(!watch.Away, hz, "auto-hide never released");
        Require(shown * dt >= CursorHideWatch.ShowDelay - 1e-9, hz, "auto-hide released too early");

        // A fresh start (after pause/resume or a recreated surface) restarts
        // the debounce rather than inheriting time from before.
        var restarted = new CursorHideWatch();
        for (int i = 0; i < brief; i++)
            restarted.Step(false, dt);
        restarted.Step(false, dt, true);
        restarted.Step(false, dt);
        Require(!restarted.Away, hz, "fresh timers did not restart the hide debounce");
    }

    // Drive the real kitten with the same lure target the desktop uses. It must
    // leave the screen while the pointer is hidden, stay out for as long as the
    // hide lasts, then run back to the pointer once visibility is stable.
    static void CheckAutoLure(int hz)
    {
        double dt = 1.0 / hz;
        var area = new Rectangle(0, 0, 1920, 1080);
        double unit = 1.16;
        double side = Math.Min(960, Math.Ceiling(216 * unit));
        var cat = new Kitten();
        var watch = new CursorHideWatch();
        bool away = false, sawAway = false, sawHome = false;
        Point target = Point.Empty;
        const double hideAt = 2.0, showAt = 7.0;
        int frames = (int)(10.6 * hz);
        for (int i = 0; i < frames; i++)
        {
            double t = (double)i / hz;
            bool visible = t < hideAt || t >= showAt;
            bool wasAway = away;
            away = watch.Step(visible, dt);
            if (away && !wasAway)
                target = CursorLure.OffscreenTarget(area, cat.x, cat.y, unit, side);
            double px = away ? target.X : 900;
            double py = away ? target.Y : 600;
            cat.Step(new FrameInput
            {
                time = 1 + t + 300, dt = dt, x = px, y = py,
                width = area.Width, height = area.Height, unit = unit,
                toy = 0, toyReaction = false, demo = "", reset = i == 0
            });
            bool fullyOut = cat.x + side * .5 <= 0 || cat.x - side * .5 >= area.Width;
            if (t >= 5.0 && t < showAt - .05)
            {
                Require(fullyOut, hz, "lured kitten came back while the pointer stayed hidden");
                sawAway = true;
            }
            if (t >= 10.2)
            {
                Require(cat.x + side * .5 > 0 && cat.x - side * .5 < area.Width,
                    hz, "kitten did not return to the screen");
                double gap = Pursuit.Visible(cat.path.cursor - cat.path.center);
                Require(gap < 90, hz, "kitten did not reach the pointer after returning (gap " +
                    gap.ToString("F1") + ")");
                sawHome = true;
            }
        }
        Require(sawAway, hz, "auto-hide simulation did not cover the hidden window");
        Require(sawHome, hz, "auto-hide simulation did not cover the return window");
    }

    public static void Verify()
    {
        CheckAutoStartCommand();
        CheckCursorLureTargets();
        foreach (int hz in new[] { 30, 60, 120 })
        {
            CheckCursorHideWatch(hz);
            CheckAutoLure(hz);
            CheckGrooming(hz);
            CheckStudioActions(hz);
            CheckArrival(hz, false, false, false);
            CheckArrival(hz, true, false, false);
            CheckArrival(hz, false, true, false);
            CheckArrival(hz, false, false, true);
            var cat = new Kitten();
            for (int scenario = 0; scenario < 5; scenario++)
            {
                bool ran = false, sat = false, stroked = false, rolled = false;
                int contacts = 0;
                for (int i = 0; i < 5 * hz; i++)
                {
                    double t = (double)i / hz;
                    var sample = new FrameInput
                    {
                        time = 1 + scenario * 5 + t, dt = 1.0 / hz, reset = i == 0,
                        width = 1920, height = 1080, unit = 1.16, x = 680, y = 410,
                        demo = ""
                    };
                    switch (scenario)
                    {
                        case 0: // Cross the feet and come to rest.
                            sample.x += Math.Round(250 * Math.Min(1, t));
                            break;
                        case 1: // Move up from the paws and stroke the head.
                            sample.x += Math.Round((33 + 28 * Math.Sin(t * 8)) * Math.Min(1, 2 * t));
                            sample.y -= Math.Round(59 * Math.Min(1, 2 * t));
                            break;
                        case 2: // Alternating left, right, both at 10 clicks/s.
                            int spacing = hz / 10;
                            if (i % spacing == 0 && i / spacing < 17)
                                sample.press = 1 + (i / spacing) % 3;
                            break;
                        case 3: // Roll while finishing a turn.
                            sample.x += Math.Round(240 * Math.Min(t, 1.25));
                            if (i == 2 * hz) sample.scroll = 120;
                            break;
                        case 4:
                            if (i % hz == 0 && i >= hz && i <= 3 * hz)
                                sample.press = i / hz;
                            break;
                    }
                    cat.Step(sample);
                    ran |= cat.state == "run";
                    sat |= cat.state == "sit";
                    stroked |= cat.state == "pet";
                    rolled |= cat.state == "roll";
                    Require(!double.IsNaN(cat.x + cat.y + cat.pose.yaw) &&
                        Math.Abs(cat.x) < 2000 && Math.Abs(cat.y) < 1200, hz, "invalid transform");
                    if (cat.hit == 0) continue;
                    Require(cat.hit == 1 + contacts % 3, hz, "contact order");
                    contacts++;
                    if (scenario != 4) continue;
                    double nominal = cat.hit == 3 ? .208 : .168;
                    double elapsed = (i + 1.0) / hz - contacts;
                    Require(elapsed >= nominal - .0001 && elapsed < nominal + 1.0 / hz, hz, "contact timing");
                    Posture p = cat.pose;
                    V tip = cat.hit == 3 ? (p.fl + p.fr) * .5 : p.Foot(cat.hit - 1);
                    V ground = p.offset + (Pursuit.Right(p.yaw) * tip.x +
                        Pursuit.Forward(p.yaw) * (tip.z + 1.8)) / Math.Sqrt(p.scale);
                    double dx = cat.x + ground.x * sample.unit - sample.x;
                    double dy = cat.y + ground.z * sample.unit * Axes.Below - sample.y;
                    Require(dx * dx + dy * dy < 1 && tip.y < .01, hz, "paw missed the pointer");
                }
                if (scenario == 0) Require(ran && sat && !stroked, hz, "false pet while chasing");
                if (scenario == 1) Require(stroked && !ran, hz, "pet gesture");
                if (scenario == 2) Require(contacts == 17, hz, "dropped click in burst");
                if (scenario == 3) Require(rolled && sat && !cat.path.pivoting, hz, "stuck after roll");
                if (scenario == 4) Require(contacts == 3, hz, "lost single click");
            }
        }
    }
}

internal sealed partial class Cat
{
    // Project both ellipsoids onto a separating axis using the solved wrist
    // orientation, so a hidden paw cannot pass the test just by being occluded.
    static double Extent(V radii, V axis)
    {
        return new V(radii.x * axis.x, radii.y * axis.y, radii.z * axis.z).Length;
    }

    internal bool PawsClear(Posture pose, bool checkChest)
    {
        p = pose;
        Solve();
        V skull = Posture.SkullRadii * headSize;
        for (int i = 0; i < 2; i++)
        {
            V d = face.Inverse(pawCenters[i] - head);
            V n = new V(d.x / (skull.x * skull.x), d.y / (skull.y * skull.y),
                d.z / (skull.z * skull.z)).Unit(V.Z);
            double pad = Extent(Posture.PawRadii, pawAxes[i].Inverse(face.Transform(n)));
            if (d.Dot(n) < Extent(skull, n) + pad) return false;
            if (!checkChest) continue;
            V delta = pawCenters[i] - chest;
            double shoulder = (14.65 + 1.75 * stand) * Ease.Bound(Math.Pow(29 / length, .25), .93, 1.13);
            if (delta.Length < shoulder + Extent(Posture.PawRadii,
                pawAxes[i].Inverse(delta.Unit(V.Z)))) return false;
        }
        return true;
    }
}
