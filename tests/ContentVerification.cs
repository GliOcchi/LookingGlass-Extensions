using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LookingGlassExtensions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class ContentVerification
{
    internal static void Run(Action<bool,string> check,Func<string,bool> balanced)
    {
        var source=new NumberFixture();var numbers=new LiveObjectNumbers(typeof(NumberFixture),source);
        check(numbers.Read("hidden")==2,"Private live instance number");source.Change(7);check(numbers.Read("hidden")==7,"Instance values are not stale");
        check(numbers.Read("setting")==3,"Configuration Value is read");source.setting.Value=9;check(numbers.Read("setting")==9,"Configuration changes invalidate no stale snapshot");
        check(numbers.Read("nested.RARE")==.4,"Nested quality values are read");check(numbers.Read("flag")==1,"Boolean setting becomes a numeric branch");check(numbers.Read("Constant")==5,"Literal constants use literal values");
        check(More033Rules.BeanExtraRoll(1,1)==0,"Guaranteed native bean roll has no undefined extra probability");
        check(Math.Abs(More033Rules.BeanExtraRoll(.1,.2)-1d/9)<1e-8,"Independent bean rolls preserve the target probability");
        check(!FortunesRules.Render("CounterfeitCurrency",2,_=>.1,default).Contains("Experience multiplier"),"Unknown team context omits team penalty instead of inventing zero copies");
        var q=new QCounts(2,2,1,0,1);
        check(Math.Abs(More033Rules.Value("BloodTester","MoveSpeed",q)-1.5)<1e-6,"Modern half-strength extra copies use each tier's value");
        check(Math.Abs(More033Rules.Value("StainedScimitar","Damage",q)-7)<1e-6,"Modern multiplier stacking subtracts the additional copies' baseline ones");
        check(More033Rules.BaseNumber("Needles","needleStrikeCount",3,q)==19,"Modern Needles count truncates the weighted result");
        check(Math.Abs(More033Rules.BaseNumber("Fork","percentDamageBonus",8,q)*q.Total-216)<.0001,"Modern Fork final mixed damage includes base family once");
        foreach(var group in More033Data.Rows.Values.GroupBy(r=>r.Class))
            for(int tier=1;tier<=4;tier++)
            {
                var copies=new QCounts(1,1,1,1,1).Add(tier,3);
                string text=More033Rules.Render(group.Key,copies);
                check(balanced(text),"Modern balanced text "+group.Key);
                check(!text.Contains("NaN")&&!text.Contains("Infinity"),"Modern finite text "+group.Key);
            }
        var defaults=new Dictionary<string,double>{{"useAlternateVersion",0},{"itemVariant",0},{"LotusVariant",0},{"vialsVariant",0}};
        double Read(string name)=>defaults.TryGetValue(name,out var value)?value:1;
        var state=new ContentState{Available=true,Level=5,HealthFraction=.5,TeamCount=3,TeamCountKnown=true,HasAmount=true,Amount=2,Buff=_=>2};
        foreach(var pack in Packs)
            foreach(string id in pack.ids)
                foreach(int variant in new[]{0,1,2})
                {
                    defaults["useAlternateVersion"]=variant==0?0:1;defaults["itemVariant"]=variant;defaults["LotusVariant"]=variant;defaults["vialsVariant"]=variant;
                    string text=AdditionalItemRules.Render(pack.pack,id,q,Read,state);
                    check(!string.IsNullOrWhiteSpace(text),"Native rule has output "+pack.pack+"/"+id);
                    check(balanced(text),"Native balanced text "+pack.pack+"/"+id);
                    check(!text.Contains("NaN")&&!text.Contains("Infinity"),"Native finite output "+pack.pack+"/"+id);
                }
        defaults["useAlternateVersion"]=0;
        string greave=FaithfulRules.Render("HasteningGreave",new QCounts(3,0,0,0,0),k=>k.StartsWith("attackSpeed",StringComparison.Ordinal)?2:.5,state);
        check(greave.Contains("8×")&&greave.Contains("0.13×"),"Hastening Greave is multiplicative, not additive");
        string timepiece=FaithfulRules.Render("RadiantTimepiece",new QCounts(1,1,1,0,0),_=>1,state);
        check(timepiece.Contains("9s"),"Radiant Timepiece multiplies total added duration by per-tier quality amplification");
        string geode=FaithfulRules.Render("LongshotGeode",new QCounts(2,1,0,0,0),_=>.2,state);
        check(geode.Contains("68%"),"Longshot Geode multiplies normal-copy and quality-copy factors");
        check(More033Rules.Render("Needles",q).Contains("Damage copied to linked targets: <style=cIsUtility>70%"),"Needles shared damage uses percent points, not fractional-percent units");
        string spray=FortunesRules.Render("SprayCan",3,_=>10,state);
        check(spray.Contains("30"),"Spray Can maximum uses scale with item copies");
        check(spray.Contains("Current remaining uses"),"Spray Can reports actual component uses");
        string noSpray=FortunesRules.Render("SprayCan",3,_=>10,default);
        check(!noSpray.Contains("Current remaining uses"),"Spray Can omits unknown component state");
        check(!FortunesRules.Render("CounterfeitCurrency",2,_=>.1,new ContentState { TeamCountKnown=true,TeamCount=0 }).Contains("NaN"),"Known zero team count stays finite");
        string flask=FortunesRules.Render("MoonshineFlask",1,_=>10,state);
        check(flask.Contains("Current stored damage"),"Moonshine reads stored damage from component state");
        check(!More033Rules.Render("ErraticGadget",q,2).Contains("Chest Chance"),"Squared damage-only mode suppresses inaccessible remote/chest proc rows");
    }
    private sealed class ConfigFixture {public double Value{get;set;}=3;}
    private sealed class QualityFixture {public double RARE=>.4;}
    private sealed class NumberFixture
    {
        private double hidden=2;public ConfigFixture setting=new ConfigFixture();public QualityFixture nested=new QualityFixture();public bool flag=true;public const int Constant=5;
        public void Change(double value)=>hidden=value;
    }
    private static readonly (string pack,string file,string folder,string dll,string prefix,HashSet<string> ids)[] Packs={
        ("classic","ClassicItemRules.cs","Risky_Lives-ClassicItemsReturns","ClassicItemsReturns.dll","ClassicItemsReturns.Items.",ClassicItemRules.Ids),
        ("faithful","FaithfulRules.cs","SpilledSoup_Projects-Faithful","Faithful.dll","Faithful.",FaithfulRules.Ids),
        ("void","VanillaVoidRules.cs","Zenithrium-VanillaVoid","vanillaVoid.dll","vanillaVoid.Items.",VanillaVoidRules.Ids),
        ("fortunes","FortunesRules.cs","FortunesTeam-FortunesFromTheScrapyard","FortunesFromTheScrapyard.dll","FortunesFromTheScrapyard.Items.",FortunesRules.Ids),
        ("lost","LostItemRules.cs","Phreel-Starstorm2Lost","Starstorm2Lost.dll","Starstorm2Lost.Content.Items.",LostItemRules.Ids)};
    internal static void Schemas(string plugins,string sources,string vectorsPath,Action<bool,string> check)
    {
        SurvivorSkillVerification.Schemas(plugins, sources, check);
        var errors=new List<string>();
        foreach(var pack in Packs)
        {
            string dll=Directory.GetFiles(Path.Combine(plugins,pack.folder),pack.dll,SearchOption.AllDirectories).Single();
            using var module=ModuleDefinition.ReadModule(dll);var types=module.Types.SelectMany(Flatten).ToDictionary(t=>t.FullName);
            var root=CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(sources,pack.file))).GetRoot();
            var render=root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(m=>m.Identifier.ValueText=="Render");
            var table=render.DescendantNodes().OfType<SwitchStatementSyntax>().First();
            foreach(var section in table.Sections)
                foreach(var label in section.Labels.OfType<CaseSwitchLabelSyntax>())
                {
                    if(label.Value is not LiteralExpressionSyntax literal)continue;
                    string id=literal.Token.ValueText;
                    TypeDefinition owner=types.Values.FirstOrDefault(t=>t.Name==id&&t.FullName.StartsWith(pack.prefix,StringComparison.Ordinal))??types.Values.FirstOrDefault(t=>t.Name==id&&t.FullName.Contains(".Equipment"))??types.Values.FirstOrDefault(t=>t.Name==id&&t.FullName.Contains(".Equipments"));
                    if(owner==null)
                    {
                        owner=types.Values.FirstOrDefault(t=>t.Fields.Any(f=>f.Name==id&&f.FieldType.FullName=="RoR2.ItemDef"));
                        if(owner==null){errors.Add("Native owner missing "+pack.pack+"/"+id);continue;}
                    }
                    check(true,"Native numeric owner "+pack.pack+"/"+id);
                    foreach(var invocation in section.DescendantNodes().OfType<InvocationExpressionSyntax>())
                    {
                        if(invocation.Expression is not IdentifierNameSyntax name)continue;
                        string fn=name.Identifier.ValueText;
                        if(fn is not ("f" or "L" or "Q" or "H" or "BuffWeighted"))continue;
                        var paths=invocation.ArgumentList.Arguments.Select(a=>a.Expression).OfType<LiteralExpressionSyntax>().Where(l=>l.Token.Value is string).Select(l=>l.Token.ValueText).ToArray();
                        if(fn=="BuffWeighted")paths=paths.Skip(1).ToArray();
                        foreach(string path in paths)
                        {
                            string actual=path;var target=owner;int split=path.IndexOf("::",StringComparison.Ordinal);
                            if(split>=0){target=types[path.Substring(0,split)];actual=path.Substring(split+2);}
                            foreach(string segment in actual.Split('.'))
                            {
                                var field=target.Fields.FirstOrDefault(f=>f.Name==segment);
                                var property=target.Properties.FirstOrDefault(p=>p.Name==segment);
                                if(field==null&&property==null){errors.Add("Read-only numeric path "+owner.Name+"/"+path+" ("+segment+")");break;}
                                check(true,"Read-only numeric path "+owner.Name+"/"+path+" ("+segment+")");
                                var next=field?.FieldType??property.PropertyType;
                                if(next is GenericInstanceType generic)next=generic.ElementType;
                                if(types.TryGetValue(next.FullName,out var nested))target=nested;
                            }
                        }
                    }
                }
        }
        foreach(string error in errors.Distinct())Console.Error.WriteLine(error);
        check(errors.Count==0,"All installed numeric field/property paths resolve");
        using var modern=ModuleDefinition.ReadModule(Directory.GetFiles(Path.Combine(plugins,"Rewouh-MoreQuality"),"MoreQuality.dll",SearchOption.AllDirectories).Single());
        var content=modern.Types.Single(t=>t.FullName=="MoreQuality.QualityContent");
        check(content.Fields.Any(f=>f.Name=="itemGroups"&&f.IsStatic),"Modern item-family registry contract");
        check(content.Fields.Any(f=>f.Name=="equipmentGroups"&&f.IsStatic),"Modern equipment-family registry contract");
        using(var fortunes=ModuleDefinition.ReadModule(Directory.GetFiles(Path.Combine(plugins,"FortunesTeam-FortunesFromTheScrapyard"),"FortunesFromTheScrapyard.dll",SearchOption.AllDirectories).Single()))
            foreach(var pair in new[]{("SprayCan","uses"),("MoonshineFlask","savedDamage")})
            {
                var owner=fortunes.Types.Single(t=>(t.Namespace=="FortunesFromTheScrapyard.Items"||t.Namespace=="FortunesFromTheScrapyard.Equipments")&&t.Name==pair.Item1);
                check(owner.NestedTypes.Any(t=>t.Fields.Any(f=>f.Name==pair.Item2)),"Live component field contract "+pair.Item1);
            }
        using(var faithful=ModuleDefinition.ReadModule(Directory.GetFiles(Path.Combine(plugins,"SpilledSoup_Projects-Faithful"),"Faithful.dll",SearchOption.AllDirectories).Single()))
        {
            check(faithful.Types.Single(t=>t.FullName=="Faithful.Utils").Properties.Any(p=>p.Name=="Items"&&p.GetMethod.IsStatic),"Faithful registry contract");
            check(faithful.Types.Single(t=>t.FullName=="Faithful.Buff").Fields.Any(f=>f.Name=="buffDef"),"Faithful native buff wrapper contract");
        }
        string version = (string)modern.Types.Single(t => t.FullName == "MoreQuality.MoreQualityPlugin")
            .CustomAttributes.Single(a => a.AttributeType.Name == "BepInPlugin").ConstructorArguments[2].Value;
        int found=0;
        foreach(var type in modern.Types.Where(t=>t.Namespace is "MoreQuality.Items" or "MoreQuality.Hallowed"))
        {
            if (More033Data.UsesNativeTooltip(version, type.Name)) continue;
            var init=type.Methods.FirstOrDefault(m=>m.IsConstructor&&m.IsStatic&&m.HasBody);if(init==null)continue;var code=init.Body.Instructions;
            for(int i=5;i<code.Count;i++)if(code[i].OpCode==OpCodes.Stsfld&&code[i].Operand is FieldReference field&&field.FieldType.FullName=="MoreQuality.T4")
            {
                string key=type.Name+"."+field.Name;check(More033Data.Rows.TryGetValue(key,out var row),"Modern native vector covered "+key);
                for(int j=0;j<4;j++)check(Math.Abs(Convert.ToDouble(code[i-5+j].Operand)-row.Values[j])<1e-8,"Modern actual binary coefficient "+key+" tier "+j);
                found++;
            }
        }
        check(found == More033Data.Rows.Values.Count(row => !More033Data.UsesNativeTooltip(version, row.Class)), "All enabled modern vectors audited");
    }
    private static IEnumerable<TypeDefinition> Flatten(TypeDefinition t)=>new[]{t}.Concat(t.NestedTypes.SelectMany(Flatten));
}
