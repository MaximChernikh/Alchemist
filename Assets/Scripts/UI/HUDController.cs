using Alchemist.Core;
using Alchemist.Player;
using Alchemist.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public class HUDController : MonoBehaviour
    {
        Image[] healthCells;
        Slider xpBar;
        Text levelText;
        Text timerText;
        Text herbText;
        Text crystalText;
        Text essenceText;
        Text killText;
        Text waveText;
        Text capacityText;
        Text shieldTextLabel;
        Image[] borderImages;

        struct BuildSlotUI
        {
            public Image diamondBg;
            public Image potionIcon;
            public Text levelText;
        }
        BuildSlotUI[] buildSlots;

        PlayerHealth health;
        PlayerXP xp;
        PlayerInventory inventory;
        RunTimer timer;
        PlayerBuild build;
        KillCounter kills;
        WaveDirector waves;
        float waveHighlightTimer;

        public void Bind(
            PlayerHealth playerHealth,
            PlayerXP playerXp,
            PlayerInventory playerInventory,
            RunTimer runTimer,
            PlayerBuild playerBuild,
            KillCounter killCounter,
            WaveDirector waveDirector,
            GameObject healthBarRoot,
            Slider xpSlider,
            Text levelLabel,
            Text timerLabel,
            Text herbLabel,
            Text crystalLabel,
            Text essenceLabel,
            GameObject buildSlotsRoot,
            Text killLabel,
            Text waveLabel,
            Text capacityLabel = null)
        {
            health = playerHealth;
            xp = playerXp;
            inventory = playerInventory;
            timer = runTimer;
            build = playerBuild;
            kills = killCounter;
            waves = waveDirector;
            
            if (healthBarRoot != null)
            {
                var list = new System.Collections.Generic.List<Image>();
                for (int i = 0; i < healthBarRoot.transform.childCount; i++)
                {
                    var child = healthBarRoot.transform.GetChild(i);
                    var img = child.GetComponent<Image>();
                    if (img != null && child.name.StartsWith("Seg_"))
                        list.Add(img);
                }
                healthCells = list.ToArray();
            }
            else
            {
                healthCells = new Image[0];
            }

            if (healthBarRoot != null)
            {
                var borderList = new System.Collections.Generic.List<Image>();
                foreach (Transform child in healthBarRoot.transform)
                {
                    if (child.name.StartsWith("Border_"))
                    {
                        var img = child.GetComponent<Image>();
                        if (img != null) borderList.Add(img);
                    }
                }
                borderImages = borderList.ToArray();
            }
            else
            {
                borderImages = new Image[0];
            }
            
            xpBar = xpSlider;
            levelText = levelLabel;
            timerText = timerLabel;
            herbText = herbLabel;
            crystalText = crystalLabel;
            essenceText = essenceLabel;
            killText = killLabel;
            waveText = waveLabel;
            capacityText = capacityLabel;

            if (buildSlotsRoot != null)
            {
                var slotsList = new System.Collections.Generic.List<BuildSlotUI>();
                for (int i = 0; i < buildSlotsRoot.transform.childCount; i++)
                {
                    var child = buildSlotsRoot.transform.GetChild(i);
                    var slot = new BuildSlotUI();
                    slot.diamondBg = child.GetComponent<Image>();
                    
                    var iconTrans = child.Find("Icon");
                    if (iconTrans != null)
                        slot.potionIcon = iconTrans.GetComponent<Image>();
                        
                    var txtTrans = child.Find("LevelText");
                    if (txtTrans != null)
                        slot.levelText = txtTrans.GetComponent<Text>();
                        
                    slotsList.Add(slot);
                }
                buildSlots = slotsList.ToArray();
            }
            else
            {
                buildSlots = new BuildSlotUI[0];
            }

            health.OnHealthChanged += UpdateHealth;
            xp.OnXpChanged += UpdateXp;
            inventory.OnIngredientsChanged += UpdateIngredients;

            if (kills != null)
                kills.OnKillCountChanged += UpdateKills;
            if (waves != null)
                waves.OnWaveChanged += UpdateWave;
            if (build != null)
                build.OnBuildChanged += UpdateBuild;

            UpdateHealth(health.CurrentHealth, health.MaxHealth);
            UpdateXp(xp.CurrentXp, xp.XpToNextLevel, xp.Level);
            UpdateIngredients();
            UpdateBuild();
            UpdateKills(kills != null ? kills.Count : 0);
            UpdateWave(waves != null ? waves.CurrentWave : 1, waves != null ? waves.WaveTitle : "");

            if (healthBarRoot != null)
            {
                var shieldGo = new GameObject("ShieldTextLabel", typeof(RectTransform));
                shieldGo.transform.SetParent(healthBarRoot.transform, false);
                var rt = shieldGo.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(1.02f, 0f);
                rt.anchorMax = new Vector2(1.5f, 1.0f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                shieldTextLabel = shieldGo.AddComponent<Text>();
                shieldTextLabel.font = levelText != null ? levelText.font : UIFont.Legacy;
                shieldTextLabel.fontSize = 14;
                shieldTextLabel.fontStyle = FontStyle.Bold;
                shieldTextLabel.alignment = TextAnchor.MiddleLeft;
                shieldTextLabel.color = new Color(0.2f, 0.75f, 1f);
            }
        }

        void Update()
        {
            if (timer != null && timerText != null)
                timerText.text = RunTimer.FormatTime(timer.RemainingSeconds);

            if (waveText != null && waveHighlightTimer > 0f)
            {
                waveHighlightTimer -= Time.deltaTime;
                var t = waveHighlightTimer / 2.5f;
                waveText.color = Color.Lerp(new Color(1f, 0.9f, 0.45f), Color.white, 1f - t);
            }
        }

        void OnDestroy()
        {
            if (health != null) health.OnHealthChanged -= UpdateHealth;
            if (xp != null) xp.OnXpChanged -= UpdateXp;
            if (inventory != null) inventory.OnIngredientsChanged -= UpdateIngredients;
            if (kills != null) kills.OnKillCountChanged -= UpdateKills;
            if (waves != null) waves.OnWaveChanged -= UpdateWave;
            if (build != null) build.OnBuildChanged -= UpdateBuild;
        }

        void UpdateHealth(float current, float max)
        {
            if (healthCells == null || healthCells.Length == 0)
                return;

            int totalSegments = healthCells.Length;
            float hpPerSegment = max / totalSegments;
            
            float currentHp = current;
            float currentShield = health != null ? health.Shield : 0f;

            for (int i = 0; i < totalSegments; i++)
            {
                float segmentStartHp = i * hpPerSegment;
                float segmentEndHp = (i + 1) * hpPerSegment;
                var img = healthCells[i];

                if (currentHp >= segmentEndHp)
                {
                    img.color = new Color(0.85f, 0.2f, 0.25f);
                }
                else if (currentHp > segmentStartHp)
                {
                    img.color = new Color(0.85f, 0.2f, 0.25f);
                }
                else if (currentHp + currentShield >= segmentEndHp)
                {
                    img.color = new Color(0.2f, 0.75f, 1f);
                }
                else if (currentHp + currentShield > segmentStartHp)
                {
                    img.color = new Color(0.2f, 0.75f, 1f);
                }
                else
                {
                    img.color = new Color(0.1f, 0.12f, 0.15f, 0.9f);
                }
            }

            if (borderImages != null)
            {
                Color borderCol = currentShield > 0f ? new Color(0.2f, 0.75f, 1f, 0.9f) : new Color(0.25f, 0.32f, 0.45f, 0.7f);
                foreach (var img in borderImages)
                {
                    if (img != null) img.color = borderCol;
                }
            }

            if (shieldTextLabel != null)
            {
                shieldTextLabel.text = currentShield > 0f ? $"ЩИТ: +{Mathf.CeilToInt(currentShield)}" : "";
            }
        }

        void UpdateXp(int current, int toNext, int level)
        {
            if (xpBar != null)
            {
                xpBar.maxValue = toNext;
                xpBar.value = current;
            }

            if (levelText != null)
                levelText.text = $"🌟 Уровень {level}";

            UpdateBuild();
            UpdateIngredients();
        }

        void UpdateIngredients()
        {
            if (inventory == null)
                return;

            if (herbText != null) herbText.text = inventory.GetCount(IngredientType.Herb).ToString();
            if (crystalText != null) crystalText.text = inventory.GetCount(IngredientType.Crystal).ToString();
            if (essenceText != null) essenceText.text = inventory.GetCount(IngredientType.Essence).ToString();

            if (capacityText != null)
            {
                int total = 0;
                for (int i = 0; i < 3; i++)
                    total += inventory.GetCount((IngredientType)i);
                capacityText.text = $"СУМКА: {total}/{inventory.MaxCapacity}";
            }
        }

        void UpdateBuild()
        {
            if (build == null || buildSlots == null)
                return;

            var active = build.GetActivePotions();
            int index = 0;

            foreach (var type in active)
            {
                if (index >= buildSlots.Length)
                    break;

                var slot = buildSlots[index];
                var level = build.GetLevel(type);
                var color = PotionVisuals.GetColor(type);

                slot.diamondBg.sprite = Alchemist.Utils.SpriteFactory.CreateDiamondSprite(Color.white, new Color(color.r, color.g, color.b, 0.45f));
                slot.diamondBg.color = Color.white;

                if (slot.potionIcon != null)
                {
                    slot.potionIcon.gameObject.SetActive(true);
                    slot.potionIcon.sprite = Alchemist.Utils.SpriteFactory.CreatePotionSprite(type, color);
                }

                if (slot.levelText != null)
                {
                    slot.levelText.text = level.ToString();
                    slot.levelText.color = Color.white;
                }

                index++;
            }

            // Clear remaining slots
            for (int i = index; i < buildSlots.Length; i++)
            {
                var slot = buildSlots[i];
                slot.diamondBg.sprite = Alchemist.Utils.SpriteFactory.CreateDiamondSprite(new Color(0.25f, 0.32f, 0.45f, 0.4f), new Color(0f, 0f, 0f, 0.25f));
                
                if (slot.potionIcon != null)
                    slot.potionIcon.gameObject.SetActive(false);

                if (slot.levelText != null)
                    slot.levelText.text = "";
            }
        }

        void UpdateKills(int count)
        {
            if (killText != null)
                killText.text = $"УБИЙСТВ: {count}";
        }

        void UpdateWave(int wave, string title)
        {
            if (waveText != null)
                waveText.text = $"Волна {wave}: {title}";

            waveHighlightTimer = 2.5f;
        }
    }
}
