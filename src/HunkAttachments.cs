namespace LookingGlassExtensions
{
    internal static class HunkAttachments
    {
        private static string Part(string name,string effect)=>"- <style=cIsUtility>"+name+"</style>: "+effect+"\n";
        internal static string Render(string id,double reload)
        {
            string text;
            switch(id)
            {
                case "MUP": text=Part("Gun Stock","3-shot burst; damage scales with attack speed.")+
                    Part("Dot Sight","No falloff; "+Display.Damage("×1.5 headshots")+" ("+Display.Damage("×2")+" in Bullet Time).")+
                    Part("High-Capacity Mag",Display.Utility("33 rounds")+"; "+Display.Utility(Display.N(reload*.5)+"s reload / attack speed")+".")+
                    Part("Muzzle Brake",Display.Damage("600% damage per hit")+"; reduced recoil and spread."); break;
                case "M19": text=Part("Suppressor",Display.Damage("1800% damage")+"; reduced recoil, no spread bloom.")+Part("High-Capacity Mag",Display.Utility("15 rounds")+"."); break;
                case "SG09": text=Part("High-Capacity Mag",Display.Utility("32 rounds")+".")+Part("Muzzle Brake",Display.Damage("900% damage")+"; reduced recoil.")+Part("Laser Sight","No falloff; "+Display.Damage("×2 headshots")+"."); break;
                case "MAGNUM": text=Part("Long Barrel",Display.Damage("3000% damage")+".")+Part("Laser Sight",Display.Damage("×2 headshots")+".")+Part("Spare Rounds",Display.Utility("Triple base ammo pickup")+"."); break;
                case "COLT": text=Part("Long Barrel",Display.Damage("4800% damage")+"."); break;
                case "REVOLVER": text=Part("Speedloader","Empty-cylinder reload: "+Display.Utility("1.2s / attack speed")+"; partial reloads remain per round."); break;
                case "SMG": text=Part("Laser Sight","No falloff or spread; "+Display.Damage("×2 headshots")+".")+Part("Extended Magazine",Display.Utility("60 rounds")+".")+Part("Moderator","Fixed firing interval; damage scales with attack speed."); break;
                case "AR": text=Part("Bayonet","Replaces the knife with "+Display.Damage("600% melee damage")+"."); break;
                case "SHOTGUN": text=Dragon(225); break;
                case "M3": text=Dragon(200); break;
                case "SSG": text=Dragon(350); break;
                case "SLUGGER": text=Dragon(5000); break;
                case "STREET_SWEEPER": text=Dragon(30); break;
                case "FLAMETHROWER": text=Part("Regulator",Display.Damage("Double tick damage")+"; double tick interval, reduced ammo consumption rate.")+Part("High-Grade Fuel Tank",Display.Damage("Triple direct proc coefficient")+"; leaves ground fire."); break;
                case "SPARKSHOT": text=Part("High Voltage Condenser","Charge time: "+Display.Utility("1s → 0.5s / attack speed")+"."); break;
                case "GRENADELAUNCHER": text=Part("Shoulder Stock","With ICBM: "+Display.Damage("4400% per rocket")+"; otherwise "+Display.Damage("3200%")+" in this version."); break;
                case "MGL": text=Part("Refurbished Cylinder","Firing cycle: "+Display.Utility("2s → 1s / attack speed")+"; earlier follow-up shots."); break;
                default:return "";
            }
            return "\n<style=cIsUtility>Attachments</style>\n"+text.TrimEnd();
        }
        private static string Dragon(double damage)=>Part("Dragon's Breath Rounds",Display.Damage(Display.N(damage)+"% per pellet/hit")+"; "+Display.Damage("ignites")+".");
    }
}
