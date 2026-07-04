using Alchemist.Crafting;
using Alchemist.Combat;
using Alchemist.Core;
using Alchemist.Enemies;
using Alchemist.Pickups;
using Alchemist.Player;
using Alchemist.Progression;
using Alchemist.UI;
using Alchemist.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Alchemist.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        public const float ArenaHalfSize = 75f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterAutoBootstrap()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) =>
            {
                if (FindAnyObjectByType<GameBootstrap>() == null)
                {
                    var go = new GameObject("GameBootstrap");
                    go.AddComponent<GameBootstrap>();
                }
            };
        }

        void Awake()
        {
            EnemyRegistry.Clear();
            Physics2D.gravity = Vector2.zero;
            SetupCamera();

            var gameManager = gameObject.AddComponent<GameManager>();
            var runTimer = gameObject.AddComponent<RunTimer>();
            var killCounter = gameObject.AddComponent<KillCounter>();
            var waveDirector = gameObject.AddComponent<WaveDirector>();
            var upgradeDatabase = gameObject.AddComponent<PotionUpgradeDatabase>();
            var craftedRegistry = gameObject.AddComponent<CraftedPotionsRegistry>();
            var upgradePool = gameObject.AddComponent<UpgradePool>();

            CreateArena();
            CreateHubCauldron();
            CreateArenaDecor();
            var projectileTemplate = CreateProjectileTemplate();
            var poisonVfxTemplate = CreatePoisonVfxTemplate();
            var enemyTemplate = CreateEnemyTemplate();
            var xpTemplate = CreateXpTemplate();
            var ingredientTemplate = CreateIngredientTemplate();
            var heartTemplate = CreateHeartTemplate();
            var chestTemplate = CreateChestTemplate();
            var destructibleTemplate = CreateDestructibleTemplate(ingredientTemplate, heartTemplate);

            var player = CreatePlayer(out var health, out var xp, out var inventory, out var build, out var controller);
            inventory.GiveStarterPack();

            var passive = player.AddComponent<PlayerPassiveEffects>();
            passive.Initialize(health, controller, build);

            var weaponHost = new GameObject("WeaponController");
            var weapons = weaponHost.AddComponent<WeaponController>();
            weapons.Initialize(player.transform, build, projectileTemplate, poisonVfxTemplate);

            var spawnerHost = new GameObject("EnemySpawner");
            var spawner = spawnerHost.AddComponent<EnemySpawner>();
            spawner.Initialize(player.transform, enemyTemplate, xpTemplate, ingredientTemplate, heartTemplate, chestTemplate, killCounter);

            var mapSpawnerHost = new GameObject("MapIngredientSpawner");
            var mapSpawner = mapSpawnerHost.AddComponent<MapIngredientSpawner>();
            mapSpawner.Initialize(ingredientTemplate, heartTemplate, chestTemplate, destructibleTemplate);

            var portal = HubPortal.Create(player.transform);

            upgradePool.Initialize(upgradeDatabase, build, inventory, craftedRegistry);

            foreach (var upgrade in upgradeDatabase.AllUpgrades)
                build.RegisterUpgradeDefinition(upgrade);

            var runController = gameObject.AddComponent<RunController>();
            runController.Initialize(spawner, mapSpawner, player.transform, health, xp, build, controller, upgradeDatabase, portal, runTimer, waveDirector, killCounter);

            CreateUI(health, xp, inventory, runTimer, build, killCounter, waveDirector, upgradePool, craftedRegistry, upgradeDatabase, controller, gameManager, out var levelUpPanel);

            mapSpawner.PopulateHub(10, 12f);

            xp.OnLevelUp += _ => levelUpPanel.Show();

            gameManager.SetState(GameState.Hub);

            if (GameManager.PendingRestart)
            {
                GameManager.PendingRestart = false;
                gameManager.StartRun();
            }
        }

        static void CreateHubCauldron()
        {
            var cauldron = new GameObject("HubCauldron");
            cauldron.transform.position = new Vector3(-4f, 2f, 0f);
            var sr = cauldron.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateCauldronSprite(32f);
            sr.sortingOrder = 0;
            cauldron.transform.localScale = Vector3.one * 1.6f;

            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(cauldron.transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.3f, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.5f), 32, 16);
            shadowSR.sortingOrder = -1;

            cauldron.AddComponent<Alchemist.Crafting.CauldronBubbler>();
        }

        static void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
                return;

            cam.backgroundColor = new Color(0.08f, 0.1f, 0.14f);
            cam.orthographicSize = 7f;

            if (cam.GetComponent<CameraFollow>() == null)
                cam.gameObject.AddComponent<CameraFollow>();
        }

        GameObject CreateArena()
        {
            var arena = new GameObject("Arena");
            var sr = arena.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateTileSprite(new Color(0.24f, 0.26f, 0.3f), 8f);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(ArenaHalfSize * 2f, ArenaHalfSize * 2f);
            sr.sortingOrder = -10;

            CreateWall(arena.transform, "WallTop", new Vector2(0, ArenaHalfSize), new Vector2(ArenaHalfSize * 2f, 1.2f));
            CreateWall(arena.transform, "WallBottom", new Vector2(0, -ArenaHalfSize), new Vector2(ArenaHalfSize * 2f, 1.2f));
            CreateWall(arena.transform, "WallLeft", new Vector2(-ArenaHalfSize, 0), new Vector2(1.2f, ArenaHalfSize * 2f));
            CreateWall(arena.transform, "WallRight", new Vector2(ArenaHalfSize, 0), new Vector2(1.2f, ArenaHalfSize * 2f));

            return arena;
        }

        void CreateArenaDecor()
        {
            var decorRoot = new GameObject("ArenaDecor");
            for (var i = 0; i < 100; i++)
            {
                var decor = new GameObject($"Decor_{i}");
                decor.transform.SetParent(decorRoot.transform);
                decor.transform.position = new Vector3(
                    Random.Range(-ArenaHalfSize + 3f, ArenaHalfSize - 3f),
                    Random.Range(-ArenaHalfSize + 3f, ArenaHalfSize - 3f),
                    0f);

                var sr = decor.AddComponent<SpriteRenderer>();
                var typeRoll = Random.value;
                if (typeRoll < 0.4f)
                {
                    // Moss/Grass patches
                    sr.sprite = SpriteFactory.CreateCircle(new Color(0.12f, 0.16f, 0.1f), 16, 32f);
                    decor.transform.localScale = new Vector3(Random.Range(1f, 2.5f), Random.Range(1f, 2.5f), 1f);
                }
                else if (typeRoll < 0.8f)
                {
                    // Rocks
                    sr.sprite = SpriteFactory.CreateSquare(new Color(0.15f, 0.15f, 0.18f), 16, 32f);
                    decor.transform.localScale = Vector3.one * Random.Range(0.8f, 1.8f);
                }
                else
                {
                    // Glowing magical crystals / ruins (subtle cyan/purple)
                    var glowColor = Random.value < 0.5f ? new Color(0.1f, 0.25f, 0.35f) : new Color(0.2f, 0.1f, 0.3f);
                    sr.sprite = SpriteFactory.CreateCircle(glowColor, 12, 32f);
                    decor.transform.localScale = Vector3.one * Random.Range(0.5f, 1.2f);
                }
                sr.sortingOrder = -5;
            }
        }

        static void CreateWall(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent);
            wall.transform.position = position;
            wall.layer = LayerMask.NameToLayer("Default");

            var col = wall.AddComponent<BoxCollider2D>();
            col.size = size;

            var sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateSquare(new Color(0.3f, 0.32f, 0.38f), 32, 32f);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingOrder = -2;

            var shadow = new GameObject("WallShadow");
            shadow.transform.SetParent(wall.transform, false);
            var shadowSr = shadow.AddComponent<SpriteRenderer>();
            shadowSr.sprite = SpriteFactory.CreateSquare(new Color(0f, 0f, 0f, 0.45f), 16, 16f);
            shadowSr.drawMode = SpriteDrawMode.Tiled;
            shadow.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            shadowSr.size = size;
            shadowSr.sortingOrder = -3;
        }

        static GameObject CreatePlayer(
            out PlayerHealth health,
            out PlayerXP xp,
            out PlayerInventory inventory,
            out PlayerBuild build,
            out PlayerController controller)
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            player.layer = LayerMask.NameToLayer(GameLayers.Player);

            var sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateSquare(CauldronPanel.SelectedSkinColor, 32, 32f);
            sr.sortingOrder = 10;

            var rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;

            var col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;

            controller = player.AddComponent<PlayerController>();
            health = player.AddComponent<PlayerHealth>();
            xp = player.AddComponent<PlayerXP>();
            inventory = player.AddComponent<PlayerInventory>();
            build = player.AddComponent<PlayerBuild>();

            var camFollow = Camera.main?.GetComponent<CameraFollow>();
            camFollow?.SetTarget(player.transform);

            return player;
        }

        static GameObject CreateProjectileTemplate()
        {
            var go = new GameObject("ProjectileTemplate");
            go.layer = LayerMask.NameToLayer(GameLayers.Projectile);
            go.SetActive(false);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateCircle(new Color(1f, 0.45f, 0.1f), 16, 32f);
            sr.sortingOrder = 5;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;

            go.AddComponent<Projectile>();
            return go;
        }

        static GameObject CreatePoisonVfxTemplate()
        {
            var go = new GameObject("PoisonVfxTemplate");
            go.SetActive(false);
            go.AddComponent<PoisonCloudVfx>();
            return go;
        }

        static GameObject CreateEnemyTemplate()
        {
            var go = new GameObject("EnemyTemplate");
            go.tag = "Enemy";
            go.layer = LayerMask.NameToLayer(GameLayers.Enemy);
            go.SetActive(false);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateSquare(new Color(0.85f, 0.2f, 0.2f), 32, 32f);
            sr.sortingOrder = 5;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;

            go.AddComponent<Enemy>();
            go.AddComponent<EnemyAI>();
            return go;
        }

        static GameObject CreateXpTemplate()
        {
            var go = new GameObject("XPTemplate");
            go.layer = LayerMask.NameToLayer(GameLayers.Pickup);
            go.SetActive(false);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateCircle(new Color(0.2f, 0.9f, 0.95f), 16, 32f);
            sr.sortingOrder = 3;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            go.AddComponent<XPPickup>();
            return go;
        }

        static GameObject CreateIngredientTemplate()
        {
            var go = new GameObject("IngredientTemplate");
            go.layer = LayerMask.NameToLayer(GameLayers.Pickup);
            go.SetActive(false);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateCircle(Color.green, 16, 32f);
            sr.sortingOrder = 3;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            go.AddComponent<IngredientPickup>();
            return go;
        }

        static LevelUpPanel CreateUI(
            PlayerHealth health,
            PlayerXP xp,
            PlayerInventory inventory,
            RunTimer timer,
            PlayerBuild build,
            KillCounter killCounter,
            WaveDirector waveDirector,
            UpgradePool pool,
            CraftedPotionsRegistry craftedRegistry,
            PotionUpgradeDatabase upgradeDatabase,
            PlayerController controller,
            GameManager gameManager,
            out LevelUpPanel levelUpPanel)
        {
            if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }

            var canvas = UIFactory.CreateCanvas();
            var hudRoot = new GameObject("HUD", typeof(RectTransform));
            hudRoot.transform.SetParent(canvas.transform, false);
            var hudRt = hudRoot.GetComponent<RectTransform>();
            hudRt.anchorMin = Vector2.zero;
            hudRt.anchorMax = Vector2.one;
            hudRt.offsetMin = Vector2.zero;
            hudRt.offsetMax = Vector2.zero;

            // --- HUD HEADER CONTAINER (Transparent) ---
            var hudHeader = new GameObject("HUDHeader", typeof(RectTransform));
            hudHeader.transform.SetParent(hudRoot.transform, false);
            var headerRt = hudHeader.GetComponent<RectTransform>();
            headerRt.anchorMin = new Vector2(0f, 0.86f);
            headerRt.anchorMax = new Vector2(1f, 1f);
            headerRt.offsetMin = Vector2.zero;
            headerRt.offsetMax = Vector2.zero;

            // Top-Left HP and XP panel
            var topLeftPanel = new GameObject("TopLeftPanel", typeof(RectTransform));
            topLeftPanel.transform.SetParent(hudHeader.transform, false);
            var tlRt = topLeftPanel.GetComponent<RectTransform>();
            tlRt.anchorMin = new Vector2(0.02f, 0.20f);
            tlRt.anchorMax = new Vector2(0.24f, 0.90f);
            tlRt.offsetMin = Vector2.zero;
            tlRt.offsetMax = Vector2.zero;

            var hpLabel = UIFactory.CreateLabel(topLeftPanel.transform, "HPLabel", "HP", 14, TextAnchor.MiddleLeft);
            hpLabel.color = new Color(0.95f, 0.3f, 0.35f);
            hpLabel.fontStyle = FontStyle.Bold;
            hpLabel.rectTransform.anchorMin = new Vector2(0f, 0.52f);
            hpLabel.rectTransform.anchorMax = new Vector2(0.15f, 0.90f);
            hpLabel.rectTransform.offsetMin = Vector2.zero;
            hpLabel.rectTransform.offsetMax = Vector2.zero;

            var healthBar = UIFactory.CreateSegmentedBar(topLeftPanel.transform, "HealthBar", new Vector2(0.16f, 0.52f), new Vector2(0.95f, 0.90f), 6);

            var xpLabel = UIFactory.CreateLabel(topLeftPanel.transform, "XPLabel", "XP", 14, TextAnchor.MiddleLeft);
            xpLabel.color = new Color(0.35f, 0.75f, 1f);
            xpLabel.fontStyle = FontStyle.Bold;
            xpLabel.rectTransform.anchorMin = new Vector2(0f, 0.10f);
            xpLabel.rectTransform.anchorMax = new Vector2(0.15f, 0.48f);
            xpLabel.rectTransform.offsetMin = Vector2.zero;
            xpLabel.rectTransform.offsetMax = Vector2.zero;

            var xpBar = UIFactory.CreateBar(topLeftPanel.transform, "XPBar", new Vector2(0.16f, 0.10f), new Vector2(0.95f, 0.48f), new Color(0.35f, 0.75f, 1f));

            var levelText = UIFactory.CreateLabel(hudHeader.transform, "Level", "Уровень 1", 20, TextAnchor.MiddleLeft);
            levelText.rectTransform.anchorMin = new Vector2(0.25f, 0.48f);
            levelText.rectTransform.anchorMax = new Vector2(0.38f, 0.78f);
            levelText.rectTransform.offsetMin = Vector2.zero;
            levelText.rectTransform.offsetMax = Vector2.zero;

            var timerText = UIFactory.CreateLabel(hudHeader.transform, "Timer", "05:00", 24, TextAnchor.MiddleCenter);
            timerText.fontStyle = FontStyle.Bold;
            timerText.rectTransform.anchorMin = new Vector2(0.42f, 0.48f);
            timerText.rectTransform.anchorMax = new Vector2(0.58f, 0.78f);
            timerText.rectTransform.offsetMin = Vector2.zero;
            timerText.rectTransform.offsetMax = Vector2.zero;

            var waveText = UIFactory.CreateLabel(hudHeader.transform, "Wave", "Волна 1: Пробуждение", 18, TextAnchor.MiddleCenter);
            waveText.rectTransform.anchorMin = new Vector2(0.35f, 0.12f);
            waveText.rectTransform.anchorMax = new Vector2(0.65f, 0.42f);
            waveText.rectTransform.offsetMin = Vector2.zero;
            waveText.rectTransform.offsetMax = Vector2.zero;

            // --- LEFT INVENTORY PANEL ---
            var leftPanel = new GameObject("LeftPanel", typeof(RectTransform));
            leftPanel.transform.SetParent(hudRoot.transform, false);
            var lpRt = leftPanel.GetComponent<RectTransform>();
            lpRt.anchorMin = new Vector2(0.02f, 0.32f);
            lpRt.anchorMax = new Vector2(0.16f, 0.76f);
            lpRt.offsetMin = Vector2.zero;
            lpRt.offsetMax = Vector2.zero;
            
            var lpImg = leftPanel.AddComponent<Image>();
            lpImg.color = new Color(0.04f, 0.05f, 0.08f, 0.75f);
            UIFactory.AddBorder(leftPanel, new Color(0.85f, 0.7f, 0.35f, 0.5f), 1.5f);

            // Herb row (Icon + Text)
            var herbGo = new GameObject("HerbRow", typeof(RectTransform));
            herbGo.transform.SetParent(leftPanel.transform, false);
            var herbRt = herbGo.GetComponent<RectTransform>();
            herbRt.anchorMin = new Vector2(0.12f, 0.78f);
            herbRt.anchorMax = new Vector2(0.88f, 0.93f);
            herbRt.offsetMin = Vector2.zero;
            herbRt.offsetMax = Vector2.zero;

            var herbIconGo = new GameObject("Icon", typeof(RectTransform));
            herbIconGo.transform.SetParent(herbGo.transform, false);
            var hIconRt = herbIconGo.GetComponent<RectTransform>();
            hIconRt.anchorMin = new Vector2(0f, 0.1f);
            hIconRt.anchorMax = new Vector2(0.28f, 0.9f);
            hIconRt.offsetMin = Vector2.zero;
            hIconRt.offsetMax = Vector2.zero;
            var herbIcon = herbIconGo.AddComponent<Image>();
            herbIcon.sprite = SpriteFactory.CreateIngredientSprite(IngredientType.Herb);
            herbIcon.preserveAspect = true;

            var herbText = UIFactory.CreateLabel(herbGo.transform, "Herb", "0", 17, TextAnchor.MiddleLeft);
            herbText.color = new Color(0.4f, 0.85f, 0.5f);
            herbText.rectTransform.anchorMin = new Vector2(0.35f, 0f);
            herbText.rectTransform.anchorMax = new Vector2(1f, 1f);
            herbText.rectTransform.offsetMin = Vector2.zero;
            herbText.rectTransform.offsetMax = Vector2.zero;

            // Crystal row (Icon + Text)
            var crystalGo = new GameObject("CrystalRow", typeof(RectTransform));
            crystalGo.transform.SetParent(leftPanel.transform, false);
            var crystalRt = crystalGo.GetComponent<RectTransform>();
            crystalRt.anchorMin = new Vector2(0.12f, 0.60f);
            crystalRt.anchorMax = new Vector2(0.88f, 0.75f);
            crystalRt.offsetMin = Vector2.zero;
            crystalRt.offsetMax = Vector2.zero;

            var crystalIconGo = new GameObject("Icon", typeof(RectTransform));
            crystalIconGo.transform.SetParent(crystalGo.transform, false);
            var cIconRt = crystalIconGo.GetComponent<RectTransform>();
            cIconRt.anchorMin = new Vector2(0f, 0.1f);
            cIconRt.anchorMax = new Vector2(0.28f, 0.9f);
            cIconRt.offsetMin = Vector2.zero;
            cIconRt.offsetMax = Vector2.zero;
            var crystalIcon = crystalIconGo.AddComponent<Image>();
            crystalIcon.sprite = SpriteFactory.CreateIngredientSprite(IngredientType.Crystal);
            crystalIcon.preserveAspect = true;

            var crystalText = UIFactory.CreateLabel(crystalGo.transform, "Crystal", "0", 17, TextAnchor.MiddleLeft);
            crystalText.color = new Color(0.4f, 0.65f, 1f);
            crystalText.rectTransform.anchorMin = new Vector2(0.35f, 0f);
            crystalText.rectTransform.anchorMax = new Vector2(1f, 1f);
            crystalText.rectTransform.offsetMin = Vector2.zero;
            crystalText.rectTransform.offsetMax = Vector2.zero;

            // Essence row (Icon + Text)
            var essenceGo = new GameObject("EssenceRow", typeof(RectTransform));
            essenceGo.transform.SetParent(leftPanel.transform, false);
            var essenceRt = essenceGo.GetComponent<RectTransform>();
            essenceRt.anchorMin = new Vector2(0.12f, 0.42f);
            essenceRt.anchorMax = new Vector2(0.88f, 0.57f);
            essenceRt.offsetMin = Vector2.zero;
            essenceRt.offsetMax = Vector2.zero;

            var essenceIconGo = new GameObject("Icon", typeof(RectTransform));
            essenceIconGo.transform.SetParent(essenceGo.transform, false);
            var eIconRt = essenceIconGo.GetComponent<RectTransform>();
            eIconRt.anchorMin = new Vector2(0f, 0.1f);
            eIconRt.anchorMax = new Vector2(0.28f, 0.9f);
            eIconRt.offsetMin = Vector2.zero;
            eIconRt.offsetMax = Vector2.zero;
            var essenceIcon = essenceIconGo.AddComponent<Image>();
            essenceIcon.sprite = SpriteFactory.CreateIngredientSprite(IngredientType.Essence);
            essenceIcon.preserveAspect = true;

            var essenceText = UIFactory.CreateLabel(essenceGo.transform, "Essence", "0", 17, TextAnchor.MiddleLeft);
            essenceText.color = new Color(1f, 0.65f, 0.25f);
            essenceText.rectTransform.anchorMin = new Vector2(0.35f, 0f);
            essenceText.rectTransform.anchorMax = new Vector2(1f, 1f);
            essenceText.rectTransform.offsetMin = Vector2.zero;
            essenceText.rectTransform.offsetMax = Vector2.zero;

            var capacityText = UIFactory.CreateLabel(leftPanel.transform, "Capacity", "СУМКА: 0/8", 14, TextAnchor.MiddleLeft);
            capacityText.rectTransform.anchorMin = new Vector2(0.12f, 0.22f);
            capacityText.rectTransform.anchorMax = new Vector2(0.88f, 0.37f);
            capacityText.rectTransform.offsetMin = Vector2.zero;
            capacityText.rectTransform.offsetMax = Vector2.zero;

            var killText = UIFactory.CreateLabel(leftPanel.transform, "Kills", "УБИЙСТВ: 0", 14, TextAnchor.MiddleLeft);
            killText.rectTransform.anchorMin = new Vector2(0.12f, 0.05f);
            killText.rectTransform.anchorMax = new Vector2(0.88f, 0.20f);
            killText.rectTransform.offsetMin = Vector2.zero;
            killText.rectTransform.offsetMax = Vector2.zero;

            // --- TOP RIGHT BUILD SLOTS (5 Diamonds) ---
            var buildSlotsRoot = new GameObject("BuildSlotsRoot", typeof(RectTransform));
            buildSlotsRoot.transform.SetParent(hudHeader.transform, false);
            var slotsRt = buildSlotsRoot.GetComponent<RectTransform>();
            slotsRt.anchorMin = new Vector2(0.65f, 0.20f);
            slotsRt.anchorMax = new Vector2(0.98f, 0.90f);
            slotsRt.offsetMin = Vector2.zero;
            slotsRt.offsetMax = Vector2.zero;

            for (int i = 0; i < 5; i++)
            {
                var slotGo = new GameObject($"Slot_{i}", typeof(RectTransform));
                slotGo.transform.SetParent(buildSlotsRoot.transform, false);
                var slotRt = slotGo.GetComponent<RectTransform>();
                
                float leftAnchor = i * 0.20f;
                float rightAnchor = (i + 1) * 0.20f;
                slotRt.anchorMin = new Vector2(leftAnchor + 0.02f, 0.05f);
                slotRt.anchorMax = new Vector2(rightAnchor - 0.02f, 0.95f);
                slotRt.offsetMin = Vector2.zero;
                slotRt.offsetMax = Vector2.zero;

                var bgImg = slotGo.AddComponent<Image>();
                bgImg.sprite = SpriteFactory.CreateDiamondSprite(new Color(0.25f, 0.32f, 0.45f, 0.4f), new Color(0f, 0f, 0f, 0.25f));
                bgImg.preserveAspect = true;

                var iconGo = new GameObject("Icon", typeof(RectTransform));
                iconGo.transform.SetParent(slotGo.transform, false);
                var iconRt = iconGo.GetComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0.25f, 0.25f);
                iconRt.anchorMax = new Vector2(0.75f, 0.75f);
                iconRt.offsetMin = Vector2.zero;
                iconRt.offsetMax = Vector2.zero;
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.preserveAspect = true;
                iconImg.gameObject.SetActive(false);

                var txtGo = new GameObject("LevelText", typeof(RectTransform));
                txtGo.transform.SetParent(slotGo.transform, false);
                var txtRt = txtGo.GetComponent<RectTransform>();
                txtRt.anchorMin = new Vector2(0.5f, 0.05f);
                txtRt.anchorMax = new Vector2(0.95f, 0.50f);
                txtRt.offsetMin = Vector2.zero;
                txtRt.offsetMax = Vector2.zero;
                var txt = txtGo.AddComponent<Text>();
                txt.font = UIFont.Legacy;
                txt.fontSize = 14;
                txt.fontStyle = FontStyle.Bold;
                txt.alignment = TextAnchor.LowerRight;
                txt.color = Color.white;
                
                var txtOutline = txtGo.AddComponent<Outline>();
                txtOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
                txtOutline.effectDistance = new Vector2(1.2f, -1.2f);
            }

            var hud = hudRoot.AddComponent<HUDController>();
            hud.Bind(health, xp, inventory, timer, build, killCounter, waveDirector, healthBar, xpBar, levelText, timerText, herbText, crystalText, essenceText, buildSlotsRoot, killText, waveText, capacityText);

            var levelUpRoot = new GameObject("LevelUpPanel", typeof(RectTransform));
            levelUpRoot.transform.SetParent(canvas.transform, false);
            var levelRt = levelUpRoot.GetComponent<RectTransform>();
            levelRt.anchorMin = Vector2.zero;
            levelRt.anchorMax = Vector2.one;
            levelRt.offsetMin = Vector2.zero;
            levelRt.offsetMax = Vector2.zero;

            var dim = levelUpRoot.AddComponent<Image>();
            dim.color = new Color(0, 0, 0, 0.65f);

            var header = UIFactory.CreateLabel(levelUpRoot.transform, "Header", "Выберите зелье для улучшения", 32, TextAnchor.UpperCenter);
            header.rectTransform.anchorMin = new Vector2(0.1f, 0.78f);
            header.rectTransform.anchorMax = new Vector2(0.9f, 0.9f);
            header.rectTransform.offsetMin = Vector2.zero;
            header.rectTransform.offsetMax = Vector2.zero;

            var subHeader = UIFactory.CreateLabel(levelUpRoot.transform, "SubHeader", "Ингредиенты повышают шанс связанных рецептов", 18, TextAnchor.UpperCenter);
            subHeader.color = new Color(0.75f, 0.8f, 0.9f);
            subHeader.rectTransform.anchorMin = new Vector2(0.1f, 0.73f);
            subHeader.rectTransform.anchorMax = new Vector2(0.9f, 0.78f);
            subHeader.rectTransform.offsetMin = Vector2.zero;
            subHeader.rectTransform.offsetMax = Vector2.zero;

            var buttons = new Button[3];
            var titles = new Text[3];
            var descriptions = new Text[3];
            var flavors = new Text[3];
            var stats = new Text[3];
            var accents = new Image[3];

            for (var i = 0; i < 3; i++)
            {
                buttons[i] = UIFactory.CreateChoiceCard(levelUpRoot.transform, $"Choice{i + 1}", out titles[i], out descriptions[i], out flavors[i], out stats[i], out accents[i]);
                var rt = buttons[i].GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, 90f - i * 165f);
            }

            levelUpPanel = levelUpRoot.AddComponent<LevelUpPanel>();
            levelUpPanel.Initialize(levelUpRoot, buttons, titles, descriptions, flavors, stats, accents, pool, build, controller, xp);

            var chestPanelRoot = new GameObject("ChestPanelUI");
            chestPanelRoot.transform.SetParent(canvas.transform, false);
            var chestPanel = chestPanelRoot.AddComponent<ChestPanel>();
            chestPanel.Initialize(health, inventory, build, controller, upgradeDatabase, craftedRegistry);

            CreateCauldronUI(canvas.transform, hudRoot, inventory, craftedRegistry, upgradeDatabase);

            var gameOverRoot = UIFactory.CreateOverlayPanel(
                canvas.transform,
                "Вы погибли",
                "Алхимик не успел найти идеальное зелье...",
                out var gameOverRestart,
                out var gameOverHub,
                "В хаб");
            var gameOver = gameOverRoot.AddComponent<GameOverPanel>();
            gameOver.Initialize(gameOverRoot, gameOverRestart, gameOverHub, gameManager);

            var winRoot = UIFactory.CreateOverlayPanel(
                canvas.transform,
                "Идеальное зелье найдено!",
                "Вы выжили 5 минут и завершили формулу.",
                out var winRestart,
                out var winHub,
                "В хаб");
            var win = winRoot.AddComponent<WinPanel>();
            win.Initialize(winRoot, winRestart, winHub);

            _ = gameManager;
            return levelUpPanel;
        }

        static void CreateCauldronUI(
            Transform canvas,
            GameObject hudRoot,
            PlayerInventory inventory,
            CraftedPotionsRegistry registry,
            PotionUpgradeDatabase database)
        {
            var hubRoot = new GameObject("HubPanel", typeof(RectTransform));
            hubRoot.transform.SetParent(canvas, false);
            var hubRt = hubRoot.GetComponent<RectTransform>();
            hubRt.anchorMin = Vector2.zero;
            hubRt.anchorMax = Vector2.one;
            hubRt.offsetMin = Vector2.zero;
            hubRt.offsetMax = Vector2.zero;

            var bg = hubRoot.AddComponent<Image>();
            bg.color = new Color(0.04f, 0.04f, 0.06f, 0.95f);

            // Title
            var title = UIFactory.CreateLabel(hubRoot.transform, "Title", "ЛАБОРАТОРИЯ АЛХИМИКА", 36, TextAnchor.UpperCenter);
            title.color = new Color(1f, 0.85f, 0.4f);
            title.fontStyle = FontStyle.Bold;
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.88f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.96f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            // Hint
            var hint = UIFactory.CreateLabel(hubRoot.transform, "Hint", "Собери ингредиенты в бою, свари зелья на алхимическом столе и отправляйся в бой через портал!", 18, TextAnchor.UpperCenter);
            hint.color = new Color(0.7f, 0.75f, 0.85f);
            hint.rectTransform.anchorMin = new Vector2(0.08f, 0.82f);
            hint.rectTransform.anchorMax = new Vector2(0.92f, 0.87f);
            hint.rectTransform.offsetMin = Vector2.zero;
            hint.rectTransform.offsetMax = Vector2.zero;

            // --- LEFT PANEL: RECIPE BOOK ---
            var leftPanel = new GameObject("RecipesPanel", typeof(RectTransform));
            leftPanel.transform.SetParent(hubRoot.transform, false);
            var leftRt = leftPanel.GetComponent<RectTransform>();
            leftRt.anchorMin = new Vector2(0.05f, 0.1f);
            leftRt.anchorMax = new Vector2(0.48f, 0.78f);
            leftRt.offsetMin = Vector2.zero;
            leftRt.offsetMax = Vector2.zero;
            leftPanel.AddComponent<Image>().color = new Color(0.07f, 0.08f, 0.11f, 0.96f);
            UIFactory.AddBorder(leftPanel, new Color(0.85f, 0.7f, 0.35f, 0.8f), 1.5f);

            var recipesTitle = UIFactory.CreateLabel(leftPanel.transform, "RecipesTitle", "КНИГА РЕЦЕПТОВ", 22, TextAnchor.UpperCenter);
            recipesTitle.color = new Color(1f, 0.85f, 0.4f);
            recipesTitle.fontStyle = FontStyle.Bold;
            recipesTitle.rectTransform.anchorMin = new Vector2(0.05f, 0.9f);
            recipesTitle.rectTransform.anchorMax = new Vector2(0.95f, 0.97f);
            recipesTitle.rectTransform.offsetMin = Vector2.zero;
            recipesTitle.rectTransform.offsetMax = Vector2.zero;

            // --- RIGHT PANEL: LABORATORY TABLE ---
            var rightPanel = new GameObject("LabPanel", typeof(RectTransform));
            rightPanel.transform.SetParent(hubRoot.transform, false);
            var rightRt = rightPanel.GetComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(0.52f, 0.1f);
            rightRt.anchorMax = new Vector2(0.95f, 0.78f);
            rightRt.offsetMin = Vector2.zero;
            rightRt.offsetMax = Vector2.zero;
            rightPanel.AddComponent<Image>().color = new Color(0.07f, 0.08f, 0.11f, 0.96f);
            UIFactory.AddBorder(rightPanel, new Color(0.85f, 0.7f, 0.35f, 0.8f), 1.5f);

            var panel = hubRoot.AddComponent<CauldronPanel>();
            panel.Initialize(hubRoot, hudRoot, leftPanel.transform, rightPanel.transform, inventory, registry, database);
        }

        static Button CreateHubButton(Transform parent, string label, Vector2 anchor, Color color)
        {
            var go = new GameObject(label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(110, 36);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = Vector2.zero;

            go.AddComponent<Image>().color = color;
            var btn = go.AddComponent<Button>();
            UIFactory.AddBorder(go, new Color(0.85f, 0.7f, 0.4f, 0.7f), 1f);
            go.AddComponent<Alchemist.UI.UIHoverScale>();

            var txt = UIFactory.CreateLabel(go.transform, "Text", label, 16, TextAnchor.MiddleCenter);
            txt.rectTransform.anchorMin = Vector2.zero;
            txt.rectTransform.anchorMax = Vector2.one;
            txt.rectTransform.offsetMin = Vector2.zero;
            txt.rectTransform.offsetMax = Vector2.zero;

            return btn;
        }

        static GameObject CreateHeartTemplate()
        {
            var go = new GameObject("HeartTemplate");
            go.layer = LayerMask.NameToLayer(GameLayers.Pickup);
            go.SetActive(false);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateCircle(Color.red, 16, 32f);
            sr.sortingOrder = 3;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            go.AddComponent<HeartPickup>();
            return go;
        }

        static GameObject CreateChestTemplate()
        {
            var go = new GameObject("ChestTemplate");
            go.layer = LayerMask.NameToLayer(GameLayers.Pickup);
            go.SetActive(false);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateSquare(Color.yellow, 16, 32f);
            sr.sortingOrder = 3;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            go.AddComponent<ChestPickup>();
            return go;
        }

        static GameObject CreateDestructibleTemplate(GameObject ingredientTemplate, GameObject heartTemplate)
        {
            var go = new GameObject("DestructibleTemplate");
            go.SetActive(false);

            var sr = go.AddComponent<SpriteRenderer>();
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.6f, 0.6f);

            var obstacle = go.AddComponent<DestructibleObstacle>();
            obstacle.Initialize(ingredientTemplate, heartTemplate);
            return go;
        }
    }
}
