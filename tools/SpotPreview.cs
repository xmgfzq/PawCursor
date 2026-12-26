using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Quick visual check for Huang Wuyi's coat pattern. Build it from the repo
// root with tools\preview-spots.ps1, then open preview\idle-front.png and
// preview\stumble-0.84.png (the fall exposes the belly).
internal static class SpotPreview
{
    static void Save(string dir, string name, Posture pose, bool outline)
    {
        using (var bmp = new Bitmap(512, 512, PixelFormat.Format32bppPArgb))
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Transparent);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TranslateTransform(256f, 512f * .73f);
            g.ScaleTransform(2.25f, 2.25f);
            using (var cat = new Cat(2))
                cat.Draw(g, 14, pose, 0.84, outline);
            bmp.Save(Path.Combine(dir, name + ".png"), ImageFormat.Png);
        }
    }

    static void Main(string[] args)
    {
        string dir = args.Length > 0 ? args[0] : Path.Combine(Environment.CurrentDirectory, "preview", "out");
        Directory.CreateDirectory(dir);

        float[] yaws = { 0f, -0.65f, -1.30f, -2.30f, 3.14159f };
        string[] names = { "front", "threequarter", "side", "back34", "back" };
        for (int v = 0; v < 5; v++)
        {
            Posture p = Moves.Idle(0.84); p.yaw = yaws[v];
            Save(dir, "idle-" + names[v], p, false);
            p = Moves.Sit(0.84, false); p.yaw = yaws[v];
            Save(dir, "sit-" + names[v], p, false);
        }
        Save(dir, "idle-front-outline", Moves.Idle(0.84), true);
        Save(dir, "sit-front-outline", Moves.Sit(0.84, false), true);

        // Belly-exposing fall: the abdomen patch lives on the underside, so it
        // should not show in the upright views but should appear here. The
        // .84 frame is where the white belly and the patch are clearest.
        Posture fall = Moves.Stumble(.84);
        Save(dir, "stumble-0.84", fall, false);
        Posture roll = Moves.Roll(.66);
        Save(dir, "roll-0.66", roll, false);
    }
}
