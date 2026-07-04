using Alchemist.Core;
using Alchemist.Player;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Enemies
{
    public class EnemyProjectileBehavior : MonoBehaviour
    {
        public float damage = 1f;

        void Start()
        {
            Destroy(gameObject, 5f);
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
            {
                Destroy(gameObject);
                return;
            }

            GameVfxManager.EnsureExists();
            GameVfxManager.Instance.SpawnTrail(transform.position, new Color(1f, 0.75f, 0.1f), 0.12f);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (other.TryGetComponent<PlayerHealth>(out var health))
                {
                    health.TakeDamage(damage);
                }
                Destroy(gameObject);
            }
        }
    }
}
