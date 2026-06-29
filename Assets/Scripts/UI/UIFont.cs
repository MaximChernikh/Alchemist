using TMPro;
using UnityEngine;

namespace Alchemist.UI
{
    public static class UIFont
    {
        static Font legacyFont;
        static TMP_FontAsset tmpFont;
        static bool tmpChecked;

        public static Font Legacy => legacyFont ??= LoadFont();

        static Font LoadFont()
        {
            var custom = Resources.Load<Font>("Fonts/AlchemistUI");
            if (custom != null)
                return custom;

            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        public static TMP_FontAsset Tmp
        {
            get
            {
                if (tmpChecked)
                    return tmpFont;

                tmpChecked = true;
                tmpFont = TMP_Settings.defaultFontAsset;
                if (tmpFont != null)
                    return tmpFont;

                tmpFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                return tmpFont;
            }
        }

        public static bool UseTmp => Tmp != null;

        public static void Apply(TextMeshProUGUI label)
        {
            if (Tmp != null)
            {
                label.font = Tmp;
                return;
            }

            Debug.LogWarning("Alchemist: TMP font not found. Import TMP Essentials (Window > TextMeshPro > Import TMP Essential Resources).");
        }
    }
}
