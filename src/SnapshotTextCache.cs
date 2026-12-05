using System;
using System.Linq.Expressions;
using System.Reflection;

namespace LookingGlassExtensions
{
    // One current input snapshot and four display variants: bounded for the weapon's lifetime.
    // All input values are checked on every request; no timer or stale-state window.
    internal sealed class SnapshotTextCache<T> where T : struct, IEquatable<T>
    {
        private readonly Func<T,int,string> render;
        private T previous;
        private bool initialized;
        private string a, b, c, d;
        internal SnapshotTextCache(Func<T,int,string> render) { this.render = render; }
        internal string Get(T snapshot, int variant)
        {
            if (!initialized || !previous.Equals(snapshot))
            {
                previous = snapshot; initialized = true;
                a = b = c = d = null;
            }
            switch (variant)
            {
                case 0: return a ?? (a = render(snapshot,variant));
                case 1: return b ?? (b = render(snapshot,variant));
                case 2: return c ?? (c = render(snapshot,variant));
                case 3: return d ?? (d = render(snapshot,variant));
                default: throw new ArgumentOutOfRangeException(nameof(variant));
            }
        }
    }
    internal struct WeaponSnapshot : IEquatable<WeaponSnapshot>
    {
        internal float Damage, Proc, Duration, Reload, Range;
        internal int Magazine;
        internal bool RoundReload, Infinite, Dud;
        internal WeaponSnapshot(float damage, float proc, float duration, float reload, float range, int magazine, bool rounds, bool infinite, bool dud)
        { Damage=damage; Proc=proc; Duration=duration; Reload=reload; Range=range; Magazine=magazine; RoundReload=rounds; Infinite=infinite; Dud=dud; }
        internal static Func<WeaponSnapshot> CompileCapture(Expression damage, Expression proc, Expression duration, Expression reload, Expression range,
            Expression magazine, Expression rounds, Expression infinite, Expression dud)
        {
            var ctor=typeof(WeaponSnapshot).GetConstructor(BindingFlags.Instance|BindingFlags.NonPublic,null,
                new[]{typeof(float),typeof(float),typeof(float),typeof(float),typeof(float),typeof(int),typeof(bool),typeof(bool),typeof(bool)},null);
            return Expression.Lambda<Func<WeaponSnapshot>>(Expression.New(ctor,damage,proc,duration,reload,range,magazine,rounds,infinite,dud)).Compile();
        }
        public bool Equals(WeaponSnapshot other) => Damage.Equals(other.Damage) && Proc.Equals(other.Proc) &&
            Duration.Equals(other.Duration) && Reload.Equals(other.Reload) && Range.Equals(other.Range) &&
            Magazine==other.Magazine && RoundReload==other.RoundReload && Infinite==other.Infinite && Dud==other.Dud;
    }
}
