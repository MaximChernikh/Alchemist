using Alchemist.Core;
using Alchemist.Enemies;
using UnityEngine;

namespace Alchemist.Combat
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 12f;
        [SerializeField] float lifetime = 3f;
        [SerializeField] bool applySlow;
        [SerializeField] float slowMultiplier = 0.5f;
        [SerializeField] float slowDuration = 2f;

        float damage;
        Vector2 direction;
        float spawnTime;

        public void Initialize(Vector2 dir, float dmg, bool slow = false)
        {
            direction = dir.normalized;
            damage = dmg;
            applySlow = slow;
            spawnTime = Time.time;
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            transform.position += (Vector3)(direction * speed * Time.deltaTime);

            if (Time.time - spawnTime >= lifetime)
                Destroy(gameObject);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Enemy"))
                return;

            if (other.TryGetComponent<Enemy>(out var enemy))
            {
                enemy.TakeDamage(damage);

                if (applySlow && other.TryGetComponent<EnemyAI>(out var ai))
                    ai.ApplySlow(slowMultiplier, slowDuration);
            }

            Destroy(gameObject);
        }
    }
}
