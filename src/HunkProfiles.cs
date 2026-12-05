using System;
using System.Collections.Generic;

namespace LookingGlassExtensions
{
    internal sealed class WeaponProfile
    {
        internal string State, DamageField="damageCoefficient", ProcField="procCoefficient";
        internal float? FixedDamage, FixedProc, FixedDuration;
        internal int Pellets=1;
        internal bool FixedCadence;
    }
    internal static class Profiles
    {
        private const string W="HunkMod.SkillStates.Hunk.Weapon.";
        private const string H="HunkMod.SkillStates.Hunk.";
        private static readonly Dictionary<string,WeaponProfile> weapons=new Dictionary<string,WeaponProfile>(StringComparer.Ordinal)
        {
            ["MUP"]=new WeaponProfile{State=W+"MUP.Shoot"},
            ["M19"]=new WeaponProfile{State=W+"M19.Shoot"},
            ["SG09"]=new WeaponProfile{State=W+"SG09.Shoot",FixedDamage=5,FixedProc=1,FixedDuration=.4f},
            ["SMG"]=new WeaponProfile{State=W+"SMG.Shoot"},
            ["AR"]=new WeaponProfile{State=W+"AssaultRifle.Shoot"},
            ["BROOMHC"]=new WeaponProfile{State=W+"BroomHC.Shoot"},
            ["MAGNUM"]=new WeaponProfile{State=W+"Magnum.Shoot"},
            ["REVOLVER"]=new WeaponProfile{State=W+"Revolver.Shoot"},
            ["COLT"]=new WeaponProfile{State=W+"Colt.Shoot",FixedDamage=20},
            ["BLUEROSE"]=new WeaponProfile{State=W+"BlueRose.Shoot",Pellets=2},
            ["GOLDGUN"]=new WeaponProfile{State=W+"GoldenGun.Shoot"},
            ["SHOTGUN"]=new WeaponProfile{State=W+"Shotgun.Shoot",Pellets=14,FixedDuration=1.2f},
            ["M3"]=new WeaponProfile{State=W+"M3.Shoot",Pellets=10,FixedDuration=.75f},
            ["SSG"]=new WeaponProfile{State=W+"SSG.Shoot",Pellets=16,FixedDuration=.9f},
            ["SLUGGER"]=new WeaponProfile{State=W+"Slugger.Shoot",FixedDuration=1.2f},
            ["STREET_SWEEPER"]=new WeaponProfile{State=W+"StreetSweeper.Shoot",Pellets=14,FixedDuration=.2f},
            ["FLAMETHROWER"]=new WeaponProfile{State=W+"Flamethrower.Shoot"},
            ["MINIGUN"]=new WeaponProfile{State=W+"Minigun.Fire",DamageField="baseDamageCoefficient",ProcField="baseProcCoefficient",FixedDuration=.05f,FixedCadence=true,Pellets=2},
            ["GRENADELAUNCHER"]=new WeaponProfile{State=W+"GrenadeLauncher.Shoot",FixedProc=1,FixedDuration=1.2f},
            ["MGL"]=new WeaponProfile{State=W+"MGL.Shoot",FixedProc=1,FixedDuration=2f},
            ["SPARKSHOT"]=new WeaponProfile{State=W+"Sparkshot.Shoot",FixedDuration=1.8f},
            ["RAILGUN"]=new WeaponProfile{State=W+"Railgun.Shoot",FixedDuration=4.5f},
            ["ATM2"]=new WeaponProfile{State=W+"ATM2.Shoot",FixedProc=1,FixedDuration=1.4f},
            ["RPG"]=new WeaponProfile{State=W+"RPG.Shoot",FixedProc=1,FixedDuration=1.4f}
        };
        private static readonly HashSet<string> abilities=new HashSet<string>{H+"SwingKnife",H+"SteadyAim",H+"Step",H+"Parry.TryParry",H+"Bash",H+"SwapWeapon",H+"Mayhem"};
        internal static bool TryGet(string id,out WeaponProfile profile)=>weapons.TryGetValue(id??"",out profile);
        internal static bool HasAbility(string state)=>abilities.Contains(state);
        internal static IEnumerable<KeyValuePair<string,WeaponProfile>> All=>weapons;
    }
}
