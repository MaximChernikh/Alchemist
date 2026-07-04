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

        public static void AddBorder(GameObject parent, Color color, float thickness = 1.5f)
        {
            var top = new GameObject("Border_Top", typeof(RectTransform));
            top.transform.SetParent(parent.transform, false);
            var topRt = top.GetComponent<RectTransform>();
            topRt.anchorMin = new Vector2(0, 1);
            topRt.anchorMax = new Vector2(1, 1);
            topRt.pivot = new Vector2(0.5f, 1);
            topRt.sizeDelta = new Vector2(0, thickness);
            topRt.anchoredPosition = Vector2.zero;
            top.AddComponent<Image>().color = color;

            var bottom = new GameObject("Border_Bottom", typeof(RectTransform));
            bottom.transform.SetParent(parent.transform, false);
            var bottomRt = bottom.GetComponent<RectTransform>();
            bottomRt.anchorMin = new Vector2(0, 0);
            bottomRt.anchorMax = new Vector2(1, 0);
            bottomRt.pivot = new Vector2(0.5f, 0);
            bottomRt.sizeDelta = new Vector2(0, thickness);
            bottomRt.anchoredPosition = Vector2.zero;
            bottom.AddComponent<Image>().color = color;

            var left = new GameObject("Border_Left", typeof(RectTransform));
            left.transform.SetParent(parent.transform, false);
            var leftRt = left.GetComponent<RectTransform>();
            leftRt.anchorMin = new Vector2(0, 0);
            leftRt.anchorMax = new Vector2(0, 1);
            leftRt.pivot = new Vector2(0, 0.5f);
            leftRt.sizeDelta = new Vector2(thickness, 0);
            leftRt.anchoredPosition = Vector2.zero;
            left.AddComponent<Image>().color = color;

            var right = new GameObject("Border_Right", typeof(RectTransform));
            right.transform.SetParent(parent.transform, false);
            var rightRt = right.GetComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(1, 0);
            rightRt.anchorMax = new Vector2(1, 1);
            rightRt.pivot = new Vector2(1, 0.5f);
            rightRt.sizeDelta = new Vector2(thickness, 0);
            rightRt.anchoredPosition = Vector2.zero;
            right.AddComponent<Image>().color = color;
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
            bg.color = new Color(0.04f, 0.05f, 0.08f, 0.9f);

            var fillGo = new GameObject("Fill", typeof(RectTransform));
            fillGo.transform.SetParent(go.transform, false);
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(2, 2);
            fillRt.offsetMax = new Vector2(-2, -2);

            var fillImage = fillGo.AddComponent<Image>();
            fillImage.color = fillColor;

            AddBorder(go, new Color(0.25f, 0.32f, 0.45f, 0.7f), 1.2f);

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

            var bg = go.AddComponent<Image>();
            bg.color = new Color(0.04f, 0.05f, 0.08f, 0.4f);

            float cellSpacing = 2f;

            for (var i = 0; i < maxCells; i++)
            {
                var cellGo = new GameObject($"Cell_{i}", typeof(RectTransform));
                cellGo.transform.SetParent(go.transform, false);
                var cellRt = cellGo.GetComponent<RectTransform>();
                cellRt.anchorMin = new Vector2(i * (1f / maxCells), 0);
                cellRt.anchorMax = new Vector2((i + 1) * (1f / maxCells), 1);
                cellRt.offsetMin = new Vector2(cellSpacing / 2f, 2);
                cellRt.offsetMax = new Vector2(-cellSpacing / 2f, -2);

                var cellImage = cellGo.AddComponent<Image>();
                cellImage.sprite = Alchemist.Utils.SpriteFactory.CreateHeartSprite();
                cellImage.color = Color.white;
            }

            return go;
        }

        public static GameObject CreateSegmentedBar(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, int maxSegments)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var bg = go.AddComponent<Image>();
            bg.color = new Color(0.04f, 0.05f, 0.08f, 0.75f);
            AddBorder(go, new Color(0.25f, 0.32f, 0.45f, 0.7f), 1.2f);

            float spacing = 2f;
            for (int i = 0; i < maxSegments; i++)
            {
                var segGo = new GameObject($"Seg_{i}", typeof(RectTransform));
                segGo.transform.SetParent(go.transform, false);
                var segRt = segGo.GetComponent<RectTransform>();
                segRt.anchorMin = new Vector2(i * (1f / maxSegments), 0f);
                segRt.anchorMax = new Vector2((i + 1) * (1f / maxSegments), 1f);
                segRt.offsetMin = new Vector2(spacing / 2f, 2f);
                segRt.offsetMax = new Vector2(-spacing / 2f, -2f);

                var img = segGo.AddComponent<Image>();
                img.color = new Color(0.1f, 0.12f, 0.15f, 0.9f); // empty segment color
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

            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.04f, 0.05f, 0.08f, 0.9f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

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
            image.color = new Color(0.08f, 0.11f, 0.18f, 0.98f);

            AddBorder(go, new Color(0.24f, 0.32f, 0.48f, 0.8f), 1.5f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            button.colors = colors;
            button.targetGraphic = image;
            go.AddComponent<UIHoverScale>();

            var accentGo = new GameObject("Accent", typeof(RectTransform));
            accentGo.transform.SetParent(go.transform, false);
            var accentRt = accentGo.GetComponent<RectTransform>();
            accentRt.anchorMin = new Vector2(0, 0);
            accentRt.anchorMax = new Vector2(0, 1);
            accentRt.pivot = new Vector2(0, 0.5f);
            accentRt.sizeDelta = new Vector2(6, 0);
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

            btnGo.AddComponent<Image>().color = new Color(0.18f, 0.38f, 0.52f);
            secondaryButton = btnGo.AddComponent<Button>();
            btnGo.AddComponent<UIHoverScale>();

            AddBorder(btnGo, new Color(0.55f, 0.85f, 1f, 0.8f), 1.5f);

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
            dim.color = new Color(0.04f, 0.05f, 0.08f, 0.82f);

            var box = new GameObject("Box", typeof(RectTransform));
            box.transform.SetParent(panel.transform, false);
            var boxRt = box.GetComponent<RectTransform>();
            boxRt.sizeDelta = new Vector2(640, 320);
            box.AddComponent<Image>().color = new Color(0.06f, 0.08f, 0.12f, 0.99f);

            AddBorder(box, new Color(0.6f, 0.3f, 0.9f, 0.8f), 2f);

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

            btnGo.AddComponent<Image>().color = new Color(0.48f, 0.22f, 0.72f);
            button = btnGo.AddComponent<Button>();
            btnGo.AddComponent<UIHoverScale>();

            AddBorder(btnGo, new Color(0.85f, 0.65f, 1f, 0.8f), 1.5f);

            var btnText = CreateLabel(btnGo.transform, "Text", buttonText, 22, TextAnchor.MiddleCenter);
            btnText.rectTransform.anchorMin = Vector2.zero;
            btnText.rectTransform.anchorMax = Vector2.one;
            btnText.rectTransform.offsetMin = Vector2.zero;
            btnText.rectTransform.offsetMax = Vector2.zero;

            return panel;
        }
    }
}
