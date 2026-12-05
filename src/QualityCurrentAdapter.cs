using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using RoR2;

namespace LookingGlassExtensions
{
    internal sealed class QualityCurrentAdapter
    {
        private readonly Dictionary<string,Entry> entries=new Dictionary<string,Entry>(StringComparer.Ordinal);
        private readonly Type tracker;
        internal QualityCurrentAdapter(Assembly assembly)
        {
            var groups=assembly.GetType("ItemQualities.ItemQualitiesContent+BuffQualityGroups",true);
            var buffs=assembly.GetType("ItemQualities.ItemQualitiesContent+Buffs",true);
            tracker=assembly.GetType("ItemQualities.CharacterMasterExtraStatsTracker",true);
            void Group(string id,string name)
            {
                var group=groups.GetField(name).GetValue(null);
                if(group==null)throw new InvalidOperationException("Quality buff group unavailable: "+name);
                var type=group.GetType();
                var indices=new BuffIndex[4];int i=0;
                foreach(string tier in new[]{"Uncommon","Rare","Epic","Legendary"})indices[i++]=(BuffIndex)type.GetProperty(tier+"BuffIndex").GetValue(group);
                entries.Add(id,new Entry(id){Indices=indices});
            }
            void Single(string id,string name)
            {
                var buff=(BuffDef)buffs.GetField(name).GetValue(null);
                if(!buff)throw new InvalidOperationException("Quality buff unavailable: "+name);
                entries.Add(id,new Entry(id){Single=buff.buffIndex});
            }
            void Master(string id,string name)
            {
                var component=Expression.Parameter(typeof(object),"component");
                var getter=Expression.Lambda<Func<object,double>>(Expression.Convert(Expression.Field(Expression.Convert(component,tracker),name),typeof(double)),component).Compile();
                entries.Add(id,new Entry(id){ReadStored=getter});
            }
            Group("MoveSpeedOnKill","KillMoveSpeed"); Group("AttackSpeedOnCrit","AttackSpeedOnCrit");
            Group("KillEliteFrenzy","KillEliteFrenzyBuff"); Group("WarCryOnMultiKill","MultikillWarCryBuff"); Group("WardOnLevel","Warbanner");
            Group("AttackSpeedPerNearbyAllyOrEnemy","AttackSpeedPerNearbyAllyOrEnemyBuff"); Group("ShieldBooster","ShieldBoosterBuff");
            Single("BonusGoldPackOnKill","GoldenGun"); Single("ShinyPearl","ShinyPearlLuck");
            Single("HealWhileSafe","SlugHealth"); Single("PersonalShield","PersonalShield");
            Master("FlatHealth","SteakBonus"); Master("Infusion","QualityInfusionBonus");
        }
        internal string Render(string id,QCounts items,CharacterBody body,CharacterMaster master)
        {
            if(!body || !entries.TryGetValue(id,out var entry))return "";
            var state=new QualityCurrentState();
            if(entry.Indices!=null)
            {
                int Count(int tier)=>entry.Indices[tier]==BuffIndex.None?0:body.GetBuffCount(entry.Indices[tier]);
                state.Buffs=new QCounts(0,Count(0),Count(1),Count(2),Count(3));
                state.Active=id!="WarCryOnMultiKill" || body.HasBuff(RoR2Content.Buffs.WarCryBuff) || body.HasBuff(RoR2Content.Buffs.TeamWarCry);
            }
            else if(entry.ReadStored!=null)
            {
                if(!master)return "";
                var component=master.GetComponent(tracker);
                if(!component)return "";
                state.Stored=entry.ReadStored(component);
            }
            else state.Stored=body.GetBuffCount(entry.Single);
            return entry.Text.Get(new QualityCurrentInputs{Items=items,State=state},0);
        }
        private sealed class Entry
        {
            internal BuffIndex[] Indices;
            internal BuffIndex Single;
            internal Func<object,double> ReadStored;
            internal readonly SnapshotTextCache<QualityCurrentInputs> Text;
            internal Entry(string id){Text=new SnapshotTextCache<QualityCurrentInputs>((s,_)=>QualityCurrentRules.Render(id,s.Items,s.State));}
        }
    }
}
