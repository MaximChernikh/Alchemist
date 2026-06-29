using Alchemist.Core;
using Alchemist.Pickups;
using UnityEngine;

namespace Alchemist.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] GameObject enemyPrefab;
        [SerializeField] GameObject xpPickupPrefab;
        [SerializeField] GameObject ingredientPickupPrefab;
        [SerializeField] float spawnIntervalStart = 2.5f;
        [SerializeField] float spawnIntervalMin = 0.55f;
        [SerializeField] float rampDuration = 240f;

        Transform player;
        Camera mainCamera;
        KillCounter killCounter;
        float spawnTimer;
        float elapsed;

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

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            elapsed += Time.deltaTime;
            spawnTimer -= Time.deltaTime;

            if (spawnTimer <= 0f)
            {
                SpawnEnemy();
                spawnTimer = GetCurrentInterval();
            }
        }

        float GetCurrentInterval()
        {
            var t = Mathf.Clamp01(elapsed / rampDuration);
            return Mathf.Lerp(spawnIntervalStart, spawnIntervalMin, t);
        }

        void SpawnEnemy()
        {
            if (player == null || enemyPrefab == null)
                return;

            var spawnPos = GetSpawnPosition();
            var healthMult = 1f + elapsed / 120f;
            var kind = RollEnemyKind();

            var enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            enemy.SetActive(true);
            enemy.GetComponent<Enemy>()?.Initialize(this, kind, healthMult);
        }

        EnemyKind RollEnemyKind()
        {
            if (elapsed < 90f)
                return EnemyKind.Slime;

            var roll = Random.value;
            if (elapsed >= 180f && roll < 0.12f)
                return EnemyKind.Brute;
            if (elapsed >= 90f && roll < 0.22f)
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

            var side = Random.Range(0, 4);
            var offset = Random.Range(-1f, 1f);
            var playerPos = player.position;

            return side switch
            {
                0 => new Vector3(playerPos.x + offset * width, playerPos.y + height + 1.5f, 0f),
                1 => new Vector3(playerPos.x + offset * width, playerPos.y - height - 1.5f, 0f),
                2 => new Vector3(playerPos.x - width - 1.5f, playerPos.y + offset * height, 0f),
                _ => new Vector3(playerPos.x + width + 1.5f, playerPos.y + offset * height, 0f)
            };
        }

        public void OnEnemyDied(Vector3 position, int xp, float ingredientChance, EnemyKind kind)
        {
            killCounter?.RegisterKill();

            if (xpPickupPrefab != null)
            {
                var xpGo = Instantiate(xpPickupPrefab, position, Quaternion.identity);
                xpGo.SetActive(true);
                xpGo.GetComponent<XPPickup>()?.SetValue(xp);
            }

            if (ingredientPickupPrefab != null && Random.value <= ingredientChance)
            {
                var type = (Progression.IngredientType)Random.Range(0, 3);
                var offset = (Vector3)(Random.insideUnitCircle * 0.3f);
                var ingGo = Instantiate(ingredientPickupPrefab, position + offset, Quaternion.identity);
                ingGo.SetActive(true);
                ingGo.GetComponent<IngredientPickup>()?.SetType(type);
            }
        }
    }
}
