using System;
using System.Collections.Generic;
using System.Linq;
using LookingGlassExtensions;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class MoreQualityVerification
{
    internal static readonly string[] Items={"ArmedBackpack","BloodTester","CoffeeBag","DetritiveTrematode","Diary","Fork","GuardingAmulet","Malice","MoltenCoin","Needles","UniversalCharger","UraniumHorseshoe","X4","CrypticSource","FieldAccelerator","HuntersSigil","JetBoots","LightningOnKill","LowQualitySpeakers","StrangeCan","WatchMetronome","DroidHead","ErraticGadget","GalvanicCore","GreenChocolate","Insecticide","NkotasHeritage","PortableReactor","SwiftSkateboard","ShackledLamp"};
    internal static readonly string[] Equipment={"BackThruster","CloakingHeadband","GreaterWarbanner","Magnet","MIDAS","WhiteFlag"};
    internal static void Run(Action<bool,string> check,Func<string,bool> balanced)
    {
        var q=new QCounts(2,2,1,0,1);
        check(Math.Abs(MoreQualityRules.Stacked("Insecticide","KillChance","KillChancePerStack",q)-2.25)<.00001,"MoreQuality mixed first-copy plus per-tier extras");
        check(Math.Abs(MoreQualityRules.BaseNumber("Fork","percentDamageBonus",8,q)*q.Total-172)<.00001,"Fork mixed total includes normal damage once");
        check(MoreQualityRules.BaseNumber("Needles","needleStrikeChance",15,q)==75,"Needles uses best quality rather than sum");
        check(MoreQualityRules.BaseNumber("Needles","needleStrikeCount",3,q)==8,"Needles highest-tier needle count");
        check(Math.Abs(MoreQualityRules.BaseNumber("UniversalCharger","baseCooldown",18,q)-18/2.2)<.00001,"Charger weighted timer reduction uses amplification conversion");
        check(MoreQualityRules.BaseNumber("GreenChocolate","buffDamage",2,q)==2,"Higher configured Chocolate damage remains higher");
        check(MoreQualityRules.BaseNumber("GreenChocolate","damageThreshold",.03,q)==.03,"Lower configured Chocolate trigger remains lower");
        check(MoreQualityRules.BaseNumber("CrypticSource","baseRadius",8,q)==16,"Legendary Cryptic Source radius doubles once");
        var f=new Dictionary<string,double>{{"procChance",.1},{"maxStax",5},{"chargePerKill",.01},{"invulnTime",80},{"stackingInvuln",40},{"maxGreaterBanners",4},{"flagRadius",20},{"flagDuration",15},{"atkSpeedBonus",.07},{"moveSpeedBonus",.05},{"moveSpeedBonusPerStack",.02},{"buffDamage",.4},{"buffCrit",20}};
        double Read(string name)=>f[name];
        var active=new MoreQualityState{Available=true,Active=true,Stacks=7,TeamTier=4,TeamValue=55};
        foreach(string id in Items)
            for(int tier=1;tier<=4;tier++)
            {
                var counts=new QCounts(2,1,1,1,1).Add(tier,2);
                foreach(var state in new[]{default(MoreQualityState),active})
                {
                    string text=MoreQualityRules.Render(id,counts,Read,state,1);
                    check(balanced(text),"MoreQuality balanced rows "+id+" tier "+tier);
                    check(!text.Contains("NaN")&&!text.Contains("Infinity"),"MoreQuality finite rows "+id);
                    check(!text.Contains("Current ") || state.Available,"No fabricated current state without body "+id);
                }
                check(MoreQualityRules.Render(id,new QCounts(4,0,0,0,0),Read,active,0)=="","No MoreQuality effect without quality copies "+id);
            }
        foreach(string id in Equipment)
            for(int tier=0;tier<=5;tier++)
            {
                string text=MoreQualityRules.Equipment(id,tier,Read);
                check(balanced(text),"Balanced equipment rows "+id+" tier "+tier);
                check(tier>=1&&tier<=4?!string.IsNullOrWhiteSpace(text):text=="","Valid equipment tier isolation "+id);
            }
        string skid=MoreQualityRules.Render("SwiftSkateboard",new QCounts(0,1,0,0,0),Read,active,0);
        check(skid.Contains("28%")&&skid.Contains("Current kickflip buffs"),"Skateboard reads current buffs instead of maximum");
        string watch=MoreQualityRules.Render("WatchMetronome",q,Read,new MoreQualityState{Available=true},0);
        check(watch.Contains("Current charged damage bonus: <style=cIsUtility>0%"),"Inactive Metronome shows zero current damage");
        string gadget=MoreQualityRules.Render("ErraticGadget",q,Read,active,2);
        check(!gadget.Contains("Remote strike chance")&&gadget.Contains("inactive"),"Squared damage-only suppresses unreachable MoreQuality Gadget bonuses");
        string ai=MoreQualityRules.Render("PortableReactor",new QCounts(0,1,0,0,0),Read,active,0,false);
        check(ai.Contains("40s"),"AI reactor divides base duration before adding quality duration");
        string b=MoreQualityPresentation.FilterBase("PortableReactor","Stage-start duration: 80s\nMovement speed: 100%\n");
        check(!b.Contains("80s")&&b.Contains("Movement speed"),"Reactor drops obsolete duration row only");
        string displayed=MoreQualityPresentation.Compose("<size=110%>old</size>","Hovered quality description",q,true,b);
        check(displayed.StartsWith("<size=110%>Hovered quality description")&&displayed.EndsWith("</size>")&&balanced(displayed),"MoreQuality preserves hovered description and size");
        check(displayed.Split("After this pickup").Length==2,"MoreQuality preview heading appears once");
    }
    internal static void Assembly(string morePath,string qualityPath,string ss2Path,string glassPath,Action<bool,string> check)
    {
        using var more=ModuleDefinition.ReadModule(morePath);
        var types=more.Types.ToDictionary(t=>t.FullName);
        var found=new HashSet<string>();
        foreach(var type in more.Types.Where(t=>t.Namespace=="MoreQuality.Items"))
        {
            var init=type.Methods.FirstOrDefault(m=>m.IsConstructor&&m.IsStatic);
            if(init==null)continue;
            var code=init.Body.Instructions;
            for(int i=5;i<code.Count;i++)
            {
                if(code[i].OpCode!=OpCodes.Stsfld || code[i].Operand is not FieldReference field || field.FieldType.FullName!="MoreQuality.T4")continue;
                string key=type.Name+"."+field.Name;
                check(MoreQualityValues.Rows.ContainsKey(key),"All binary coefficient vectors mapped: "+key);
                var expected=MoreQualityValues.Rows[key];
                check(code[i-1].OpCode==OpCodes.Newobj,"Expected T4 constructor "+key);
                for(int j=0;j<4;j++)check(Math.Abs(Convert.ToDouble(code[i-5+j].Operand)-expected[j])<.000002,"Binary coefficient "+key+" tier "+j);
                found.Add(key);
            }
        }
        check(found.Count==MoreQualityValues.Rows.Count,"No unmatched MoreQuality vectors");
        var content=types["MoreQuality.QualityContent"];
        IEnumerable<Instruction> Code(TypeDefinition t)=>t.Methods.Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).Concat(t.NestedTypes.SelectMany(Code));
        var fields=Code(content).Where(i=>i.Operand is FieldReference).Select(i=>(FieldReference)i.Operand);
        var actualItems=fields.Where(f=>f.DeclaringType.FullName=="SS2.SS2Content/Items").Select(f=>f.Name).Distinct().OrderBy(n=>n);
        var actualEquipment=fields.Where(f=>f.DeclaringType.FullName=="SS2.SS2Content/Equipments").Select(f=>f.Name).Distinct().OrderBy(n=>n);
        check(actualItems.SequenceEqual(Items.OrderBy(n=>n)),"Every registered MoreQuality item covered (30)");
        check(actualEquipment.SequenceEqual(Equipment.OrderBy(n=>n)),"Every registered MoreQuality equipment covered (6)");
        check(content.Methods.Count(m=>m.Name=="Group"&&m.IsPublic&&m.IsStatic&&m.Parameters.Count==1)==2,"MoreQuality optional reflection group entry points");
        using var quality=ModuleDefinition.ReadModule(qualityPath);
        foreach(var pair in new[]{("Item","Item"),("Equipment","Equipment")})
        {
            var type=quality.Types.Single(t=>t.FullName=="ItemQualities."+pair.Item1+"QualityGroup");
            foreach(string tier in new[]{"Uncommon","Rare","Epic","Legendary"})
                check(type.Properties.Any(p=>p.Name==tier+pair.Item2+"Index"&&p.GetMethod.IsPublic),"Quality group index schema "+pair.Item1+" "+tier);
        }
        using var ss2=ModuleDefinition.ReadModule(ss2Path);
        foreach(string id in Items)check(ss2.Types.Any(t=>t.FullName=="SS2.Items."+(id=="UraniumHorseshoe"?"UraniumHoreshoe":id)),"SS2 numeric owner exists "+id);
        foreach(string id in Equipment)check(ss2.Types.Any(t=>t.FullName=="SS2.Equipments."+id),"SS2 equipment numeric owner exists "+id);
        foreach(var pair in new[]{("CoffeeBag","procChance"),("CoffeeBag","atkSpeedBonus"),("CoffeeBag","moveSpeedBonus"),("SwiftSkateboard","moveSpeedBonus"),("SwiftSkateboard","moveSpeedBonusPerStack"),("GreenChocolate","buffDamage"),("GreenChocolate","buffCrit"),("FieldAccelerator","chargePerKill"),("PortableReactor","invulnTime"),("PortableReactor","stackingInvuln"),("GreaterWarbanner","maxGreaterBanners"),("WhiteFlag","flagRadius"),("WhiteFlag","flagDuration")})
            check(ss2.Types.Single(t=>t.FullName=="SS2."+(Equipment.Contains(pair.Item1)?"Equipments.":"Items.")+pair.Item1).Fields.Any(f=>f.Name==pair.Item2&&f.IsStatic),"Live field schema "+pair);
        using var glass=ModuleDefinition.ReadModule(glassPath);
        var stats=glass.Types.Single(t=>t.FullName=="LookingGlass.ItemStatsNameSpace.ItemStats");
        check(stats.Methods.Any(m=>m.Name=="GetEquipmentExtras"&&m.IsPublic&&m.IsStatic&&m.Parameters.Count==2),"LookingGlass equipment hook schema");
        var buffs=ss2.Types.Single(t=>t.FullName=="SS2.SS2Content").NestedTypes.Single(t=>t.Name=="Buffs");
        foreach(string name in new[]{"BuffCoffeeBag","BuffChocolate","BuffWatchMetronome","BuffReactor","BuffKickflip","BuffSigilStack"})
            check(buffs.Fields.Any(f=>f.Name==name&&f.IsPublic&&f.IsStatic),"Dynamic SS2 buff schema "+name);
        foreach(string name in new[]{"BloodRush","FieldAura"})check(types["MoreQuality.CustomBuffs"].Fields.Any(f=>f.Name==name&&f.IsPublic&&f.IsStatic),"Dynamic MoreQuality buff schema "+name);
    }
    internal static void Squared(string path,Action<bool,string> check)
    {
        using var module=ModuleDefinition.ReadModule(path);
        var gadget=module.Types.Single(t=>t.FullName=="StarstormSquared.Changes.Items.ErraticGadgetItem");
        var reactor=module.Types.Single(t=>t.FullName=="StarstormSquared.Changes.Items.PortableReactor");
        bool Float(MethodDefinition m,float value)=>m.Body.Instructions.Any(i=>i.OpCode==OpCodes.Ldc_R4&&Math.Abs((float)i.Operand-value)<1e-5);
        var multiplier=gadget.Methods.Single(m=>m.Name=="GetErraticGadgetDamageMult");
        check(Float(multiplier,2)&&Float(multiplier,3)&&Float(multiplier,1.5f),"Squared 1.9.1 Gadget multipliers remain 2x / 3+1.5 per stack");
        var skip=gadget.Methods.Single(m=>m.Name=="ErraticGadget_OnDamageDealtServer");
        check(!skip.Body.Instructions.Any(i=>i.OpCode==OpCodes.Call||i.OpCode==OpCodes.Callvirt),"Squared damage-only prefix skips original Gadget trigger");
        check(Float(reactor.Methods.Single(m=>m.Name=="AlsoGiveArmorWhenActive"),100),"Squared Reactor grants 100 armor");
        IEnumerable<TypeDefinition> Flatten(TypeDefinition type)=>new[]{type}.Concat(type.NestedTypes.SelectMany(Flatten));
        check(Flatten(reactor).SelectMany(t=>t.Methods).Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).Any(i=>i.OpCode==OpCodes.Ldstr&&(string)i.Operand=="rejected"),"Squared Reactor patches damage rejection (compiler-generated predicate)");
        var literals=module.Types.SelectMany(Flatten).SelectMany(t=>t.Methods).Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).Where(i=>i.OpCode==OpCodes.Ldstr).Select(i=>(string)i.Operand).ToHashSet();
        foreach(string name in new[]{"Item Changes - Erratic Gadget","Item Change","Allow void lightning to be affected","Item Changes","Portable Reactor"})check(literals.Contains(name),"Squared restart-required configuration key "+name);
    }
}
