using Alchemist.Core;
using Alchemist.Pickups;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] GameObject enemyPrefab;
        [SerializeField] GameObject xpPickupPrefab;
        [SerializeField] GameObject ingredientPickupPrefab;
        [SerializeField] float spawnIntervalStart = 1.6f;
        [SerializeField] float spawnIntervalMin = 0.25f;
        [SerializeField] float rampDuration = 150f;

        Transform player;
        Camera mainCamera;
        KillCounter killCounter;
        float spawnTimer;
        float elapsed;
        bool active;

        public void Initialize(
            Transform playerTransform,
            GameObject enemyTemplate,
            GameObject xpTemplate,
            GameObject ingredientTemplate,
            KillCounter kills)
        {
            player = playerTransform;
            enemyPrefab = enemyTemplate;
            xpPickupPrefab = xpTemplate;
            ingredientPickupPrefab = ingredientTemplate;
            killCounter = kills;
            mainCamera = Camera.main;
        }

        public void SetActive(bool value) => active = value;

        public void ResetForNewRun()
        {
            elapsed = 0f;
            spawnTimer = 0.5f;
        }

        public void ClearAllEnemies()
        {
            var enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            foreach (var enemy in enemies)
                Destroy(enemy.gameObject);
        }

        void Update()
        {
            if (!active || GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            elapsed += Time.deltaTime;
            spawnTimer -= Time.deltaTime;

            if (spawnTimer <= 0f)
            {
                var burst = GetSpawnBurst();
                for (var i = 0; i < burst; i++)
                    SpawnEnemy();
                spawnTimer = GetCurrentInterval();
            }
        }

        int GetSpawnBurst()
        {
            if (elapsed >= 210f)
                return 3;
            if (elapsed >= 120f)
                return 2;
            return 1;
        }

        float GetCurrentInterval()
        {
            var t = Mathf.Clamp01(elapsed / rampDuration);
            return Mathf.Lerp(spawnIntervalStart, spawnIntervalMin, t * t);
        }

        void SpawnEnemy()
        {
            if (player == null || enemyPrefab == null)
                return;

            var spawnPos = GetSpawnPosition();
            var healthMult = 1f + elapsed / 90f;
            var kind = RollEnemyKind();

            var enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            enemy.SetActive(true);
            enemy.GetComponent<Enemy>()?.Initialize(this, kind, healthMult);
        }

        EnemyKind RollEnemyKind()
        {
            if (elapsed < 60f)
                return EnemyKind.Slime;

            var roll = Random.value;
            if (elapsed >= 210f && roll < 0.1f)
                return EnemyKind.Elite;
            if (elapsed >= 150f && roll < 0.18f)
                return EnemyKind.Brute;
            if (elapsed >= 60f && roll < 0.28f)
                return EnemyKind.Swarm;
            return EnemyKind.Slime;
        }

        Vector3 GetSpawnPosition()
        {
            var cam = mainCamera != null ? mainCamera : Camera.main;
            var orthoSize = cam != null ? cam.orthographicSize : 5f;
            var aspect = cam != null ? cam.aspect : 16f / 9f;
            var width = orthoSize * aspect;
            var height = orthoSize;
            var edgeOffset = 0.6f;

            var side = Random.Range(0, 4);
            var offset = Random.Range(-1f, 1f);
            var playerPos = player.position;

            return side switch
            {
                0 => new Vector3(playerPos.x + offset * width, playerPos.y + height + edgeOffset, 0f),
                1 => new Vector3(playerPos.x + offset * width, playerPos.y - height - edgeOffset, 0f),
                2 => new Vector3(playerPos.x - width - edgeOffset, playerPos.y + offset * height, 0f),
                _ => new Vector3(playerPos.x + width + edgeOffset, playerPos.y + offset * height, 0f)
            };
        }

        public void OnEnemyDied(Vector3 position, int xp, float ingredientChance, EnemyKind kind, int bonusDrops)
        {
            killCounter?.RegisterKill();

            if (xpPickupPrefab != null)
            {
                var xpGo = Instantiate(xpPickupPrefab, position, Quaternion.identity);
                xpGo.SetActive(true);
                xpGo.GetComponent<XPPickup>()?.SetValue(xp);
            }

            if (ingredientPickupPrefab == null)
                return;

            if (Random.value <= ingredientChance)
                DropIngredient(position, 0.3f);

            for (var i = 0; i < bonusDrops; i++)
                DropIngredient(position + (Vector3)(Random.insideUnitCircle * 0.4f), 0.15f * i);
        }

        void DropIngredient(Vector3 position, float scatter)
        {
            var type = (IngredientType)Random.Range(0, 3);
            var offset = (Vector3)(Random.insideUnitCircle * scatter);
            var ingGo = Instantiate(ingredientPickupPrefab, position + offset, Quaternion.identity);
            ingGo.SetActive(true);
            ingGo.GetComponent<IngredientPickup>()?.SetType(type);
        }
    }
}
