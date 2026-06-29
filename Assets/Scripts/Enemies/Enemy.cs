using Alchemist.Core;
using Alchemist.Player;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Enemies
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] float maxHealth = 20f;
        [SerializeField] int xpReward = 3;
        [SerializeField] float ingredientDropChance = 0.3f;
        [SerializeField] float contactDamagePerSecond = 10f;

        float currentHealth;
        EnemySpawner spawner;
        EnemyKind kind = EnemyKind.Slime;
        Color baseColor = new(0.85f, 0.2f, 0.2f);
        SpriteRenderer spriteRenderer;

        public float CurrentHealth => currentHealth;
        public EnemyKind Kind => kind;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Initialize(EnemySpawner owner, EnemyKind enemyKind, float healthMultiplier = 1f)
        {
            spawner = owner;
            kind = enemyKind;
            ApplyKindStats(healthMultiplier);
            currentHealth = maxHealth;
        }

        void ApplyKindStats(float healthMultiplier)
        {
            switch (kind)
            {
                case EnemyKind.Swarm:
                    maxHealth = 12f * healthMultiplier;
                    xpReward = 2;
                    contactDamagePerSecond = 8f;
                    baseColor = new Color(1f, 0.55f, 0.2f);
                    transform.localScale = Vector3.one * 0.75f;
                    if (TryGetComponent<EnemyAI>(out var swarmAi))
                        swarmAi.SetMoveSpeed(3.6f);
                    break;
                case EnemyKind.Brute:
                    maxHealth = 45f * healthMultiplier;
                    xpReward = 6;
                    contactDamagePerSecond = 14f;
                    ingredientDropChance = 0.45f;
                    baseColor = new Color(0.55f, 0.15f, 0.15f);
                    transform.localScale = Vector3.one * 1.35f;
                    if (TryGetComponent<EnemyAI>(out var bruteAi))
                        bruteAi.SetMoveSpeed(1.6f);
                    break;
                default:
                    maxHealth = 20f * healthMultiplier;
                    xpReward = 3;
                    contactDamagePerSecond = 10f;
                    baseColor = new Color(0.85f, 0.2f, 0.2f);
                    transform.localScale = Vector3.one;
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
            spawner?.OnEnemyDied(transform.position, xpReward, ingredientDropChance, kind);
            Destroy(gameObject);
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            if (other.TryGetComponent<PlayerHealth>(out var health))
                health.TakeDamage(contactDamagePerSecond * Time.deltaTime);
        }
    }
}
