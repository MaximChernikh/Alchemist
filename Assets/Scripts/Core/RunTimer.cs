using System;
using UnityEngine;

namespace Alchemist.Core
{
    public class RunTimer : MonoBehaviour
    {
        [SerializeField] float durationSeconds = 300f;

        public float RemainingSeconds { get; private set; }
        public float ElapsedSeconds => durationSeconds - RemainingSeconds;

        public event Action OnVictory;

        void Awake()
        {
            RemainingSeconds = durationSeconds;
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            RemainingSeconds -= Time.deltaTime;

            if (RemainingSeconds <= 0f)
            {
                RemainingSeconds = 0f;
                GameManager.Instance?.SetState(GameState.Victory);
                OnVictory?.Invoke();
                enabled = false;
            }
        }

        public void ResetTimer()
        {
            RemainingSeconds = durationSeconds;
            enabled = true;
        }

        public static string FormatTime(float seconds)
        {
            var total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            var minutes = total / 60;
            var secs = total % 60;
            return $"{minutes:00}:{secs:00}";
        }
    }
}
