using System;
using UnityEngine;

namespace Alchemist.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Hub;

        public event Action<GameState> OnStateChanged;
        public event Action OnRunStarted;
        public event Action OnReturnedToHub;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            ApplyTimeScale(State);
        }

        public bool IsPlaying => State == GameState.Playing;
        public bool IsHub => State == GameState.Hub;

        public void SetState(GameState newState)
        {
            if (State == newState)
                return;

            State = newState;
            ApplyTimeScale(newState);
            OnStateChanged?.Invoke(newState);
        }

        static void ApplyTimeScale(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                case GameState.Hub:
                    Time.timeScale = 1f;
                    break;
                case GameState.LevelUp:
                case GameState.GameOver:
                case GameState.Victory:
                    Time.timeScale = 0f;
                    break;
            }
        }

        public void ResumePlaying() => SetState(GameState.Playing);

        public void StartRun()
        {
            SetState(GameState.Playing);
            OnRunStarted?.Invoke();
        }

        public void ReturnToHub()
        {
            Time.timeScale = 1f;
            SetState(GameState.Hub);
            OnReturnedToHub?.Invoke();
        }

        public void RestartRun()
        {
            Time.timeScale = 1f;
            State = GameState.Hub;
            Resources.UnloadUnusedAssets();
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}
