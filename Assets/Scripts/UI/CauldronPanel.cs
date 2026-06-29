using Alchemist.Core;
using Alchemist.Crafting;
using Alchemist.Player;
using Alchemist.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public class CauldronPanel : MonoBehaviour
    {
        GameObject panelRoot;
        GameObject hudRoot;
        Text inventoryLabel;
        Text slot1Label;
        Text slot2Label;
        Text statusLabel;
        Text recipesLabel;
        Button brewButton;
        Button clearButton;
        Button startRunButton;

        PlayerInventory inventory;
        CraftedPotionsRegistry registry;
        PotionUpgradeDatabase database;

        IngredientType? slot1;
        IngredientType? slot2;

        public void Initialize(
            GameObject root,
            GameObject hud,
            Text invLabel,
            Text s1,
            Text s2,
            Text status,
            Text recipes,
            Button brew,
            Button clear,
            Button startRun,
            PlayerInventory inv,
            CraftedPotionsRegistry reg,
            PotionUpgradeDatabase db)
        {
            panelRoot = root;
            hudRoot = hud;
            inventoryLabel = invLabel;
            slot1Label = s1;
            slot2Label = s2;
            statusLabel = status;
            recipesLabel = recipes;
            brewButton = brew;
            clearButton = clear;
            startRunButton = startRun;
            inventory = inv;
            registry = reg;
            database = db;

            brewButton.onClick.AddListener(Brew);
            clearButton.onClick.AddListener(ClearSlots);
            startRunButton.onClick.AddListener(() => GameManager.Instance?.StartRun());

            CreateIngredientButtons(root.transform);

            if (inventory != null)
                inventory.OnIngredientsChanged += Refresh;

            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += HandleState;

            Refresh();
            HandleState(GameManager.Instance != null ? GameManager.Instance.State : GameState.Hub);
        }

        void OnDestroy()
        {
            if (inventory != null)
                inventory.OnIngredientsChanged -= Refresh;
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleState;
        }

        void HandleState(GameState state)
        {
            var inHub = state == GameState.Hub;
            panelRoot.SetActive(inHub);
            if (hudRoot != null)
                hudRoot.SetActive(state == GameState.Playing || state == GameState.LevelUp);
        }

        void CreateIngredientButtons(Transform parent)
        {
            var row = new GameObject("IngredientButtons", typeof(RectTransform));
            row.transform.SetParent(parent.transform, false);
            var rt = row.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.05f, 0.52f);
            rt.anchorMax = new Vector2(0.95f, 0.58f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            CreateAddButton(row.transform, "Трава", IngredientType.Herb, new Color(0.2f, 0.7f, 0.3f), -220);
            CreateAddButton(row.transform, "Кристалл", IngredientType.Crystal, new Color(0.3f, 0.55f, 1f), 0);
            CreateAddButton(row.transform, "Эссенция", IngredientType.Essence, new Color(1f, 0.55f, 0.15f), 220);
        }

        void CreateAddButton(Transform parent, string label, IngredientType type, Color color, float x)
        {
            var go = new GameObject(label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 44);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x, 0);

            go.AddComponent<Image>().color = color * 0.85f;
            var btn = go.AddComponent<Button>();
            var captured = type;
            btn.onClick.AddListener(() => AddToSlot(captured));

            var txt = UIFactory.CreateLabel(go.transform, "Text", $"+ {label}", 18, TextAnchor.MiddleCenter);
            txt.rectTransform.anchorMin = Vector2.zero;
            txt.rectTransform.anchorMax = Vector2.one;
            txt.rectTransform.offsetMin = Vector2.zero;
            txt.rectTransform.offsetMax = Vector2.zero;
        }

        void AddToSlot(IngredientType type)
        {
            if (!inventory.HasAny(type))
            {
                statusLabel.text = "Нет такого ингредиента в сумке.";
                return;
            }

            if (slot1 == null)
            {
                if (!inventory.TryConsume(type))
                    return;
                slot1 = type;
            }
            else if (slot2 == null)
            {
                if (!inventory.TryConsume(type))
                    return;
                slot2 = type;
            }
            else
            {
                statusLabel.text = "Котёл полон — очистите слоты.";
                return;
            }

            statusLabel.text = "Ингредиент добавлен в котёл.";
            RefreshSlots();
        }

        void ClearSlots()
        {
            if (slot1 != null)
                inventory.AddIngredient(slot1.Value);
            if (slot2 != null)
                inventory.AddIngredient(slot2.Value);

            slot1 = null;
            slot2 = null;
            statusLabel.text = "Слоты очищены.";
            RefreshSlots();
        }

        void Brew()
        {
            if (slot1 == null || slot2 == null)
            {
                statusLabel.text = "Добавьте два ингредиента в котёл.";
                return;
            }

            if (registry.TryCraftFromSlots(slot1.Value, slot2.Value, database, out _, out var message))
            {
                slot1 = null;
                slot2 = null;
            }
            else if (slot1 != null && slot2 != null)
            {
                inventory.AddIngredient(slot1.Value);
                inventory.AddIngredient(slot2.Value);
                slot1 = null;
                slot2 = null;
            }

            statusLabel.text = message;
            RefreshSlots();
            Refresh();
        }

        void RefreshSlots()
        {
            slot1Label.text = $"Слот 1: {FormatIngredient(slot1)}";
            slot2Label.text = $"Слот 2: {FormatIngredient(slot2)}";
        }

        static string FormatIngredient(IngredientType? type) => type switch
        {
            IngredientType.Herb => "Трава",
            IngredientType.Crystal => "Кристалл",
            IngredientType.Essence => "Эссенция",
            _ => "—"
        };

        void Refresh()
        {
            if (inventory == null)
                return;

            inventoryLabel.text =
                $"Сумка:  Трава {inventory.GetCount(IngredientType.Herb)}  |  " +
                $"Кристалл {inventory.GetCount(IngredientType.Crystal)}  |  " +
                $"Эссенция {inventory.GetCount(IngredientType.Essence)}";

            if (recipesLabel != null)
            {
                var lines = "Рецепты (порядок важен!):\n";
                foreach (var recipe in RecipeBook.All)
                {
                    var def = FindDef(recipe.result);
                    var name = def != null ? def.displayName : recipe.result.ToString();
                    var known = registry != null && registry.IsUnlocked(recipe.result) ? "[+]" : "[ ]";
                    lines += $"{known} {recipe.hint} → {name}\n";
                }

                recipesLabel.text = lines;
            }

            RefreshSlots();
        }

        PotionUpgrade FindDef(PotionType type)
        {
            if (database == null)
                return null;

            foreach (var u in database.AllUpgrades)
            {
                if (u.type == type)
                    return u;
            }

            return null;
        }
    }
}
