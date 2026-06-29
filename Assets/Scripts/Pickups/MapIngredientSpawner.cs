using Alchemist.Core;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Pickups
{
    public class MapIngredientSpawner : MonoBehaviour
    {
        [SerializeField] int initialCount = 22;
        [SerializeField] int maxOnMap = 28;
        [SerializeField] float respawnInterval = 35f;
        [SerializeField] float arenaHalfSize = 36f;

        GameObject ingredientTemplate;
        float respawnTimer;
        bool active;

        public void Initialize(GameObject template)
        {
            ingredientTemplate = template;
        }

        public void SetActive(bool value) => active = value;

        public void ClearPickups()
        {
            var pickups = FindObjectsByType<IngredientPickup>(FindObjectsSortMode.None);
            foreach (var pickup in pickups)
                Destroy(pickup.gameObject);
        }

        public void PopulateArena()
        {
            ClearPickups();
            for (var i = 0; i < initialCount; i++)
                SpawnRandom();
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
            if (!active || GameManager.Instance == null || !GameManager.Instance.IsPlaying)
                return;

            respawnTimer -= Time.deltaTime;
            if (respawnTimer > 0f)
                return;

            respawnTimer = respawnInterval;
            var current = FindObjectsByType<IngredientPickup>(FindObjectsSortMode.None).Length;
            if (current >= maxOnMap)
                return;

            SpawnRandom();
            SpawnRandom();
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

            var type = (IngredientType)Random.Range(0, 3);
            var go = Instantiate(ingredientTemplate, position, Quaternion.identity);
            go.SetActive(true);
            go.GetComponent<IngredientPickup>()?.SetType(type);
        }
    }
}
