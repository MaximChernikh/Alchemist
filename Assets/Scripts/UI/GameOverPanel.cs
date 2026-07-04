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
        GameManager gameManager;

        public void Initialize(GameObject root, Button restart, Button hub, GameManager gameManager)
        {
            panelRoot = root;
            restartButton = restart;
            hubButton = hub;
            this.gameManager = gameManager;

            restartButton.onClick.AddListener(() =>
            {
                panelRoot.SetActive(false);
                gameManager?.RestartRun();
            });

            hubButton.onClick.AddListener(() =>
            {
                panelRoot.SetActive(false);
                gameManager?.ReturnToHub();
            });
            panelRoot.SetActive(false);

            if (this.gameManager != null)
            {
                this.gameManager.OnStateChanged += HandleStateChanged;
                HandleStateChanged(this.gameManager.State);
            }
        }

        void OnDestroy()
        {
            if (gameManager != null)
                gameManager.OnStateChanged -= HandleStateChanged;
        }

        void HandleStateChanged(GameState state)
        {
            panelRoot.SetActive(state == GameState.GameOver);
        }
    }
}
