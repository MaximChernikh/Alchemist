using Alchemist.Core;
using Alchemist.Enemies;
using Alchemist.Utils;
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

        private SpriteRenderer sr;

        private static readonly System.Collections.Generic.Queue<Projectile> Pool = new System.Collections.Generic.Queue<Projectile>();

        public static Projectile Spawn(Projectile prefab, Vector3 position, Quaternion rotation)
        {
            while (Pool.Count > 0)
            {
                var proj = Pool.Dequeue();
                if (proj != null)
                {
                    proj.transform.position = position;
                    proj.transform.rotation = rotation;
                    proj.gameObject.SetActive(true);
                    return proj;
                }
            }
            var go = Instantiate(prefab.gameObject, position, rotation);
            go.SetActive(true);
            return go.GetComponent<Projectile>();
        }

        public void Recycle()
        {
            gameObject.SetActive(false);
            Pool.Enqueue(this);
        }

        public void Initialize(Vector2 dir, float dmg, bool slow = false)
        {
            direction = dir.normalized;
            damage = dmg;
            applySlow = slow;
            spawnTime = Time.time;

            sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = Alchemist.Utils.SpriteFactory.CreatePotionSprite(
                    slow ? Alchemist.Progression.PotionType.IceDraught : Alchemist.Progression.PotionType.FireFlask,
                    slow ? new Color(0.45f, 0.85f, 1f) : new Color(1f, 0.45f, 0.15f)
                );
                sr.color = Color.white;
            }

            Transform shadowTrans = transform.Find("Shadow");
            if (shadowTrans == null)
            {
                var shadowGo = new GameObject("Shadow");
                shadowGo.transform.SetParent(transform, false);
                shadowGo.transform.localPosition = new Vector3(0f, -0.2f, 0f);
                var shadowSR = shadowGo.AddComponent<SpriteRenderer>();
                shadowSR.sprite = Alchemist.Utils.SpriteFactory.CreateShadow(new Color(0f, 0f, 0f, 0.35f), 16, 8);
                shadowSR.sortingOrder = sr != null ? sr.sortingOrder - 1 : 4;
            }
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            transform.position += (Vector3)(direction * speed * Time.deltaTime);
            transform.Rotate(0f, 0f, (applySlow ? -180f : 360f) * Time.deltaTime);

            GameVfxManager.EnsureExists();
            GameVfxManager.Instance.SpawnTrail(
                transform.position,
                applySlow ? new Color(0.45f, 0.85f, 1f, 0.5f) : new Color(1f, 0.45f, 0.15f, 0.5f),
                0.15f
            );

            if (Time.time - spawnTime >= lifetime)
                Recycle();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                if (other.TryGetComponent<Enemy>(out var enemy))
                {
                    enemy.TakeDamage(damage);

                    if (applySlow && other.TryGetComponent<EnemyAI>(out var ai))
                        ai.ApplySlow(slowMultiplier, slowDuration);
                }
                Recycle();
            }
            else if (other.TryGetComponent<Alchemist.Core.DestructibleObstacle>(out var obstacle))
            {
                obstacle.TakeDamage(damage);
                Recycle();
            }
        }
    }
}
