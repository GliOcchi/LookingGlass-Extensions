using System;

namespace LookingGlassExtensions
{
    internal readonly struct QCounts
    {
        internal readonly int B, U, R, E, L;
        internal QCounts(int b, int u, int r, int e, int l) { B = Math.Max(0,b); U = Math.Max(0,u); R = Math.Max(0,r); E = Math.Max(0,e); L = Math.Max(0,l); }
        internal int Total => B + U + R + E + L;
        internal int this[int tier] => tier==0?B:tier==1?U:tier==2?R:tier==3?E:tier==4?L:0;
        internal int QualityTotal => U + R + E + L;
        internal int HighestTier => L > 0 ? 4 : E > 0 ? 3 : R > 0 ? 2 : U > 0 ? 1 : 0;
        internal double Sum(double u, double r, double e, double l) => U*u + R*r + E*e + L*l;
        internal double Product(double u, double r, double e, double l) => Math.Pow(u,U) * Math.Pow(r,R) * Math.Pow(e,E) * Math.Pow(l,L);
        internal double Highest(double u, double r, double e, double l) => HighestTier == 4 ? l : HighestTier == 3 ? e : HighestTier == 2 ? r : HighestTier == 1 ? u : 0;
        internal QCounts Add(int tier, int n) => new QCounts(B+(tier==0?n:0),U+(tier==1?n:0),R+(tier==2?n:0),E+(tier==3?n:0),L+(tier==4?n:0));
        internal QCounts Combine(QCounts other) => new QCounts(B+other.B,U+other.U,R+other.R,E+other.E,L+other.L);
        internal string Mix() => "(" + B + " normal / " + U + " U / " + R + " R / " + E + " E / " + L + " L)";
        internal static string TierName(int tier)
        {
            switch(tier) { case 0:return "Normal"; case 1:return "Uncommon"; case 2:return "Rare"; case 3:return "Epic"; case 4:return "Legendary"; default:throw new ArgumentOutOfRangeException(nameof(tier)); }
        }
    }
}

