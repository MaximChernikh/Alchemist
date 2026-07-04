using Alchemist.Core;
using Alchemist.Pickups;
using Alchemist.Progression;
using UnityEngine;
using UnityEngine.UI;
using Alchemist.UI;

namespace Alchemist.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] GameObject enemyPrefab;
        [SerializeField] GameObject xpPickupPrefab;
        [SerializeField] GameObject ingredientPickupPrefab;
        [SerializeField] GameObject heartPickupPrefab;
        [SerializeField] GameObject chestPickupPrefab;
        [SerializeField] float spawnIntervalStart = 1.6f;
        [SerializeField] float spawnIntervalMin = 0.25f;
        [SerializeField] float rampDuration = 150f;

        Transform player;
        Camera mainCamera;
        KillCounter killCounter;
        float spawnTimer;
        float elapsed;
        bool active;

        float circleSpawnTimer = 45f;
        float wallSpawnTimer = 30f;
        Enemy activeMiniBoss;
        GameObject bossHealthUI;
        Text bossHealthText;
        Image bossHealthFill;

        public void Initialize(
            Transform playerTransform,
            GameObject enemyTemplate,
            GameObject xpTemplate,
            GameObject ingredientTemplate,
            GameObject heartTemplate,
            GameObject chestTemplate,
            KillCounter kills)
        {
            player = playerTransform;
            enemyPrefab = enemyTemplate;
            xpPickupPrefab = xpTemplate;
            ingredientPickupPrefab = ingredientTemplate;
            heartPickupPrefab = heartTemplate;
            chestPickupPrefab = chestTemplate;
            killCounter = kills;
            mainCamera = Camera.main;

            var waves = FindAnyObjectByType<WaveDirector>();
            if (waves != null)
            {
                waves.OnWaveChanged += HandleWaveChanged;
            }
        }

        void OnDestroy()
        {
            var waves = FindAnyObjectByType<WaveDirector>();
            if (waves != null)
            {
                waves.OnWaveChanged -= HandleWaveChanged;
            }

            if (bossHealthUI != null)
                Destroy(bossHealthUI);
        }

        public void SetActive(bool value) => active = value;

        public void ResetForNewRun()
        {
            elapsed = 0f;
            spawnTimer = 0.5f;
            circleSpawnTimer = 45f;
            wallSpawnTimer = 30f;
            activeMiniBoss = null;
            if (bossHealthUI != null)
            {
                Destroy(bossHealthUI);
                bossHealthUI = null;
                bossHealthText = null;
            }
        }

        public void ClearAllEnemies()
        {
            var enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude);
            foreach (var enemy in enemies)
                Destroy(enemy.gameObject);
        }

        void Update()
        {
            if (!active || GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            elapsed += Time.deltaTime;

            // Handle patterns
            circleSpawnTimer -= Time.deltaTime;
            if (circleSpawnTimer <= 0f)
            {
                circleSpawnTimer = 45f;
                TriggerCircleSpawn();
            }

            wallSpawnTimer -= Time.deltaTime;
            if (wallSpawnTimer <= 0f)
            {
                wallSpawnTimer = 30f;
                TriggerWallSpawn();
            }

            // Boss health display
            if (activeMiniBoss != null)
            {
                if (bossHealthText != null)
                {
                    bossHealthText.text = $"<b>БОСС: ХРАНИТЕЛЬ</b> — {Mathf.CeilToInt(activeMiniBoss.CurrentHealth)} / {Mathf.CeilToInt(activeMiniBoss.MaxHealth)} HP";
                }
                if (bossHealthFill != null)
                {
                    float pct = activeMiniBoss.MaxHealth > 0f ? (activeMiniBoss.CurrentHealth / activeMiniBoss.MaxHealth) : 0f;
                    bossHealthFill.rectTransform.anchorMax = new Vector2(pct, 1.0f);
                }
            }
            else
            {
                if (bossHealthUI != null)
                {
                    Destroy(bossHealthUI);
                    bossHealthUI = null;
                    bossHealthText = null;
                    bossHealthFill = null;
                }
            }

            // Reduce regular spawns by 80% if MiniBoss is active
            float dt = Time.deltaTime;
            if (activeMiniBoss != null)
                dt *= 0.2f;

            spawnTimer -= dt;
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
            var healthMult = 1f + elapsed / 240f;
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
            float arenaBound = GameBootstrap.ArenaHalfSize - 1f;
            var cam = mainCamera != null ? mainCamera : Camera.main;
            var orthoSize = cam != null ? cam.orthographicSize : 5f;
            var aspect = cam != null ? cam.aspect : 16f / 9f;
            var width = orthoSize * aspect;
            var height = orthoSize;
            var edgeOffset = 0.6f;

            var side = Random.Range(0, 4);
            var offset = Random.Range(-1f, 1f);
            var playerPos = player.position;

            var pos = side switch
            {
                0 => new Vector3(playerPos.x + offset * width, playerPos.y + height + edgeOffset, 0f),
                1 => new Vector3(playerPos.x + offset * width, playerPos.y - height - edgeOffset, 0f),
                2 => new Vector3(playerPos.x - width - edgeOffset, playerPos.y + offset * height, 0f),
                _ => new Vector3(playerPos.x + width + edgeOffset, playerPos.y + offset * height, 0f)
            };

            pos.x = Mathf.Clamp(pos.x, -arenaBound, arenaBound);
            pos.y = Mathf.Clamp(pos.y, -arenaBound, arenaBound);
            return pos;
        }

        public void OnEnemyDied(Vector3 position, int xp, float ingredientChance, EnemyKind kind, int bonusDrops)
        {
            killCounter?.RegisterKill();

            if (xpPickupPrefab != null)
            {
                XPPickup nearbyGem = null;
                float mergeDistanceSq = 2.0f * 2.0f;
                for (int i = 0; i < XPPickup.ActivePickups.Count; i++)
                {
                    var gem = XPPickup.ActivePickups[i];
                    if (gem != null && gem.gameObject.activeInHierarchy)
                    {
                        if ((gem.transform.position - position).sqrMagnitude < mergeDistanceSq)
                        {
                            nearbyGem = gem;
                            break;
                        }
                    }
                }

                if (nearbyGem != null)
                {
                    nearbyGem.XpValue += xp;
                }
                else
                {
                    var xpGo = Instantiate(xpPickupPrefab, position, Quaternion.identity);
                    xpGo.SetActive(true);
                    xpGo.GetComponent<XPPickup>()?.SetValue(xp);
                }
            }

            // Defeating MiniBoss drops a Chest and 3 random ingredients
            if (kind == EnemyKind.MiniBoss)
            {
                if (chestPickupPrefab != null)
                {
                    var chestGo = Instantiate(chestPickupPrefab, position, Quaternion.identity);
                    chestGo.SetActive(true);
                }
                for (var i = 0; i < 3; i++)
                {
                    DropIngredient(position + (Vector3)(Random.insideUnitCircle * 0.5f), 0.2f);
                }
            }
            else
            {
                // Normal drops
                var dropRoll = Random.value;
                if (dropRoll < 0.005f) // 0.5% Heart
                {
                    if (heartPickupPrefab != null)
                    {
                        var heartGo = Instantiate(heartPickupPrefab, position, Quaternion.identity);
                        heartGo.SetActive(true);
                    }
                }
                else if (dropRoll < 0.015f) // 1.0% Chest
                {
                    if (chestPickupPrefab != null)
                    {
                        var chestGo = Instantiate(chestPickupPrefab, position, Quaternion.identity);
                        chestGo.SetActive(true);
                    }
                }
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

        void HandleWaveChanged(int wave, string title)
        {
            if (wave % 5 == 0)
            {
                SpawnMiniBoss();
            }
        }

        void SpawnMiniBoss()
        {
            if (player == null || enemyPrefab == null)
                return;

            var spawnPos = GetSpawnPosition();
            var healthMult = 1f + elapsed / 240f;

            var enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            enemy.SetActive(true);
            var enemyComp = enemy.GetComponent<Enemy>();
            if (enemyComp != null)
            {
                enemyComp.Initialize(this, EnemyKind.MiniBoss, healthMult);
                activeMiniBoss = enemyComp;
            }

            CreateBossHealthUI();
        }

        void CreateBossHealthUI()
        {
            if (bossHealthUI != null)
                Destroy(bossHealthUI);

            var canvasObj = GameObject.Find("Canvas") ?? GameObject.Find("UI_Canvas");
            var canvas = canvasObj != null ? canvasObj.GetComponent<Canvas>() : null;
            if (canvas == null)
            {
                var allCanvases = FindObjectsByType<Canvas>(FindObjectsInactive.Exclude);
                foreach (var c in allCanvases)
                {
                    if (c.gameObject.activeInHierarchy && (c.name == "Canvas" || c.name == "UI_Canvas"))
                    {
                        canvas = c;
                        break;
                    }
                }
                if (canvas == null && allCanvases.Length > 0)
                {
                    canvas = allCanvases[0];
                }
            }
            if (canvas == null)
                return;

            // Container: bottom-centered
            bossHealthUI = new GameObject("BossHealthUI", typeof(RectTransform));
            bossHealthUI.transform.SetParent(canvas.transform, false);
            var rt = bossHealthUI.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.25f, 0.04f);
            rt.anchorMax = new Vector2(0.75f, 0.08f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var bg = bossHealthUI.AddComponent<Image>();
            bg.color = new Color(0.04f, 0.05f, 0.08f, 0.85f);
            UIFactory.AddBorder(bossHealthUI, new Color(0.85f, 0.7f, 0.35f, 0.9f), 2f);

            // Red Fill bar child
            var fillGo = new GameObject("Fill", typeof(RectTransform));
            fillGo.transform.SetParent(bossHealthUI.transform, false);
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            bossHealthFill = fillGo.AddComponent<Image>();
            bossHealthFill.color = new Color(0.75f, 0.15f, 0.15f);

            // Overlay Text child
            var textGo = new GameObject("BossText", typeof(RectTransform));
            textGo.transform.SetParent(bossHealthUI.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            bossHealthText = textGo.AddComponent<Text>();
            bossHealthText.font = UIFont.Legacy;
            bossHealthText.fontSize = 15;
            bossHealthText.fontStyle = FontStyle.Bold;
            bossHealthText.alignment = TextAnchor.MiddleCenter;
            bossHealthText.color = new Color(1f, 0.95f, 0.85f);
            bossHealthText.supportRichText = true;

            var textOutline = textGo.AddComponent<Outline>();
            textOutline.effectColor = new Color(0.04f, 0.05f, 0.08f, 0.9f);
            textOutline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        void TriggerCircleSpawn()
        {
            if (player == null || enemyPrefab == null)
                return;

            int count = Random.Range(8, 13);
            float radius = 13.5f;
            float arenaBound = GameBootstrap.ArenaHalfSize - 1f;

            for (var i = 0; i < count; i++)
            {
                float angle = i * 2f * Mathf.PI / count;
                Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
                Vector3 pos = player.position + offset;
                pos.x = Mathf.Clamp(pos.x, -arenaBound, arenaBound);
                pos.y = Mathf.Clamp(pos.y, -arenaBound, arenaBound);

                var healthMult = 1f + elapsed / 240f;
                var enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
                enemy.SetActive(true);
                enemy.GetComponent<Enemy>()?.Initialize(this, EnemyKind.Slime, healthMult);
            }
        }

        void TriggerWallSpawn()
        {
            if (player == null || enemyPrefab == null)
                return;

            var cam = mainCamera != null ? mainCamera : Camera.main;
            var orthoSize = cam != null ? cam.orthographicSize : 5f;
            var aspect = cam != null ? cam.aspect : 16f / 9f;
            var width = orthoSize * aspect;
            var height = orthoSize;

            bool spawnOnLeft = Random.value < 0.5f;
            float xPos = spawnOnLeft ? (player.position.x - width - 3.5f) : (player.position.x + width + 3.5f);
            float arenaBound = GameBootstrap.ArenaHalfSize - 1f;
            xPos = Mathf.Clamp(xPos, -arenaBound, arenaBound);

            int count = Random.Range(5, 8);
            float yMin = player.position.y - height;
            float yMax = player.position.y + height;

            for (var i = 0; i < count; i++)
            {
                float t = count > 1 ? (float)i / (count - 1) : 0.5f;
                float yPos = Mathf.Lerp(yMin, yMax, t);
                yPos = Mathf.Clamp(yPos, -arenaBound, arenaBound);
                Vector3 pos = new Vector3(xPos, yPos, 0f);

                var healthMult = 1f + elapsed / 240f;
                var enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
                enemy.SetActive(true);
                enemy.GetComponent<Enemy>()?.Initialize(this, EnemyKind.Slime, healthMult);
            }
        }
    }
}
