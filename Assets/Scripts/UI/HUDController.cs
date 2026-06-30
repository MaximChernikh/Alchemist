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
        Text buildText;
        Text killText;
        Text waveText;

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
            GameObject healthCellsRoot,
            Slider xpSlider,
            Text levelLabel,
            Text timerLabel,
            Text herbLabel,
            Text crystalLabel,
            Text essenceLabel,
            Text buildLabel,
            Text killLabel,
            Text waveLabel)
        {
            health = playerHealth;
            xp = playerXp;
            inventory = playerInventory;
            timer = runTimer;
            build = playerBuild;
            kills = killCounter;
            waves = waveDirector;
            
            // Получаем только Image компоненты из дочерних объектов (Cell_0, Cell_1, ...)
            if (healthCellsRoot != null)
            {
                var cellImages = new System.Collections.Generic.List<Image>();
                for (var i = 0; i < healthCellsRoot.transform.childCount; i++)
                {
                    var child = healthCellsRoot.transform.GetChild(i);
                    var img = child.GetComponent<Image>();
                    if (img != null && child.name.StartsWith("Cell_"))
                        cellImages.Add(img);
                }
                healthCells = cellImages.ToArray();
            }
            else
            {
                healthCells = new Image[0];
            }
            
            xpBar = xpSlider;
            levelText = levelLabel;
            timerText = timerLabel;
            herbText = herbLabel;
            crystalText = crystalLabel;
            essenceText = essenceLabel;
            buildText = buildLabel;
            killText = killLabel;
            waveText = waveLabel;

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
            // Обновляем видимость ячеек. При дробном здоровье показываем потерю сразу.
            var filledCells = current > 0f ? Mathf.Max(1, Mathf.FloorToInt(current)) : 0;
            filledCells = Mathf.Clamp(filledCells, 0, healthCells.Length);
            for (var i = 0; i < healthCells.Length; i++)
            {
                healthCells[i].enabled = i < filledCells;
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
                levelText.text = $"Уровень {level}";

            UpdateBuild();
        }

        void UpdateIngredients()
        {
            if (inventory == null)
                return;

            if (herbText != null) herbText.text = $"Трава: {inventory.GetCount(IngredientType.Herb)}";
            if (crystalText != null) crystalText.text = $"Кристалл: {inventory.GetCount(IngredientType.Crystal)}";
            if (essenceText != null) essenceText.text = $"Эссенция: {inventory.GetCount(IngredientType.Essence)}";
        }

        void UpdateBuild()
        {
            if (build == null || buildText == null)
                return;

            var summary = "Билд: ";
            var any = false;
            foreach (var type in build.GetActivePotions())
            {
                var level = build.GetLevel(type);
                var def = build.GetDefinition(type);
                var name = def != null ? def.displayName : type.ToString();
                summary += any ? $", {name} {level}" : $"{name} {level}";
                any = true;
            }

            buildText.text = any ? summary : "Билд: Огненный флакон 1";
        }

        void UpdateKills(int count)
        {
            if (killText != null)
                killText.text = $"Убийств: {count}";
        }

        void UpdateWave(int wave, string title)
        {
            if (waveText != null)
                waveText.text = $"Волна {wave}: {title}";

            waveHighlightTimer = 2.5f;
        }
    }
}
