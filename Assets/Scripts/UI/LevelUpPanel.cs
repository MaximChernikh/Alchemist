using System;
using Alchemist.Core;
using Alchemist.Player;
using Alchemist.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public class LevelUpPanel : MonoBehaviour
    {
        GameObject panelRoot;
        Button[] choiceButtons = new Button[3];
        Text[] titleLabels = new Text[3];
        Text[] descLabels = new Text[3];
        Text[] flavorLabels = new Text[3];
        Text[] statLabels = new Text[3];
        Image[] accentBars = new Image[3];

        UpgradePool upgradePool;
        PlayerBuild build;
        PlayerController playerController;
        PlayerXP playerXp;
        System.Collections.Generic.List<PotionUpgrade> currentChoices = new();
        bool skipNextShow = false;

        public void Initialize(
            GameObject root,
            Button[] buttons,
            Text[] titles,
            Text[] descriptions,
            Text[] flavors,
            Text[] stats,
            Image[] accents,
            UpgradePool pool,
            PlayerBuild playerBuild,
            PlayerController controller,
            PlayerXP xp)
        {
            panelRoot = root;
            choiceButtons = buttons;
            titleLabels = titles;
            descLabels = descriptions;
            flavorLabels = flavors;
            statLabels = stats;
            accentBars = accents;
            upgradePool = pool;
            build = playerBuild;
            playerController = controller;
            playerXp = xp;

            for (var i = 0; i < choiceButtons.Length; i++)
            {
                var index = i;
                choiceButtons[i].onClick.AddListener(() => SelectChoice(index));
            }

            panelRoot.SetActive(false);
        }

        public void Show()
        {
            if (skipNextShow)
            {
                skipNextShow = false;
                return;
            }

            currentChoices = upgradePool.RollChoices();
            if (currentChoices.Count == 0)
            {
                // Все зелья полностью прокачаны, нечего показывать
                panelRoot.SetActive(false);
                GameManager.Instance?.ResumePlaying();
                skipNextShow = true;
                playerXp?.CheckPendingLevelUp();
                return;
            }

            panelRoot.SetActive(true);

            for (var i = 0; i < choiceButtons.Length; i++)
            {
                var hasChoice = i < currentChoices.Count;
                choiceButtons[i].gameObject.SetActive(hasChoice);

                if (!hasChoice)
                    continue;

                var upgrade = currentChoices[i];
                var nextLevel = build.GetLevel(upgrade.type) + 1;
                var color = PotionVisuals.GetColor(upgrade.type);
                var tag = PotionVisuals.GetTag(upgrade.type);

                titleLabels[i].text = $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>[{tag}]</color>  {upgrade.displayName}  —  ур. {nextLevel}/{upgrade.maxLevel}";
                descLabels[i].text = upgrade.description;
                statLabels[i].text = upgrade.GetStatPreview(nextLevel);
                flavorLabels[i].text = upgrade.flavorText;

                if (accentBars[i] != null)
                    accentBars[i].color = color;
            }
        }

        void SelectChoice(int index)
        {
            if (index < 0 || index >= currentChoices.Count)
                return;

            var upgrade = currentChoices[index];
            if (upgrade != null && upgrade.type == PotionType.HealSip && upgrade.maxLevel == 1 && upgrade.baseDamage <= 1f)
            {
                var health = FindObjectOfType<Alchemist.Player.PlayerHealth>();
                if (health != null)
                    health.Heal(1f);
            }
            else
            {
                build.ApplyUpgrade(upgrade);
                playerController.SetSpeedMultiplier(build.SpeedMultiplier);
            }

            panelRoot.SetActive(false);
            GameManager.Instance?.ResumePlaying();
            playerXp?.CheckPendingLevelUp();
        }
    }
}
