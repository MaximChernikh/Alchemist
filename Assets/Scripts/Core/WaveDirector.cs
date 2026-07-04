using System;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Core
{
    public class WaveDirector : MonoBehaviour
    {
        [SerializeField] float waveDuration = 60f;

        public int CurrentWave { get; private set; } = 1;
        public string WaveTitle { get; private set; } = "Пробуждение";

        public event Action<int, string> OnWaveChanged;

        float waveTimer;

        static readonly string[] WaveTitles =
        {
            "Пробуждение",
            "Настой кипит",
            "Яд в воздухе",
            "Котёл переполнен",
            "Охота на алхимика",
            "Идеальная формула"
        };

        public void ResetForNewRun()
        {
            CurrentWave = 1;
            WaveTitle = WaveTitles[0];
            waveTimer = 0f;
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            waveTimer += Time.deltaTime;
            if (waveTimer < waveDuration)
                return;

            waveTimer = 0f;
            CurrentWave++;
            WaveTitle = WaveTitles[Mathf.Min(CurrentWave - 1, WaveTitles.Length - 1)];
            OnWaveChanged?.Invoke(CurrentWave, WaveTitle);
        }
    }
}
