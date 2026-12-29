using System;

// Wearables use the same oriented solids, z buffer and lighting as the cat.
// Part numbers above the last tail joint are reserved for fabric materials.
internal sealed partial class Cat
{
    const int Hood = Tail + Segments + 1, Crown = Hood + 1, Cuff = Hood + 2,
        Snow = Hood + 3, Pine = Hood + 4, Piping = Hood + 5, Wine = Hood + 6,
        BerryPom = Hood + 7, Knot = Hood + 8, CheckBand = Hood + 9, Fold = Hood + 10, Wrap = Hood + 11, Hem = Hood + 12, Strip = Hood + 13;
    const int Links = 11;
    readonly V[] clothPath = new V[Links + 1];
    readonly Axes[] clothFrame = new Axes[Links + 1];
    Axes collarAxes;
    V collar, tieRoot;

    // The plane is in head space, so the opening turns away with the muzzle.
    bool HoodOpening(double x, double y, double z)
    {
        return x * face.nose.x + y * face.nose.y + z * face.nose.z > 9 * headSize;
    }

    V AboveFloor(V v, double r)
    {
        return v + Axes.Camera.up * Math.Max(0, r + p.offset.y - v.Dot(Axes.Camera.up));
    }

    static V Outside(V v, V origin, double radius, V fallback)
    {
        V diff = v - origin;
        return diff.Squared < radius * radius ? origin + diff.Unit(fallback) * radius : v;
    }

    void WoolBall(V origin, double radius, int material)
    {
        Ball(origin, (float)radius, material);
        for (int i = 0; i < 18; i++)
        {
            double h = (i+.5)/9 - 1, r = Math.Sqrt(1-h*h);
            V tuft = face.Project(r*Math.Cos(2.4*i), h, r*Math.Sin(2.4*i));
            Ball(origin + tuft*(radius*.79), (float)(radius*.29), material);
        }
    }

    void BuildHood()
    {
        double s = headSize;
        Oval(head, face, 22.4*s, 18.2*s, 19.5*s, Hood);
        for (int i = 0; i < 44; i++)
        {
            double a = i * Ease.Tau / 44;
            V rim = head + face.Project(19.7*Math.Cos(a), 16*Math.Sin(a), 9.3)*s;
            Ball(rim, (float)(3.05*s), Cuff);
        }

        // Fold the point sideways as the head rolls onto the floor.
        V basePoint = head + face.Project(0, 11, -2)*s;
        V tip = head + face.Project(3 + p.cloth.z*.85, 32.5 + p.cloth.y, -3)*s;
        tip -= Axes.Camera.up.Reject(face.up)*3.4;
        double press = Math.Max(0, 6 + p.offset.y - tip.Dot(Axes.Camera.up));
        tip = AboveFloor(tip - face.nose * (press*.8) + face.side * (press*.55), 5.8);
        tip = AboveFloor(Outside(tip, head, 22*s, face.nose*(-1)), 5.8);
        for (int i = 0; i <= 10; i++)
        {
            double t = i / 10.0;
            double r = (17.3 - 14.9*t)*s;
            V pos = AboveFloor(V.Mix(basePoint, tip, t*(.85+.15*t)), Math.Min(r, 6));
            Oval(pos, face, r, 4.6*s, .79*r, Crown);
        }
        WoolBall(tip, 5.7*s, Snow);
    }

    // Lift the rear arc over the shoulder surface, tapering towards the
    // throat. Follow the neck axis when the animal lies on its side.
    V FitNape(V pos, V axis, double back, double pad)
    {
        if (back <= 0) return pos;
        double rise = 0;
        for (int i = 0; i < backSpine.Length; i++)
        {
            V diff = backSpine[i]-pos;
            double height = diff.Dot(axis);
            double reach = backRadius[i]+pad;
            double disc = reach*reach - diff.Squared + height*height;
            if (disc > 0) rise = Math.Max(rise, height+Math.Sqrt(disc));
        }
        return pos + axis*(Ease.Ramp(back, 0, .74)*Math.Min(rise, 10));
    }

    readonly V[] backSpine = new V[6];
    readonly double[] backRadius = new double[6];

    // Reuse the circle samples across all poses. A ring only needs its
    // tangent and outward normal rotated into the current neck frame.
    const int RingCount = 30;
    static readonly V[] ringSamples = MakeRing();
    static V[] MakeRing()
    {
        var result = new V[RingCount];
        for (int i = 0; i < RingCount; i++)
        {
            double a = i * Ease.Tau / RingCount;
            result[i] = new V(Math.Sin(a), Math.Cos(12*a), Math.Cos(a));
        }
        return result;
    }

    void BuildNeckwear()
    {
        bool scarf = p.accessory == 2;
        // As the shoulders collapse, follow the actual neck rather than the
        // standing pose. Keep the rim below the chin throughout the fall.
        V joint = (head-chest).Unit(body.up);
        double folded = Ease.Ramp(joint.Dot(body.up), .86, .55);
        V axis = V.Mix(body.up, joint, .48 + .52*folded).Unit(body.up);
        V right = body.side.Reject(axis).Unit(body.side);
        collarAxes = new Axes(right, axis, axis.Cross(right));
        collar = V.Mix(chest, head, .31) + body.nose * 1.6;
        // A short neck in a fall still needs a gap between the band and
        // the shoulder. Expand around it instead of retreating into the torso.
        double room = Math.Min(19.6, .91*(head-chest).Length);
        collar -= joint * Math.Max(0, room - (head-collar).Dot(joint));
        double radius = (scarf ? 13.55 : 13.15) + .92*folded;
        V end = p.drape.End;
        double trail = Ease.Bound(end.x - (scarf && end.Squared > 0 ? .75 : 0), -2, 2);
        for (int i = 0; i < RingCount; i++)
        {
            V sample = ringSamples[i];
            double front = sample.z;
            Axes ring = new Axes(right*front - collarAxes.nose*sample.x, axis,
                right*sample.x + collarAxes.nose*front);
            V pos = FitNape(collar + ring.nose*radius, axis, .24-front, scarf ? 2 : 1.45);
            pos -= axis*(folded*Ease.Ramp(front, .2, .9)*2.4);
            if (scarf)
            {
                double cross = 1.9*sample.x - 2.6*front;
                Oval(pos + axis*(1.7 + cross*.54), ring, 3.65, 3.1, 2.12, Wine);
                Oval(pos + axis*(cross-1) + ring.nose*.96, ring, 3.65, 3.3, 2.12, Fold);
            }
            else
            {
                Oval(pos, ring, 3.35, 2.6, 1.7, front < -.82 ? CheckBand : Pine);
                Ball(pos - axis*(2+.42*sample.y), 1.18f, Piping);
                Oval(pos + axis*2.15, ring, 3, 1.3, 1.7, CheckBand);
            }
        }
        tieRoot = collar + collarAxes.Project(0, (scarf ? -3.8 : -3.4)-folded*2.1, radius + 3.4);
        if (!scarf)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                V corner = tieRoot;
                for (int i = 0; i <= 14; i++)
                {
                    double t = i/14.0;
                    Axes frame = collarAxes.Turn(side*(.16 + .86*t), 0, 0);
                    double flutter = t*t*(.66*side*trail + p.cloth.y*.8);
                    V mid = collar - axis*(2.1*folded) + frame.nose*(radius + 2.15 + 2.4*t + .48*flutter) - axis*(.6 + 4.4*t + flutter);
                    Oval(mid, frame, 1.9, 1.55+4.45*t, 1.36, Pine);
                    corner = mid - axis*(1 + 4.45*t + .66*Math.Sin(24*t)) + frame.nose*1.12;
                    Ball(corner, 1.18f, Piping);
                }
                V ball = corner - axis*1.3 + right*(trail*.55) - Axes.Camera.up*.85;
                V bob = FitFabric(ball, right, 0, 2.16);
                V stem = bob-corner;
                if (stem.Squared > 8)
                    for (int k = 1; k < 5; k++) Ball(corner + stem*(k*.2), .94f, Piping);
                Ball(bob, 2.16f, Piping);
            }
        }
        BuildStrip(scarf);
        if (!scarf) Oval(tieRoot + collarAxes.nose*1.1, collarAxes, 3.55, 2.82, 2.36, Knot);
        if (scarf)
        {
            Axes knot = collarAxes.Turn(0, 0, -.28 + .06*trail);
            for (int i = -3; i <= 3; i++)
                Oval(tieRoot + knot.Project(i*1.12,.5,1.45), knot, 1.28, 3.65-.08*i*i, 2.8, Wrap);
            V pom = tieRoot + collarAxes.Project(-7.8 + .77*trail, -1.0 + end.z*.55, 2.3)
                - Axes.Camera.up*(2+.45*p.cloth.y);
            pom = FitFabric(pom, right, 0, 4.3);
            for (int i = 1; i < 8; i++) Ball(V.Mix(tieRoot, pom, i/8.0), 1.4f, Wine);
            WoolBall(pom, 4.61, BerryPom);
        }
    }

    // A capsule around each foreleg, including the wrist. Test the closest
    // point of the ribbon cross-section, not only its centre.
    static V Separate(V pos, V side, double half, V obstacle, double radius, V normal)
    {
        V diff = obstacle-pos;
        if (diff.Squared >= (radius+half)*(radius+half)) return pos;
        V edge = side*Ease.Bound(diff.Dot(side), -half, half);
        V gap = edge-diff;
        if (gap.Squared >= radius*radius) return pos;
        return pos + gap.Unit(normal)*(radius-gap.Length);
    }

    V FitFabric(V pos, V side, double half, double thickness)
    {
        V normal = collarAxes.nose;
        pos = Separate(pos, side, half, chest, 13.8+thickness, normal);
        pos = Separate(pos, side, half, head, 17*headSize+thickness, normal);
        for (int j = 0; j < 2; j++)
        {
            V upper = knees[j]-mounts[j];
            double u = Ease.Limit((pos-mounts[j]).Dot(upper)/Math.Max(upper.Squared,.01));
            pos = Separate(pos, side, half, mounts[j]+upper*u, 8.2-1.8*u+thickness, normal);
            V leg = pawCenters[j]-knees[j];
            double t = Ease.Limit((pos-knees[j]).Dot(leg)/Math.Max(leg.Squared,.01));
            pos = Separate(pos, side, half, knees[j]+leg*t, 6.8-1.6*t+thickness, normal);
            pos = Separate(pos, side, half, pawCenters[j], 6.4+thickness, normal);
        }
        if (yarnRadius > 0) pos = Separate(pos, side, half, yarnPos, yarnRadius+thickness, normal);
        return AboveFloor(pos, thickness + half*Math.Abs(side.Dot(Axes.Camera.up)));
    }

    const double TieLength = 16.4, ScarfLength = 14.8;
    void BuildStrip(bool scarf)
    {
        V down = Axes.Camera.up*(-1);
        double step = (scarf ? ScarfLength : TieLength)/Links;
        V gravityDelta = down - collarAxes.Transform(body.Inverse(down));
        V dir = collarAxes.up*(-1);
        V right = collarAxes.side;
        V pos = tieRoot;
        for (int i = 0; i <= Links; i++)
        {
            double t = i/(double)Links;
            double width = scarf ? 3.25 + .38*t :
                1.65 + 2.75*Ease.Ramp(t, 0, .54) - 3.85*Ease.Ramp(t,.76,1);
            double thickness = scarf ? 1.39 : 1.04;
            if (i > 0)
            {
                V rest = new V(scarf ? .27 : 0, -1, .08);
                V tangent = p.drape.Direction(t,rest);
                V desired = collarAxes.Transform(tangent) + collarAxes.side*(scarf ? .24*(1-t) : 0);
                // Let the end fold across the chest when the body rolls over.
                desired += gravityDelta*(.6*t);
                dir = V.Mix(dir, desired, .74).Unit(down);
                V next = pos + dir*step;
                for (int pass = 0; pass < 3; pass++)
                {
                    V safe = FitFabric(next, right, width, thickness);
                    if ((safe-next).Squared < .00001) break;
                    next = pos + (safe-pos).Unit(dir)*step;
                }
                dir = (next-pos).Unit(dir);
                pos = next;
            }
            right = right.Reject(dir).Unit(collarAxes.side);
            Axes frame = new Axes(right, dir*(-1), right.Cross(dir));
            clothPath[i] = pos;
            clothFrame[i] = frame;
            Oval(pos, frame, width, 1.78, thickness, Strip+i);
            if (scarf && i == Links)
                for (int u = -3; u <= 3; u++)
                    Oval(pos + right*u, frame, 1, 1.86, 1.5, Hem);
        }
    }

    static int Argyle(double x, double y)
    {
        double a = (x+y)/7, b = (x-y)/7;
        int u = (int)Math.Floor(a), v = (int)Math.Floor(b);
        if (Math.Min(a-u, b-v) < .055) return RGB(0xe8c37b);
        return ((u+v)&1) == 0 ? RGB(0xfff6dd) : (u&1) == 0 ? RGB(0xbd192a) : RGB(0x328749);
    }

    int ClothColor(V point, int id, double shade)
    {
        int color;
        double rib = 0;
        if (id >= Strip)
        {
            int i = id - Strip;
            V local = clothFrame[i].Inverse(point - clothPath[i]);
            double along = i*(p.accessory == 1 ? TieLength : ScarfLength)/Links - local.y;
            if (p.accessory == 1) color = Argyle(local.x*1.27+1, along*1.16);
            else { color = RGB(0x85172f); rib = local.x*3.4; if (along > ScarfLength-1.6) shade -= .25; }
        }
        else if (id == Hood || id == Crown)
        {
            V q = face.Inverse(point-head);
            color = RGB(0xdc2134);
            rib = Math.Atan2(q.x, q.z+2)*34;
        }
        else if (id == Cuff || id == Snow)
        {
            color = RGB(0xfff5e6);
            if (id == Cuff)
            {
                V q = face.Inverse(point-head);
                rib = Math.Atan2(q.y,q.x)*44;
            }
        }
        else if (id == Knot) { V q = collarAxes.Inverse(point-tieRoot); color = Argyle(q.x+3, q.y+1); }
        else if (id == Piping) color = RGB(0xc21c2c);
        else if (id == BerryPom)
        {
            color = RGB(0x8a1631);
            V q = collarAxes.Inverse(point-tieRoot);
            shade += .23*Math.Sin(q.x*4+q.y*7)*Math.Cos(q.z*5);
        }
        else if (id == Wrap || id == Hem)
        {
            V q = id == Wrap ? collarAxes.Inverse(point-tieRoot) :
                clothFrame[Links].Inverse(point-clothPath[Links]);
            color = RGB(id == Wrap ? 0x9c1b3b : 0x71122c);
            rib = (q.x - .25*q.y)*5.4;
        }
        else if (id == Fold || id == Wine)
        {
            V q = collarAxes.Inverse(point-collar);
            color = RGB(id == Fold ? 0x901636 : 0x74112b);
            rib = (q.y - .12*q.x + .17*q.z)*3.8;
        }
        else
        {
            V q = collarAxes.Inverse(point-collar);
            double angle = Math.Atan2(q.x,q.z);
            if (id == CheckBand) color = Argyle(angle*15,q.y);
            else { color = RGB(0x235c42); rib = angle*40 + q.y*.19; }
        }
        if (rib != 0) shade += .24*Math.Cos(rib);
        return shade > 0 ? Blend(color, RGB(0xfff8ee), shade*.34)
                         : Blend(color, RGB(0x32151a), -shade*.53);
    }
}

