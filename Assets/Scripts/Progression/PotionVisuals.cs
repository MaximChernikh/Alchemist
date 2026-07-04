using UnityEngine;

namespace Alchemist.Progression
{
    public static class PotionVisuals
    {
        public static Color GetColor(PotionType type) => type switch
        {
            PotionType.FireFlask => new Color(1f, 0.45f, 0.15f),
            PotionType.PoisonCloud => new Color(0.35f, 0.9f, 0.35f),
            PotionType.IceDraught => new Color(0.45f, 0.85f, 1f),
            PotionType.ShieldPotion => new Color(0.9f, 0.4f, 0.7f),
            PotionType.Shockwave => new Color(1f, 0.75f, 0.1f),
            PotionType.SpeedElixir => new Color(0.85f, 0.75f, 0.2f),
            _ => Color.white
        };

        public static string GetTag(PotionType type) => type switch
        {
            PotionType.FireFlask => "ОГН",
            PotionType.PoisonCloud => "ЯД",
            PotionType.IceDraught => "ЛЁД",
            PotionType.ShieldPotion => "ЩИТ",
            PotionType.Shockwave => "ИМП",
            PotionType.SpeedElixir => "SPD",
            _ => "?"
        };
    }
}
