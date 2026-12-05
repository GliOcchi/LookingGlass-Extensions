using System;

namespace LookingGlassExtensions
{
    internal struct QualityCurrentState : IEquatable<QualityCurrentState>
    {
        internal QCounts Buffs;
        internal double Stored;
        internal bool Active;
        public bool Equals(QualityCurrentState other)=>Buffs.B==other.Buffs.B && Buffs.U==other.Buffs.U && Buffs.R==other.Buffs.R &&
            Buffs.E==other.Buffs.E && Buffs.L==other.Buffs.L && Stored.Equals(other.Stored) && Active==other.Active;
    }
    internal struct QualityCurrentInputs : IEquatable<QualityCurrentInputs>
    {
        internal QCounts Items;
        internal QualityCurrentState State;
        public bool Equals(QualityCurrentInputs other)=>Items.B==other.Items.B && Items.U==other.Items.U && Items.R==other.Items.R && Items.E==other.Items.E && Items.L==other.Items.L && State.Equals(other.State);
    }
    internal static class QualityCurrentRules
    {
        internal static string Render(string id,QCounts items,QualityCurrentState state)
        {
            int buffs=state.Buffs.QualityTotal;
            string Counts()=>Display.Row("Current accumulated quality buffs",buffs);
            switch(id)
            {
                case "MoveSpeedOnKill": return Counts()+Display.Row("Current quality movement speed bonus",100*items.Sum(.005,.006,.007,.01)*buffs,"%");
                case "AttackSpeedOnCrit": return Counts()+Display.Row("Current quality attack speed bonus",100*items.Sum(.01,.02,.03,.05)*buffs,"%");
                case "KillEliteFrenzy": return Counts()+Display.Row("Current quality damage bonus",100*items.Sum(.1,.2,.4,.6)*buffs,"%","cIsDamage");
                case "WarCryOnMultiKill": return Counts()+Display.Row("Current active quality damage bonus",state.Active?100*items.Sum(.01,.02,.03,.05)*buffs:0,"%","cIsDamage");
                case "WardOnLevel": return Display.Row("Current quality warbanner buffs",buffs)+Display.Row("Current quality attack speed bonus",100*state.Buffs.Sum(.02,.03,.04,.05),"%");
                case "AttackSpeedPerNearbyAllyOrEnemy": return Display.Row("Current quality kill buffs",buffs)+Display.Row("Current quality attack speed bonus",100*QualityRules.NearbyAttackPerBuff(items)*buffs,"%")+
                    Display.Row("Current additional diameter",QualityRules.NearbyDiameterPerBuff(items)*buffs," m");
                case "ShieldBooster": return Display.Row("Current quality charge",buffs,"%")+Display.Row("Current blast damage bonus",items.Sum(2,5,10,15)*buffs,"% base","cIsDamage")+
                    Display.Row("Current additional blast radius",items.Sum(5,12,18,25)*buffs/100.0," m");
                case "BonusGoldPackOnKill": return Display.Row("Current gold buffs",state.Stored)+Display.Row("Current bonus base damage",state.Stored,"% of character base damage","cIsDamage");
                case "ShinyPearl": return Display.Row("Current quality luck bonus",state.Stored*.01);
                case "HealWhileSafe": return Display.Row("Current temporary quality health",state.Stored," HP","cIsHealing");
                case "FlatHealth": return Display.Row("Current earned quality health",state.Stored," HP","cIsHealing");
                case "Infusion": return Display.Row("Current earned quality health",state.Stored," HP","cIsHealing");
                case "PersonalShield": return Display.Row("Current stored quality shield",state.Stored," shield","cIsHealing");
                default:return "";
            }
        }
    }
}
