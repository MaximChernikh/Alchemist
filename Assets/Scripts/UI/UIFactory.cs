using Alchemist.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public static class UIFactory
    {
        public static Canvas CreateCanvas()
        {
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static Slider CreateBar(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color fillColor)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var bg = go.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);

            var fillGo = new GameObject("Fill", typeof(RectTransform));
            fillGo.transform.SetParent(go.transform, false);
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(4, 4);
            fillRt.offsetMax = new Vector2(-4, -4);

            var fillImage = fillGo.AddComponent<Image>();
            fillImage.color = fillColor;

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fillRt;
            slider.targetGraphic = fillImage;
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.value = 100f;

            return slider;
        }

        public static GameObject CreateHealthCells(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, int maxCells, Color fillColor)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            // Добавляем фон
            var bg = go.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);

            float cellSpacing = 2f;
            float cellWidth = (1f / maxCells) - (cellSpacing / 1000f);

            for (var i = 0; i < maxCells; i++)
            {
                var cellGo = new GameObject($"Cell_{i}", typeof(RectTransform));
                cellGo.transform.SetParent(go.transform, false);
                var cellRt = cellGo.GetComponent<RectTransform>();
                cellRt.anchorMin = new Vector2(i * (1f / maxCells), 0);
                cellRt.anchorMax = new Vector2((i + 1) * (1f / maxCells), 1);
                cellRt.offsetMin = new Vector2(cellSpacing / 2f, 4);
                cellRt.offsetMax = new Vector2(-cellSpacing / 2f, -4);

                var cellImage = cellGo.AddComponent<Image>();
                cellImage.color = fillColor;
            }

            return go;
        }

        public static Text CreateLabel(Transform parent, string name, string text, int fontSize, TextAnchor alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var label = go.AddComponent<Text>();
            label.font = UIFont.Legacy;
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = Color.white;
            label.raycastTarget = false;
            label.supportRichText = true;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;

            return label;
        }

        public static Button CreateChoiceCard(
            Transform parent,
            string name,
            out Text title,
            out Text description,
            out Text flavor,
            out Text stats,
            out Image accent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(760, 150);

            var image = go.AddComponent<Image>();
            image.color = new Color(0.12f, 0.1f, 0.18f, 0.98f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            button.colors = colors;
            button.targetGraphic = image;

            var accentGo = new GameObject("Accent", typeof(RectTransform));
            accentGo.transform.SetParent(go.transform, false);
            var accentRt = accentGo.GetComponent<RectTransform>();
            accentRt.anchorMin = new Vector2(0, 0);
            accentRt.anchorMax = new Vector2(0, 1);
            accentRt.pivot = new Vector2(0, 0.5f);
            accentRt.sizeDelta = new Vector2(8, 0);
            accentRt.anchoredPosition = Vector2.zero;
            accent = accentGo.AddComponent<Image>();
            accent.raycastTarget = false;

            title = CreateLabel(go.transform, "Title", "Upgrade", 26, TextAnchor.UpperLeft);
            title.fontStyle = FontStyle.Bold;
            title.rectTransform.anchorMin = new Vector2(0, 0.62f);
            title.rectTransform.anchorMax = new Vector2(1, 1);
            title.rectTransform.offsetMin = new Vector2(20, 0);
            title.rectTransform.offsetMax = new Vector2(-16, -10);

            description = CreateLabel(go.transform, "Description", "...", 20, TextAnchor.UpperLeft);
            description.color = new Color(0.92f, 0.92f, 0.92f);
            description.rectTransform.anchorMin = new Vector2(0, 0.38f);
            description.rectTransform.anchorMax = new Vector2(1, 0.62f);
            description.rectTransform.offsetMin = new Vector2(20, 0);
            description.rectTransform.offsetMax = new Vector2(-16, 0);

            stats = CreateLabel(go.transform, "Stats", "...", 18, TextAnchor.UpperLeft);
            stats.color = new Color(0.65f, 0.95f, 0.75f);
            stats.rectTransform.anchorMin = new Vector2(0, 0.18f);
            stats.rectTransform.anchorMax = new Vector2(1, 0.38f);
            stats.rectTransform.offsetMin = new Vector2(20, 0);
            stats.rectTransform.offsetMax = new Vector2(-16, 0);

            flavor = CreateLabel(go.transform, "Flavor", "...", 16, TextAnchor.LowerLeft);
            flavor.fontStyle = FontStyle.Italic;
            flavor.color = new Color(0.7f, 0.78f, 0.95f);
            flavor.rectTransform.anchorMin = new Vector2(0, 0);
            flavor.rectTransform.anchorMax = new Vector2(1, 0.18f);
            flavor.rectTransform.offsetMin = new Vector2(20, 8);
            flavor.rectTransform.offsetMax = new Vector2(-16, 0);

            return button;
        }

        public static GameObject CreateOverlayPanel(
            Transform parent,
            string title,
            string subtitle,
            out Button restartButton,
            out Button secondaryButton,
            string secondaryLabel = "В хаб")
        {
            var panel = CreateOverlayPanel(parent, title, subtitle, out restartButton);

            var box = panel.transform.Find("Box");
            if (box == null)
            {
                secondaryButton = restartButton;
                return panel;
            }

            var btnGo = new GameObject("SecondaryButton", typeof(RectTransform));
            btnGo.transform.SetParent(box, false);
            var btnRt = btnGo.GetComponent<RectTransform>();
            btnRt.sizeDelta = new Vector2(220, 48);
            btnRt.anchorMin = new Vector2(0.5f, 0.12f);
            btnRt.anchorMax = new Vector2(0.5f, 0.12f);
            btnRt.anchoredPosition = new Vector2(130f, 0f);

            btnGo.AddComponent<Image>().color = new Color(0.3f, 0.45f, 0.55f);
            secondaryButton = btnGo.AddComponent<Button>();

            var btnText = CreateLabel(btnGo.transform, "Text", secondaryLabel, 20, TextAnchor.MiddleCenter);
            btnText.rectTransform.anchorMin = Vector2.zero;
            btnText.rectTransform.anchorMax = Vector2.one;
            btnText.rectTransform.offsetMin = Vector2.zero;
            btnText.rectTransform.offsetMax = Vector2.zero;

            var restartRt = restartButton.GetComponent<RectTransform>();
            if (restartRt != null)
                restartRt.anchoredPosition = new Vector2(-130f, 0f);

            return panel;
        }

        public static GameObject CreateOverlayPanel(Transform parent, string title, string subtitle, out Button restartButton)
        {
            return CreateOverlayPanel(parent, title, subtitle, "Заново", out restartButton);
        }

        public static GameObject CreateOverlayPanel(Transform parent, string title, string subtitle, string buttonText, out Button button)
        {
            var panel = new GameObject("Panel", typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            var panelRt = panel.GetComponent<RectTransform>();
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;

            var dim = panel.AddComponent<Image>();
            dim.color = new Color(0, 0, 0, 0.75f);

            var box = new GameObject("Box", typeof(RectTransform));
            box.transform.SetParent(panel.transform, false);
            var boxRt = box.GetComponent<RectTransform>();
            boxRt.sizeDelta = new Vector2(640, 320);
            box.AddComponent<Image>().color = new Color(0.12f, 0.1f, 0.18f, 0.98f);

            var titleLabel = CreateLabel(box.transform, "Title", title, 36, TextAnchor.MiddleCenter);
            titleLabel.rectTransform.anchorMin = new Vector2(0, 0.55f);
            titleLabel.rectTransform.anchorMax = new Vector2(1, 0.9f);
            titleLabel.rectTransform.offsetMin = new Vector2(24, 0);
            titleLabel.rectTransform.offsetMax = new Vector2(-24, 0);

            var subLabel = CreateLabel(box.transform, "Subtitle", subtitle, 20, TextAnchor.MiddleCenter);
            subLabel.rectTransform.anchorMin = new Vector2(0, 0.35f);
            subLabel.rectTransform.anchorMax = new Vector2(1, 0.55f);
            subLabel.rectTransform.offsetMin = new Vector2(24, 0);
            subLabel.rectTransform.offsetMax = new Vector2(-24, 0);

            var btnGo = new GameObject("ActionButton", typeof(RectTransform));
            btnGo.transform.SetParent(box.transform, false);
            var btnRt = btnGo.GetComponent<RectTransform>();
            btnRt.sizeDelta = new Vector2(220, 48);
            btnRt.anchorMin = new Vector2(0.5f, 0.12f);
            btnRt.anchorMax = new Vector2(0.5f, 0.12f);
            btnRt.anchoredPosition = Vector2.zero;

            btnGo.AddComponent<Image>().color = new Color(0.45f, 0.25f, 0.65f);
            button = btnGo.AddComponent<Button>();

            var btnText = CreateLabel(btnGo.transform, "Text", buttonText, 22, TextAnchor.MiddleCenter);
            btnText.rectTransform.anchorMin = Vector2.zero;
            btnText.rectTransform.anchorMax = Vector2.one;
            btnText.rectTransform.offsetMin = Vector2.zero;
            btnText.rectTransform.offsetMax = Vector2.zero;

            return panel;
        }
    }
}
