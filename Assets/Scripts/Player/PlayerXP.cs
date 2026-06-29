using System;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Player
{
    public class PlayerXP : MonoBehaviour
    {
        [SerializeField] int baseXpToLevel = 10;
        [SerializeField] int xpGrowthPerLevel = 5;

        int currentXp;
        int level = 1;
        int xpToNextLevel;

        public int Level => level;
        public int CurrentXp => currentXp;
        public int XpToNextLevel => xpToNextLevel;
        public float XpPercent => xpToNextLevel > 0 ? (float)currentXp / xpToNextLevel : 0f;

        public event Action<int> OnLevelUp;
        public event Action<int, int, int> OnXpChanged;

        void Awake()
        {
            RecalculateThreshold();
        }

        void RecalculateThreshold()
        {
            xpToNextLevel = baseXpToLevel + (level - 1) * xpGrowthPerLevel;
        }

        public void AddXp(int amount)
        {
            if (amount <= 0)
                return;

            currentXp += amount;
            OnXpChanged?.Invoke(currentXp, xpToNextLevel, level);

            TryLevelUp();
        }

        public void CheckPendingLevelUp()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPlaying)
                TryLevelUp();
        }

        void TryLevelUp()
        {
            if (currentXp < xpToNextLevel)
                return;

            currentXp -= xpToNextLevel;
            level++;
            RecalculateThreshold();
            OnLevelUp?.Invoke(level);
            GameManager.Instance?.SetState(GameState.LevelUp);
            OnXpChanged?.Invoke(currentXp, xpToNextLevel, level);
        }

        public void ResetForHub()
        {
            currentXp = 0;
            level = 1;
            RecalculateThreshold();
            OnXpChanged?.Invoke(currentXp, xpToNextLevel, level);
        }
    }
}
