using System.Collections.Generic;
using Alchemist.Core;
using Alchemist.Crafting;
using Alchemist.Player;
using Alchemist.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public class ChestPanel : MonoBehaviour
    {
        public static ChestPanel Instance { get; private set; }

        GameObject panelRoot;
        Button[] choiceButtons = new Button[3];
        Text[] titleLabels = new Text[3];
        Text[] descLabels = new Text[3];
        Text[] flavorLabels = new Text[3];
        Text[] statLabels = new Text[3];
        Image[] accentBars = new Image[3];

        PlayerHealth playerHealth;
        PlayerInventory inventory;
        PlayerBuild build;
        PlayerController playerController;
        PotionUpgradeDatabase database;
        CraftedPotionsRegistry craftedRegistry;

        List<PotionUpgrade> availableUpgrades = new();
        private Coroutine animateCoroutine;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Initialize(
            PlayerHealth health,
            PlayerInventory inv,
            PlayerBuild playerBuild,
            PlayerController controller,
            PotionUpgradeDatabase db,
            CraftedPotionsRegistry registry)
        {
            playerHealth = health;
            inventory = inv;
            build = playerBuild;
            playerController = controller;
            database = db;
            craftedRegistry = registry;

            panelRoot = gameObject;

            // Make sure panel fills screen
            var rt = panelRoot.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var dim = panelRoot.AddComponent<Image>();
            dim.color = new Color(0.06f, 0.05f, 0.08f, 0.96f);

            var titleLabel = UIFactory.CreateLabel(panelRoot.transform, "Title", "СУНДУК НАЙДЕН!", 36, TextAnchor.UpperCenter);
            titleLabel.color = new Color(1f, 0.82f, 0.22f);
            titleLabel.fontStyle = FontStyle.Bold;
            titleLabel.rectTransform.anchorMin = new Vector2(0.1f, 0.82f);
            titleLabel.rectTransform.anchorMax = new Vector2(0.9f, 0.92f);
            titleLabel.rectTransform.offsetMin = Vector2.zero;
            titleLabel.rectTransform.offsetMax = Vector2.zero;

            var subLabel = UIFactory.CreateLabel(panelRoot.transform, "Subtitle", "Выберите свою награду:", 20, TextAnchor.UpperCenter);
            subLabel.color = new Color(0.85f, 0.88f, 0.95f);
            subLabel.rectTransform.anchorMin = new Vector2(0.1f, 0.76f);
            subLabel.rectTransform.anchorMax = new Vector2(0.9f, 0.81f);
            subLabel.rectTransform.offsetMin = Vector2.zero;
            subLabel.rectTransform.offsetMax = Vector2.zero;

            for (var i = 0; i < 3; i++)
            {
                var index = i;
                choiceButtons[i] = CreateChestCard(panelRoot.transform, $"Choice{i + 1}", out titleLabels[i], out descLabels[i], out flavorLabels[i], out statLabels[i], out accentBars[i]);
                var cardRt = choiceButtons[i].GetComponent<RectTransform>();
                cardRt.anchorMin = new Vector2(0.5f, 0.5f);
                cardRt.anchorMax = new Vector2(0.5f, 0.5f);
                cardRt.pivot = new Vector2(0.5f, 0.5f);
                cardRt.anchoredPosition = new Vector2(-260f + i * 260f, -50f);

                choiceButtons[i].onClick.AddListener(() => SelectChoice(index));
            }

            panelRoot.SetActive(false);
        }

        public void Show()
        {
            panelRoot.SetActive(true);
            GameManager.Instance?.SetState(GameState.LevelUp); // Pause game state

            if (animateCoroutine != null) StopCoroutine(animateCoroutine);
            animateCoroutine = StartCoroutine(AnimateOpen());

            // Refresh choice information
            SetupChoices();
        }

        System.Collections.IEnumerator AnimateOpen()
        {
            float elapsed = 0f;
            float duration = 0.15f;
            panelRoot.transform.localScale = Vector3.one * 0.85f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                t = Mathf.Sin(t * Mathf.PI * 0.5f);
                panelRoot.transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, t);
                yield return null;
            }
            panelRoot.transform.localScale = Vector3.one;
        }

        void SetupChoices()
        {
            // Card 1: Shield
            titleLabels[0].text = "Пополнить щит (+1 щит)";
            descLabels[0].text = "Получите защитный энергетический щит, поглощающий следующее полученное ранение.";
            statLabels[0].text = $"Текущий щит: {(playerHealth != null ? playerHealth.Shield : 0)}";
            flavorLabels[0].text = "Древняя алхимическая броня";
            accentBars[0].color = new Color(0.2f, 0.75f, 1f);

            // Card 2: Ingredients
            titleLabels[1].text = "Запас сырья (+2 Травы, +1 Эссенция)";
            descLabels[1].text = "Пополните ваши запасы базовых алхимических ингредиентов.";
            statLabels[1].text = "Полезно для варки новых эликсиров в котле.";
            flavorLabels[1].text = "Сбор диких ресурсов";
            accentBars[1].color = new Color(0.2f, 0.85f, 0.3f);

            // Card 3: Random Recipe Upgrade
            availableUpgrades.Clear();
            if (database != null && craftedRegistry != null && build != null)
            {
                foreach (var upgrade in database.AllUpgrades)
                {
                    if (craftedRegistry.IsUnlocked(upgrade.type) && build.CanUpgrade(upgrade))
                    {
                        availableUpgrades.Add(upgrade);
                    }
                }
            }

            if (availableUpgrades.Count > 0)
            {
                titleLabels[2].text = "Случайный рецепт (+1 уровень)";
                descLabels[2].text = "Повышает уровень случайного из разблокированных вами рецептов зелий.";
                statLabels[2].text = "Случайный выбор из доступных улучшений.";
                flavorLabels[2].text = "Мгновенное алхимическое озарение";
                accentBars[2].color = new Color(0.6f, 0.3f, 0.9f);
            }
            else
            {
                titleLabels[2].text = "Восстановление сил (+1 здоровье)";
                descLabels[2].text = "Нет доступных для улучшения рецептов. Восстановите 1 ячейку здоровья.";
                statLabels[2].text = "Все известные рецепты уже улучшены до максимума.";
                flavorLabels[2].text = "Чистая исцеляющая энергия";
                accentBars[2].color = new Color(0.95f, 0.15f, 0.25f);
            }
        }

        void SelectChoice(int index)
        {
            if (index == 0)
            {
                // Choice 1: Add shield
                if (playerHealth != null)
                    playerHealth.AddShield(1);
            }
            else if (index == 1)
            {
                // Choice 2: Add ingredients
                if (inventory != null)
                {
                    inventory.AddIngredient(IngredientType.Herb, 2);
                    inventory.AddIngredient(IngredientType.Essence, 1);
                }
            }
            else if (index == 2)
            {
                // Choice 3: Random active/unlocked recipe upgrade or heal if none
                if (availableUpgrades.Count > 0)
                {
                    var chosen = availableUpgrades[Random.Range(0, availableUpgrades.Count)];
                    if (build != null)
                    {
                        build.ApplyUpgrade(chosen);
                        playerController?.SetSpeedMultiplier(build.SpeedMultiplier);
                    }
                }
                else
                {
                    if (playerHealth != null)
                        playerHealth.Heal(1f);
                }
            }

            panelRoot.SetActive(false);
            GameManager.Instance?.ResumePlaying();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        Button CreateChestCard(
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
            rt.sizeDelta = new Vector2(230, 400);

            var image = go.AddComponent<Image>();
            image.color = new Color(0.06f, 0.08f, 0.12f, 0.98f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            button.colors = colors;
            button.targetGraphic = image;

            UIFactory.AddBorder(go, new Color(0.85f, 0.7f, 0.35f, 0.85f), 1.8f);
            go.AddComponent<UIHoverScale>();

            var accentGo = new GameObject("Accent", typeof(RectTransform));
            accentGo.transform.SetParent(go.transform, false);
            var accentRt = accentGo.GetComponent<RectTransform>();
            accentRt.anchorMin = new Vector2(0, 1);
            accentRt.anchorMax = new Vector2(1, 1);
            accentRt.pivot = new Vector2(0.5f, 1f);
            accentRt.sizeDelta = new Vector2(0, 10);
            accentRt.anchoredPosition = Vector2.zero;
            accent = accentGo.AddComponent<Image>();
            accent.raycastTarget = false;

            title = UIFactory.CreateLabel(go.transform, "Title", "Upgrade", 18, TextAnchor.UpperCenter);
            title.fontStyle = FontStyle.Bold;
            title.color = Color.white;
            title.rectTransform.anchorMin = new Vector2(0, 0.72f);
            title.rectTransform.anchorMax = new Vector2(1, 0.95f);
            title.rectTransform.offsetMin = new Vector2(10, 0);
            title.rectTransform.offsetMax = new Vector2(-10, 0);

            description = UIFactory.CreateLabel(go.transform, "Description", "...", 15, TextAnchor.UpperCenter);
            description.color = new Color(0.85f, 0.88f, 0.95f);
            description.rectTransform.anchorMin = new Vector2(0, 0.32f);
            description.rectTransform.anchorMax = new Vector2(1, 0.68f);
            description.rectTransform.offsetMin = new Vector2(10, 0);
            description.rectTransform.offsetMax = new Vector2(-10, 0);

            stats = UIFactory.CreateLabel(go.transform, "Stats", "...", 14, TextAnchor.LowerCenter);
            stats.fontStyle = FontStyle.Italic;
            stats.color = new Color(1f, 0.9f, 0.5f);
            stats.rectTransform.anchorMin = new Vector2(0, 0.15f);
            stats.rectTransform.anchorMax = new Vector2(1, 0.3f);
            stats.rectTransform.offsetMin = new Vector2(10, 0);
            stats.rectTransform.offsetMax = new Vector2(-10, 0);

            flavor = UIFactory.CreateLabel(go.transform, "Flavor", "...", 12, TextAnchor.LowerCenter);
            flavor.color = new Color(0.7f, 0.65f, 0.6f);
            flavor.rectTransform.anchorMin = new Vector2(0, 0.02f);
            flavor.rectTransform.anchorMax = new Vector2(1, 0.12f);
            flavor.rectTransform.offsetMin = new Vector2(10, 0);
            flavor.rectTransform.offsetMax = new Vector2(-10, 0);

            return button;
        }
    }
}
