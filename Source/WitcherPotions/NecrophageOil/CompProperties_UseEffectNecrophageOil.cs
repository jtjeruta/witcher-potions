using RimWorld;
using Verse;

namespace WitcherPotions
{
    public class CompProperties_UseEffectNecrophageOil : CompProperties_UseEffect
    {
        public HediffDef hediffDef;

        public CompProperties_UseEffectNecrophageOil()
        {
            compClass = typeof(CompUseEffect_NecrophageOil);
        }
    }
}
