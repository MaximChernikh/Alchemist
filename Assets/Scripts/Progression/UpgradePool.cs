using System.Collections.Generic;
using Alchemist.Crafting;
using Alchemist.Player;
using UnityEngine;

namespace Alchemist.Progression
{
    public class UpgradePool : MonoBehaviour
    {
        [SerializeField] int choicesCount = 3;

        PotionUpgradeDatabase database;
        PlayerBuild build;
        PlayerInventory inventory;
        CraftedPotionsRegistry craftedRegistry;

        public void Initialize(
            PotionUpgradeDatabase db,
            PlayerBuild playerBuild,
            PlayerInventory playerInventory,
            CraftedPotionsRegistry registry)
        {
            database = db;
            build = playerBuild;
            inventory = playerInventory;
            craftedRegistry = registry;
        }

        public List<PotionUpgrade> RollChoices()
        {
            var result = new List<PotionUpgrade>();
            var candidates = new List<(PotionUpgrade upgrade, float weight)>();

            foreach (var upgrade in database.AllUpgrades)
            {
                if (craftedRegistry != null && !craftedRegistry.IsUnlocked(upgrade.type))
                    continue;

                if (!build.CanUpgrade(upgrade))
                    continue;

                var weight = 1f + GetIngredientWeight(upgrade.type);
                candidates.Add((upgrade, weight));
            }

            if (candidates.Count == 0)
            {
                var fallback = CreateFallbackHealUpgrade();
                if (fallback != null)
                    result.Add(fallback);

                return result;
            }

            while (result.Count < choicesCount && candidates.Count > 0)
            {
                var pick = WeightedPick(candidates);
                result.Add(pick.upgrade);
                candidates.Remove(pick);
            }

            return result;
        }

        PotionUpgrade CreateFallbackHealUpgrade()
        {
            var fallback = ScriptableObject.CreateInstance<PotionUpgrade>();
            fallback.type = PotionType.HealSip;
            fallback.displayName = "Тихий глоток";
            fallback.description = "Небольшое восстановление 1 HP, если больше нечего прокачать.";
            fallback.flavorText = "Выживание в любой ситуации";
            fallback.maxLevel = 1;
            fallback.baseDamage = 1f;
            fallback.damagePerLevel = 0f;
            return fallback;
        }

        float GetIngredientWeight(PotionType type)
        {
            if (inventory == null)
                return 0f;

            return type switch
            {
                PotionType.PoisonCloud when inventory.HasAny(IngredientType.Herb) => 2f,
                PotionType.IceDraught when inventory.HasAny(IngredientType.Crystal) => 2f,
                PotionType.FireFlask when inventory.HasAny(IngredientType.Essence) => 1.5f,
                PotionType.SpeedElixir when inventory.HasAny(IngredientType.Essence) => 1.5f,
                PotionType.HealSip when inventory.HasAny(IngredientType.Herb) => 1f,
                _ => 0f
            };
        }

        static (PotionUpgrade upgrade, float weight) WeightedPick(List<(PotionUpgrade upgrade, float weight)> items)
        {
            var total = 0f;
            foreach (var item in items)
                total += item.weight;

            var roll = Random.value * total;
            var cumulative = 0f;

            foreach (var item in items)
            {
                cumulative += item.weight;
                if (roll <= cumulative)
                    return item;
            }

            return items[items.Count - 1];
        }
    }
}
