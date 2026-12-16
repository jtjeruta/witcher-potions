using System.Collections.Generic;
using RimWorld;
using Verse;

namespace WitcherPotions
{
    // Recipe XML marks alcohol solvents with <customSummary>alcohol</customSummary> and Beer as seed.
    // At startup, expand those filters to every ingestible whose drug comp uses ChemicalDef Alcohol.
    [StaticConstructorOnStartup]
    public static class AlcoholIngredientExpander
    {
        private const string AlcoholSummary = "alcohol";

        static AlcoholIngredientExpander()
        {
            ChemicalDef alcohol = DefDatabase<ChemicalDef>.GetNamedSilentFail("Alcohol");
            if (alcohol == null)
            {
                return;
            }

            List<ThingDef> alcoholDrinks = FindAlcoholDrinks(alcohol);
            if (alcoholDrinks.Count == 0)
            {
                return;
            }

            foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                bool hasAlcoholIngredient = false;
                if (recipe.ingredients != null)
                {
                    foreach (IngredientCount ing in recipe.ingredients)
                    {
                        if (IsAlcoholSolventFilter(ing.filter))
                        {
                            ExpandFilter(ing.filter, alcoholDrinks);
                            hasAlcoholIngredient = true;
                        }
                    }
                }

                if (hasAlcoholIngredient && recipe.fixedIngredientFilter != null)
                {
                    ExpandFilter(recipe.fixedIngredientFilter, alcoholDrinks);
                }
            }
        }

        private static bool IsAlcoholSolventFilter(ThingFilter filter)
        {
            return filter != null && filter.customSummary == AlcoholSummary;
        }

        private static void ExpandFilter(ThingFilter filter, List<ThingDef> alcoholDrinks)
        {
            // Defs the recipe already accepted, plus the drinks we are about to add.
            // SetAllow on a def must not leave that def's whole category accepted.
            List<ThingDef> keep = new List<ThingDef>();
            foreach (ThingDef already in filter.AllowedThingDefs)
            {
                keep.Add(already);
            }

            for (int i = 0; i < alcoholDrinks.Count; i++)
            {
                ThingDef drink = alcoholDrinks[i];
                if (!filter.Allows(drink))
                {
                    keep.Add(drink);
                }

                filter.SetAllow(drink, true);
            }

            if (!ThingCategoryNodeDatabase.initialized)
            {
                return;
            }

            HashSet<ThingDef> keepSet = new HashSet<ThingDef>(keep);
            List<ThingCategoryDef> opened = new List<ThingCategoryDef>();
            for (int i = 0; i < alcoholDrinks.Count; i++)
            {
                CollectOpenedCategories(filter, alcoholDrinks[i], keepSet, opened);
            }

            if (opened.Count == 0)
            {
                return;
            }

            for (int i = 0; i < opened.Count; i++)
            {
                filter.SetAllow(opened[i], false);
            }

            for (int i = 0; i < keep.Count; i++)
            {
                filter.SetAllow(keep[i], true);
            }
        }

        private static void CollectOpenedCategories(ThingFilter filter, ThingDef drink, HashSet<ThingDef> keep, List<ThingCategoryDef> opened)
        {
            if (drink.thingCategories == null)
            {
                return;
            }

            for (int i = 0; i < drink.thingCategories.Count; i++)
            {
                ThingCategoryDef category = drink.thingCategories[i];
                while (category != null)
                {
                    if (!opened.Contains(category) && CategoryAllowedExtraDef(filter, category, keep))
                    {
                        opened.Add(category);
                    }

                    category = category.parent;
                }
            }
        }

        private static bool CategoryAllowedExtraDef(ThingFilter filter, ThingCategoryDef category, HashSet<ThingDef> keep)
        {
            foreach (ThingDef descendant in category.DescendantThingDefs)
            {
                if (filter.Allows(descendant) && !keep.Contains(descendant))
                {
                    return true;
                }
            }

            return false;
        }

        private static List<ThingDef> FindAlcoholDrinks(ChemicalDef alcohol)
        {
            List<ThingDef> list = new List<ThingDef>();
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                CompProperties_Drug drug = def.GetCompProperties<CompProperties_Drug>();
                if (drug != null && drug.chemical == alcohol)
                {
                    list.Add(def);
                }
            }
            return list;
        }
    }
}
