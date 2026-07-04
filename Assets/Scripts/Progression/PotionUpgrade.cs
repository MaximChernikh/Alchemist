using UnityEngine;

namespace Alchemist.Progression
{
    [CreateAssetMenu(fileName = "PotionUpgrade", menuName = "Alchemist/Potion Upgrade")]
    public class PotionUpgrade : ScriptableObject
    {
        public string displayName;
        [TextArea] public string description;
        [TextArea] public string flavorText;
        public PotionType type;
        public int maxLevel = 5;

        public float baseDamage = 10f;
        public float damagePerLevel = 5f;
        public float baseCooldown = 1.2f;
        public float cooldownReductionPerLevel = 0.1f;
        public float baseRadius = 2f;
        public float radiusPerLevel = 0.5f;
        public int baseProjectileCount = 1;
        public int projectileCountPerLevel = 1;

        public float GetDamage(int level) => baseDamage + damagePerLevel * (level - 1);
        public float GetCooldown(int level) => Mathf.Max(0.2f, baseCooldown - cooldownReductionPerLevel * (level - 1));
        public float GetRadius(int level) => baseRadius + radiusPerLevel * (level - 1);
        public int GetProjectileCount(int level) => baseProjectileCount + projectileCountPerLevel * (level - 1);

        public string GetStatPreview(int level)
        {
            switch (type)
            {
                case PotionType.FireFlask:
                case PotionType.IceDraught:
                    return $"Урон: {GetDamage(level):0}  |  Снарядов: {GetProjectileCount(level)}  |  КД: {GetCooldown(level):0.0}с";
                case PotionType.PoisonCloud:
                    return $"Урон: {GetDamage(level):0}  |  Радиус: {GetRadius(level):0.0}  |  КД: {GetCooldown(level):0.0}с";
                case PotionType.ShieldPotion:
                    return $"Защитный щит (1 удар)  |  Перезарядка: {GetCooldown(level):0.0}с";
                case PotionType.Shockwave:
                    return $"Урон: {GetDamage(level):0}  |  Радиус: {GetRadius(level):0.0}  |  КД: {GetCooldown(level):0.0}с";
                case PotionType.SpeedElixir:
                    return $"Скорость: +{level * 10}%  |  Быстрее атаки";
                case PotionType.HealSip:
                    return $"Регенерация: +{GetDamage(level) * 0.05f:0.00} HP/сек";
                default:
                    return string.Empty;
            }
        }
    }
}
