using System;
using HarmonyLib;
using Verse;

namespace WitcherPotions
{
    [StaticConstructorOnStartup]
    internal static class NecrophageOilPatches
    {
        private const string HarmonyId = "witcher.potions.necrophageoil";

        static NecrophageOilPatches()
        {
            try
            {
                Harmony harmony = new Harmony(HarmonyId);
                new PatchClassProcessor(harmony, typeof(Patch_Thing_TakeDamage_NecrophageOil)).Patch();
            }
            catch (Exception ex)
            {
                Log.Warning("[WitcherPotions] Necrophage oil patch failed: " + ex);
            }
        }
    }
}
