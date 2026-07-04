using Alchemist.Pickups;
using Alchemist.Progression;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Core
{
    public class DestructibleObstacle : MonoBehaviour
    {
        float maxHealth = 1f;
        float currentHealth;
        GameObject ingredientPickupPrefab;
        GameObject heartPickupPrefab;
        SpriteRenderer spriteRenderer;

        void Awake()
        {
            currentHealth = maxHealth;
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Start()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = SpriteFactory.CreateBoxSprite(32f);
                spriteRenderer.color = Color.white;
            }

            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.3f, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.4f), 24, 12);
            shadowSR.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder - 1 : 1;
        }

        public void Initialize(GameObject ingredientTemplate, GameObject heartTemplate)
        {
            ingredientPickupPrefab = ingredientTemplate;
            heartPickupPrefab = heartTemplate;
        }

        public void TakeDamage(float amount)
        {
            currentHealth -= amount;
            if (currentHealth <= 0f)
            {
                Break();
            }
        }

        void Break()
        {
            GameVfxManager.EnsureExists();
            GameVfxManager.Instance.SpawnBurst(transform.position, 8, new Color(0.4f, 0.25f, 0.15f), 0.2f);

            var roll = Random.value;
            if (roll < 0.02f) // 2% Heart
            {
                if (heartPickupPrefab != null)
                {
                    var heartGo = Instantiate(heartPickupPrefab, transform.position, Quaternion.identity);
                    heartGo.SetActive(true);
                }
            }
            else if (roll < 0.22f) // 20% Ingredient (22% total: 0.02 to 0.22 is 20%)
            {
                if (ingredientPickupPrefab != null)
                {
                    var type = (IngredientType)Random.Range(0, 3);
                    var ingGo = Instantiate(ingredientPickupPrefab, transform.position, Quaternion.identity);
                    ingGo.SetActive(true);
                    ingGo.GetComponent<IngredientPickup>()?.SetType(type);
                }
            }

            Destroy(gameObject);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Break();
            }
        }
    }
}
