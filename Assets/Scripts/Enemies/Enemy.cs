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

        private Vector3 baseScale = Vector3.one;
        private float bobTimer;

        public float CurrentHealth => currentHealth;
        public EnemyKind Kind => kind;
        public int BonusIngredientDrops => bonusIngredientDrops;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Start()
        {
            // Create shadow under the enemy
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            float shadowY = -0.3f;
            if (kind == EnemyKind.MiniBoss)
                shadowY = -0.15f;
            else if (kind == EnemyKind.Elite)
                shadowY = -0.2f;
            else if (kind == EnemyKind.Brute)
                shadowY = -0.2f;
            shadowGo.transform.localPosition = new Vector3(0f, shadowY, 0f);
            var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
            shadowSR.sprite = SpriteFactory.CreateEnemyShadow(24, 12);
            shadowSR.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder - 1 : 1;
            
            // Randomize timer offset to de-synchronize
            bobTimer = Random.Range(0f, 10f);
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            bobTimer += Time.deltaTime * 6.5f;

            // Bouncy squash/stretch only for Slimes
            if (kind == EnemyKind.Slime)
            {
                if (TryGetComponent<Rigidbody2D>(out var rb) && rb.linearVelocity.sqrMagnitude > 0.05f)
                {
                    float squash = 1f + Mathf.Sin(bobTimer) * 0.15f;
                    float stretch = 1f - Mathf.Sin(bobTimer) * 0.15f;
                    transform.localScale = new Vector3(baseScale.x * stretch, baseScale.y * squash, 1f);
                }
                else
                {
                    // Idle breathing
                    float breathe = 1f + Mathf.Sin(bobTimer * 0.5f) * 0.04f;
                    transform.localScale = new Vector3(baseScale.x, baseScale.y * breathe, 1f);
                }
            }
            else
            {
                transform.localScale = baseScale;
            }
        }

        public void Initialize(EnemySpawner owner, EnemyKind enemyKind, float healthMultiplier = 1f)
        {
            spawner = owner;
            kind = enemyKind;
            bonusIngredientDrops = 0;
            ApplyKindStats(healthMultiplier);
            currentHealth = maxHealth;
            EnemyRegistry.Register(transform);
        }

        public float MaxHealth => maxHealth;

        void ApplyKindStats(float healthMultiplier)
        {
            switch (kind)
            {
                case EnemyKind.Swarm:
                    maxHealth = 20f * healthMultiplier;
                    xpReward = 2;
                    contactDamagePerSecond = 16f;
                    ingredientDropChance = 0.02f;
                    baseColor = new Color(1f, 0.55f, 0.2f);
                    transform.localScale = Vector3.one * 0.8f;
                    if (TryGetComponent<EnemyAI>(out var swarmAi))
                        swarmAi.SetMoveSpeed(2.0f);
                    break;
                case EnemyKind.Brute:
                    maxHealth = 72f * healthMultiplier;
                    xpReward = 7;
                    contactDamagePerSecond = 28f;
                    ingredientDropChance = 0.10f;
                    bonusIngredientDrops = 1;
                    baseColor = new Color(0.55f, 0.15f, 0.15f);
                    transform.localScale = Vector3.one * 1.4f;
                    if (TryGetComponent<EnemyAI>(out var bruteAi))
                        bruteAi.SetMoveSpeed(0.8f);
                    break;
                case EnemyKind.Elite:
                    maxHealth = 125f * healthMultiplier;
                    xpReward = 12;
                    contactDamagePerSecond = 35f;
                    ingredientDropChance = 0.20f;
                    bonusIngredientDrops = 2;
                    baseColor = new Color(0.45f, 0.1f, 0.55f);
                    transform.localScale = Vector3.one * 1.55f;
                    if (TryGetComponent<EnemyAI>(out var eliteAi))
                        eliteAi.SetMoveSpeed(1.4f);
                    break;
                case EnemyKind.Archer:
                    maxHealth = 32f * healthMultiplier;
                    xpReward = 4;
                    contactDamagePerSecond = 10f;
                    ingredientDropChance = 0.03f;
                    baseColor = new Color(0.85f, 0.65f, 0.15f);
                    transform.localScale = Vector3.one;
                    if (TryGetComponent<EnemyAI>(out var archerAi))
                        archerAi.SetMoveSpeed(1.0f);
                    break;
                case EnemyKind.MiniBoss:
                    maxHealth = 600f * healthMultiplier;
                    xpReward = 50;
                    contactDamagePerSecond = 40f;
                    ingredientDropChance = 1f;
                    bonusIngredientDrops = 3;
                    baseColor = new Color(0.95f, 0.1f, 0.6f);
                    transform.localScale = Vector3.one * 2.2f;
                    if (TryGetComponent<EnemyAI>(out var bossAi))
                        bossAi.SetMoveSpeed(1.0f);
                    break;
                default:
                    maxHealth = 32f * healthMultiplier;
                    xpReward = 3;
                    contactDamagePerSecond = 20f;
                    ingredientDropChance = 0.03f;
                    baseColor = new Color(0.85f, 0.2f, 0.2f);
                    transform.localScale = Vector3.one;
                    if (TryGetComponent<EnemyAI>(out var slimeAi))
                        slimeAi.SetMoveSpeed(1.2f);
                    break;
            }

            baseScale = transform.localScale;

            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = SpriteFactory.CreateEnemySprite(kind, baseColor);
                if (kind == EnemyKind.Elite)
                    spriteRenderer.color = new Color(0.7f, 0.45f, 1.0f, 1f);
                else
                    spriteRenderer.color = Color.white;
            }
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f)
                return;

            currentHealth -= amount;
            FlashHit();

            // Spawn floating damage numbers!
            var isCrit = amount > 20f;
            var numColor = isCrit ? new Color(1f, 0.35f, 0.1f) : new Color(0.92f, 0.92f, 0.95f);
            var prefix = isCrit ? "💥 " : "";
            Alchemist.Utils.DamageNumber.Create(transform.position, prefix + Mathf.RoundToInt(amount).ToString(), numColor);

            // Spawn hit sparks
            GameVfxManager.EnsureExists();
            GameVfxManager.Instance.SpawnBurst(transform.position, isCrit ? 10 : 5, numColor, isCrit ? 0.3f : 0.15f);

            if (currentHealth <= 0f)
                Die();
        }

        void FlashHit()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.red; // flash red is cooler than white in some games, or we can use white
                CancelInvoke(nameof(ResetColor));
                Invoke(nameof(ResetColor), 0.1f);
            }
        }

        void ResetColor()
        {
            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;
        }

        void Die()
        {
            EnemyRegistry.Unregister(transform);
            spawner?.OnEnemyDied(transform.position, xpReward, ingredientDropChance, kind, bonusIngredientDrops);
            
            // Death particles!
            GameVfxManager.EnsureExists();
            GameVfxManager.Instance.SpawnBurst(transform.position, 12, baseColor, 0.25f);
            
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            EnemyRegistry.Unregister(transform);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            if (other.TryGetComponent<PlayerHealth>(out var health))
            {
                var damage = contactDamagePerSecond * Time.fixedDeltaTime;
                damage = Mathf.Max(1f, damage);
                health.TakeDamage(damage);
            }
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
