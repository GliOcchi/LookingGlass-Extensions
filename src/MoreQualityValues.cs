using System.Collections.Generic;
namespace LookingGlassExtensions { internal static class MoreQualityValues {
internal static readonly Dictionary<string,double[]> Rows = new Dictionary<string,double[]> {
["ArmedBackpack.Size"] = new double[] { 2, 3.5, 6, 12 },
["ArmedBackpack.Radius"] = new double[] { 4, 7, 11, 20 },
["ArmedBackpack.BonusDamage"] = new double[] { 2, 5, 10, 20 },
["BackThruster.Duration"] = new double[] { 10, 12, 15, 20 },
["BackThruster.RamDamage"] = new double[] { 3, 5, 8, 12 },
["BloodTester.Duration"] = new double[] { 4, 5, 6, 8 },
["BloodTester.MoveSpeed"] = new double[] { 0.2, 0.3, 0.4, 0.5 },
["BloodTester.AttackSpeed"] = new double[] { 0, 0.2, 0.3, 0.4 },
["BloodTester.Damage"] = new double[] { 0, 0, 0.2, 0.3 },
["BloodTester.Armor"] = new double[] { 0, 0, 0, 30 },
["CloakingHeadband.Bonus"] = new double[] { 0.5, 1, 2, 3 },
["CoffeeBag.DropChance"] = new double[] { 0.12, 0.14, 0.17, 0.22 },
["CoffeeBag.Espresso"] = new double[] { 0.5, 1, 1.5, 2.5 },
["CrypticSource.Refund"] = new double[] { 0.5, 1, 1.5, 2.5 },
["DetritiveTrematode.Targets"] = new double[] { 1, 2, 3, 5 },
["DetritiveTrematode.Range"] = new double[] { 15, 15, 20, 25 },
["DroidHead.ExtraLife"] = new double[] { 10, 20, 35, 60 },
["DroidHead.ExtraDroneChance"] = new double[] { 15, 30, 50, 75 },
["DroidHead.ExtendOthers"] = new double[] { 5, 10, 15, 25 },
["ErraticGadget.ChainChance"] = new double[] { 0.15, 0.2, 0.3, 0.45 },
["ErraticGadget.RemoteChance"] = new double[] { 5, 10, 20, 35 },
["ErraticGadget.RemoteChancePerStack"] = new double[] { 5, 5, 5, 5 },
["FieldAccelerator.ChargePerKill"] = new double[] { 0.015, 0.02, 0.03, 0.04 },
["FieldAccelerator.AttackSpeed"] = new double[] { 5, 10, 15, 25 },
["Fork.Damage"] = new double[] { 0.16, 0.28, 0.44, 0.64 },
["GalvanicCore.StunChance"] = new double[] { 0.15, 0.2, 0.3, 0.45 },
["GalvanicCore.DamageTaken"] = new double[] { 0.1, 0.2, 0.3, 0.5 },
["GalvanicCore.Debuffs"] = new double[] { 1, 1, 2, 3 },
["GalvanicCore.DebuffDuration"] = new double[] { 3, 4, 5, 6 },
["GreaterWarbanner.Radius"] = new double[] { 0.2, 0.4, 0.6, 1 },
["GreaterWarbanner.MaxBanners"] = new double[] { 1, 2, 2, 3 },
["GreenChocolate.Threshold"] = new double[] { 0.17, 0.15, 0.12, 0.08 },
["GreenChocolate.BuffDamage"] = new double[] { 0.6, 0.75, 1, 1.5 },
["GreenChocolate.BuffCrit"] = new double[] { 25, 30, 40, 50 },
["GuardingAmulet.Barrier"] = new double[] { 0.1, 0.2, 0.35, 0.5 },
["HuntersSigil.Radius"] = new double[] { 10, 12, 15, 20 },
["HuntersSigil.Crit"] = new double[] { 10, 15, 25, 40 },
["Insecticide.KillChance"] = new double[] { 0.25, 0.5, 1, 1.5 },
["Insecticide.KillChancePerStack"] = new double[] { 0.25, 0.25, 0.5, 0.5 },
["JetBoots.Cooldown"] = new double[] { 8, 6.5, 5, 3 },
["JetBoots.Damage"] = new double[] { 5, 6.5, 8.5, 12 },
["LightningOnKill.Chance"] = new double[] { 10, 20, 35, 50 },
["LightningOnKill.ChancePerStack"] = new double[] { 10, 15, 20, 25 },
["LightningOnKill.Damage"] = new double[] { 3, 5, 8, 12 },
["LightningOnKill.Radius"] = new double[] { 6, 7, 8, 10 },
["LowQualitySpeakers.Height"] = new double[] { 10, 20, 35, 55 },
["Magnet.UpgradeChance"] = new double[] { 5, 8, 12, 20 },
["Malice.Chance"] = new double[] { 0.15, 0.25, 0.4, 0.6 },
["Malice.MaxHops"] = new double[] { 3, 5, 8, 12 },
["MIDAS.HealthCost"] = new double[] { 0.4, 0.35, 0.25, 0.15 },
["MIDAS.GoldMultiplier"] = new double[] { 1.25, 1.5, 2, 3 },
["MoltenCoin.Chance"] = new double[] { 8, 10, 13, 18 },
["MoltenCoin.Gold"] = new double[] { 2, 4, 6, 10 },
["Needles.Chance"] = new double[] { 30, 40, 55, 75 },
["Needles.Count"] = new double[] { 4, 5, 6, 8 },
["PortableReactor.ExtraDuration"] = new double[] { 20, 40, 60, 100 },
["PortableReactor.Damage"] = new double[] { 0.2, 0.4, 0.7, 1 },
["ShackledLamp.UsesPerShot"] = new double[] { 4, 4, 3, 2 },
["ShackledLamp.Chance"] = new double[] { 15, 25, 40, 60 },
["ShackledLamp.ChancePerStack"] = new double[] { 10, 10, 10, 10 },
["StrangeCan.RadiusPerStack"] = new double[] { 0.5, 1, 1.5, 2.5 },
["StrangeCan.Applied"] = new double[] { 1, 2, 3, 5 },
["StrangeCan.AppliedPerStack"] = new double[] { 1, 1, 1, 1 },
["SwiftSkateboard.MaxStacks"] = new double[] { 5, 6, 8, 10 },
["SwiftSkateboard.AttackSpeedPerStack"] = new double[] { 0.04, 0.06, 0.09, 0.12 },
["UniversalCharger.TimerReduction"] = new double[] { 15, 30, 45, 60 },
["UraniumHorseshoe.Bonus"] = new double[] { 0.2, 0.35, 0.55, 0.8 },
["WatchMetronome.Damage"] = new double[] { 0.1, 0.2, 0.35, 0.5 },
["WhiteFlag.Radius"] = new double[] { 0.2, 0.4, 0.6, 1 },
["WhiteFlag.Regen"] = new double[] { 0.02, 0.04, 0.07, 0.1 },
["X4.Chance"] = new double[] { 25, 40, 60, 100 },
["X4.ChancePerStack"] = new double[] { 10, 10, 10, 10 },
};
private static readonly Dictionary<string,Dictionary<string,double[]>> families=Build();
private static Dictionary<string,Dictionary<string,double[]>> Build()
{
    var result=new Dictionary<string,Dictionary<string,double[]>>();
    foreach(var pair in Rows)
    {
        int dot=pair.Key.IndexOf('.');string id=pair.Key.Substring(0,dot),field=pair.Key.Substring(dot+1);
        if(!result.TryGetValue(id,out var family))result.Add(id,family=new Dictionary<string,double[]>());
        family.Add(field,pair.Value);
    }
    return result;
}
internal static double[] Get(string id,string field)=>families[id][field];
} }
