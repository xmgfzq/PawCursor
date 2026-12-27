using System;
using System.Drawing;
using Pocket;

// Cat-only companion placement role for the 2.2 guide logic. The 1.5.4
// custom build is kitten-only and keeps its own roster (12 base cats, two
// Devon variants and Huang Wuyi), so no Bubu/Balls/Duo roles are needed.
internal struct Partner
{
    public const int Cat=0;
    public const int Playful=-2, Smart=-1, Custom=4;
    public int Kind,Id,Size,Spot; // negative follows, 0..3 corners, 4 custom point
    public Point Pin;
    public bool Fixed { get { return Spot>=0; } }
    public bool Duo { get { return false; } }
    public bool Group { get { return false; } }
    public int ArtId { get { return 0; } }
    public float CatScale { get { return Size==0?.70f:Size==1?1.16f:1.54f; } }
    public static Partner New(int id)
    {
        return new Partner {Kind=Cat,Id=id,Size=1,Spot=Smart};
    }
    public Vec Station(RectangleF bounds)
    {
        if(Spot==Custom)return new Vec(Pin.X,Pin.Y);
        return new Vec((Spot&1)==0 ? bounds.Left : bounds.Right,(Spot&2)==0 ? bounds.Top : bounds.Bottom);
    }
    public bool Valid
    {
        get
        {
            if(Kind!=Cat||Size<0||Size>2||Spot<Playful||Spot>Custom)return false;
            if(Math.Abs((long)Pin.X)>1000000||Math.Abs((long)Pin.Y)>1000000)return false;
            return Id>=0&&Id<global::Cat.CoatCount;
        }
    }
}
