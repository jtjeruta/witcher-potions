using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace WitcherPotions
{
    [HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
    internal static class Patch_Thing_TakeDamage_NecrophageOil
    {
        private static bool resolved;
        private static HediffDef oilHediff;
        private static HediffDef shamblerHediff;
        private static HediffDef ghoulHediff;
        private static HediffDef awokenCorpseHediff;

        public static void Prefix(Thing __instance, ref DamageInfo dinfo)
        {
            if (dinfo.Amount <= 0f || __instance is not Pawn victim)
            {
                return;
            }

            if (dinfo.Instigator is not Pawn attacker || attacker == victim || attacker.health?.hediffSet == null)
            {
                return;
            }

            ResolveDefs();
            if (oilHediff == null || !attacker.health.hediffSet.HasHediff(oilHediff))
            {
                return;
            }

            if (!IsMelee(dinfo) || !IsNecrophage(victim))
            {
                return;
            }

            float factor = MeleeDamageFactor();
            if (factor == 1f)
            {
                return;
            }

            dinfo.SetAmount(dinfo.Amount * factor);
        }

        private static void ResolveDefs()
        {
            if (resolved)
            {
                return;
            }

            resolved = true;
            oilHediff = DefDatabase<HediffDef>.GetNamedSilentFail("WitcherOil_NecrophageHediff");
            shamblerHediff = DefDatabase<HediffDef>.GetNamedSilentFail("Shambler");
            ghoulHediff = DefDatabase<HediffDef>.GetNamedSilentFail("Ghoul");
            awokenCorpseHediff = DefDatabase<HediffDef>.GetNamedSilentFail("AwokenCorpse");
        }

        private static float MeleeDamageFactor()
        {
            NecrophageOilModExtension ext = oilHediff.GetModExtension<NecrophageOilModExtension>();
            if (ext == null || ext.meleeDamageFactor <= 0f)
            {
                return 2f;
            }

            return ext.meleeDamageFactor;
        }

        private static bool IsMelee(DamageInfo dinfo)
        {
            if (dinfo.Weapon != null && dinfo.Weapon.IsMeleeWeapon)
            {
                return true;
            }

            return dinfo.Tool != null;
        }

        private static bool IsNecrophage(Pawn pawn)
        {
            HediffSet hediffs = pawn.health?.hediffSet;
            if (hediffs != null)
            {
                if (shamblerHediff != null && hediffs.HasHediff(shamblerHediff))
                {
                    return true;
                }

                if (ghoulHediff != null && hediffs.HasHediff(ghoulHediff))
                {
                    return true;
                }

                if (awokenCorpseHediff != null && hediffs.HasHediff(awokenCorpseHediff))
                {
                    return true;
                }
            }

            if (pawn.def != null && pawn.def.defName == "Devourer")
            {
                return true;
            }

            Type type = pawn.GetType();
            return type.Namespace == "ZombieLand";
        }
    }
}
