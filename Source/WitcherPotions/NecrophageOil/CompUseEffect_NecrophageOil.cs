using RimWorld;
using Verse;

namespace WitcherPotions
{
    public class CompUseEffect_NecrophageOil : CompUseEffect
    {
        public CompProperties_UseEffectNecrophageOil OilProps => (CompProperties_UseEffectNecrophageOil)props;

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p == null || p.Dead || p.health == null)
            {
                return false;
            }

            if (OilProps.hediffDef == null)
            {
                return false;
            }

            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            HediffDef hediffDef = OilProps.hediffDef;
            if (usedBy == null || hediffDef == null)
            {
                return;
            }

            Hediff hediff = usedBy.health.hediffSet.GetFirstHediffOfDef(hediffDef);
            if (hediff == null)
            {
                hediff = usedBy.health.AddHediff(hediffDef);
            }

            if (hediff == null)
            {
                return;
            }

            HediffComp_Disappears disappears = hediff.TryGetComp<HediffComp_Disappears>();
            if (disappears != null)
            {
                disappears.ResetElapsedTicks();
            }

            ConsumeOne();
        }

        private void ConsumeOne()
        {
            if (parent == null || parent.Destroyed)
            {
                return;
            }

            if (parent.stackCount > 1)
            {
                parent.SplitOff(1).Destroy(DestroyMode.Vanish);
            }
            else
            {
                parent.Destroy(DestroyMode.Vanish);
            }
        }
    }
}
