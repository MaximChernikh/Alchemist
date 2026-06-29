using Alchemist.Core;
using Alchemist.Player;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Enemies
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] float maxHealth = 28f;
        [SerializeField] int xpReward = 3;
        [SerializeField] float ingredientDropChance = 0.35f;
        [SerializeField] float contactDamagePerSecond = 22f;
        [SerializeField] int bonusIngredientDrops;

        float currentHealth;
        EnemySpawner spawner;
        EnemyKind kind = EnemyKind.Slime;
        Color baseColor = new(0.85f, 0.2f, 0.2f);
        SpriteRenderer spriteRenderer;

        public float CurrentHealth => currentHealth;
        public EnemyKind Kind => kind;
        public int BonusIngredientDrops => bonusIngredientDrops;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Initialize(EnemySpawner owner, EnemyKind enemyKind, float healthMultiplier = 1f)
        {
            spawner = owner;
            kind = enemyKind;
            bonusIngredientDrops = 0;
            ApplyKindStats(healthMultiplier);
            currentHealth = maxHealth;
        }

        void ApplyKindStats(float healthMultiplier)
        {
            switch (kind)
            {
                case EnemyKind.Swarm:
                    maxHealth = 18f * healthMultiplier;
                    xpReward = 2;
                    contactDamagePerSecond = 18f;
                    ingredientDropChance = 0.25f;
                    baseColor = new Color(1f, 0.55f, 0.2f);
                    transform.localScale = Vector3.one * 0.8f;
                    if (TryGetComponent<EnemyAI>(out var swarmAi))
                        swarmAi.SetMoveSpeed(5.4f);
                    break;
                case EnemyKind.Brute:
                    maxHealth = 65f * healthMultiplier;
                    xpReward = 7;
                    contactDamagePerSecond = 32f;
                    ingredientDropChance = 0.85f;
                    bonusIngredientDrops = 1;
                    baseColor = new Color(0.55f, 0.15f, 0.15f);
                    transform.localScale = Vector3.one * 1.4f;
                    if (TryGetComponent<EnemyAI>(out var bruteAi))
                        bruteAi.SetMoveSpeed(3.1f);
                    break;
                case EnemyKind.Elite:
                    maxHealth = 110f * healthMultiplier;
                    xpReward = 12;
                    contactDamagePerSecond = 40f;
                    ingredientDropChance = 1f;
                    bonusIngredientDrops = 2;
                    baseColor = new Color(0.45f, 0.1f, 0.55f);
                    transform.localScale = Vector3.one * 1.55f;
                    if (TryGetComponent<EnemyAI>(out var eliteAi))
                        eliteAi.SetMoveSpeed(3.8f);
                    break;
                default:
                    maxHealth = 28f * healthMultiplier;
                    xpReward = 3;
                    contactDamagePerSecond = 22f;
                    ingredientDropChance = 0.35f;
                    baseColor = new Color(0.85f, 0.2f, 0.2f);
                    transform.localScale = Vector3.one;
                    if (TryGetComponent<EnemyAI>(out var slimeAi))
                        slimeAi.SetMoveSpeed(4.4f);
                    break;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = SpriteFactory.CreateSquare(baseColor, 32, 32f);
                spriteRenderer.color = baseColor;
            }
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f)
                return;

            currentHealth -= amount;
            FlashHit();

            if (currentHealth <= 0f)
                Die();
        }

        void FlashHit()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.white;
                CancelInvoke(nameof(ResetColor));
                Invoke(nameof(ResetColor), 0.08f);
            }
        }

        void ResetColor()
        {
            if (spriteRenderer != null)
                spriteRenderer.color = baseColor;
        }

        void Die()
        {
            spawner?.OnEnemyDied(transform.position, xpReward, ingredientDropChance, kind, bonusIngredientDrops);
            Destroy(gameObject);
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            if (other.TryGetComponent<PlayerHealth>(out var health))
                health.TakeContinuousDamage(contactDamagePerSecond);
        }
    }
}
