using Alchemist.Core;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class MapIngredientSpawner : MonoBehaviour
    {
        [SerializeField] float arenaHalfSize = 36f;

        GameObject ingredientTemplate;
        GameObject heartTemplate;
        GameObject chestTemplate;
        GameObject destructibleTemplate;
        bool active;

        void Start()
        {
            arenaHalfSize = GameBootstrap.ArenaHalfSize - 4f;
        }

        public void Initialize(GameObject template, GameObject heart, GameObject chest, GameObject destructible)
        {
            ingredientTemplate = template;
            heartTemplate = heart;
            chestTemplate = chest;
            destructibleTemplate = destructible;
        }

        public void SetActive(bool value) => active = value;

        public void ClearPickups()
        {
            var pickups = FindObjectsByType<IngredientPickup>(FindObjectsInactive.Exclude);
            foreach (var pickup in pickups)
                Destroy(pickup.gameObject);

            var hearts = FindObjectsByType<HeartPickup>(FindObjectsInactive.Exclude);
            foreach (var h in hearts)
                Destroy(h.gameObject);

            var chests = FindObjectsByType<ChestPickup>(FindObjectsInactive.Exclude);
            foreach (var c in chests)
                Destroy(c.gameObject);

            var obstacles = FindObjectsByType<DestructibleObstacle>(FindObjectsInactive.Exclude);
            foreach (var o in obstacles)
                Destroy(o.gameObject);
        }

        public void PopulateArena()
        {
            ClearPickups();
            for (var i = 0; i < 15; i++) // Spawn slightly more destructibles (15) since map ingredients are gone!
                SpawnDestructible();
        }

        void SpawnDestructible()
        {
            if (destructibleTemplate == null)
                return;

            var pos = new Vector3(
                Random.Range(-arenaHalfSize + 3f, arenaHalfSize - 3f),
                Random.Range(-arenaHalfSize + 3f, arenaHalfSize - 3f),
                0f);

            var go = Instantiate(destructibleTemplate, pos, Quaternion.identity);
            go.SetActive(true);
        }

        public void PopulateHub(int count, float radius)
        {
            for (var i = 0; i < count; i++)
            {
                var pos = Random.insideUnitCircle * radius;
                SpawnAt(new Vector3(pos.x, pos.y, 0f));
            }
        }

        void Update()
        {
            // Do not spawn random ingredients over time during the run
        }

        void SpawnRandom()
        {
            var pos = new Vector3(
                Random.Range(-arenaHalfSize, arenaHalfSize),
                Random.Range(-arenaHalfSize, arenaHalfSize),
                0f);
            SpawnAt(pos);
        }

        void SpawnAt(Vector3 position)
        {
            if (ingredientTemplate == null)
                return;

            var gm = GameManager.Instance;
            bool forceIngredient = gm == null || gm.IsHub;

            var roll = Random.value;
            if (!forceIngredient && roll < 0.05f) // 5% chance
            {
                var pickRoll = Random.value;
                if (pickRoll < 0.4f && heartTemplate != null) // 2% Heart
                {
                    var go = Instantiate(heartTemplate, position, Quaternion.identity);
                    go.SetActive(true);
                }
                else if (chestTemplate != null) // 3% Chest
                {
                    var go = Instantiate(chestTemplate, position, Quaternion.identity);
                    go.SetActive(true);
                }
            }
            else
            {
                var type = (IngredientType)Random.Range(0, 3);
                var go = Instantiate(ingredientTemplate, position, Quaternion.identity);
                go.SetActive(true);
                go.GetComponent<IngredientPickup>()?.SetType(type);
            }
        }
    }
}
