using System.Collections.Generic;
using UnityEngine;

namespace Alchemist.Progression
{
    public class PlayerBuild : MonoBehaviour
    {
        readonly Dictionary<PotionType, int> potionLevels = new();
        readonly Dictionary<PotionType, PotionUpgrade> upgradeDefinitions = new();

        float regenPerSecond;
        float speedBonus;

        public float RegenPerSecond => regenPerSecond;
        public float SpeedMultiplier => 1f + speedBonus;

        public int GetLevel(PotionType type) =>
            potionLevels.TryGetValue(type, out var level) ? level : 0;

        public bool CanUpgrade(PotionUpgrade upgrade)
        {
            var current = GetLevel(upgrade.type);
            return current < upgrade.maxLevel;
        }

        public void RegisterUpgradeDefinition(PotionUpgrade upgrade)
        {
            upgradeDefinitions[upgrade.type] = upgrade;
        }

        public PotionUpgrade GetDefinition(PotionType type) =>
            upgradeDefinitions.TryGetValue(type, out var def) ? def : null;

        public void ApplyUpgrade(PotionUpgrade upgrade)
        {
            if (upgrade == null)
                return;

            var current = GetLevel(upgrade.type);
            if (current >= upgrade.maxLevel)
                return;

            potionLevels[upgrade.type] = current + 1;
            upgradeDefinitions[upgrade.type] = upgrade;
            RecalculatePassiveBonuses();
            NotifyBuildChanged();
        }

        void RecalculatePassiveBonuses()
        {
            regenPerSecond = 0f;
            speedBonus = 0f;

            if (potionLevels.TryGetValue(PotionType.HealSip, out var healLevel) && healLevel > 0)
            {
                var def = GetDefinition(PotionType.HealSip);
                regenPerSecond = def != null ? def.GetDamage(healLevel) * 0.05f : healLevel * 0.05f;
            }

            if (potionLevels.TryGetValue(PotionType.SpeedElixir, out var speedLevel) && speedLevel > 0)
            {
                var def = GetDefinition(PotionType.SpeedElixir);
                speedBonus = def != null ? 0.06f * speedLevel : 0.06f * speedLevel;
            }
        }

        public IEnumerable<PotionType> GetActivePotions()
        {
            foreach (var pair in potionLevels)
            {
                if (pair.Value > 0)
                    yield return pair.Key;
            }
        }

        public void ResetForRun(PotionUpgrade fireUpgrade)
        {
            potionLevels.Clear();
            regenPerSecond = 0f;
            speedBonus = 0f;

            if (fireUpgrade != null)
                ApplyUpgrade(fireUpgrade);

            NotifyBuildChanged();
        }

        public event System.Action OnBuildChanged;

        void NotifyBuildChanged() => OnBuildChanged?.Invoke();
    }
}
