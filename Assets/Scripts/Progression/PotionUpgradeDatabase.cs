using System.Collections.Generic;
using Alchemist.Player;
using UnityEngine;

namespace Alchemist.Progression
{
    public class PotionUpgradeDatabase : MonoBehaviour
    {
        public IReadOnlyList<PotionUpgrade> AllUpgrades => upgrades;

        readonly List<PotionUpgrade> upgrades = new();

        void Awake()
        {
            upgrades.AddRange(CreateDefaults());
            foreach (var upgrade in upgrades)
            {
                // Keep assets alive for the session.
                upgrade.hideFlags = HideFlags.DontSave;
            }
        }

        static IEnumerable<PotionUpgrade> CreateDefaults()
        {
            yield return Create(
                PotionType.FireFlask,
                "Огненный флакон",
                "Выпускает огненные снаряды в ближайших врагов.",
                "Essence + Herb → вспышка пламени",
                baseDamage: 12f, baseCooldown: 1.1f, projectileCount: 1);

            yield return Create(
                PotionType.PoisonCloud,
                "Ядовитое облако",
                "Отравляет врагов вокруг вас.",
                "Herb + Essence → ядовитое облако",
                baseDamage: 8f, baseCooldown: 1.5f, baseRadius: 2.2f);

            yield return Create(
                PotionType.IceDraught,
                "Ледяной настой",
                "Замедляет врагов ледяными снарядами.",
                "Crystal + Herb → морозная волна",
                baseDamage: 10f, baseCooldown: 1.3f, projectileCount: 1);

            yield return Create(
                PotionType.HealSip,
                "Глоток исцеления",
                "Медленно восстанавливает здоровье.",
                "Herb + Crystal → живительный нектар",
                baseDamage: 15f, baseCooldown: 0f);

            yield return Create(
                PotionType.SpeedElixir,
                "Эликсир скорости",
                "Ускоряет движение и атаку.",
                "Essence + Crystal → вихрь алхимика",
                baseDamage: 0f, baseCooldown: 0f);
        }

        static PotionUpgrade Create(
            PotionType type,
            string name,
            string description,
            string flavor,
            float baseDamage = 10f,
            float baseCooldown = 1f,
            float baseRadius = 2f,
            int projectileCount = 1)
        {
            var upgrade = ScriptableObject.CreateInstance<PotionUpgrade>();
            upgrade.type = type;
            upgrade.displayName = name;
            upgrade.description = description;
            upgrade.flavorText = flavor;
            upgrade.baseDamage = baseDamage;
            upgrade.baseCooldown = baseCooldown;
            upgrade.baseRadius = baseRadius;
            upgrade.baseProjectileCount = projectileCount;
            return upgrade;
        }
    }
}
