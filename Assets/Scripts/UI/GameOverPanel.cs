using Alchemist.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.UI
{
    public class GameOverPanel : MonoBehaviour
    {
        GameObject panelRoot;
        Button restartButton;
        Button hubButton;

        public void Initialize(GameObject root, Button restart, Button hub)
        {
            panelRoot = root;
            restartButton = restart;
            hubButton = hub;
            restartButton.onClick.AddListener(() => GameManager.Instance?.RestartRun());
            hubButton.onClick.AddListener(() =>
            {
                panelRoot.SetActive(false);
                GameManager.Instance?.ReturnToHub();
            });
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
