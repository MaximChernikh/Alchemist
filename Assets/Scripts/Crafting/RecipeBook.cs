using System.Collections.Generic;
using Alchemist.Progression;

namespace Alchemist.Crafting
{
    public struct PotionRecipe
    {
        public IngredientType first;
        public IngredientType second;
        public PotionType result;
        public string hint;

        public bool Matches(IngredientType a, IngredientType b) =>
            first == a && second == b;
    }

    public static class RecipeBook
    {
        public static IReadOnlyList<PotionRecipe> All { get; } = new List<PotionRecipe>
        {
            new() { first = IngredientType.Essence, second = IngredientType.Herb, result = PotionType.FireFlask, hint = "Essence + Herb" },
            new() { first = IngredientType.Herb, second = IngredientType.Essence, result = PotionType.PoisonCloud, hint = "Herb + Essence" },
            new() { first = IngredientType.Crystal, second = IngredientType.Herb, result = PotionType.IceDraught, hint = "Crystal + Herb" },
            new() { first = IngredientType.Herb, second = IngredientType.Crystal, result = PotionType.ShieldPotion, hint = "Herb + Crystal" },
            new() { first = IngredientType.Crystal, second = IngredientType.Essence, result = PotionType.Shockwave, hint = "Crystal + Essence" },
            new() { first = IngredientType.Essence, second = IngredientType.Crystal, result = PotionType.SpeedElixir, hint = "Essence + Crystal" }
        };

        public static bool TryFind(IngredientType a, IngredientType b, out PotionRecipe recipe)
        {
            foreach (var entry in All)
            {
                if (entry.Matches(a, b))
                {
                    recipe = entry;
                    return true;
                }
            }

            recipe = default;
            return false;
        }
    }
}
