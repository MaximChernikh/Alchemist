using Alchemist.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public class GameOverPanel : MonoBehaviour
    {
        GameObject panelRoot;
        Button restartButton;

        public void Initialize(GameObject root, Button restart)
        {
            panelRoot = root;
            restartButton = restart;
            restartButton.onClick.AddListener(() => GameManager.Instance?.RestartRun());
            panelRoot.SetActive(false);

            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += HandleStateChanged;
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        void HandleStateChanged(GameState state)
        {
            if (state == GameState.GameOver)
                panelRoot.SetActive(true);
        }
    }
}
