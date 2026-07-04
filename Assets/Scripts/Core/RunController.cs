using Alchemist.Combat;
using Alchemist.Core;
using Alchemist.Enemies;
using Alchemist.Pickups;
using Alchemist.Player;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Core
{
    public class RunController : MonoBehaviour
    {
        EnemySpawner spawner;
        MapIngredientSpawner mapIngredients;
        Transform player;
        PlayerHealth health;
        PlayerXP xp;
        PlayerBuild build;
        PlayerController controller;
        PotionUpgradeDatabase database;
        HubPortal portal;
        RunTimer runTimer;
        WaveDirector waveDirector;
        KillCounter killCounter;

        public void Initialize(
            EnemySpawner enemySpawner,
            MapIngredientSpawner ingredientSpawner,
            Transform playerTransform,
            PlayerHealth playerHealth,
            PlayerXP playerXp,
            PlayerBuild playerBuild,
            PlayerController playerController,
            PotionUpgradeDatabase upgradeDatabase,
            HubPortal hubPortal,
            RunTimer timer,
            WaveDirector waves,
            KillCounter kills)
        {
            spawner = enemySpawner;
            mapIngredients = ingredientSpawner;
            player = playerTransform;
            health = playerHealth;
            xp = playerXp;
            build = playerBuild;
            controller = playerController;
            database = upgradeDatabase;
            portal = hubPortal;
            runTimer = timer;
            waveDirector = waves;
            killCounter = kills;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnRunStarted += BeginRun;
                GameManager.Instance.OnReturnedToHub += EnterHub;
            }

            spawner?.SetActive(false);
            mapIngredients?.SetActive(false);
            portal?.SetVisible(true);
        }

        void OnDestroy()
        {
            if (GameManager.Instance == null)
                return;

            GameManager.Instance.OnRunStarted -= BeginRun;
            GameManager.Instance.OnReturnedToHub -= EnterHub;
        }

        void BeginRun()
        {
            runTimer?.ResetTimer();
            waveDirector?.ResetForNewRun();
            killCounter?.Reset();

            spawner?.SetActive(true);
            spawner?.ResetForNewRun();
            mapIngredients?.SetActive(true);
            mapIngredients?.PopulateArena();
            portal?.SetVisible(false);
            health?.ResetHealth();

            var fire = FindUpgrade(database, PotionType.FireFlask);
            build?.ResetForRun(fire);
            controller?.SetSpeedMultiplier(build != null ? build.SpeedMultiplier : 1f);
        }

        void EnterHub()
        {
            spawner?.SetActive(false);
            spawner?.ClearAllEnemies();
            mapIngredients?.SetActive(false);
            mapIngredients?.ClearPickups();
            mapIngredients?.PopulateHub(10, 12f);
            portal?.SetVisible(true);

            foreach (var obj in FindObjectsByType<XPPickup>(FindObjectsInactive.Exclude))
                Destroy(obj.gameObject);
            foreach (var obj in FindObjectsByType<Projectile>(FindObjectsInactive.Exclude))
                Destroy(obj.gameObject);
            foreach (var obj in FindObjectsByType<PoisonCloudVfx>(FindObjectsInactive.Exclude))
                Destroy(obj.gameObject);

            if (player != null)
                player.position = Vector3.zero;

            health?.ResetHealth();
            xp?.ResetForHub();
        }

        static PotionUpgrade FindUpgrade(PotionUpgradeDatabase db, PotionType type)
        {
            if (db == null)
                return null;

            foreach (var upgrade in db.AllUpgrades)
            {
                if (upgrade.type == type)
                    return upgrade;
            }

            return null;
        }
    }
}
