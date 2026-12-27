using System;

namespace Pocket
{
    internal struct Vec
    {
        public readonly double X, Y;
        public Vec(double x, double y) { X = x; Y = y; }
        public double Length { get { return Math.Sqrt(X*X + Y*Y); } }
        public static Vec operator +(Vec a, Vec b) { return new Vec(a.X+b.X,a.Y+b.Y); }
        public static Vec operator -(Vec a, Vec b) { return new Vec(a.X-b.X,a.Y-b.Y); }
        public static Vec operator *(Vec a, double b) { return new Vec(a.X*b,a.Y*b); }
        public Vec Limit(double distance)
        {
            double d = Length;
            return d <= distance || d < 1e-7 ? this : this * (distance/d);
        }
    }

    internal static class MathEx
    {
        public const double Tau = Math.PI * 2;
        public static double Clamp(double x, double a, double b) { return Math.Max(a, Math.Min(b, x)); }
        public static double Sat(double x) { return Clamp(x,0,1); }
        public static double Smooth(double start, double end, double v)
        {
            double t = Sat((v-start)/(end-start));
            return t*t*(3-2*t);
        }
        public static double Lerp(double a, double b, double t) { return a+(b-a)*t; }
        public static double Damp(double a, double b, double rate, double dt)
        { return Lerp(a,b,1-Math.Exp(-rate*dt)); }
        public static double Bell(double a, double peak, double b, double v)
        { return Smooth(a,peak,v)*(1-Smooth(peak,b,v)); }
    }
}
