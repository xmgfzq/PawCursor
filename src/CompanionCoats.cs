using System;

// These companions share the paw solver and reactions. All extra fur is
// part of the depth-tested surface, including on turns and during grooming.
internal sealed partial class Cat
{
    internal const int RedPanda=12, Cameo=13, HuangWuyi=14, CoatCount=HuangWuyi+1;
    readonly V[] earOrigin=new V[2], tailTangent=new V[Segments+1];
    readonly Axes[] earBasis=new Axes[2];
    readonly double[] plumeRadius=new double[Segments+1];
    internal static bool UsesChirp(int id){return id==1 || id==RedPanda;}
    static readonly int Cream=RGB(0xfff4da), Espresso=RGB(0x38202a);
    static readonly int ApricotTip=RGB(0xf69b6e), Pearl=RGB(0xfffdfa);

    bool Plume { get {return coat==RedPanda || coat==Cameo;} }

    // The underside of a resting brush follows the floor even as its
    // thickness changes. Tuck it close to the backbone during a somersault.
    void BrushProfile()
    {
        for(int i=0;i<=Segments;i++)
        {
            double u=(double)i/Segments;
            double fluff=coat==RedPanda
                ? 6.2+3.55*Ease.Ramp(u,0,.48)-2.85*Ease.Ramp(u,.72,1.06)
                : 5.6+4.2*Ease.Ramp(u,0,.56)-5.6*Ease.Ramp(u,.73,1.08);
            plumeRadius[i]=fluff*(1-.29*p.tuck);
        }
    }

    void BrushFrame()
    {
        for(int i=0;i<=Segments;i++)
        {
            V delta=tail[Math.Min(i+1,Segments)]-tail[Math.Max(i-1,0)];
            tailTangent[i]=delta.Unit(body.nose);
        }
    }

    int BrushCoat(double x,double y,double z,int index,double shade)
    {
        // Follow the curved centreline. Sub-segment interpolation avoids
        // bands hopping between the individual spheres of the brush.
        V a=tail[index], t=tailTangent[index];
        V local=new V(x,y,z)-a;
        double at=local.Dot(t);
        if(index>0 && index<Segments)
        {
            V normal=(local-t*at).Unit(V.Z);
            shade=-.24*normal.x-.62*normal.y+.74*normal.z-.58;
        }
        double u=Ease.Limit(((double)index/Segments)+at*(1.0/52));
        if(coat==RedPanda)
        {
            double ring=Math.Abs(Ease.Fraction(4.4*u-.36)-.5);
            int rust=Blend(RGB(0xb64027),RGB(0x793126),Ease.Ramp(u,.42,1));
            double rings=Ease.Ramp(ring,.26,.19)*Ease.Window(u,.12,.16,.84,.91);
            return Velvet(Blend(rust,RGB(0xffb864),rings),shade);
        }
        double top=(local-t*at).Dot(body.up)/plumeRadius[index];
        double warm=Ease.Ramp(top,-1.25,.62)*Ease.Ramp(u,1.07,.58);
        return Velvet(Blend(Pearl,ApricotTip,.14+.80*warm),shade);
    }

    void CompanionEars(int sign,double fold,double spread)
    {
        int k=sign>0?1:0;
        bool panda=coat==RedPanda;
        // Fold the ears into the coat on the way into a roll. The long tips
        // travel with the head instead of acting as a second floor contact.
        double h=headSize*(1-.62*p.tuck);
        V basePoint=head+face.Project(sign*(panda?13.9:12.2),panda?9.5:9,-2)*headSize*(1-.36*p.tuck);
        var frame=face.Turn(0,-fold,-sign*(spread+(panda?.42:.17)));
        earBasis[k]=frame;
        earOrigin[k]=basePoint;
        if(panda)
        {
            // A round, cream-edged cup with a dark inset. The pigment and
            // shell both pivot about the same point on an ear flick.
            Oval(basePoint+frame.up*(5*h),frame,7.55*h,9.15*h,4.35*h,Ear);
            return;
        }
        // Tall triangular ears with a fine tuft that flexes at the tip.
        for(int j=0;j<=20;j++)
        {
            double u=j*.05;
            double width=9.1-7.2*u+1.75*Ease.Pulse(u,.68,.33);
            V q=basePoint+frame.Project(sign*u*.7,20.5*u,0)*h;
            Oval(q,frame,width*h,2.25*h,(7.8-6.2*u)*h,Ear);
        }
        for(int i=0;i<=8;i++)
        {
            double u=i/8.0;
            double lean=2.4+1.5*spread+.7*Math.Sin(beat*3.1+.4*sign);
            V q=basePoint+frame.Project(sign*(.7+u*u*lean),20+7.2*u,-.9*u)*h;
            Oval(q,frame,(2.02-1.15*u)*h,1.55*h,(1.65-1.04*u)*h,Ear);
        }
    }

    int EarCoat(double x,double y,double z,double shade)
    {
        int k=(x-head.x)*face.side.x+(y-head.y)*face.side.y+(z-head.z)*face.side.z>0?1:0;
        V e=earBasis[k].Inverse(new V(x,y,z)-earOrigin[k])*(invHead/(1-.62*p.tuck));
        if(coat==RedPanda)
        {
            double d=e.x*e.x/23+(e.y-5.6)*(e.y-5.6)/34;
            int inner=Blend(Espresso,RGB(0x945045),Ease.Ramp(e.y,9,1));
            return Velvet(Blend(Cream,inner,Ease.Ramp(d,1.13,.78)*Ease.Ramp(e.z,1.5,2.2)),shade);
        }
        int outer=Blend(RGB(0xffdec1),stripe,Ease.Ramp(e.y,2,21));
        outer=Blend(outer,RGB(0xa14c39),Ease.Ramp(e.y,19,25));
        double width=5.4-.265*e.y;
        double lining=Ease.Ramp(Math.Abs(e.x)-width,.6,-.5)*Ease.Ramp(e.y,1,5)*Ease.Ramp(e.z,.8,1.85);
        return Velvet(Blend(outer,RGB(0xf68886),lining),shade);
    }

    void FaceFluff(int sign)
    {
        double h=headSize;
        bool panda=coat==RedPanda;
        // Keep room between the cheek and the paw as it sweeps past.
        double fold=Ease.Limit(p.groom*sign)*.65+.42*p.tuck;
        double reach=1-Ease.Limit(fold);
        V cheek=head+face.Project(15.4*sign,-4,2.6)*h;
        Oval(cheek,face,(5.4+1.3*reach)*h,7.9*h,8.7*h,Skull);
        if(panda)
        {
            // A short projecting snout. Keep the local face mask on it.
            Oval(head+face.Project(sign*2.25,-5.5,14)*h,face,5.4*h,4.4*h,4.9*h,Skull);
            return;
        }
        for(int i=0;i<2;i++)
        {
            V start=head+face.Project((15.4-2*i)*sign,-2-5*i,1.8)*h;
            for(int j=0;j<=10;j++)
            {
                double u=j*.1;
                double r=5.5-4.55*u;
                V q=start+face.Project(sign*u*(10.7-1.1*i)*reach,-(3.3+2.2*i)*u*u,-1.9*u)*h;
                Oval(q,face,r*h,r*h,1.42*r*h,Skull);
            }
        }
    }

    void Ruff()
    {
        // The mane belongs to the neck, so a head tilt doesn't pull the bib
        // across the forelegs. Compress the long fur when the chin tucks in.
        double open=Ease.Ramp((head-chest).Length,15,29)*(1-.66*p.tuck);
        V neck=V.Mix(chest,head,.29)+body.nose*(2.8*stand);
        Round(neck,15.6+2.9*open,Trunk);
        for(int i=-1;i<=1;i++)
        {
            V v=neck+body.Project(i*9,-2,9)*stand;
            for(int j=0;j<=6;j++)
            {
                double u=j/6.0;
                V q=v+body.Project(i*6.8*u,-(17-5*Math.Abs(i))*u,1.55*u)*stand*open;
                Round(q,7.9-6.1*u,Trunk);
            }
        }
    }

    int PandaFace(double x,double y,double z)
    {
        // Local face coordinates keep the mask on the front of the head.
        int red=Blend(fur,RGB(0xe4682c),Ease.Ramp(y,1,14));
        double cheek=Ease.Ramp(x-.23*y,10.7,15)*Ease.Ramp(y,11,1)*Ease.Ramp(z,-9,2);
        int col=Blend(red,Cream,cheek);
        if(z<1)return col;
        double front=Ease.Ramp(z,1,8);
        double hood=(x-10)*(x-10)/43+(y-1)*(y-1)/35;
        double tear=Ease.Ramp(Math.Abs(x-10.1+.31*y),4.6,2.5)*Ease.Ramp(y,3,-1)*Ease.Ramp(y,-13,-7);
        double mask=Math.Max(Ease.Ramp(hood,1.4,.65),tear);
        col=Blend(col,RGB(0x702e27),mask*front);
        double bib=x*x/86+(y+6.6)*(y+6.6)/58;
        double spot=(x-9.8)*(x-9.8)/20+(y-9.3+.21*(x-9.8))*(y-9.3+.21*(x-9.8))/5.7;
        return Blend(col,Cream,Math.Max(Ease.Ramp(spot,1.23,.70),Ease.Ramp(bib,1.26,.84))*front);
    }

    int CameoFace(double x,double y,double z)
    {
        // A pale silver base, with red tipping on the crown and temples.
        double sides=Ease.Ramp(x,10,17)*Ease.Ramp(y,-9,6)*Ease.Ramp(z,-1,8);
        double part=Ease.Ramp(x,0,5);
        double edge=6.5-3.2*part-.15*z;
        double cap=Ease.Ramp(y,edge-3,edge+8);
        double backCap=Ease.Ramp(z,5,-5)*Ease.Ramp(y,-9,8);
        double tint=Math.Max(.72*sides,Math.Max(cap,backCap));
        int coatColor=Blend(Pearl,ApricotTip,tint);
        if(z<2)return coatColor;
        double furrow=Math.Abs(x-.29*(y-6));
        double tufts=Ease.Ramp(furrow,2.3,.38)*Ease.Ramp(y,4.2,10.8)*Ease.Ramp(z,1,8);
        return Blend(coatColor,stripe,.52*tufts);
    }

    int PlumeBody(double along,double high)
    {
        if(coat==RedPanda)
        {
            double backEdge=Ease.Ramp(high+.65-3.2*along,-3.2,2);
            int chestColor=Blend(RGB(0x38202a),RGB(0x6b342d),Ease.Ramp(along,.78,1.94));
            return Blend(chestColor,fur,backEdge);
        }
        double saddle=Ease.Ramp(high,-6,14)*Ease.Ramp(along,1.35,.22);
        int bib=Blend(RGB(0xffe9dc),Pearl,Ease.Ramp(along,.45,1.05));
        return Blend(bib,ApricotTip,saddle);
    }
}
