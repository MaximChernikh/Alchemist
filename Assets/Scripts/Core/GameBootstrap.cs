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
        const float ArenaHalfSize = 40f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoBootstrap()
        {
            if (FindAnyObjectByType<GameBootstrap>() != null)
                return;

            var go = new GameObject("GameBootstrap");
            go.AddComponent<GameBootstrap>();
        }

        void Awake()
        {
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

            var player = CreatePlayer(out var health, out var xp, out var inventory, out var build, out var controller);
            inventory.GiveStarterPack();

            var passive = player.AddComponent<PlayerPassiveEffects>();
            passive.Initialize(health, controller, build);

            var weaponHost = new GameObject("WeaponController");
            var weapons = weaponHost.AddComponent<WeaponController>();
            weapons.Initialize(player.transform, build, projectileTemplate, poisonVfxTemplate);

            var spawnerHost = new GameObject("EnemySpawner");
            var spawner = spawnerHost.AddComponent<EnemySpawner>();
            spawner.Initialize(player.transform, enemyTemplate, xpTemplate, ingredientTemplate, killCounter);

            var mapSpawnerHost = new GameObject("MapIngredientSpawner");
            var mapSpawner = mapSpawnerHost.AddComponent<MapIngredientSpawner>();
            mapSpawner.Initialize(ingredientTemplate);

            var portal = HubPortal.Create(player.transform);

            upgradePool.Initialize(upgradeDatabase, build, inventory, craftedRegistry);

            foreach (var upgrade in upgradeDatabase.AllUpgrades)
                build.RegisterUpgradeDefinition(upgrade);

            var runController = gameObject.AddComponent<RunController>();
            runController.Initialize(spawner, mapSpawner, player.transform, health, xp, build, controller, upgradeDatabase, portal);

            CreateUI(health, xp, inventory, runTimer, build, killCounter, waveDirector, upgradePool, craftedRegistry, upgradeDatabase, controller, gameManager, out var levelUpPanel);

            mapSpawner.PopulateHub(10, 12f);

            xp.OnLevelUp += _ => levelUpPanel.Show();

            gameManager.SetState(GameState.Hub);
        }

        static void CreateHubCauldron()
        {
            var cauldron = new GameObject("HubCauldron");
            cauldron.transform.position = new Vector3(-4f, 2f, 0f);
            var sr = cauldron.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.CreateCircle(new Color(0.35f, 0.2f, 0.5f), 48, 32f);
            sr.sortingOrder = 0;
            cauldron.transform.localScale = Vector3.one * 1.8f;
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
            sr.sprite = SpriteFactory.CreateSquare(new Color(0.14f, 0.18f, 0.12f), 64, 8f);
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = new Vector2(ArenaHalfSize * 2f, ArenaHalfSize * 2f);
            sr.sortingOrder = -10;

            CreateWall(arena.transform, "WallTop", new Vector2(0, ArenaHalfSize), new Vector2(ArenaHalfSize * 2f, 1f));
            CreateWall(arena.transform, "WallBottom", new Vector2(0, -ArenaHalfSize), new Vector2(ArenaHalfSize * 2f, 1f));
            CreateWall(arena.transform, "WallLeft", new Vector2(-ArenaHalfSize, 0), new Vector2(1f, ArenaHalfSize * 2f));
            CreateWall(arena.transform, "WallRight", new Vector2(ArenaHalfSize, 0), new Vector2(1f, ArenaHalfSize * 2f));

            return arena;
        }

        void CreateArenaDecor()
        {
            var decorRoot = new GameObject("ArenaDecor");
            for (var i = 0; i < 18; i++)
            {
                var rock = new GameObject($"Rock_{i}");
                rock.transform.SetParent(decorRoot.transform);
                rock.transform.position = new Vector3(
                    Random.Range(-ArenaHalfSize + 2f, ArenaHalfSize - 2f),
                    Random.Range(-ArenaHalfSize + 2f, ArenaHalfSize - 2f),
                    0f);

                var sr = rock.AddComponent<SpriteRenderer>();
                sr.sprite = SpriteFactory.CreateSquare(new Color(0.1f, 0.13f, 0.09f), 24, 32f);
                sr.sortingOrder = -5;
                rock.transform.localScale = Vector3.one * Random.Range(0.6f, 1.6f);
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
            sr.sprite = SpriteFactory.CreateSquare(new Color(0.55f, 0.25f, 0.85f), 32, 32f);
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

            var healthBar = UIFactory.CreateHealthCells(hudRoot.transform, "HealthBar", new Vector2(0.02f, 0.92f), new Vector2(0.35f, 0.97f), 6, new Color(0.85f, 0.2f, 0.25f));
            var xpBar = UIFactory.CreateBar(hudRoot.transform, "XPBar", new Vector2(0.02f, 0.86f), new Vector2(0.35f, 0.91f), new Color(0.35f, 0.75f, 1f));

            var levelText = UIFactory.CreateLabel(hudRoot.transform, "Level", "Уровень 1", 22, TextAnchor.UpperRight);
            levelText.rectTransform.anchorMin = new Vector2(0.7f, 0.92f);
            levelText.rectTransform.anchorMax = new Vector2(0.98f, 0.97f);
            levelText.rectTransform.offsetMin = Vector2.zero;
            levelText.rectTransform.offsetMax = Vector2.zero;

            var timerText = UIFactory.CreateLabel(hudRoot.transform, "Timer", "05:00", 28, TextAnchor.UpperCenter);
            timerText.rectTransform.anchorMin = new Vector2(0.4f, 0.92f);
            timerText.rectTransform.anchorMax = new Vector2(0.6f, 0.98f);
            timerText.rectTransform.offsetMin = Vector2.zero;
            timerText.rectTransform.offsetMax = Vector2.zero;

            var waveText = UIFactory.CreateLabel(hudRoot.transform, "Wave", "Волна 1: Пробуждение", 18, TextAnchor.UpperCenter);
            waveText.rectTransform.anchorMin = new Vector2(0.35f, 0.86f);
            waveText.rectTransform.anchorMax = new Vector2(0.65f, 0.91f);
            waveText.rectTransform.offsetMin = Vector2.zero;
            waveText.rectTransform.offsetMax = Vector2.zero;

            var herbText = UIFactory.CreateLabel(hudRoot.transform, "Herb", "Трава: 0", 18, TextAnchor.UpperLeft);
            herbText.rectTransform.anchorMin = new Vector2(0.02f, 0.8f);
            herbText.rectTransform.anchorMax = new Vector2(0.14f, 0.85f);
            herbText.rectTransform.offsetMin = Vector2.zero;
            herbText.rectTransform.offsetMax = Vector2.zero;

            var crystalText = UIFactory.CreateLabel(hudRoot.transform, "Crystal", "Кристалл: 0", 18, TextAnchor.UpperLeft);
            crystalText.rectTransform.anchorMin = new Vector2(0.15f, 0.8f);
            crystalText.rectTransform.anchorMax = new Vector2(0.3f, 0.85f);
            crystalText.rectTransform.offsetMin = Vector2.zero;
            crystalText.rectTransform.offsetMax = Vector2.zero;

            var essenceText = UIFactory.CreateLabel(hudRoot.transform, "Essence", "Эссенция: 0", 18, TextAnchor.UpperLeft);
            essenceText.rectTransform.anchorMin = new Vector2(0.31f, 0.8f);
            essenceText.rectTransform.anchorMax = new Vector2(0.46f, 0.85f);
            essenceText.rectTransform.offsetMin = Vector2.zero;
            essenceText.rectTransform.offsetMax = Vector2.zero;

            var buildText = UIFactory.CreateLabel(hudRoot.transform, "Build", "Билд:", 17, TextAnchor.UpperLeft);
            buildText.rectTransform.anchorMin = new Vector2(0.02f, 0.74f);
            buildText.rectTransform.anchorMax = new Vector2(0.55f, 0.79f);
            buildText.rectTransform.offsetMin = Vector2.zero;
            buildText.rectTransform.offsetMax = Vector2.zero;

            var killText = UIFactory.CreateLabel(hudRoot.transform, "Kills", "Убийств: 0", 18, TextAnchor.UpperRight);
            killText.rectTransform.anchorMin = new Vector2(0.7f, 0.86f);
            killText.rectTransform.anchorMax = new Vector2(0.98f, 0.91f);
            killText.rectTransform.offsetMin = Vector2.zero;
            killText.rectTransform.offsetMax = Vector2.zero;

            var hud = hudRoot.AddComponent<HUDController>();
            hud.Bind(health, xp, inventory, timer, build, killCounter, waveDirector, healthBar, xpBar, levelText, timerText, herbText, crystalText, essenceText, buildText, killText, waveText);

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

            CreateCauldronUI(canvas.transform, hudRoot, inventory, craftedRegistry, upgradeDatabase);

            var gameOverRoot = UIFactory.CreateOverlayPanel(
                canvas.transform,
                "Вы погибли",
                "Алхимик не успел найти идеальное зелье...",
                out var gameOverRestart,
                out var gameOverHub,
                "В хаб");
            var gameOver = gameOverRoot.AddComponent<GameOverPanel>();
            gameOver.Initialize(gameOverRoot, gameOverRestart, gameOverHub);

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
            bg.color = new Color(0.05f, 0.04f, 0.08f, 0.92f);

            var title = UIFactory.CreateLabel(hubRoot.transform, "Title", "Лаборатория алхимика", 34, TextAnchor.UpperCenter);
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.88f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.96f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            var hint = UIFactory.CreateLabel(hubRoot.transform, "Hint", "Собери ингредиенты, смешай в котле (порядок важен), затем иди в портал (E) или нажми «В бой!»", 18, TextAnchor.UpperCenter);
            hint.color = new Color(0.75f, 0.78f, 0.85f);
            hint.rectTransform.anchorMin = new Vector2(0.08f, 0.82f);
            hint.rectTransform.anchorMax = new Vector2(0.92f, 0.88f);
            hint.rectTransform.offsetMin = Vector2.zero;
            hint.rectTransform.offsetMax = Vector2.zero;

            var inventoryLabel = UIFactory.CreateLabel(hubRoot.transform, "Inventory", "", 20, TextAnchor.UpperLeft);
            inventoryLabel.rectTransform.anchorMin = new Vector2(0.06f, 0.74f);
            inventoryLabel.rectTransform.anchorMax = new Vector2(0.94f, 0.8f);
            inventoryLabel.rectTransform.offsetMin = Vector2.zero;
            inventoryLabel.rectTransform.offsetMax = Vector2.zero;

            var slot1 = UIFactory.CreateLabel(hubRoot.transform, "Slot1", "Слот 1: —", 22, TextAnchor.MiddleCenter);
            slot1.rectTransform.anchorMin = new Vector2(0.15f, 0.62f);
            slot1.rectTransform.anchorMax = new Vector2(0.45f, 0.68f);
            slot1.rectTransform.offsetMin = Vector2.zero;
            slot1.rectTransform.offsetMax = Vector2.zero;

            var slot2 = UIFactory.CreateLabel(hubRoot.transform, "Slot2", "Слот 2: —", 22, TextAnchor.MiddleCenter);
            slot2.rectTransform.anchorMin = new Vector2(0.55f, 0.62f);
            slot2.rectTransform.anchorMax = new Vector2(0.85f, 0.68f);
            slot2.rectTransform.offsetMin = Vector2.zero;
            slot2.rectTransform.offsetMax = Vector2.zero;

            var cauldronLabel = UIFactory.CreateLabel(hubRoot.transform, "Cauldron", "~ КОТЁЛ ~", 28, TextAnchor.MiddleCenter);
            cauldronLabel.color = new Color(0.7f, 0.45f, 1f);
            cauldronLabel.rectTransform.anchorMin = new Vector2(0.3f, 0.48f);
            cauldronLabel.rectTransform.anchorMax = new Vector2(0.7f, 0.56f);
            cauldronLabel.rectTransform.offsetMin = Vector2.zero;
            cauldronLabel.rectTransform.offsetMax = Vector2.zero;

            var status = UIFactory.CreateLabel(hubRoot.transform, "Status", "Добавь два ингредиента и сварите зелье.", 18, TextAnchor.MiddleCenter);
            status.rectTransform.anchorMin = new Vector2(0.1f, 0.38f);
            status.rectTransform.anchorMax = new Vector2(0.9f, 0.44f);
            status.rectTransform.offsetMin = Vector2.zero;
            status.rectTransform.offsetMax = Vector2.zero;

            var recipes = UIFactory.CreateLabel(hubRoot.transform, "Recipes", "", 16, TextAnchor.UpperLeft);
            recipes.rectTransform.anchorMin = new Vector2(0.06f, 0.08f);
            recipes.rectTransform.anchorMax = new Vector2(0.52f, 0.36f);
            recipes.rectTransform.offsetMin = Vector2.zero;
            recipes.rectTransform.offsetMax = Vector2.zero;

            var brewBtn = CreateHubButton(hubRoot.transform, "Сварить", new Vector2(0.62f, 0.22f), new Color(0.35f, 0.55f, 0.3f));
            var clearBtn = CreateHubButton(hubRoot.transform, "Очистить", new Vector2(0.78f, 0.22f), new Color(0.45f, 0.25f, 0.25f));
            var startBtn = CreateHubButton(hubRoot.transform, "В бой!", new Vector2(0.7f, 0.12f), new Color(0.45f, 0.25f, 0.65f));

            var panel = hubRoot.AddComponent<CauldronPanel>();
            panel.Initialize(hubRoot, hudRoot, inventoryLabel, slot1, slot2, status, recipes, brewBtn, clearBtn, startBtn, inventory, registry, database);
        }

        static Button CreateHubButton(Transform parent, string label, Vector2 anchor, Color color)
        {
            var go = new GameObject(label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(180, 46);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = Vector2.zero;

            go.AddComponent<Image>().color = color;
            var btn = go.AddComponent<Button>();

            var txt = UIFactory.CreateLabel(go.transform, "Text", label, 20, TextAnchor.MiddleCenter);
            txt.rectTransform.anchorMin = Vector2.zero;
            txt.rectTransform.anchorMax = Vector2.one;
            txt.rectTransform.offsetMin = Vector2.zero;
            txt.rectTransform.offsetMax = Vector2.zero;

            return btn;
        }
    }
}
