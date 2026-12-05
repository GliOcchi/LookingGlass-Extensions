namespace LookingGlassExtensions
{
    internal sealed class WeaponView
    {
        internal string Id;
        internal double Damage, Proc, Duration, Reload;
        internal int Pellets=1, Magazine;
        internal bool RoundReload, Infinite, FixedCadence, ShowProc=true;
    }
    internal static class WeaponPresentation
    {
        internal static string Render(WeaponSnapshot state,string id,int pellets,bool fixedCadence,int variant)
        {
            string text=Render(new WeaponView { Id=id, Damage=state.Damage, Proc=state.Proc, Duration=state.Duration, Pellets=pellets,
                Magazine=state.Magazine, Reload=state.Reload, RoundReload=state.RoundReload,
                Infinite=state.Infinite, FixedCadence=fixedCadence, ShowProc=(variant & 2)!=0 })+"\n";
            if((variant & 1)!=0) text+=HunkAttachments.Render(id,state.Reload);
            return text.TrimEnd();
        }
        internal static double EmptyReload(double parameter,int magazine,bool rounds) => rounds ? 2*parameter+.4*magazine : parameter;
        internal static string Render(WeaponView w)
        {
            string amount=(w.Pellets>1?w.Pellets+" × ":"")+Display.N(w.Damage*100)+"%";
            string text="Damage per "+(w.Pellets>1?"shot":"hit")+": "+Display.Damage(amount)+"\n";
            if(w.ShowProc) text+=Display.Row("Proc Coefficient",w.Proc,w.Pellets>1?" per hit":"","cIsDamage");
            text+="Magazine: "+Display.Utility(w.Magazine.ToString())+"\n";
            text+=Display.Row(w.RoundReload?"Reload Time (empty)":"Reload Time",EmptyReload(w.Reload,w.Magazine,w.RoundReload),"s / attack speed");
            if(w.RoundReload) text+=Display.Row("Insert interval",.4,"s / attack speed");
            text+=Display.Row("Nominal rate",w.Duration>0?60/w.Duration:0,w.FixedCadence?" RPM":" RPM × attack speed");
            if(w.Id=="MUP") text+="Headshots: "+Display.Damage("×1.25")+".\n";
            if(w.Infinite) text+=Display.Healing("Infinite reserve ammunition.")+"\n";
            return text.TrimEnd();
        }
    }
}
