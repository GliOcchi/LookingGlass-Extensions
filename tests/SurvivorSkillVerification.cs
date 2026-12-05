using System;
using System.IO;
using System.Linq;
using LookingGlassExtensions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Mono.Cecil;

static class SurvivorSkillVerification
{
    internal static void Schemas(string plugins, string sources, Action<bool, string> check)
    {
        foreach (var pack in new[]
        {
            ("AKYUZS-Honey", "HoneyMod.dll", "SurvivorSkillRules.cs", "Honey", "HoneyMod."),
            ("PlxS_Studio-Ziro", "Zero.dll", "SurvivorSkillRules.cs", "Zero", "ZeroHunter."),
            ("Nebulos-Elementalist", "ElementalistMod.dll", "ElementalistSkillRules.cs", "Extras",
                "ElementalistMod.Survivors.Elementalist.Elements.Fire.")
        })
        {
            using var module = ModuleDefinition.ReadModule(Directory.GetFiles(Path.Combine(plugins, pack.Item1),
                pack.Item2, SearchOption.AllDirectories).Single());
            var root = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(sources, pack.Item3))).GetRoot();
            var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Single(m => m.Identifier.ValueText == pack.Item4);
            int fields = 0;
            foreach (var invocation in method.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                if (invocation.Expression is not IdentifierNameSyntax name) continue;
                string function = name.Identifier.ValueText;
                var args = invocation.ArgumentList.Arguments.Select(a => a.Expression)
                    .OfType<LiteralExpressionSyntax>().Where(l => l.Token.Value is string)
                    .Select(l => l.Token.ValueText).ToArray();
                string typeName, field;
                if (pack.Item4 == "Honey" && function == "V" && args.Length == 2)
                {
                    typeName = pack.Item5 + args[0];
                    field = args[1];
                }
                else if (pack.Item4 == "Zero" && (function == "V" || function == "A") && args.Length == 1)
                {
                    typeName = pack.Item5 + (function == "V" ? "HunterBalance" : "ZeroApex");
                    field = args[0];
                }
                else if (pack.Item4 == "Extras" && (function == "Sword" || function == "Axe" || function == "Crossbow") && args.Length == 1)
                {
                    typeName = pack.Item5 + function + ".Fire" + function + "Skills";
                    field = args[0];
                }
                else continue;
                var type = module.Types.SingleOrDefault(t => t.FullName == typeName);
                check(type != null && type.Fields.Any(f => f.Name == field && f.IsStatic),
                    "Installed survivor numeric source " + typeName + "::" + field);
                fields++;
            }
            check(fields > 0, "Survivor source audit covers " + pack.Item1);
            foreach (var section in method.DescendantNodes().OfType<SwitchStatementSyntax>().First().Sections)
                foreach (var label in section.Labels.OfType<CaseSwitchLabelSyntax>())
                {
                    if (label.Value is not LiteralExpressionSyntax literal) continue;
                    string id = literal.Token.ValueText;
                    foreach (bool showProc in new[] { false, true })
                    {
                        string text = pack.Item4 == "Honey" ? SurvivorSkillRules.Honey(id, _ => 1, showProc) :
                            pack.Item4 == "Zero" ? SurvivorSkillRules.Zero(id, _ => 1, showProc) :
                            ElementalistSkillRules.Extras(id, _ => 1, showProc);
                        check(text.Split("<style=").Length == text.Split("</style>").Length,
                            "Balanced survivor styles " + pack.Item1 + "/" + id);
                        check(text != null && !text.Contains("NaN") && !text.Contains("Infinity"),
                            "Finite survivor description " + pack.Item1 + "/" + id);
                    }
                }
        }
        check(SurvivorSkillRules.Zero("PRIMARY", _ => 1, true).Contains("70%"),
            "Alternating crossbows deal 70 percent per bolt, not twice that amount");
        check(SurvivorSkillRules.Zero("SECONDARY", _ => 2.5, true).Contains("250%") &&
            SurvivorSkillRules.Zero("SECONDARY", _ => 2.5, true).Contains("0.7"),
            "Piercing bolts use live damage and 0.7 proc");
        check(ElementalistSkillRules.Extras("FIRE_SWORD_FIERY_FLOURISH", _ => 1, true).Contains("1 / 1 / 1.3"),
            "Elementalist combo finisher has a distinct proc");
    }
}
