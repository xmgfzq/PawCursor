using System;
using System.Drawing;

namespace Pocket
{
    // All desktop hosts steer the existing walkers and jumpers. Changing an
    // input mode must never respawn, blank, or fade a visible character.
    internal sealed class DesktopGuide
    {
        Vec previous, anchor, goal, pointer;
        RectangleF caret;
        bool started, above, smart, quiet, unavailable, protective, touching, forgetGoal;
        double dt, scale, speed, settled, slow, pause, pressure, sinceMove, menuTime;
        double approach, contact, wheelPause;
        bool waitingForUp, playAllowed, historyReset, selectingNow;
        readonly MousePlay play=new MousePlay();
        double wheelNextAt;
        Vec downPoint, dragStart;
        bool selectingLast, dragHopped;
        int activeDistance;
        public int Distance { get; set; }
        // Full reset (initial launch, area/DPI change, pause resume): the next
        // frame may land the companion at its new goal.
        public void Reset() { started=false; forgetGoal=true; historyReset=false; }
        // Forget pointer history and the old goal without setting FrameInput.reset.
        // Used for the hidden-pointer lure, fullscreen hide and live mode/pin
        // changes so the companion walks/runs instead of teleporting.
        public void Forget() { historyReset=true; forgetGoal=true; }
        SpaceMap pendingSpace;
        Vec sampledAt;
        double expires;
        public SpaceMap Nearby { private get; set; }
        public RectangleF Footprint { get; private set; }
        public byte Alpha { get { return 255; } }
        public bool Audible { get; private set; }

        static double Fit(double v, double lo, double hi)
        {
            return lo>hi ? (lo+hi)*.5 : MathEx.Clamp(v,lo,hi);
        }

        void Begin(Partner role, RectangleF work, double dpi, ref FrameInput f)
        {
            scale=Math.Max(.25,dpi);
            dt=MathEx.Clamp(f.dt,.001,.1);
            unavailable=f.noPointer;
            pointer=unavailable && started && !f.reset ? previous : new Vec(f.x,f.y);
            caret=f.caret;
            if(!started || f.reset)
            {
                started=f.reset=true;
                historyReset=false;
                previous=anchor=pointer;
                waitingForUp=false;wheelPause=0;
                above=true;
                pause=pressure=slow=settled=sinceMove=menuTime=approach=contact=0;
            }
            else if(historyReset)
            {
                // Keep the current companion position (no reset/landing) but
                // discard the jump between the lure/offscreen pointer and the
                // real pointer, so it runs back into view naturally.
                historyReset=false;
                previous=anchor=pointer;
                waitingForUp=false;wheelPause=0;
                pause=pressure=slow=settled=sinceMove=menuTime=approach=contact=0;
            }
            speed=(pointer-previous).Length/(dt*scale);
            previous=pointer;
            sinceMove+=dt;
            settled=speed<5 ? settled+dt : 0;
            smart=!role.Fixed && (role.Spot==Partner.Smart || f.reduced);
            quiet=smart || role.Fixed;
            // Holding the follow target still is independent of performing a
            // gesture. In particular a right click opens a menu, and a roll
            // starts a scroll pause. Neither should cancel the action or sound.
            bool selecting=f.dragging || f.grab || f.precision;
            selectingNow=selecting;
            if(selecting && !selectingLast)dragStart=pointer;
            selectingLast=selecting;
            if(!selecting)dragHopped=false;
            else if(!smart && f.grab && !dragHopped)
            {
                // First frame of a Playful yarn drag: launch the sideways leap.
                f.dragHop=true;
                dragHopped=true;
            }
            // While the user drags to select text, Smart mode should still be
            // alive (walking/turning/gazing) but keep a wide berth instead of
            // sitting on the selection. Other modes keep their usual distance.
            activeDistance=selecting && smart ? Math.Max(Distance,2) : Distance;
            bool disabled=role.Fixed || f.reduced || unavailable;
            pause=Math.Max(0,pause-dt);
            menuTime=Math.Max(0,menuTime-dt);
            wheelPause=Math.Max(0,wheelPause-dt);
            if(f.menu || (f.press&2)!=0)menuTime=f.menu?.35:1.8;
            if(selecting)pause=.42;
            if(f.scroll!=0)pause=Math.Max(pause,.32);
            // A pressed left button normally holds the companion still. During
            // a text drag (selecting) that hold is lifted so it can keep
            // moving at the wider selection distance; clicks/scroll/pet/play
            // are still suppressed below.
            protective=unavailable || (quiet && (menuTime>0 || (f.leftHeld && !selecting) || (pause>0 && !selecting)));
            playAllowed=!f.reset && !disabled && !selecting && !f.menu && menuTime<=0 &&
                pause<=0 && !f.leftHeld && !f.busy && f.press==0 && f.scroll==0 && f.volume==0;
            bool canTouch=!protective && !selecting && !f.reduced && !f.reset && f.press==0 && f.scroll==0;
            slow=canTouch && speed<460 ? slow+dt : 0;
            touching=slow>.095 && settled<.15;
            if(!canTouch || speed>550)approach=contact=0;
            else
            {
                approach=Math.Max(0,approach-dt);
                contact=Math.Max(0,contact-dt);
            }

            bool calmClick=!smart && f.textCursor;
            if(disabled || (smart && selecting))
            {
                waitingForUp=false;
                f.press=f.scroll=f.volume=0;
                f.grab=false;
            }
            else if(calmClick && selecting)
            {
                // Playful text drag: no swat/swipe at press, keep the yarn grab
                // so the companion simply follows and pushes the ball (no hop).
                waitingForUp=false;
                f.press=f.scroll=f.volume=0;
            }
            else if(smart)
            {
                // A down/up pair shorter than one frame is still a click.
                // A held left button is undecided until it moves or lifts.
                if(waitingForUp && (pointer-downPoint).Length>8*scale)waitingForUp=false;
                if(f.menu)
                {
                    waitingForUp=false;
                    f.press&=2;
                    f.scroll=0;
                }
                if((f.press&1)!=0 && f.leftHeld)
                {
                    waitingForUp=true;downPoint=pointer;f.press&=~1;
                }
                if(waitingForUp && (!f.leftHeld || (f.press&6)!=0))
                {
                    waitingForUp=false;f.press|=1;
                }
                // A continuous wheel stream earns one roll, then the
                // companion watches until scrolling stops. Clicks take priority.
                if(f.scroll!=0)
                {
                    waitingForUp=false;
                    if(wheelPause>0 || f.press!=0 || f.leftHeld)f.scroll=0;
                    wheelPause=.40;
                }
                f.smartGestures=!protective && f.press==0;
            }
            else if(calmClick)
            {
                // Playful over a text cursor: hold the left swat until release
                // so starting a drag selection does not fire a paw swipe first.
                if(waitingForUp && (pointer-downPoint).Length>8*scale)waitingForUp=false;
                if(f.menu)
                {
                    waitingForUp=false;
                    f.press&=2;
                    f.scroll=0;
                }
                if((f.press&1)!=0 && f.leftHeld)
                {
                    waitingForUp=true;downPoint=pointer;f.press&=~1;
                }
                if(waitingForUp && (!f.leftHeld || (f.press&6)!=0))
                {
                    waitingForUp=false;f.press|=1;
                }
            }
            // Playful continuous scrolling: keep rolling, and every couple of
            // turns overlay a quick hop in the rolling pose. No standing up, no
            // wind-up/recovery, no dead gap between rolls.
            if(!quiet && !smart)
            {
                if(selecting || f.menu || f.press!=0 || f.grab)
                {
                    wheelNextAt=0;
                }
                else if(f.scroll!=0)
                {
                    if(wheelNextAt<=0)wheelNextAt=f.time+.95;
                    else if(f.time>=wheelNextAt)
                    {
                        f.wheelHop=true;
                        wheelNextAt=f.time+.95;
                    }
                }
                else if(wheelNextAt>0 && f.time>wheelNextAt+.35)wheelNextAt=0;
            }
            if(role.Kind==Partner.Cat && f.press>2)f.press=3;
            Audible=!unavailable && !f.reduced && !(quiet && selecting);
        }

        // Reserve a short approach to a resting companion. Someone trying to
        // scratch its head must be able to reach it before it walks away.
        bool Stroke(Vec foot, double unit, bool resting)
        {
            if(!resting && contact<=0)return false;
            Vec delta=pointer-(foot-new Vec(0,44*unit));
            // Don't step away during the few frames needed to distinguish
            // the start of a slow circle from a stroke across the forehead.
            if(!touching)
            {
                if(slow>0 && slow<=.095 && delta.Length<80*unit)approach=.14;
                return false;
            }
            if(delta.Length<136*unit+34*scale && speed>2)approach=.26;
            if(Math.Abs(delta.X)>53*unit || Math.Abs(delta.Y)>58*unit)return false;
            contact=.44;
            return true;
        }

        bool CoversCaret(double left,double top,double right,double bottom)
        {
            return caret.Height>0 && right>caret.Left-212*scale && left<caret.Right+156*scale &&
                   bottom>caret.Top-22*scale && top<caret.Bottom+84*scale;
        }

        bool Blocked(Vec foot,double halfWidth,double height,double bottom)
        {
            if(CoversCaret(foot.X-halfWidth,foot.Y-height,foot.X+halfWidth,foot.Y+bottom))return true;
            if(unavailable)return false;
            double x=(Math.Abs(foot.X-pointer.X)-halfWidth)/scale;
            double y=(Math.Max(foot.Y-pointer.Y-height,pointer.Y-foot.Y-bottom))/scale;
            return (x<180 && y<16) || (x<22 && y<19) ||
                (menuTime>0 && x<235 && foot.Y+bottom>pointer.Y && foot.Y-height<pointer.Y+214*scale);
        }

        Vec Destination(Partner role, RectangleF work, double unit, bool reset, bool reduced, bool chase=false)
        {
            if(Nearby!=null)
            {
                pendingSpace=Nearby;
                Nearby=null;
                sampledAt=pointer;
                expires=.55;
            }
            expires-=dt;
            if(reset || protective || reduced || expires<=0 ||
                (pendingSpace!=null && (sampledAt-pointer).Length>10*scale))pendingSpace=null;
            double drift=(pointer-anchor).Length/scale;
            // A final short diagonal can put a formerly safe landing right
            // under the pointer. Refresh that goal before takeoff, even if the
            // last few pixels are inside the normal follow dead zone.
            bool finish=chase && !protective && speed<145 && drift>2.5;
            bool yieldSpace=pressure>.14 && sinceMove>.36;
            bool fresh=pendingSpace!=null || forgetGoal;
            if(!reset)
            {
                if(approach>0 || contact>0)return goal;
                if(!yieldSpace && !fresh && !finish)
                {
                    if(protective || sinceMove<.09)return goal;
                    if(reduced && (settled<.30 || drift<320))return goal;
                    double threshold=activeDistance==0?70:activeDistance==1?96:128;
                    if(drift<threshold || (drift<threshold*1.95 && settled<.105))return goal;
                }
            }

            var places=new RestingPlace(role,work,pointer,goal,!reset && !forgetGoal,scale,unit,activeDistance,
                above,menuTime>0,caret,pendingSpace);
            pendingSpace=null;
            forgetGoal=false;
            Vec next=places.Find();
            if(!reset && (next-goal).Length<((yieldSpace || finish) ? .5 : 17)*scale)
            {
                pressure=0;
                anchor=pointer;
                return goal;
            }
            above=places.Body(next).Bottom<=pointer.Y;
            anchor=pointer;
            pressure=sinceMove=0;
            return goal=next;
        }

        static RectangleF Box(Vec foot,double half,double h,double down)
        {
            return new RectangleF((float)(foot.X-half),(float)(foot.Y-h),(float)(2*half),(float)(h+down));
        }

        void End(bool blocked)
        {
            pressure=smart && blocked && approach<=0 && contact<=0 ? pressure+dt : 0;
        }

        public void Cat(Kitten kitten,Partner role,RectangleF work,float dpi,FrameInput f)
        {
            Begin(role,work,dpi,ref f);
            double u=f.unit;
            Vec oldFoot=new Vec(work.Left+kitten.x,work.Top+kitten.y);
            bool fall=play.Push(pointer,oldFoot,u,scale,f.time,playAllowed && f.press==0 &&
                kitten.CanWatchMouse);
            // Smart lets short arcs pause and watch; Playful keeps chasing the
            // pointer so a slow circle around the cat feels responsive. Only a
            // completed 3-lap close orbit triggers the dizzy fall there.
            bool circle=smart ? (play.Watching || fall) : fall;
            f.fastPull=play.Flick && !circle;
            bool resting=kitten.state=="sit" || kitten.state=="idle" || kitten.state=="pet" ||
                kitten.state=="sleep" || kitten.state=="lieDown";
            bool pet=!selectingNow && !circle && Stroke(oldFoot,u,resting);
            Vec target=pointer;
            if(role.Fixed)
            {
                Vec pos=role.Station(work);
                double cx=Fit(pos.X,work.Left+93*u,work.Right-93*u);
                double cy=Fit(pos.Y+42*u,work.Top+112*u,work.Bottom-27*u);
                V face=Pursuit.Forward(-Math.PI/4)*Pursuit.Radius;
                target=new Vec(cx+face.x*u,cy+face.z*u*Axes.Below);
            }
            else if(smart && !circle)target=Destination(role,work,u,f.reset,f.reduced,f.fastPull);
            else if(!smart && selectingNow && f.grab)
            {
                // Playful yarn drag: hop one body length to the SIDE of the
                // drag direction (perpendicular), so a horizontal text
                // selection is pushed from the line(s) above/below and the
                // hand stays unobstructed. Near a screen edge, pick the side
                // with more room (away from that edge).
                Vec dir=pointer-dragStart;
                if(dir.Length<8*scale)dir=new Vec(1,0);
                Vec n=new Vec(-dir.Y,dir.X);
                double nl=n.Length;
                if(nl<.001){n=new Vec(0,1);nl=1;}
                n=n*(1/nl);
                // The companion rests about one body behind the aim point, so
                // aim one body plus that rest gap away. Default side: above a
                // horizontal drag, left of a vertical drag; if that side is
                // pinned against a screen edge, use the opposite side instead.
                double off=118*u;
                Vec ca=pointer+n*off, cb=pointer-n*off;
                bool first=Math.Abs(ca.Y-cb.Y)>1*u ? ca.Y<cb.Y : ca.X<cb.X; // above, then left
                Vec pick=first?ca:cb;
                double margin=18*u;
                Func<Vec,double> clearance=delegate(Vec p)
                {
                    return Math.Min(Math.Min(p.X-work.Left,work.Right-p.X),Math.Min(p.Y-work.Top,work.Bottom-p.Y));
                };
                if(clearance(pick)<margin)pick=first?cb:ca;
                target=new Vec(MathEx.Clamp(pick.X,work.Left+margin,work.Right-margin),
                    MathEx.Clamp(pick.Y,work.Top+margin,work.Bottom-margin));
            }
            f.guided=quiet;
            f.anchored=role.Fixed;
            f.playFollow=!quiet;
            f.allowPet=pet;
            f.pointerSpeed=speed*scale/u;
            f.gazeX=pointer.X-work.Left;
            f.gazeY=pointer.Y-work.Top;
            f.width=work.Width;f.height=work.Height;
            f.x=target.X-work.Left;f.y=target.Y-work.Top;
            if(circle)kitten.WatchMouse(ref f,fall);
            kitten.Step(f);
            Vec foot=new Vec(work.Left+kitten.x,work.Top+kitten.y);
            double rise=Math.Max(0,kitten.pose.offset.y)*u;
            Footprint=Box(foot,76*u,98*u+rise,15*u);
            End(!circle && Blocked(foot,70*u,98*u+rise,12*u));
        }
    }
}

