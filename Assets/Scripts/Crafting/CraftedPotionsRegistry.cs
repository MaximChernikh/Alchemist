using System.Collections.Generic;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Crafting
{
    public class CraftedPotionsRegistry : MonoBehaviour
    {
        readonly HashSet<PotionType> unlocked = new() { PotionType.FireFlask };

        public bool IsUnlocked(PotionType type) => unlocked.Contains(type);

        public IReadOnlyCollection<PotionType> UnlockedPotions => unlocked;

        public bool Unlock(PotionType type) => unlocked.Add(type);

        public bool TryCraftFromSlots(IngredientType slotA, IngredientType slotB, PotionUpgradeDatabase database, out PotionType result, out string message)
        {
            result = default;

            if (!RecipeBook.TryFind(slotA, slotB, out var recipe))
            {
                message = "Рецепт не найден. Порядок ингредиентов важен!";
                return false;
            }

            result = recipe.result;
            var wasNew = Unlock(result);
            var def = FindUpgrade(database, result);
            var name = def != null ? def.displayName : result.ToString();
            message = wasNew
                ? $"Сварено: {name}! Зелье открыто для level-up."
                : $"Сварено: {name}. Рецепт уже известен.";

            return true;
        }

        static PotionUpgrade FindUpgrade(PotionUpgradeDatabase database, PotionType type)
        {
            foreach (var upgrade in database.AllUpgrades)
            {
                if (upgrade.type == type)
                    return upgrade;
            }

            return null;
        }
    }
}
