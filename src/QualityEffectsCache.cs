using System;

namespace LookingGlassExtensions
{
    internal struct QualityEffectInputs : IEquatable<QualityEffectInputs>
    {
        internal readonly QCounts Counts;
        internal readonly double Level, BonusHealth;
        internal QualityEffectInputs(QCounts counts,double level,double bonusHealth) { Counts=counts; Level=level; BonusHealth=bonusHealth; }
        public bool Equals(QualityEffectInputs other) => Counts.B==other.Counts.B && Counts.U==other.Counts.U && Counts.R==other.Counts.R &&
            Counts.E==other.Counts.E && Counts.L==other.Counts.L && Level.Equals(other.Level) && BonusHealth.Equals(other.BonusHealth);
    }
    internal sealed class QualityEffectsCache
    {
        private readonly SnapshotTextCache<QualityEffectInputs> text;
        internal QualityEffectsCache(string id) { text=new SnapshotTextCache<QualityEffectInputs>((s,_)=>QualityRules.Render(id,s.Counts,s.Level,s.BonusHealth)); }
        internal string Render(QCounts counts,double level,double bonusHealth) => text.Get(new QualityEffectInputs(counts,level,bonusHealth),0);
    }
}
