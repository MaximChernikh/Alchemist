using Alchemist.Core;
using Alchemist.Crafting;
using Alchemist.Player;
using Alchemist.Progression;
using Alchemist.Utils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public class CauldronPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private GameObject hudRoot;
        private Transform leftPanel;
        private Transform rightPanel;

        private PlayerInventory inventory;
        private CraftedPotionsRegistry registry;
        private PotionUpgradeDatabase database;

        private IngredientType? slot1;
        private IngredientType? slot2;

        // UI references
        private Image slot1Image;
        private Image slot2Image;
        private Text statusLabel;

        // Backpack elements
        private Text herbCountText;
        private Text crystalCountText;
        private Text essenceCountText;

        // Recipe card containers
        private List<GameObject> recipeCards = new();

        public static Color SelectedSkinColor { get; private set; } = new Color(0.55f, 0.25f, 0.85f);

        public void Initialize(
            GameObject root,
            GameObject hud,
            Transform left,
            Transform right,
            PlayerInventory inv,
            CraftedPotionsRegistry reg,
            PotionUpgradeDatabase db)
        {
            panelRoot = root;
            hudRoot = hud;
            leftPanel = left;
            rightPanel = right;
            inventory = inv;
            registry = reg;
            database = db;

            // Create Left Panel: Recipe Book Cards
            BuildRecipeBook();

            // Create Right Panel: Laboratory Table
            BuildLaboratoryTable();

            if (inventory != null)
                inventory.OnIngredientsChanged += Refresh;

            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += HandleState;

            Refresh();
            HandleState(GameManager.Instance != null ? GameManager.Instance.State : GameState.Hub);
        }

        private void OnDestroy()
        {
            if (inventory != null)
                inventory.OnIngredientsChanged -= Refresh;
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleState;
        }

        private void HandleState(GameState state)
        {
            var inHub = state == GameState.Hub;
            panelRoot.SetActive(inHub);
            if (hudRoot != null)
                hudRoot.SetActive(state == GameState.Playing || state == GameState.LevelUp);
        }

        // ==========================================
        // LEFT PANEL: RECIPE BOOK BUILDER
        // ==========================================
        private void BuildRecipeBook()
        {
            // Clear existing
            foreach (var card in recipeCards)
                Destroy(card);
            recipeCards.Clear();

            // Position 6 recipe cards inside leftPanel
            var recipesList = RecipeBook.All;
            for (int i = 0; i < recipesList.Count; i++)
            {
                var recipe = recipesList[i];
                var index = i;

                var cardGo = new GameObject($"RecipeCard_{i}", typeof(RectTransform));
                cardGo.transform.SetParent(leftPanel, false);
                var rt = cardGo.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.85f);
                rt.anchorMax = new Vector2(0.5f, 0.85f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(620, 68);
                rt.anchoredPosition = new Vector2(0, -50f - i * 82f);

                // Add button to auto-load recipe
                var img = cardGo.AddComponent<Image>();
                img.color = new Color(0.04f, 0.05f, 0.08f, 0.95f);
                
                var btn = cardGo.AddComponent<Button>();
                btn.onClick.AddListener(() => AutoLoadRecipe(recipe));
                cardGo.AddComponent<UIHoverScale>();

                // Border: we will refresh the borders on update
                recipeCards.Add(cardGo);
            }
        }

        private void RefreshRecipeCards()
        {
            var recipesList = RecipeBook.All;
            for (int i = 0; i < recipesList.Count; i++)
            {
                var recipe = recipesList[i];
                var card = recipeCards[i];
                var isUnlocked = registry != null && registry.IsUnlocked(recipe.result);
                
                // Clear old sub-elements to rebuild cleanly
                foreach (Transform child in card.transform)
                {
                    if (!child.name.StartsWith("Border_"))
                    {
                        Destroy(child.gameObject);
                    }
                }

                // Add Border
                var borderColor = isUnlocked ? new Color(0.85f, 0.7f, 0.35f, 0.85f) : new Color(0.35f, 0.38f, 0.42f, 0.45f);
                // Clear old borders first
                foreach (Transform child in card.transform)
                {
                    if (child.name.StartsWith("Border_"))
                        Destroy(child.gameObject);
                }
                UIFactory.AddBorder(card, borderColor, 1.8f);

                // 1. First ingredient icon
                var ing1Go = new GameObject("Ing1", typeof(RectTransform));
                ing1Go.transform.SetParent(card.transform, false);
                var ing1Rt = ing1Go.GetComponent<RectTransform>();
                ing1Rt.sizeDelta = new Vector2(38, 38);
                ing1Rt.anchorMin = new Vector2(0f, 0.5f);
                ing1Rt.anchorMax = new Vector2(0f, 0.5f);
                ing1Rt.anchoredPosition = new Vector2(30f, 0);
                var ing1Img = ing1Go.AddComponent<Image>();
                ing1Img.sprite = SpriteFactory.CreateIngredientSprite(recipe.first, 32f);

                // Plus label
                var plusText = UIFactory.CreateLabel(card.transform, "Plus", "+", 18, TextAnchor.MiddleCenter);
                plusText.color = new Color(0.7f, 0.72f, 0.78f);
                plusText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                plusText.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                plusText.rectTransform.sizeDelta = new Vector2(20, 20);
                plusText.rectTransform.anchoredPosition = new Vector2(70f, 0);

                // 2. Second ingredient icon
                var ing2Go = new GameObject("Ing2", typeof(RectTransform));
                ing2Go.transform.SetParent(card.transform, false);
                var ing2Rt = ing2Go.GetComponent<RectTransform>();
                ing2Rt.sizeDelta = new Vector2(38, 38);
                ing2Rt.anchorMin = new Vector2(0f, 0.5f);
                ing2Rt.anchorMax = new Vector2(0f, 0.5f);
                ing2Rt.anchoredPosition = new Vector2(100f, 0);
                var ing2Img = ing2Go.AddComponent<Image>();
                ing2Img.sprite = SpriteFactory.CreateIngredientSprite(recipe.second, 32f);

                // Arrow label
                var arrowText = UIFactory.CreateLabel(card.transform, "Arrow", "→", 20, TextAnchor.MiddleCenter);
                arrowText.color = new Color(0.85f, 0.7f, 0.35f);
                arrowText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                arrowText.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                arrowText.rectTransform.sizeDelta = new Vector2(30, 20);
                arrowText.rectTransform.anchoredPosition = new Vector2(150f, 0);

                // Potion Color calculation
                var potionColor = recipe.result switch
                {
                    PotionType.FireFlask => new Color(1f, 0.35f, 0.15f),
                    PotionType.PoisonCloud => new Color(0.35f, 0.9f, 0.35f),
                    PotionType.IceDraught => new Color(0.2f, 0.8f, 1f),
                    PotionType.ShieldPotion => new Color(0.1f, 0.5f, 1f),
                    PotionType.Shockwave => new Color(0.8f, 0.3f, 0.9f),
                    _ => new Color(1f, 0.85f, 0.15f) // Speed
                };

                // Potion Flask icon
                var flaskGo = new GameObject("Flask", typeof(RectTransform));
                flaskGo.transform.SetParent(card.transform, false);
                var flaskRt = flaskGo.GetComponent<RectTransform>();
                flaskRt.sizeDelta = new Vector2(42, 42);
                flaskRt.anchorMin = new Vector2(0f, 0.5f);
                flaskRt.anchorMax = new Vector2(0f, 0.5f);
                flaskRt.anchoredPosition = new Vector2(205f, 0);
                var flaskImg = flaskGo.AddComponent<Image>();
                flaskImg.sprite = SpriteFactory.CreatePotionSprite(recipe.result, potionColor, 32f);
                flaskImg.color = isUnlocked ? Color.white : new Color(0.12f, 0.12f, 0.12f, 0.85f); // black silhouette if locked

                // Potion Name
                var def = FindDef(recipe.result);
                var displayName = isUnlocked ? (def != null ? def.displayName : recipe.result.ToString()) : "??? (Неизвестно)";
                var nameText = UIFactory.CreateLabel(card.transform, "Name", displayName, 17, TextAnchor.MiddleLeft);
                nameText.color = isUnlocked ? potionColor : new Color(0.5f, 0.52f, 0.56f);
                nameText.fontStyle = isUnlocked ? FontStyle.Bold : FontStyle.Italic;
                nameText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                nameText.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                nameText.rectTransform.sizeDelta = new Vector2(220, 30);
                nameText.rectTransform.anchoredPosition = new Vector2(360f, 0);

                // Level badge / status
                string lvlStr = isUnlocked ? "[ИЗУЧЕНО]" : "[БЛОК]";
                var levelText = UIFactory.CreateLabel(card.transform, "Level", lvlStr, 15, TextAnchor.MiddleRight);
                levelText.color = isUnlocked ? new Color(0.85f, 0.7f, 0.35f) : new Color(0.45f, 0.48f, 0.52f);
                levelText.rectTransform.anchorMin = new Vector2(1f, 0.5f);
                levelText.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                levelText.rectTransform.pivot = new Vector2(1f, 0.5f);
                levelText.rectTransform.sizeDelta = new Vector2(80, 20);
                levelText.rectTransform.anchoredPosition = new Vector2(-25f, 0);
            }
        }

        // ==========================================
        // RIGHT PANEL: LABORATORY TABLE BUILDER
        // ==========================================
        private static void SetTopAnchor(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = new Vector2(x, y);
        }

        private void BuildLaboratoryTable()
        {
            // Title
            var title = UIFactory.CreateLabel(rightPanel, "LabTitle", "АЛХИМИЧЕСКИЙ СТОЛ", 24, TextAnchor.UpperCenter);
            title.color = new Color(0.7f, 0.45f, 1f);
            title.fontStyle = FontStyle.Bold;
            SetTopAnchor(title.rectTransform, 0f, -25f, 600f, 35f);

            // Two circular slots (sockets) for Cauldron (y: -90)
            slot1Image = CreateCauldronSocket(rightPanel, "Slot1Socket", -90f, -90f, () => ClickSocket(1));
            slot2Image = CreateCauldronSocket(rightPanel, "Slot2Socket", 90f, -90f, () => ClickSocket(2));

            // Status label (y: -195)
            statusLabel = UIFactory.CreateLabel(rightPanel, "StatusLabel", "Добавьте ингредиенты для варки...", 17, TextAnchor.MiddleCenter);
            statusLabel.color = new Color(0.85f, 0.88f, 0.94f);
            SetTopAnchor(statusLabel.rectTransform, 0f, -195f, 600f, 30f);

            // Brew and Clear buttons (y: -255)
            var brewGo = new GameObject("BrewButton", typeof(RectTransform));
            brewGo.transform.SetParent(rightPanel, false);
            var brewRt = brewGo.GetComponent<RectTransform>();
            SetTopAnchor(brewRt, -100f, -255f, 160, 42);
            brewGo.AddComponent<Image>().color = new Color(0.18f, 0.45f, 0.18f);
            var brewBtn = brewGo.AddComponent<Button>();
            brewBtn.onClick.AddListener(Brew);
            UIFactory.AddBorder(brewGo, new Color(0.85f, 0.7f, 0.35f, 0.8f), 1.5f);
            brewGo.AddComponent<UIHoverScale>();
            var brewTxt = UIFactory.CreateLabel(brewGo.transform, "Text", "🧪 Сварить", 16, TextAnchor.MiddleCenter);
            brewTxt.rectTransform.anchorMin = Vector2.zero;
            brewTxt.rectTransform.anchorMax = Vector2.one;
            brewTxt.rectTransform.offsetMin = Vector2.zero;
            brewTxt.rectTransform.offsetMax = Vector2.zero;

            var clearGo = new GameObject("ClearButton", typeof(RectTransform));
            clearGo.transform.SetParent(rightPanel, false);
            var clearRt = clearGo.GetComponent<RectTransform>();
            SetTopAnchor(clearRt, 100f, -255f, 160, 42);
            clearGo.AddComponent<Image>().color = new Color(0.48f, 0.18f, 0.18f);
            var clearBtn = clearGo.AddComponent<Button>();
            clearBtn.onClick.AddListener(ClearSlots);
            UIFactory.AddBorder(clearGo, new Color(0.85f, 0.7f, 0.35f, 0.8f), 1.5f);
            clearGo.AddComponent<UIHoverScale>();
            var clearTxt = UIFactory.CreateLabel(clearGo.transform, "Text", "🧹 Очистить", 16, TextAnchor.MiddleCenter);
            clearTxt.rectTransform.anchorMin = Vector2.zero;
            clearTxt.rectTransform.anchorMax = Vector2.one;
            clearTxt.rectTransform.offsetMin = Vector2.zero;
            clearTxt.rectTransform.offsetMax = Vector2.zero;

            // Backpack Title (y: -335)
            var bpTitle = UIFactory.CreateLabel(rightPanel, "BackpackTitle", "РЮКЗАК ИНГРЕДИЕНТОВ", 19, TextAnchor.MiddleCenter);
            bpTitle.color = new Color(0.85f, 0.85f, 0.9f);
            bpTitle.fontStyle = FontStyle.Bold;
            SetTopAnchor(bpTitle.rectTransform, 0f, -335f, 600f, 25f);

            // Backpack buttons: Herb, Crystal, Essence (y: -380)
            CreateBackpackButton(rightPanel, "HerbSlot", IngredientType.Herb, -130f, -380f, out herbCountText);
            CreateBackpackButton(rightPanel, "CrystalSlot", IngredientType.Crystal, 0f, -380f, out crystalCountText);
            CreateBackpackButton(rightPanel, "EssenceSlot", IngredientType.Essence, 130f, -380f, out essenceCountText);

            // Skin selection title (y: -480)
            var skinsTitle = UIFactory.CreateLabel(rightPanel, "SkinsTitle", "ОБЛИК АЛХИМИКА", 18, TextAnchor.MiddleCenter);
            skinsTitle.color = new Color(0.85f, 0.85f, 0.9f);
            skinsTitle.fontStyle = FontStyle.Bold;
            SetTopAnchor(skinsTitle.rectTransform, 0f, -480f, 600f, 25f);

            // Skin buttons with Preview sprites (y: -525)
            CreateSkinSelectionButton(rightPanel, "Обычный", new Color(0.55f, 0.25f, 0.85f), -130f, -525f);
            CreateSkinSelectionButton(rightPanel, "Пиромант", new Color(0.9f, 0.2f, 0.1f), 0f, -525f);
            CreateSkinSelectionButton(rightPanel, "Криомант", new Color(0.1f, 0.8f, 0.9f), 130f, -525f);

            // Start Run Button (y: -625)
            var startGo = new GameObject("StartRunButton", typeof(RectTransform));
            startGo.transform.SetParent(rightPanel, false);
            var startRt = startGo.GetComponent<RectTransform>();
            SetTopAnchor(startRt, 0f, -625f, 250, 48);
            startGo.AddComponent<Image>().color = new Color(0.35f, 0.15f, 0.65f);
            var startBtn = startGo.AddComponent<Button>();
            startBtn.onClick.AddListener(() => GameManager.Instance?.StartRun());
            UIFactory.AddBorder(startGo, new Color(0.95f, 0.85f, 0.45f, 0.95f), 2f);
            startGo.AddComponent<UIHoverScale>();
            var startTxt = UIFactory.CreateLabel(startGo.transform, "Text", "⚔️ ОТПРАВИТЬСЯ В БОЙ", 17, TextAnchor.MiddleCenter);
            startTxt.fontStyle = FontStyle.Bold;
            startTxt.color = new Color(1f, 0.95f, 0.85f);
            startTxt.rectTransform.anchorMin = Vector2.zero;
            startTxt.rectTransform.anchorMax = Vector2.one;
            startTxt.rectTransform.offsetMin = Vector2.zero;
            startTxt.rectTransform.offsetMax = Vector2.zero;
        }

        private Image CreateCauldronSocket(Transform parent, string name, float x, float y, UnityEngine.Events.UnityAction onClickAction)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            SetTopAnchor(rt, x, y, 85, 85);

            // Socket Background circle
            var bgImg = go.AddComponent<Image>();
            bgImg.sprite = SpriteFactory.CreateCircle(new Color(0.04f, 0.05f, 0.08f, 0.8f), 32, 32f);
            UIFactory.AddBorder(go, new Color(0.85f, 0.7f, 0.35f, 0.6f), 2f);

            var button = go.AddComponent<Button>();
            button.onClick.AddListener(onClickAction);
            go.AddComponent<UIHoverScale>();

            // Foreground ingredient icon child
            var iconGo = new GameObject("Icon", typeof(RectTransform));
            iconGo.transform.SetParent(go.transform, false);
            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = Vector2.zero;
            iconRt.anchorMax = Vector2.one;
            iconRt.offsetMin = new Vector2(15, 15);
            iconRt.offsetMax = new Vector2(-15, -15);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.color = Color.clear; // default transparent

            return iconImg;
        }

        private void CreateBackpackButton(Transform parent, string name, IngredientType type, float x, float y, out Text countText)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            SetTopAnchor(rt, x, y, 100, 72);

            var img = go.AddComponent<Image>();
            img.color = new Color(0.05f, 0.06f, 0.09f, 0.95f);
            UIFactory.AddBorder(go, new Color(0.35f, 0.4f, 0.5f, 0.7f), 1.5f);

            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => AddToSlot(type));
            go.AddComponent<UIHoverScale>();

            // Icon child
            var iconGo = new GameObject("Icon", typeof(RectTransform));
            iconGo.transform.SetParent(go.transform, false);
            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.sizeDelta = new Vector2(36, 36);
            iconRt.anchoredPosition = new Vector2(0, 8f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = SpriteFactory.CreateIngredientSprite(type, 32f);

            // Count text child (bottom-right)
            var countGo = new GameObject("CountText", typeof(RectTransform));
            countGo.transform.SetParent(go.transform, false);
            var countRt = countGo.GetComponent<RectTransform>();
            countRt.anchorMin = new Vector2(0.5f, 0f);
            countRt.anchorMax = new Vector2(1f, 0.4f);
            countRt.offsetMin = Vector2.zero;
            countRt.offsetMax = Vector2.zero;
            countRt.anchoredPosition = new Vector2(0, 4f);

            countText = countGo.AddComponent<Text>();
            countText.font = UIFont.Legacy;
            countText.fontSize = 14;
            countText.alignment = TextAnchor.MiddleCenter;
            countText.color = Color.white;

            // Label text child (e.g. "Трава")
            string labelName = type switch
            {
                IngredientType.Herb => "Трава",
                IngredientType.Crystal => "Кристалл",
                _ => "Эссенция"
            };
            var label = UIFactory.CreateLabel(go.transform, "Label", labelName, 12, TextAnchor.LowerCenter);
            label.color = new Color(0.7f, 0.72f, 0.78f);
            label.rectTransform.anchorMin = new Vector2(0f, 0f);
            label.rectTransform.anchorMax = new Vector2(1f, 0f);
            label.rectTransform.pivot = new Vector2(0.5f, 0f);
            label.rectTransform.sizeDelta = new Vector2(0, 18);
            label.rectTransform.anchoredPosition = new Vector2(0, 2f);
        }

        private void CreateSkinSelectionButton(Transform parent, string label, Color skinColor, float x, float y)
        {
            var go = new GameObject($"Skin_{label}", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            SetTopAnchor(rt, x, y, 100, 72);

            var img = go.AddComponent<Image>();
            img.color = new Color(0.05f, 0.06f, 0.09f, 0.95f);
            UIFactory.AddBorder(go, new Color(0.85f, 0.7f, 0.35f, 0.5f), 1.5f);

            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => SetPlayerSkinColor(skinColor));
            go.AddComponent<UIHoverScale>();

            // Character preview sprite (scaled down inside slot)
            var prevGo = new GameObject("Preview", typeof(RectTransform));
            prevGo.transform.SetParent(go.transform, false);
            var prevRt = prevGo.GetComponent<RectTransform>();
            prevRt.sizeDelta = new Vector2(36, 36);
            prevRt.anchoredPosition = new Vector2(0, 8f);
            var prevImg = prevGo.AddComponent<Image>();
            prevImg.sprite = SpriteFactory.CreatePlayerSprite(skinColor, 32f);

            // Label child
            var lbl = UIFactory.CreateLabel(go.transform, "Label", label, 12, TextAnchor.LowerCenter);
            lbl.color = new Color(0.85f, 0.88f, 0.95f);
            lbl.rectTransform.anchorMin = new Vector2(0f, 0f);
            lbl.rectTransform.anchorMax = new Vector2(1f, 0f);
            lbl.rectTransform.pivot = new Vector2(0.5f, 0f);
            lbl.rectTransform.sizeDelta = new Vector2(0, 18);
            lbl.rectTransform.anchoredPosition = new Vector2(0, 2f);
        }

        // ==========================================
        // ACTION MECHANICS
        // ==========================================
        private void ClickSocket(int slotNum)
        {
            if (slotNum == 1 && slot1 != null)
            {
                inventory.AddIngredient(slot1.Value);
                slot1 = null;
                statusLabel.text = "Ингредиент удален из Слота 1.";
            }
            else if (slotNum == 2 && slot2 != null)
            {
                inventory.AddIngredient(slot2.Value);
                slot2 = null;
                statusLabel.text = "Ингредиент удален из Слота 2.";
            }
            RefreshSlots();
        }

        private void AddToSlot(IngredientType type)
        {
            if (!inventory.HasAny(type))
            {
                statusLabel.text = "Нет такого ингредиента в рюкзаке.";
                return;
            }

            if (slot1 == null)
            {
                if (inventory.TryConsume(type))
                {
                    slot1 = type;
                    statusLabel.text = $"Добавлен {FormatIngredientName(type)} в Слот 1.";
                }
            }
            else if (slot2 == null)
            {
                if (inventory.TryConsume(type))
                {
                    slot2 = type;
                    statusLabel.text = $"Добавлен {FormatIngredientName(type)} в Слот 2.";
                }
            }
            else
            {
                statusLabel.text = "Котёл уже заполнен! Нажмите сварить или очистите слоты.";
            }

            RefreshSlots();
        }

        private void AutoLoadRecipe(PotionRecipe recipe)
        {
            if (!registry.IsUnlocked(recipe.result))
            {
                statusLabel.text = "Сначала разблокируйте этот рецепт в бою!";
                return;
            }

            // Return slots back to inventory
            ClearSlotsSilent();

            // Check ingredients
            if (inventory.HasAny(recipe.first) && inventory.HasAny(recipe.second))
            {
                if (recipe.first == recipe.second && inventory.GetCount(recipe.first) < 2)
                {
                    statusLabel.text = $"Нужно {FormatIngredientName(recipe.first)} x2.";
                    return;
                }

                inventory.TryConsume(recipe.first);
                inventory.TryConsume(recipe.second);
                slot1 = recipe.first;
                slot2 = recipe.second;

                var name = FindDef(recipe.result)?.displayName ?? recipe.result.ToString();
                statusLabel.text = $"Загружены ингредиенты для: {name}.";
                RefreshSlots();
            }
            else
            {
                statusLabel.text = "Недостаточно ингредиентов для авто-загрузки.";
            }
        }

        private void ClearSlotsSilent()
        {
            if (slot1 != null) inventory.AddIngredient(slot1.Value);
            if (slot2 != null) inventory.AddIngredient(slot2.Value);
            slot1 = null;
            slot2 = null;
        }

        private void ClearSlots()
        {
            ClearSlotsSilent();
            statusLabel.text = "Котёл очищен.";
            RefreshSlots();
        }

        private void Brew()
        {
            if (slot1 == null || slot2 == null)
            {
                statusLabel.text = "Положите два ингредиента в котёл.";
                return;
            }

            if (registry.TryCraftFromSlots(slot1.Value, slot2.Value, database, out _, out var message))
            {
                slot1 = null;
                slot2 = null;
            }
            else
            {
                // return ingredients on fail
                if (slot1 != null) inventory.AddIngredient(slot1.Value);
                if (slot2 != null) inventory.AddIngredient(slot2.Value);
                slot1 = null;
                slot2 = null;
            }

            statusLabel.text = message;
            RefreshSlots();
            Refresh();
        }

        private string FormatIngredientName(IngredientType type) => type switch
        {
            IngredientType.Herb => "Трава",
            IngredientType.Crystal => "Кристалл",
            _ => "Эссенция"
        };

        private void RefreshSlots()
        {
            UpdateSocket(slot1Image, slot1);
            UpdateSocket(slot2Image, slot2);
        }

        private void UpdateSocket(Image img, IngredientType? type)
        {
            if (img == null) return;
            if (type == null)
            {
                img.sprite = null;
                img.color = Color.clear;
            }
            else
            {
                img.sprite = SpriteFactory.CreateIngredientSprite(type.Value, 32f);
                img.color = Color.white;
            }
        }

        private void Refresh()
        {
            if (inventory == null) return;

            // Update Backpack text badges
            if (herbCountText != null) herbCountText.text = $"x{inventory.GetCount(IngredientType.Herb)}";
            if (crystalCountText != null) crystalCountText.text = $"x{inventory.GetCount(IngredientType.Crystal)}";
            if (essenceCountText != null) essenceCountText.text = $"x{inventory.GetCount(IngredientType.Essence)}";

            // Re-render recipe book items to show locks/unlocks/levels
            RefreshRecipeCards();
            RefreshSlots();
        }

        private PotionUpgrade FindDef(PotionType type)
        {
            if (database == null) return null;
            foreach (var u in database.AllUpgrades)
            {
                if (u.type == type) return u;
            }
            return null;
        }

        private void SetPlayerSkinColor(Color color)
        {
            SelectedSkinColor = color;
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                var sr = playerObj.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = SpriteFactory.CreatePlayerSprite(color);
                }
            }
            statusLabel.text = "Облик алхимика успешно изменен.";
        }
    }
}
