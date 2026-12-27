using System;

namespace Pocket
{
    // Observe the hand in screen space. A new blank-space suggestion, steering
    // delay or moving kitten must never manufacture pointer movement.
    internal sealed class MousePlay
    {
        struct Sample
        {
            public Vec Point, Body;
            public double Time, LastSeen;
        }

        // At most 60 samples/s, no allocation on the animation thread.
        readonly Sample[] trail=new Sample[288];
        int count, next;
        double watchUntil, flickUntil;
        // A full orbit now needs three close, consecutive laps around a
        // companion that stays in one small area instead of one lap anywhere.
        int orbitLaps;
        double orbitLast;
        Vec orbitBody;
        public bool Watching { get; private set; }
        public bool Flick { get; private set; }

        public void Clear()
        {
            count=next=0;
            watchUntil=flickUntil=0;
            orbitLaps=0; orbitLast=0; orbitBody=new Vec(0,0);
            Watching=Flick=false;
        }

        static double Cross(Vec a,Vec b) { return a.X*b.Y-a.Y*b.X; }

        public bool Push(Vec p,Vec foot,double unit,double dpi,double time,bool enabled)
        {
            if(!enabled) { Clear();return false; }
            double u=Math.Max(.65*dpi,unit);
            Vec body=foot-new Vec(0,42*unit);
            Watching=time<watchUntil;
            Flick=time<flickUntil;
            if(count>0)
            {
                int tail=(next+trail.Length-1)%trail.Length;
                Sample last=trail[tail];
                double dt=time-last.Time;
                if(dt<0 || dt>.42)Clear();
                else if(dt<.0166)return false;
                else if((p-last.Point).Length<2.25*u)
                {
                    // Retain a recent origin for a sudden flick after resting,
                    // but never stretch a gesture over a long idle interval.
                    if(dt>.33)
                    {
                        Clear();
                        trail[0]=new Sample{Point=p,Body=body,Time=time,LastSeen=time};
                        next=count=1;
                    }
                    // Measure a flick from departure, not from the first frame
                    // of the pause. Keep the original arc sample for circles.
                    else trail[tail].LastSeen=time;
                    return false;
                }
            }

            // Walk backwards over possible starting points. The signed area
            // of the polygon closed at the current tip cancels for retraced
            // strokes. No exact radius, speed or starting angle is required.
            double left=p.X,right=p.X,top=p.Y,bottom=p.Y;
            double twiceArea=0,length=0,longest=0,closest=double.MaxValue;
            Vec prev=p;
            for(int n=1;n<=count;n++)
            {
                Sample s=trail[(next+trail.Length-n)%trail.Length];
                double age=time-s.Time;
                if(age>4.5)break;
                Vec start=s.Point;
                double chord=(start-p).Length;
                if(time-s.LastSeen<=.36 && chord>=Math.Max(222*dpi,163*u))
                {
                    flickUntil=time+.48;
                    Flick=true;
                }
                double step=(start-prev).Length;
                length+=step;
                longest=Math.Max(longest,step);
                twiceArea+=Cross(start-p,prev-p);
                prev=start;
                left=Math.Min(left,start.X);right=Math.Max(right,start.X);
                top=Math.Min(top,start.Y);bottom=Math.Max(bottom,start.Y);
                double w=right-left,h=bottom-top;
                double size=Math.Max(w,h);
                if(size>Math.Max(480*dpi,435*u) && age>.36)break;
                if(n<3 || age<.045 || size<20*u)continue;

                // Pause pursuit once the pointer traces an arc around the
                // visible pet. Keep the original centre even if it took a step.
                Vec a=start-s.Body,b=p-s.Body;
                double ra=a.Length,rb=b.Length,turn=Cross(a,b);
                closest=Math.Min(closest,ra);
                if(chord>19*u && age<1.55 && Math.Abs(twiceArea)>.125*length*length &&
                    Math.Max(ra,rb)<Math.Max(240*dpi,236*u) && Math.Min(ra,rb)>.50*Math.Max(ra,rb) &&
                    turn*twiceArea>0 && Math.Abs(turn)>.45*ra*rb)
                {
                    watchUntil=time+.26;
                    Watching=true;
                }

                if(n<6 || age<.14 || size>Math.Max(330*dpi,300*u) ||
                    Math.Max(ra,rb)>Math.Max(165*dpi,150*u) ||
                    Math.Min(w,h)<Math.Max(37*u,.32*size) || longest>size*.53 ||
                    chord>size*.30 || closest<Math.Min(22*u,.12*size))continue;
                double perimeter=length+chord;
                if(Math.Abs(twiceArea)<w*h || 2*Math.PI*Math.Abs(twiceArea)<.49*perimeter*perimeter)continue;
                double dx=(s.Body.X-(left+right)*.5)/(.345*w+13*u);
                double dy=(s.Body.Y-(top+bottom)*.5)/(.345*h+17*u);
                if(dx*dx+dy*dy>1.02)continue;
                // Count successive small circles. The companion must stay in
                // roughly one spot between laps; three laps are required
                // before it gets dizzy. A single large swing never fires.
                bool continuing=orbitLaps>0 && time-orbitLast<=2.4 &&
                    (body-orbitBody).Length<=Math.Max(65*u,45*dpi);
                int laps=continuing?orbitLaps+1:1;
                Vec center=continuing?orbitBody:body;
                Clear();
                orbitLaps=laps; orbitLast=time; orbitBody=center;
                if(laps>=3){ orbitLaps=0; return true; }
                return false;
            }
            trail[next]=new Sample{Point=p,Body=body,Time=time,LastSeen=time};
            next=(next+1)%trail.Length;
            count=Math.Min(count+1,trail.Length);
            return false;
        }
    }
}
