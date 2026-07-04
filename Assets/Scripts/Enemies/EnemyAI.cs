using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 4.4f;
        [SerializeField] float separationRadius = 1.0f;
        [SerializeField] float separationForce = 3.5f;

        static readonly Collider2D[] separationBuffer = new Collider2D[10];

        Transform player;
        Rigidbody2D rb;
        Enemy enemyComponent;
        float speedMultiplier = 1f;
        float slowEndTime;
        float shootTimer;
        float knockbackEndTime;
        Vector2 knockbackVelocity;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            enemyComponent = GetComponent<Enemy>();
        }

        void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
            
            // Randomize initial shoot timer to de-synchronize archers
            shootTimer = Random.Range(0.5f, 2f);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm != null && !gm.IsPlaying)
                return;

            if (Time.time >= slowEndTime && speedMultiplier < 1f)
                speedMultiplier = 1f;

            if (enemyComponent != null && enemyComponent.Kind == EnemyKind.Archer && player != null)
            {
                shootTimer -= Time.deltaTime;
                if (shootTimer <= 0f)
                {
                    shootTimer = 2f;
                    ShootArrow();
                }
            }
        }

        void FixedUpdate()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            if (Time.time < knockbackEndTime)
            {
                rb.linearVelocity = knockbackVelocity;
                return;
            }

            if (player == null)
                return;

            bool isArcher = enemyComponent != null && enemyComponent.Kind == EnemyKind.Archer;
            float dist = Vector2.Distance(player.position, transform.position);

            if (isArcher && dist <= 5f)
            {
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                Vector2 dir = (player.position - transform.position).normalized;
                var separation = CalculateSeparation();
                var combined = (dir + separation).normalized;
                rb.linearVelocity = combined * moveSpeed * speedMultiplier;
            }
        }

        void ShootArrow()
        {
            if (player == null)
                return;

            var arrow = new GameObject("ArcherArrow");
            arrow.transform.position = transform.position;
            arrow.layer = LayerMask.NameToLayer(GameLayers.Enemy);

            var sr = arrow.AddComponent<SpriteRenderer>();
            // Small yellow-orange square projectile
            sr.sprite = Alchemist.Utils.SpriteFactory.CreateSquare(new Color(1f, 0.75f, 0.1f), 12, 32f);
            sr.color = Color.white;
            sr.sortingOrder = 6;

            var col = arrow.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.2f, 0.2f);

            var rb2d = arrow.AddComponent<Rigidbody2D>();
            rb2d.bodyType = RigidbodyType2D.Dynamic;
            rb2d.gravityScale = 0f;

            var dir = (player.position - transform.position).normalized;
            rb2d.linearVelocity = dir * 6.5f;

            var behavior = arrow.AddComponent<EnemyProjectileBehavior>();
            behavior.damage = 1f; // Hits for 1 cell
        }

        public void ApplySlow(float multiplier, float duration)
        {
            speedMultiplier = Mathf.Clamp(multiplier, 0.1f, 1f);
            slowEndTime = Time.time + duration;
        }

        public void ApplyKnockback(Vector2 direction, float force, float duration)
        {
            knockbackVelocity = direction * force;
            knockbackEndTime = Time.time + duration;
        }

        public void SetMoveSpeed(float speed)
        {
            moveSpeed = speed;
        }

        Vector2 CalculateSeparation()
        {
            var filter = new ContactFilter2D();
            filter.SetLayerMask(GameLayers.EnemyMask);
            filter.useTriggers = true;
            var count = Physics2D.OverlapCircle(transform.position, separationRadius, filter, separationBuffer);
            var separation = Vector2.zero;

            for (var i = 0; i < count; i++)
            {
                var other = separationBuffer[i];
                if (other == null || other.gameObject == gameObject)
                    continue;

                var away = (Vector2)(transform.position - other.transform.position);
                var dist = away.magnitude;
                if (dist > 0f && dist < separationRadius)
                    separation += away.normalized * (1f - dist / separationRadius);
            }

            return separation * separationForce;
        }
    }
}
