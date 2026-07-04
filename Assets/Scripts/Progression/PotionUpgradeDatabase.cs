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
                baseDamage: 16f, baseCooldown: 1.25f, projectileCount: 1,
                damagePerLevel: 6f, cooldownReductionPerLevel: 0.06f);

            yield return Create(
                PotionType.PoisonCloud,
                "Ядовитое облако",
                "Отравляет врагов вокруг вас.",
                "Herb + Essence → ядовитое облако",
                baseDamage: 8f, baseCooldown: 1.8f, baseRadius: 2.2f,
                damagePerLevel: 3f, cooldownReductionPerLevel: 0.06f, radiusPerLevel: 0.25f);

            yield return Create(
                PotionType.IceDraught,
                "Ледяной настой",
                "Замедляет врагов ледяными снарядами.",
                "Crystal + Herb → морозная волна",
                baseDamage: 14f, baseCooldown: 1.45f, projectileCount: 1,
                damagePerLevel: 5f, cooldownReductionPerLevel: 0.05f);

            yield return Create(
                PotionType.ShieldPotion,
                "Защитный щит",
                "Накладывает щит, поглощающий 1 удар. Перезарядка уменьшается с уровнем.",
                "Трава + Кристалл → сфера защиты",
                baseDamage: 0f, baseCooldown: 30f,
                damagePerLevel: 0f, cooldownReductionPerLevel: 5f,
                baseRadius: 0f, radiusPerLevel: 0f);

            yield return Create(
                PotionType.Shockwave,
                "Ударная волна",
                "Периодически испускает ударную волну, наносящую урон и отталкивающую врагов.",
                "Кристалл + Эссенция → импульс силы",
                baseDamage: 24f, baseCooldown: 4f, baseRadius: 3f, projectileCount: 1,
                damagePerLevel: 8f, cooldownReductionPerLevel: 0.4f, radiusPerLevel: 0.4f);

            yield return Create(
                PotionType.SpeedElixir,
                "Эликсир скорости",
                "Ускоряет движение и атаку.",
                "Essence + Crystal → вихрь алхимика",
                baseDamage: 0f, baseCooldown: 0f,
                damagePerLevel: 0f);
        }

        static PotionUpgrade Create(
            PotionType type,
            string name,
            string description,
            string flavor,
            float baseDamage = 10f,
            float baseCooldown = 1f,
            float baseRadius = 2f,
            int projectileCount = 1,
            float damagePerLevel = 5f,
            float cooldownReductionPerLevel = 0.1f,
            float radiusPerLevel = 0.5f)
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
            upgrade.damagePerLevel = damagePerLevel;
            upgrade.cooldownReductionPerLevel = cooldownReductionPerLevel;
            upgrade.radiusPerLevel = radiusPerLevel;
            return upgrade;
        }
    }
}
