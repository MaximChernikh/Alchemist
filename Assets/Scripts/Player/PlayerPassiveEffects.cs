using Alchemist.Core;
using Alchemist.Player;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Player
{
    public class PlayerPassiveEffects : MonoBehaviour
    {
        PlayerHealth health;
        PlayerController controller;
        PlayerBuild build;

        public void Initialize(PlayerHealth h, PlayerController c, PlayerBuild b)
        {
            health = h;
            controller = c;
            build = b;
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (build == null || health == null || controller == null)
                return;

            if (build.RegenPerSecond > 0f)
                health.SetRegen(build.RegenPerSecond);

            controller.SetSpeedMultiplier(build.SpeedMultiplier);
        }
    }
}
