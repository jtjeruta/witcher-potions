using RimWorld;
using Verse;

namespace WitcherPotions
{
    // Matches corpses that were not shamblers. Disallowed on the necrophage oil
    // recipe so the bill accepts only corpses tagged ShamblerCorpse. Allowed by
    // default everywhere else, so butcher and cremate bills are unchanged.
    public class SpecialThingFilterWorker_NonShamblerCorpse : SpecialThingFilterWorker
    {
        public override bool Matches(Thing t)
        {
            Corpse corpse = t as Corpse;
            if (corpse?.InnerPawn?.health?.hediffSet == null)
            {
                return false;
            }

            HediffDef marker = DefDatabase<HediffDef>.GetNamedSilentFail("ShamblerCorpse");
            if (marker == null)
            {
                return false;
            }

            return !corpse.InnerPawn.health.hediffSet.HasHediff(marker);
        }

        public override bool CanEverMatch(ThingDef def)
        {
            return def?.thingClass != null && typeof(Corpse).IsAssignableFrom(def.thingClass);
        }
    }
}
