using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using LookingGlassExtensions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class Program
{
    static int checks;
    static void Check(bool ok,string message) { if(!ok) throw new Exception("FAIL: "+message); checks++; }
    static int Main(string[] args)
    {
        if(args.Length>0 && args[0]=="--benchmark") return Benchmark();
        if(args.Length==3 && args[0]=="--installed-content")
        {ContentVerification.Schemas(args[1],args[2],null,Check);Console.WriteLine("PASS: "+checks+" installed content schema/coefficient checks.");return 0;}
        if(args.Length>=5 && args[0]=="--more-quality")
        { MoreQualityVerification.Assembly(args[1],args[2],args[3],args[4],Check); if(args.Length>=6)MoreQualityVerification.Squared(args[5],Check); Console.WriteLine("PASS: "+checks+" MoreQuality/Squared binary and schema checks."); return 0; }
        if(args.Length==3 && args[0]=="--runtime-access")
        { AuditRuntimeAccess(args[1],args[2]); Console.WriteLine("PASS: "+checks+" runtime game-access checks. No game process executed."); return 0; }
        if(args.Length>0 && args[0]=="--dynamic-benchmark") return DynamicBenchmark();
        VerifyDynamicOptimizations();
        MoreQualityVerification.Run(Check,Balanced);
        ContentVerification.Run(Check,Balanced);
        VerifyQualityCorrections();
        VerifyBuffRegistration();
        string cardSummary = EnemyPingText.Monster("FLYINGVERMIN_BODY_NAME", false);
        Check(cardSummary.Contains("spits") && EnemyPingText.Compose(cardSummary, "") == cardSummary &&
            EnemyPingText.Compose(cardSummary, "Magnetic").StartsWith(cardSummary + "\n<color=") &&
            EnemyPingText.Compose(cardSummary, "Magnetic").EndsWith("\nMagnetic"),
            "Enemy card shows Blind Pest attacks before the separator and affixes");
        string affixCard = EnemyPingText.Format("Plated", "Blocks 80% of hits. <color=#ffffff>Grants armor.</color>", true);
        Check(affixCard.Contains("</b></color>\n") && affixCard.Contains("<color=#FFD66B>80%</color>") &&
            affixCard.Contains("<color=#91DFD4>armor</color>") && affixCard.Contains("<color=#ffffff>"),
            "Affix headings and highlights preserve existing rich-text tags");
        Check(EnemyPingText.Elite("ELITE_MODIFIER_RISINGTIDES_MIRROR", false).Contains("steal items"),
            "Phenakite uses its registered Mirror token and describes item theft");
        Check(EnemyPingText.Monster("BELL_BODY_NAME", true).Contains("grant armor") &&
            !EnemyPingText.Monster("BELL_BODY_NAME", false).Contains("grant armor"),
            "Brass Contraption armor support is specific to EnemiesPlusPlus");
        Check(EnemyPingText.Plated(6).Contains("6 hits") && EnemyPingText.Plated(1).StartsWith("Every hit"),"Plated description follows the configured interval");
        Check(EnemyPingText.Elite("ELITE_MODIFIER_RISINGTIDES_MONEY",true).Contains("zone") &&
            EnemyPingText.Elite("ELITE_MODIFIER_RISINGTIDES_MONEY",false).Contains("airborne"),"Magnetic description distinguishes the rework");
        Check(EnemyPingText.Elite("ELITE_MODIFIER_RISINGTIDES_BARRIER",true,true)=="Applies random debuffs on hit." &&
            EnemyPingText.Elite("ELITE_MODIFIER_RISINGTIDES_BARRIER",false).Contains("knockback"),"Bismuth respects barrier removal");
        Check(EnemyPingText.Elite("ELITE_MODIFIER_RISINGTIDES_WATER",true).Contains("periodic hits") &&
            EnemyPingText.Elite("ELITE_MODIFIER_RISINGTIDES_WATER",false).Contains("Invulnerable"),"Aquamarine distinguishes reworked and idle protection");
        Check(EnemyPingText.Elite("ELITE_MODIFIER_UNKNOWN",false)==null,"Unknown affixes have no invented effect");
        Check(!EnemyPingText.IsDescription("????","DESC") && !EnemyPingText.IsDescription("Become an aspect of fire.","DESC") &&
            EnemyPingText.IsDescription("Burns on hit.","DESC"),"Reject aspect placeholders");
        Check(EnemyPingText.Monster("BEETLE_BODY_NAME",true).Contains("burrows") &&
            !EnemyPingText.Monster("BEETLE_BODY_NAME",false).Contains("burrows"),"Beetle uses the EnemiesPlusPlus-specific note only when supported");
        VerifyWeaponCache();
        var counts=new QCounts(3,2,0,0,0);
        Check(counts.Total==5 && counts.QualityTotal==2,"Mixed family is counted once");
        Check(counts.Add(4,1).Total==6 && counts.Total==5,"Preview is immutable");
        Check(new QCounts(0,8,3,2,1).HighestTier==4,"Highest tier ignores lower-tier quantity");
        Check(new QCounts(0,2,0,0,0).Product(.9,.8,.7,.5)==.81,"Multiplicative stacking");
        Check(new QCounts(-1,-1,0,0,0).Total==0,"No negative counts");
        string mixed=QualityRules.Render("CritGlasses",new QCounts(3,2,1,0,1));
        Check(mixed.Contains("180%"),"Mixed Lens-Maker quality bonus 2*.15+.3+1.2 = 180%");
        Check(QualityRules.Render("Hoof",new QCounts(3,2,1,0,0)).Contains("132%"),"Mixed hoof family total");
        Check(QualityRules.Render("Syringe",new QCounts(1,1,1,1,1)).Contains("360%"),"Mixed syringe family total");
        Check(QualityRules.Render("PersonalShield",new QCounts(0,10,2,1,1)).Contains("10% max HP"),"Highest-only shield gain");
        Check(QualityRules.Render("SecondarySkillMagazine",new QCounts(0,2,0,0,0)).Contains("27.75%"),"Nonlinear magazine chance");
        string mocha=QualityRules.Render("AttackSpeedAndMoveSpeed",new QCounts(1,0,0,1,0));
        Check(mocha.Contains("40%") && mocha.Contains("only one at a time") && !mocha.Contains("Attack speed bonus:") && !mocha.Contains("Movement speed bonus:"),"Epic Mocha has one conditional 40% bonus, not two simultaneous bonuses");
        Check(mocha.Contains("relative to its base value") && mocha.Contains("excluding sprint") && mocha.Contains("Ties favor movement speed"),"Mocha describes the actual normalized comparison and tie rule");
        Check(QualityRules.Render("AttackSpeedAndMoveSpeed",new QCounts(3,1,1,1,1)).Contains("130%"),"Mixed Mocha qualities combine into one conditional bonus");
        Check(Balanced(mocha),"Balanced conditional Mocha styles");
        var dampenerCounts=new QCounts(2,1,0,0,0);
        string lgVanilla="<size=110%>Original vanilla shield description.\n\nArmor: 90\nProc Coefficient: 1.0</size>";
        string vanillaTooltip=QualityPresentation.Compose(true,lgVanilla,"Unused variant text","\nArmor: 90",dampenerCounts,false,"Maximum radius increase: 5 m\n");
        Check(vanillaTooltip.StartsWith(lgVanilla.Substring(0,lgVanilla.Length-7)),"Vanilla keeps the full LookingGlass description and original stats prefix");
        Check(!vanillaTooltip.Contains("Unused variant text") && vanillaTooltip.Split("Armor: 90").Length==2,"Vanilla neither replaces description nor duplicates base calculations");
        Check(vanillaTooltip.Contains("Family total:") && vanillaTooltip.Contains("Maximum radius increase: 5 m"),"Vanilla appends combined quality calculation");
        string variantTooltip=QualityPresentation.Compose(false,"<size=110%>old</size>","Uncommon shield description.","\nArmor: 90",dampenerCounts,false,"Maximum radius increase: 5 m\n");
        Check(variantTooltip.StartsWith("<size=110%>Uncommon shield description.") && !variantTooltip.Contains("Original vanilla shield description"),"Quality variant keeps the hovered tier's own description");
        string preview=QualityPresentation.Compose(true,"<size=110%>Vanilla\nWith another stack, you will have:\nArmor: 120</size>","", "",dampenerCounts.Add(0,1),true,"Quality extra");
        Check(preview.Split("With another stack, you will have:").Length==2 && !preview.Contains("After this pickup"),"Vanilla preview retains LookingGlass heading exactly once");
        Check(vanillaTooltip.EndsWith("</size>") && Balanced(vanillaTooltip) && Balanced(variantTooltip),"Distinct tooltips preserve font wrapper and balanced styles");
        CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("pt-BR");
        Check(Display.N(.125)=="0.13","Locale-invariant English formatting");
        Check(Display.CloseStyles("<style=cKeywordName>Looting</style><style=cSub>Ammo.").EndsWith("Ammo.</style>"),"Close original HUNK keyword style");
        Check(WeaponPresentation.EmptyReload(1.2,16,false)==1.2,"MUP magazine reload");
        Check(Math.Abs(WeaponPresentation.EmptyReload(.7,6,true)-3.8)<.0001,"Six-round empty reload includes startup, insert checks and exit");
        var mup=WeaponPresentation.Render(new WeaponView{Id="MUP",Damage=3.2,Proc=1,Duration=.5,Reload=1.2,Magazine=16});
        Check(mup.Contains("120 RPM")&&mup.Contains("1.2s")&&mup.Contains("320%"),"Compact MUP stats and reload");
        Check(mup.Split('\n').Length<=7 && !mup.Contains("HUNK Loadout Details"),"Compact presentation without addon header");
        Check(!mup.Contains("Max Reserve")&&!mup.Contains("Uncapped"),"Uncapped reserve row omitted by user preference");
        var infinite=WeaponPresentation.Render(new WeaponView{Id="BROOMHC",Damage=1.8,Proc=1,Duration=.5,Reload=1.4,Magazine=9,Infinite=true,FixedCadence=false,RoundReload=false});
        Check(infinite.Contains("Infinite")&&infinite.Contains("1.4s"),"Infinite reserve still requires magazine reload");
        var revolver=WeaponPresentation.Render(new WeaponView{Id="REVOLVER",Damage=12,Proc=1,Duration=.15,Reload=.7,Magazine=6,RoundReload=true,FixedCadence=false});
        Check(revolver.Contains("3.8s")&&revolver.Contains("0.4s"),"Round reload display includes full time and insert interval");
        Check(QualityRules.Render("CloverVoid",new QCounts(0,100,0,0,0)).Contains("100%"),"Normalized RNG chance caps at 100%");
        Check(HunkAttachments.Render("MUP",1.2).Contains("0.6s") && HunkAttachments.Render("MUP",1.2).Contains("33 rounds"),"MUP attachment reload and magazine");
        Check(HunkAttachments.Render("MAGNUM",1).Contains("×2 headshots"),"Magnum laser follows actual implementation");
        foreach(var profile in Profiles.All)
        {
            var attachment=HunkAttachments.Render(profile.Key,1.2);
            Check(Balanced(attachment),"Balanced attachment styles "+profile.Key);
        }
        var fields=new Dictionary<string,double>{{"invulnTime",80},{"stackingInvuln",40},{"procChance",.25},{"damageCoefficient",5},{"bounceTargets",2},{"repeatDamageMultiplier",1}};
        string SS(string id,int n,int mode=0,bool reactor=false)=>StarstormRules.Render(id,n,key=>fields[key],_=>0,_=>0,mode,reactor,true,true);
        Check(SS("PortableReactor",3).Contains("160s") && SS("PortableReactor",3).Contains("Invulnerable"),"Reactor stack duration");
        Check(SS("PortableReactor",3,0,true).Contains("100") && !SS("PortableReactor",3,0,true).Contains("Invulnerable"),"Squared reactor replacement");
        Check(SS("ErraticGadget",3,2).Contains("6×") && !SS("ErraticGadget",3,2).Contains("On-hit lightning chance"),"Squared damage-only mode");
        Check(SS("ErraticGadget",3,1).Contains("2×") && SS("ErraticGadget",3,1).Contains("7"),"Squared mixed mode and bounce targets");
        Check(Math.Abs(StarstormRules.InverseHyperbolic(10,.2,50,3)-(10+40*(1-1/1.4)))<1e-9,"MSU inverse hyperbolic implementation");
        Check(HunkItemRules.Render("SecondarySkillMagazine",3,false).Contains("3 Fake Ammo"),"Backup Magazine fake ammo scales per copy");
        Check(HunkItemRules.Render("EquipmentMagazineVoid",4,false).Contains("4 Fake Ammo"),"Lysate Cell fake ammo scales per copy");
        Check(HunkItemRules.Render("AlienHead",3,false).Contains("+75%"),"Alien Head additive pickup bonus");
        Check(HunkItemRules.Render("AlienHead",3,true).Contains("+30%"),"Green Alien Head reduced pickup bonus");
        Check(HunkItemRules.Render("LunarBadLuck",3,false).Contains("×4"),"Purity uses one plus copy count rather than repeated doubling");
        Check(HunkItemRules.Render("Bandolier",8,false)==HunkItemRules.Render("Bandolier",1,false),"Bandolier refill does not scale with item copies");
        Check(!HunkItemRules.Render("Bandolier",1,false).Contains("half"),"Bandolier follows published full-mag refill");
        Check(HunkItemRules.Render("Unknown",3,false)=="","Unrelated items get no HUNK note");
        foreach(string id in new[]{"SecondarySkillMagazine","EquipmentMagazineVoid","AlienHead","KillEliteFrenzy","Bandolier","LunarBadLuck"})
            Check(Balanced(HunkItemRules.Render(id,2,false)),"Balanced HUNK item note "+id);
        string note=HunkItemRules.Render("SecondarySkillMagazine",2,false);
        string added=HunkItemRules.Append("<size=100%>Original description\nOriginal calculations</size>",note);
        Check(added.StartsWith("<size=100%>Original description\nOriginal calculations") && added.EndsWith("</size>") && added.IndexOf(HunkItemRules.Heading)<added.IndexOf("</size>"),"HUNK note preserves original calculation and size wrapper");
        Check(HunkItemRules.Append(added,note)==added,"No duplicated HUNK note");
        if(args.Length>=1) AuditQuality(args[0]);
        if(args.Length>=2) AuditAssembly(args[1]);
        if(args.Length>=3) AuditSchemas(args[2]);
        if(args.Length>=4)
        {
            var previews=new Dictionary<string,string>{{"MUP",mup+"\n\n"+HunkAttachments.Render("MUP",1.2)},{"Quality mixed family",mixed},{"Portable Reactor",SS("PortableReactor",3,0,true)}};
            File.WriteAllText(args[3],System.Text.Json.JsonSerializer.Serialize(previews));
        }
        Console.WriteLine("PASS: "+checks+" checks. No game process executed.");
        return 0;
    }
    sealed class LiveWeapon
    {
        public float Damage=3.2f, Proc=1, Duration=.5f, Reload=1.2f, Range=0;
        public int Magazine=16;
        public bool RoundReload=false, Infinite=false;
        public bool Dud { get; set; }
    }
    static void VerifyBuffRegistration()
    {
        Check(QualityBuffTexts.TryGroup("KillMoveSpeed",1,out var harpoon)&&harpoon.Name=="Hunter's Harpoon — Momentum (Uncommon)","Readable name and tier for screenshot Harpoon buff");
        Check(!harpoon.Description.Contains("0.5%")&&harpoon.Description.Contains("depends on your quality copies"),"Harpoon buff description avoids a fixed per-buff value that would ignore mixed inventory");
        Check(!QualityBuffTexts.TryGroup("Unknown",1,out _)&&!QualityBuffTexts.TryGroup("KillMoveSpeed",0,out _),"Do not rename unknown groups or vanilla base buff");
        var live=new Dictionary<string,string>();var owned=new Dictionary<string,string>();int writes=0;
        void Setup(string name,string value){writes++;live["LG_TOKEN_"+name]=value;}
        Check(BuffTokenRegistration.Add(live,owned,"bdKillMoveSpeedUncommon",harpoon,Setup),"Register both LookingGlass buff tokens");
        Check(live["LG_TOKEN_NAME_bdKillMoveSpeedUncommon"]==harpoon.Name && live["LG_TOKEN_DESCRIPTION_bdKillMoveSpeedUncommon"]==harpoon.Description,"Use exact runtime buff name and LookingGlass key convention");
        Check(!BuffTokenRegistration.Add(live,owned,"bdKillMoveSpeedUncommon",harpoon,Setup)&&writes==2,"Repeated application does not rewrite existing tokens");
        live.Clear();
        Check(BuffTokenRegistration.Add(live,owned,"bdKillMoveSpeedUncommon",harpoon,Setup)&&owned.Count==2,"Re-register after language strings reload without growing ownership records");
        live["LG_TOKEN_DESCRIPTION_bdKillMoveSpeedUncommon"]="Another mod changed this.";
        BuffTokenRegistration.RemoveOwned(live,owned);
        Check(!live.ContainsKey("LG_TOKEN_NAME_bdKillMoveSpeedUncommon")&&live["LG_TOKEN_DESCRIPTION_bdKillMoveSpeedUncommon"]=="Another mod changed this.","Unload removes only tokens still owned by this addon");
        foreach(string existing in new[]{"NAME_","DESCRIPTION_"})
        {
            live.Clear();owned.Clear();writes=0;live["LG_TOKEN_"+existing+"buff"]="Preserve me";
            Check(!BuffTokenRegistration.Add(live,owned,"buff",harpoon,Setup)&&writes==0&&owned.Count==0,"Preserve existing complete or partial third-party registration "+existing);
        }
    }
    static void VerifyQualityCorrections()
    {
        var rare=new QCounts(0,0,1,0,0);
        string extra=QualityRules.Render("Syringe",rare);
        string variant=QualityPresentation.Compose(false,"<size=100%>old</size>","Rare Syringe: 60%.","\n<color=\"white\">Attack Speed: </color><style=cIsDamage>15%</style>",rare,false,extra,"Syringe");
        Check(variant.Contains("60%")&&!variant.Contains("15%")&&!variant.Contains("Base stats — all copies"),"Rare Syringe shows final 60% without obsolete 15% baseline or empty base section");
        var mixed=new QCounts(1,0,1,0,0);
        Check(QualityPresentation.Compose(false,"", "Rare Syringe", "\nAttack Speed: 30%",mixed,false,QualityRules.Render("Syringe",mixed),"Syringe").Contains("75%"),"Mixed normal and Rare Syringe displays final 75%");
        var mappings=new Dictionary<string,string[]>{{"Syringe",new[]{"Attack Speed:"}},{"Hoof",new[]{"Movement Speed:"}},{"SprintBonus",new[]{"Sprint Bonus:","Actual Movement Speed:"}},{"Feather",new[]{"Extra Jumps:"}},{"Pearl",new[]{"Health Bonus:"}}};
        foreach(var mapping in mappings)
        {
            var counts=new QCounts(1,1,1,0,0);
            const string description="Keep my original vanilla description.";
            string rows=string.Concat(mapping.Value.Select(label=>"\n<color=\"white\">"+label+" </color><style=cIsUtility>1</style>"));
            string original="<size=100%>"+description+"\nWith another stack, you will have:"+rows+"\nProc Coefficient: 1</size>";
            string result=QualityPresentation.Compose(true,original,description,"",counts,true,QualityRules.Render(mapping.Key,counts),mapping.Key);
            Check(result.StartsWith("<size=100%>"+description)&&result.Contains("With another stack, you will have:")&&result.Contains("Proc Coefficient: 1"),"Preserve native description, preview and unrelated rows "+mapping.Key);
            Check(mapping.Value.All(label=>!result.Contains(label))&&result.Contains("(family total)")&&result.Contains("Combined item effects")&&result.EndsWith("</size>")&&Balanced(result),"Remove only replaced baselines, including colored labels "+mapping.Key);
        }
        Check(QualityBaselinePolicy.Filter("Syringe",rare,"Attack Speed: 15%</size>")=="</size>","Removing last baseline preserves closing size tag");
        string pearlBase="\nHealth Bonus: 10%";
        Check(QualityBaselinePolicy.Filter("Pearl",rare,pearlBase)==pearlBase,"Pearl keeps native health when no Uncommon health bonus is present");
        Check(QualityBaselinePolicy.Filter("Syringe",new QCounts(2,0,0,0,0),"Attack Speed: 30%")=="Attack Speed: 30%","Vanilla-only inventory is unchanged");
        Check(QualityBaselinePolicy.Filter("PersonalShield",rare,"Shield Bonus: 8%")=="Shield Bonus: 8%","Independent extra mechanics retain their native baseline");
        var harpoon=new QCounts(0,1,0,0,0);
        var state=new QualityCurrentState{Buffs=new QCounts(0,20,0,0,0),Active=true};
        string current=QualityCurrentRules.Render("MoveSpeedOnKill",harpoon,state);
        Check(current.Contains("20")&&current.Contains("10%"),"Twenty Uncommon Harpoon buffs yield current 10% movement bonus");
        var itemCounts=new QCounts(0,1,1,0,0);
        state.Buffs=new QCounts(0,10,5,0,0);
        Check(QualityCurrentRules.Render("MoveSpeedOnKill",itemCounts,state).Contains("16.5%"),"Harpoon sums quality buff tiers and all item weights");
        Check(QualityCurrentRules.Render("AttackSpeedOnCrit",harpoon,state).Contains("15%"),"Predatory Instincts uses actual quality buff count");
        Check(QualityCurrentRules.Render("WardOnLevel",harpoon,state).Contains("35%"),"Warbanner weights the active buff qualities rather than item copies");
        var charge=new QualityCurrentState{Buffs=new QCounts(0,50,0,0,0)};
        string shield=QualityCurrentRules.Render("ShieldBooster",harpoon,charge);
        Check(shield.Contains("50%")&&shield.Contains("100% base")&&shield.Contains("2.5 m"),"Kinetic Dampener shows current half-charge damage and radius instead of maximum only");
        string nearby=QualityCurrentRules.Render("AttackSpeedPerNearbyAllyOrEnemy",harpoon,new QualityCurrentState{Buffs=new QCounts(0,2,0,0,0)});
        Check(nearby.Contains("10%")&&nearby.Contains("10 m"),"Nearby attack-speed item shows current kill stacks and additional diameter");
        state.Active=false;
        Check(QualityCurrentRules.Render("WarCryOnMultiKill",harpoon,state).Contains(">0%</style>"),"Pauldron damage is zero when native War Cry is inactive");
        state.Stored=27;
        Check(QualityCurrentRules.Render("ShinyPearl",harpoon,state).Contains("0.27"),"Current luck uses real stored buff count");
        foreach(string id in new[]{"BonusGoldPackOnKill","HealWhileSafe","FlatHealth","Infusion","PersonalShield"})Check(QualityCurrentRules.Render(id,harpoon,state).Contains("27"),"Current stored value is shown "+id);
        var liveCache=new SnapshotTextCache<QualityCurrentInputs>((s,_)=>QualityCurrentRules.Render("MoveSpeedOnKill",s.Items,s.State));
        var inputs=new QualityCurrentInputs{Items=harpoon,State=new QualityCurrentState{Buffs=new QCounts(0,1,0,0,0)}};
        string first=liveCache.Get(inputs,0);inputs.State.Buffs=new QCounts(0,2,0,0,0);
        string second=liveCache.Get(inputs,0);
        Check(first!=second&&second.Contains("1%"),"Live accumulator changes invalidate cached current text immediately");
        inputs.State.Buffs=new QCounts();Check(liveCache.Get(inputs,0).Contains(">0%</style>"),"Stage/death reset to zero updates the current bonus");
        Check(Balanced(current)&&Balanced(second),"Live bonus rows have balanced rich text");
    }
    static Func<WeaponSnapshot> Capture(LiveWeapon source)
    {
        var value=System.Linq.Expressions.Expression.Constant(source);
        System.Linq.Expressions.Expression Field(string name)=>System.Linq.Expressions.Expression.Field(value,name);
        return WeaponSnapshot.CompileCapture(Field("Damage"),Field("Proc"),Field("Duration"),Field("Reload"),Field("Range"),Field("Magazine"),Field("RoundReload"),Field("Infinite"),System.Linq.Expressions.Expression.Property(value,"Dud"));
    }
    static void VerifyWeaponCache()
    {
        var source=new LiveWeapon();
        var capture=Capture(source);
        int renders=0;
        var cache=new SnapshotTextCache<WeaponSnapshot>((state,variant)=>{renders++;return WeaponPresentation.Render(state,"MUP",1,false,variant);});
        var initial=capture();
        string wheel=cache.Get(initial,2);
        bool reused=true;
        for(int i=0;i<10000;i++) reused &= object.ReferenceEquals(wheel,cache.Get(capture(),2));
        Check(reused,"10,000 stable weapon reads reuse the same string");
        Check(renders==1,"Repeated wheel reads format only once");
        string full=cache.Get(initial,3);
        Check(full.Contains("Attachments")&&!wheel.Contains("Attachments"),"Wheel and full tooltips cache separate attachment variants");
        Check(!cache.Get(initial,0).Contains("Proc Coefficient")&&cache.Get(initial,2).Contains("Proc Coefficient"),"Live proc display toggle selects the correct cached variant");
        Check(object.ReferenceEquals(full,cache.Get(initial,3)),"Returning to a prior display variant reuses it");
        foreach(var field in typeof(WeaponSnapshot).GetFields(BindingFlags.NonPublic|BindingFlags.Instance))
        {
            object changed=initial;
            if(field.FieldType==typeof(float)) field.SetValue(changed,(float)field.GetValue(changed)+1);
            else if(field.FieldType==typeof(int)) field.SetValue(changed,(int)field.GetValue(changed)+1);
            else if(field.FieldType==typeof(bool)) field.SetValue(changed,!(bool)field.GetValue(changed));
            int before=renders;
            cache.Get((WeaponSnapshot)changed,2);
            Check(renders==before+1,"Changing snapshot input invalidates cache: "+field.Name);
            cache.Get(initial,2);
        }
        source.Damage=6; source.Magazine=33; source.Dud=true;
        var updated=capture();
        Check(updated.Damage==6&&updated.Magazine==33&&updated.Dud,"Compiled capture reads live mutable fields and config property, not startup constants");
        Check(cache.Get(updated,2).Contains("600%") && cache.Get(updated,2).Contains("33"),"Changed weapon values immediately refresh rendered text");
        foreach(var profile in Profiles.All)
        {
            var p=profile.Value;
            foreach(int variant in new[]{0,1,2,3})
            {
                var state=new WeaponSnapshot(3.2f,1,.5f,1.2f,0,16,false,false,false);
                string before=WeaponPresentation.Render(new WeaponView{Id=profile.Key,Damage=state.Damage,Proc=state.Proc,Duration=state.Duration,Reload=state.Reload,Magazine=state.Magazine,Pellets=p.Pellets,FixedCadence=p.FixedCadence,ShowProc=(variant&2)!=0})+"\n";
                if((variant&1)!=0)before+=HunkAttachments.Render(profile.Key,state.Reload);
                string after=WeaponPresentation.Render(state,profile.Key,p.Pellets,p.FixedCadence,variant);
                Check(before.TrimEnd()==after,"Rendering equivalence "+profile.Key+" variant "+variant);
            }
        }
    }
    static string benchmarkSink;
    static class BalanceFields { internal static float Fraction=.25f; internal static int Count=3; internal static double Coefficient=1.5; }
    static void VerifyDynamicOptimizations()
    {
        var readers=new LiveNumberFields(typeof(BalanceFields));
        Check(readers.Read("Fraction")==Convert.ToDouble(BalanceFields.Fraction) && readers.Read("Count")==3 && readers.Read("Coefficient")==1.5,"Compiled numeric readers preserve float/int/double conversion");
        BalanceFields.Fraction=.75f; BalanceFields.Count=7; BalanceFields.Coefficient=4.25;
        Check(readers.Read("Fraction")==.75 && readers.Read("Count")==7 && readers.Read("Coefficient")==4.25,"Cached numeric accessors observe changed balance values immediately");
        foreach(string id in new[]{"CritGlasses","AttackSpeedAndMoveSpeed","PersonalShield","BarrierOnKill","SecondarySkillMagazine","Pearl","DeathMark","ExtraShrineItem"})
        {
            var cache=new QualityEffectsCache(id);
            var q=new QCounts(2,1,0,1,0);
            string first=cache.Render(q,1,100);
            Check(first==QualityRules.Render(id,q,1,100),"Quality cache preserves formula output "+id);
            Check(object.ReferenceEquals(first,cache.Render(q,1,100)),"Stable Quality extra reuses text "+id);
            foreach(var changed in new[]{new QCounts(3,1,0,1,0),new QCounts(2,2,0,1,0),new QCounts(2,1,1,1,0),new QCounts(2,1,0,2,0),new QCounts(2,1,0,1,1)})
                Check(cache.Render(changed,1,100)==QualityRules.Render(id,changed,1,100),"Changed family tier count is fresh "+id);
            Check(cache.Render(q,5,100)==QualityRules.Render(id,q,5,100),"Level change is fresh "+id);
            Check(cache.Render(q,5,250)==QualityRules.Render(id,q,5,250),"Bonus health change is fresh "+id);
            Check(cache.Render(q.Add(4,1),5,250)==QualityRules.Render(id,q.Add(4,1),5,250),"Next-pickup preview stays fresh "+id);
        }
        Check(new QCounts(1,2,3,4,5).Combine(new QCounts(5,4,3,2,1)).Mix()==new QCounts(6,6,6,6,6).Mix(),"Team count combination preserves all five tiers");
        foreach(string id in new[]{"ItemOnBossKill","ItemOnEliteKill","ScrapFromChest","FieldAccelerator"})
        {
            int reads=0,total=3;
            string Render()=>StarstormRules.Render(id,1,_=>.1,_=>0,_=>0,0,false,false,true,_=>{reads++;return total;});
            string before=Render();
            Check(reads==1,"One team scan per tooltip "+id);
            total=8; string after=Render();
            Check(reads==2 && before!=after && after.Contains("8"),"New tooltip reads changed team count "+id);
        }
    }
    static int DynamicBenchmark()
    {
        const int iterations=100000;
        var q=new QCounts(3,2,1,1,1);
        var quality=new QualityEffectsCache("CritGlasses");
        var numbers=new LiveNumberFields(typeof(BalanceFields));
        var field=typeof(BalanceFields).GetField("Fraction",BindingFlags.Static|BindingFlags.NonPublic);
        double sink=0;
        for(int i=0;i<10000;i++){benchmarkSink=QualityRules.Render("CritGlasses",q,1,0);benchmarkSink=quality.Render(q,1,0);sink+=numbers.Read("Fraction");}
        object Measure(Action work)
        {
            var times=new List<double>();long bytes=0;
            for(int round=0;round<5;round++)
            {
                var timer=System.Diagnostics.Stopwatch.StartNew();long before=GC.GetAllocatedBytesForCurrentThread();
                for(int i=0;i<iterations;i++)work();
                bytes=GC.GetAllocatedBytesForCurrentThread()-before; timer.Stop(); times.Add(timer.Elapsed.TotalMilliseconds*1000000/iterations);
            }
            times.Sort();return new {medianNanoseconds=times[2],bytesPerCall=(double)bytes/iterations};
        }
        var result=new {
            runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            iterationsPerRound=iterations,rounds=5,
            qualityUncached=Measure(()=>benchmarkSink=QualityRules.Render("CritGlasses",q,1,0)),
            qualityCached=Measure(()=>benchmarkSink=quality.Render(q,1,0)),
            numericReflection=Measure(()=>sink+=Convert.ToDouble(field.GetValue(null))),
            numericCompiled=Measure(()=>sink+=numbers.Read("Fraction")),
            note="Isolated .NET stable Quality-extra text and live numeric field access; excludes inventory capture, LookingGlass, Unity, hooks and full tooltip composition; not an FPS/whole-game CPU result"
        };
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(result,new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
        GC.KeepAlive(sink); GC.KeepAlive(benchmarkSink); return 0;
    }
    static int Benchmark()
    {
        const int iterations=100000, rounds=5;
        var source=new LiveWeapon();
        var capture=Capture(source);
        string Render(WeaponSnapshot state,int variant)=>WeaponPresentation.Render(state,"MUP",1,false,variant);
        var cache=new SnapshotTextCache<WeaponSnapshot>(Render);
        for(int i=0;i<10000;i++){benchmarkSink=Render(capture(),2);benchmarkSink=cache.Get(capture(),2);}
        var uncachedTimes=new List<double>();var cachedTimes=new List<double>();
        long rawBytes=0, cachedBytes=0;
        for(int round=0;round<rounds;round++)
        {
            var timer=System.Diagnostics.Stopwatch.StartNew();
            long before=GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<iterations;i++) benchmarkSink=Render(capture(),2);
            rawBytes=GC.GetAllocatedBytesForCurrentThread()-before;
            timer.Stop();uncachedTimes.Add(timer.Elapsed.TotalMilliseconds*1000000/iterations);
            timer.Restart();before=GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<iterations;i++) benchmarkSink=cache.Get(capture(),2);
            cachedBytes=GC.GetAllocatedBytesForCurrentThread()-before;
            timer.Stop();cachedTimes.Add(timer.Elapsed.TotalMilliseconds*1000000/iterations);
        }
        uncachedTimes.Sort();cachedTimes.Sort();
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new {
            runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            scenario="Stable MUP wheel text; live compiled input capture plus formatter versus snapshot cache; no Unity, hooks, config lookups or game loop",
            iterationsPerRound=iterations,rounds,
            uncachedMedianNanoseconds=uncachedTimes[rounds/2],cachedMedianNanoseconds=cachedTimes[rounds/2],
            uncachedBytesPerCall=(double)rawBytes/iterations,cachedBytesPerCall=(double)cachedBytes/iterations,
            note="Synthetic .NET microbenchmark, not an FPS or Unity/Mono CPU measurement"
        },new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
        GC.KeepAlive(benchmarkSink);
        return 0;
    }
    static bool Balanced(string text)
    {
        int depth=0;
        foreach(System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text,@"<style=[^>]+>|</style>"))
        { depth+=m.Value=="</style>"?-1:1; if(depth<0)return false; }
        return depth==0;
    }
    static void AuditSchemas(string refs)
    {
        using var h=ModuleDefinition.ReadModule(Path.Combine(refs,"HunkMod.dll"));
        var types=h.Types.SelectMany(Flatten).ToDictionary(t=>t.FullName);
        var controller=types["HunkMod.Modules.Components.HunkController"];
        var ammoPickup=controller.Methods.Single(m=>m.Name=="AddAmmoFromIndex");
        bool HasFloat(MethodDefinition method,float value)=>method.Body.Instructions.Any(i=>i.OpCode==OpCodes.Ldc_R4 && Math.Abs((float)i.Operand-value)<1e-5);
        Check(HasFloat(ammoPickup,.25f)&&HasFloat(ammoPickup,.1f),"Published Alien Head pickup coefficients");
        var refill=controller.Methods.Single(m=>m.Name=="ApplyBandolier");
        Check(HasFloat(refill,1)&&!HasFloat(refill,.5f),"Published Bandolier full-mag amount");
        Check(controller.Methods.Single(m=>m.Name=="ConsumeAmmo").Body.Instructions.Any(i=>i.Operand is FieldReference f && f.Name=="NoCooldowns"),"Published Brainstalks ammo exemption");
        Check(types["HunkWeaponDef"].Fields.Any(f=>f.Name=="itemDef" && f.FieldType.FullName=="RoR2.ItemDef"),"Published weapon-to-item mapping");
        var radial=types["HunkMod.Modules.Components.WeaponRadial"].Methods.Single(m=>m.Name=="Update");
        var radialReads=radial.Body.Instructions.Where(i=>i.OpCode==OpCodes.Ldfld && i.Operand is FieldReference f && f.DeclaringType.FullName=="RoR2.Skills.SkillDef" && f.Name=="skillDescriptionToken").ToArray();
        Check(radialReads.Length==1,"One unambiguous radial skill-description read");
        Check(radialReads[0].Next.OpCode==OpCodes.Call && radialReads[0].Next.Operand is MethodReference read && read.DeclaringType.FullName=="RoR2.Language" && read.Name=="GetString" && read.Parameters.Count==1 && read.ReturnType.FullName=="System.String","Exact radial replacement signature and stack shape");
        var expected=new Dictionary<string,double[]>{
            ["MUP"]=new[]{3.2,1,.5},["M19"]=new[]{5d,1,.6},["SG09"]=new[]{5d,1,.4},["SMG"]=new[]{1.1,1,.12},
            ["AR"]=new[]{3.85,1,.2},["BROOMHC"]=new[]{1.8,1,.5},["MAGNUM"]=new[]{15d,1,1},["REVOLVER"]=new[]{12d,1,.15},
            ["COLT"]=new[]{20d,1,1},["BLUEROSE"]=new[]{38d,1,.8},["GOLDGUN"]=new[]{999d,5,.8},["SHOTGUN"]=new[]{1.5,1,1.2},
            ["M3"]=new[]{1.3,1,.75},["SSG"]=new[]{2.5,1,.9},["SLUGGER"]=new[]{30d,1,1.2},["STREET_SWEEPER"]=new[]{.24,.33,.2},
            ["FLAMETHROWER"]=new[]{1.75,1,.05},["MINIGUN"]=new[]{2.5,1,.05},["GRENADELAUNCHER"]=new[]{32d,1,1.2},
            ["MGL"]=new[]{24d,1,2},["SPARKSHOT"]=new[]{10d,1,1.8},["RAILGUN"]=new[]{200d,3,4.5},["ATM2"]=new[]{80d,1,1.4},["RPG"]=new[]{80d,1,1.4}};
        foreach(var pair in Profiles.All)
        {
            var p=pair.Value;
            Check(types.ContainsKey(p.State),"HUNK state "+pair.Key);
            var t=types[p.State];
            if(!p.FixedDamage.HasValue) Check(t.Fields.Any(f=>f.Name==p.DamageField),"Damage field "+pair.Key);
            if(!p.FixedProc.HasValue) Check(t.Fields.Any(f=>f.Name==p.ProcField),"Proc field "+pair.Key);
            if(!p.FixedDuration.HasValue) Check(t.Fields.Any(f=>f.Name=="baseDuration"),"Cycle field "+pair.Key);
            Check(Math.Abs((p.FixedDamage??Initial(t,p.DamageField))-expected[pair.Key][0])<1e-4,"Published damage "+pair.Key);
            Check(Math.Abs((p.FixedProc??Initial(t,p.ProcField))-expected[pair.Key][1])<1e-4,"Published proc "+pair.Key);
            Check(Math.Abs((p.FixedDuration??Initial(t,"baseDuration"))-expected[pair.Key][2])<1e-4,"Published cycle baseline "+pair.Key);
        }
        using var ss=ModuleDefinition.ReadModule(Path.Combine(refs,"Starstorm2.dll"));
        var ssTypes=ss.Types.SelectMany(Flatten).ToDictionary(t=>t.FullName);
        var own=SyntaxFactory.ParseSyntaxTree(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"../../../../src/StarstormRules.cs"))).GetRoot();
        foreach(var section in own.DescendantNodes().OfType<SwitchSectionSyntax>())
        {
            var label=section.Labels.OfType<CaseSwitchLabelSyntax>().FirstOrDefault()?.Value as LiteralExpressionSyntax;
            if(label?.Token.Value is not string id || !ssTypes.TryGetValue("SS2.Items."+id,out var type))continue;
            foreach(var call in section.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(i=>i.Expression.ToString()=="f"||i.Expression.ToString()=="L"))
                foreach(var a in call.ArgumentList.Arguments)
                    if(a.Expression is LiteralExpressionSyntax l && l.Token.Value is string field)
                        Check(type.Fields.Any(f=>f.Name==field && f.IsStatic),"SS2 configuration field "+id+"."+field);
        }
        using var quality=ModuleDefinition.ReadModule(Path.Combine(refs,"ItemQualities.dll"));
        var qualityTypes=quality.Types.SelectMany(Flatten).ToDictionary(t=>t.FullName);
        var buffGroup=qualityTypes["ItemQualities.BuffQualityGroup"];
        foreach(string tier in new[]{"Uncommon","Rare","Epic","Legendary"})Check(buffGroup.Properties.Any(p=>p.Name==tier+"BuffIndex"),"Published live buff index schema "+tier);
        var buffGroups=qualityTypes["ItemQualities.ItemQualitiesContent/BuffQualityGroups"];
        int friendlyBuffs=0;
        foreach(var field in buffGroups.Fields.Where(f=>f.IsPublic&&f.IsStatic&&f.FieldType.FullName=="ItemQualities.BuffQualityGroup"))
            for(int tier=1;tier<=4;tier++)
            {
                Check(QualityBuffTexts.TryGroup(field.Name,tier,out var text),"Friendly names cover published Quality buff group "+field.Name+" tier "+tier);
                Check(!string.IsNullOrWhiteSpace(text.Description)&&!text.Name.StartsWith("bd")&&Balanced(text.Description),"Readable balanced Quality group text "+field.Name+" tier "+tier);
                friendlyBuffs++;
            }
        foreach(string name in new[]{"KillMoveSpeed","AttackSpeedOnCrit","KillEliteFrenzyBuff","MultikillWarCryBuff","Warbanner","AttackSpeedPerNearbyAllyOrEnemyBuff","ShieldBoosterBuff"})Check(buffGroups.Fields.Any(f=>f.Name==name&&f.IsStatic),"Published accumulator buff group "+name);
        var buffs=qualityTypes["ItemQualities.ItemQualitiesContent/Buffs"];
        foreach(var field in buffs.Fields.Where(f=>f.IsPublic&&f.IsStatic&&f.FieldType.FullName=="RoR2.BuffDef"))
        {
            Check(QualityBuffTexts.TrySingle(field.Name,out var text),"Friendly names cover published Quality standalone buff "+field.Name);
            Check(!string.IsNullOrWhiteSpace(text.Description)&&!text.Name.StartsWith("bd")&&Balanced(text.Description),"Readable balanced standalone text "+field.Name);
            friendlyBuffs++;
        }
        Check(friendlyBuffs==135,"135 published quality-variant and standalone buff definitions covered");
        foreach(string name in new[]{"GoldenGun","ShinyPearlLuck","SlugHealth","PersonalShield"})Check(buffs.Fields.Any(f=>f.Name==name&&f.IsStatic),"Published stored buff "+name);
        var tracker=qualityTypes["ItemQualities.CharacterMasterExtraStatsTracker"];
        Check(tracker.Fields.Any(f=>f.Name=="SteakBonus"&&f.FieldType.FullName=="System.Single"),"Published earned steak health field");
        Check(tracker.Fields.Any(f=>f.Name=="QualityInfusionBonus"&&f.FieldType.FullName=="System.UInt32"),"Published earned infusion health field");
        var group=quality.Types.Single(t=>t.FullName=="ItemQualities.ItemQualityGroup");
        Check(group.Fields.Any(f=>f.Name=="BaseItemIndex"),"Quality effective base field");
        foreach(string name in new[]{"UncommonItemIndex","RareItemIndex","EpicItemIndex","LegendaryItemIndex"}) Check(group.Properties.Any(p=>p.Name==name),"Quality variant property "+name);
        using var glass=ModuleDefinition.ReadModule(Path.Combine(refs,"LookingGlass.dll"));
        var languageApi=glass.Types.Single(t=>t.FullName=="LookingGlass.LookingGlassLanguage.LookingGlassLanguageAPI").Methods.Single(m=>m.Name=="SetupToken");
        Check(languageApi.IsPublic&&languageApi.IsStatic&&languageApi.Parameters.Count==3&&languageApi.Parameters[0].ParameterType.FullName=="RoR2.Language","Published LookingGlass buff language API signature");
        Check(languageApi.Body.Instructions.Any(i=>i.OpCode==OpCodes.Ldstr&&(string)i.Operand=="LG_TOKEN_"),"Published LookingGlass language prefix");
        var hook=glass.Types.Single(t=>t.FullName=="LookingGlass.ItemStatsNameSpace.ItemStats").Methods.Single(m=>m.Name=="GetItemDescription");
        Check(hook.IsStatic && hook.Parameters.Count==5 && hook.ReturnType.FullName=="System.String","LookingGlass item hook signature");
        foreach(var tuple in new[]{(h,"com.rob.Hunk","1.5.3"),(glass,"droppod.lookingglass","1.16.3"),(quality,"com.Gorakh.ItemQualities","0.8.5"),(ss,"com.TeamMoonstorm.Starstorm2","0.6.46")})
        {
            var plugin=tuple.Item1.Types.SelectMany(Flatten).SelectMany(t=>t.CustomAttributes).Single(a=>a.AttributeType.Name=="BepInPlugin");
            Check((string)plugin.ConstructorArguments[0].Value==tuple.Item2 && (string)plugin.ConstructorArguments[2].Value==tuple.Item3,"Audited upstream identity "+tuple.Item2);
        }
    }
    static float Initial(TypeDefinition type,string field)
    {
        foreach(var method in type.Methods.Where(m=>m.Name==".cctor" && m.HasBody))
            foreach(var instruction in method.Body.Instructions)
                if(instruction.OpCode==OpCodes.Stsfld && instruction.Operand is FieldReference f && f.Name==field && instruction.Previous.OpCode==OpCodes.Ldc_R4)
                    return (float)instruction.Previous.Operand;
        throw new Exception("Missing static initializer "+type.FullName+"."+field);
    }
    static void AuditQuality(string directory)
    {
        if(File.Exists(Path.Combine(Directory.GetParent(directory).FullName,"PickupRollInfo.cs"))) directory=Directory.GetParent(directory).FullName;
        var sourceFiles=Directory.GetFiles(directory,"*.cs",SearchOption.AllDirectories).Select(path=>new {Path=path,Text=File.ReadAllText(path)}).ToArray();
        var own=SyntaxFactory.ParseSyntaxTree(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"../../../../src/QualityRules.cs"))).GetRoot();
        var calls=own.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(c=>c.Expression.ToString()=="A");
        var misses=new List<string>();
        int rows=0;
        foreach(var call in calls)
        {
            var a=call.ArgumentList.Arguments;
            string id=(string)((LiteralExpressionSyntax)a[0].Expression).Token.Value;
            string label=(string)((LiteralExpressionSyntax)a[1].Expression).Token.Value;
            double[] expected=a.Skip(3).Take(4).Select(x=>Eval(x.Expression,new double[5])).ToArray();
            var candidates=sourceFiles.Where(file=>file.Text.Contains("ItemQualityGroups."+id) || Path.GetFileNameWithoutExtension(file.Path)==id).ToArray();
            bool match=false;
            foreach(var file in candidates)
            {
                var root=SyntaxFactory.ParseSyntaxTree(file.Text).GetRoot();
                foreach(var expr in root.DescendantNodes().OfType<ExpressionSyntax>().Where(e=>e is BinaryExpressionSyntax || e is ParenthesizedExpressionSyntax))
                {
                    string text=expr.ToString();
                    if(!new[]{"UncommonCount","RareCount","EpicCount","LegendaryCount"}.All(text.Contains)) continue;
                    try
                    {
                        double baseline=Eval(expr,new double[5]);
                        bool same=true;
                        for(int tier=1;tier<=4;tier++)
                        {
                            var q=new double[5];q[tier]=1;
                            if(Math.Abs((Eval(expr,q)-baseline)-expected[tier-1])>.00001){same=false;break;}
                        }
                        if(same){match=true;break;}
                    } catch(NotSupportedException) { }
                }
                if(!match)
                {
                    // Some effects use four separate += statements instead of one combined expression.
                    var increments=root.DescendantNodes().OfType<AssignmentExpressionSyntax>().Where(a=>a.IsKind(SyntaxKind.AddAssignmentExpression))
                        .GroupBy(a=>(a.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText??"")+":"+a.Left.ToString());
                    foreach(var group in increments)
                    {
                        bool same=true;
                        try {
                            double Sum(double[] q)=>group.Sum(a=>Eval(a.Right,q));
                            double baseline=Sum(new double[5]);
                            for(int tier=1;tier<=4;tier++){var q=new double[5];q[tier]=1;if(Math.Abs(Sum(q)-baseline-expected[tier-1])>.00001){same=false;break;}}
                            if(same){match=true;break;}
                        }catch(NotSupportedException){}
                    }
                }
                if(match) break;
            }
            if(!match) misses.Add(id+" / "+label+" ["+string.Join(",",expected)+"]");
            else checks++;
            rows++;
        }
        foreach(var miss in misses) Console.Error.WriteLine("UNMATCHED source vector: "+miss);
        Check(misses.Count==0,"Quality coefficient audit "+(rows-misses.Count)+"/"+rows);
    }
    static double Eval(ExpressionSyntax expression,double[] q)
    {
        switch(expression)
        {
            case LiteralExpressionSyntax l when l.Token.Value is IConvertible && l.Token.Value is not string && l.Token.Value is not bool: return Convert.ToDouble(l.Token.Value,CultureInfo.InvariantCulture);
            case ParenthesizedExpressionSyntax p: return Eval(p.Expression,q);
            case CastExpressionSyntax c: return Eval(c.Expression,q);
            case PrefixUnaryExpressionSyntax p when p.IsKind(SyntaxKind.UnaryMinusExpression): return -Eval(p.Operand,q);
            case MemberAccessExpressionSyntax m:
                return m.Name.Identifier.ValueText switch {"BaseItemCount"=>q[0],"UncommonCount"=>q[1],"RareCount"=>q[2],"EpicCount"=>q[3],"LegendaryCount"=>q[4],"TotalCount"=>q.Sum(),"TotalQualityCount"=>q.Skip(1).Sum(),_=>1};
            case IdentifierNameSyntax: return 1;
            case BinaryExpressionSyntax b:
                double left=Eval(b.Left,q),right=Eval(b.Right,q);
                return b.Kind() switch {SyntaxKind.AddExpression=>left+right,SyntaxKind.SubtractExpression=>left-right,SyntaxKind.MultiplyExpression=>left*right,SyntaxKind.DivideExpression=>left/right,_=>throw new NotSupportedException()};
            default: throw new NotSupportedException();
        }
    }
    static void AuditAssembly(string path)
    {
        var resolver=new DefaultAssemblyResolver();
        string packages=Environment.GetEnvironmentVariable("NUGET_PACKAGES")??Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../work/nuget"));
        resolver.AddSearchDirectory(Path.Combine(packages,"bepinex.baselib/5.4.20/lib/netstandard2.0"));
        using var module=ModuleDefinition.ReadModule(path,new ReaderParameters{AssemblyResolver=resolver});
        var plugin=module.Types.Single(t=>t.Name=="Plugin");
        var attr=plugin.CustomAttributes.Single(a=>a.AttributeType.Name=="BepInPlugin");
        Check((string)attr.ConstructorArguments[1].Value=="LookingGlass Extensions","Final mod name");
        foreach(var dep in plugin.CustomAttributes.Where(a=>a.AttributeType.Name=="BepInDependency"))
        {
            string guid=(string)dep.ConstructorArguments[0].Value;
            if(guid!="droppod.lookingglass") Check(Convert.ToInt32(dep.ConstructorArguments[1].Value)==2,"Optional dependency "+guid);
        }
        var all=module.Types.SelectMany(Flatten).SelectMany(t=>t.Methods).Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).ToArray();
        var stores=all.Where(i=>i.OpCode==OpCodes.Stfld || i.OpCode==OpCodes.Stsfld).Select(i=>(FieldReference)i.Operand).Where(f=>f.DeclaringType.Scope.Name!=module.Name).ToArray();
        Check(stores.All(f=>f.DeclaringType.FullName=="RoR2.RoR2Application" && f.Name=="onLoad"),"No external gameplay or SkillDef metadata writes");
        Check(!all.Any(i=>i.OpCode==OpCodes.Ldstr && ((string)i.Operand).StartsWith("HLD_DESCRIPTION_")),"No synthetic unregistered skill tokens");
    }
    static IEnumerable<TypeDefinition> Flatten(TypeDefinition t){yield return t;foreach(var n in t.NestedTypes.SelectMany(Flatten))yield return n;}
    static void AuditRuntimeAccess(string gamePath,string addonPath)
    {
        using var game=ModuleDefinition.ReadModule(gamePath);
        using var addon=ModuleDefinition.ReadModule(addonPath);
        var gameTypes=game.Types.SelectMany(Flatten).ToDictionary(t=>t.FullName);
        var violations=new HashSet<string>();
        foreach(var reference in addon.GetMemberReferences().OfType<FieldReference>().Where(f=>f.DeclaringType.Scope.Name==game.Assembly.Name.Name))
        {
            if(!gameTypes.TryGetValue(reference.DeclaringType.FullName,out var type))continue;
            var field=type.Fields.FirstOrDefault(f=>f.Name==reference.Name);
            if(field==null || !field.IsPublic) violations.Add(reference.FullName);
            else checks++;
        }
        foreach(string violation in violations)Console.Error.WriteLine("ILLEGAL direct game field access: "+violation);
        Check(violations.Count==0,"Direct game field references use real public runtime fields, not only publicized SDK fields");
        var queue=gameTypes["RoR2.CharacterMasterNotificationQueue"];
        var controller=gameTypes["RoR2.UI.NotificationUIController"];
        Check(queue.Methods.Any(m=>m.Name=="PushNotification" && m.Parameters.Count==2) &&
            queue.Fields.Any(f=>f.Name=="notifications"),"Enemy card notification queue reflection targets exist");
        Check(controller.Methods.Any(m=>m.Name=="SetUpNotification" && m.Parameters.Count==1) &&
            controller.Fields.Any(f=>f.Name=="currentNotification"),"Enemy card UI reflection targets exist");
        Check(gameTypes["RoR2.PingerController"].Methods.Any(m=>m.Name=="SetCurrentPing" && m.Parameters.Count==1),
            "Enemy card ping hook target exists");
        Check(gameTypes["RoR2.UI.AsyncRawImage"].Methods.Any(m=>m.IsPublic && m.Name=="SetValue" &&
            m.Parameters.Count==1 && m.Parameters[0].ParameterType.FullName=="UnityEngine.Texture"),
            "Enemy portrait can use the native notification image");
        var language=gameTypes["RoR2.Language"];
        Check(language.Fields.Single(f=>f.Name=="stringsByToken").IsPrivate,"Runtime language table is private (regression fixture)");
        Check(language.Methods.Any(m=>m.Name=="SetStringByToken"&&m.IsPublic&&m.Parameters.Count==2),"Runtime public language token setter exists");
        var buffModule=addon.Types.Single(t=>t.FullName=="LookingGlassExtensions.QualityBuffModule");
        var code=Flatten(buffModule).SelectMany(t=>t.Methods).SelectMany(FlattenMethodInstructions).ToArray();
        Check(!code.Any(i=>i.Operand is FieldReference f&&f.DeclaringType.FullName=="RoR2.Language"&&f.Name=="stringsByToken"),"Buff module emits no direct private language-table field access");
        Check(code.Any(i=>i.Operand is MethodReference m&&m.DeclaringType.FullName=="RoR2.Language"&&m.Name=="SetStringByToken"),"Buff registration writes via verified public language setter");
    }
    static IEnumerable<Instruction> FlattenMethodInstructions(MethodDefinition method)=>method.HasBody?method.Body.Instructions:Enumerable.Empty<Instruction>();
}
