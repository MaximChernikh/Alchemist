using System.Collections.Generic;
using Alchemist.Core;
using Alchemist.Enemies;
using Alchemist.Player;
using Alchemist.Progression;
using UnityEngine;

namespace Alchemist.Combat
{
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] GameObject projectilePrefab;

        Transform playerTransform;
        PlayerBuild build;
        GameObject poisonVfxPrefab;
        readonly Dictionary<PotionType, float> nextFireTimes = new();

        public void Initialize(Transform player, PlayerBuild playerBuild, GameObject projectileTemplate, GameObject poisonVfxTemplate = null)
        {
            playerTransform = player;
            build = playerBuild;
            projectilePrefab = projectileTemplate;
            poisonVfxPrefab = poisonVfxTemplate;
        }

        void Update()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (build == null || playerTransform == null)
                return;

            foreach (var type in build.GetActivePotions())
            {
                var def = build.GetDefinition(type);
                var level = build.GetLevel(type);
                if (def == null || level <= 0)
                    continue;

                switch (type)
                {
                    case PotionType.FireFlask:
                    case PotionType.IceDraught:
                        FireProjectiles(type, def, level);
                        break;
                    case PotionType.PoisonCloud:
                        FireArea(type, def, level);
                        break;
                }
            }
        }

        void FireProjectiles(PotionType type, PotionUpgrade def, int level)
        {
            if (!CanFire(type, def.GetCooldown(level)))
                return;

            var count = def.GetProjectileCount(level);
            var enemies = FindEnemies();

            for (var i = 0; i < count; i++)
            {
                var target = i < enemies.Count ? enemies[i] : enemies.Count > 0 ? enemies[0] : null;
                if (target == null)
                    break;

                var dir = (target.position - playerTransform.position).normalized;
                if (dir.sqrMagnitude < 0.01f)
                    dir = Random.insideUnitCircle.normalized;

                SpawnProjectile(dir, def.GetDamage(level), type == PotionType.IceDraught);
            }
        }

        void FireArea(PotionType type, PotionUpgrade def, int level)
        {
            if (!CanFire(type, def.GetCooldown(level)))
                return;

            var hits = Physics2D.OverlapCircleAll(playerTransform.position, def.GetRadius(level), GameLayers.EnemyMask);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<Enemy>(out var enemy))
                    enemy.TakeDamage(def.GetDamage(level));
            }

            SpawnPoisonVfx(def.GetRadius(level));
        }

        void SpawnPoisonVfx(float radius)
        {
            if (poisonVfxPrefab == null || playerTransform == null)
                return;

            var vfx = Instantiate(poisonVfxPrefab, playerTransform.position, Quaternion.identity);
            vfx.SetActive(true);
            vfx.GetComponent<PoisonCloudVfx>()?.Play(radius, new Color(0.35f, 0.9f, 0.35f, 0.5f));
        }

        bool CanFire(PotionType type, float cooldown)
        {
            if (!nextFireTimes.TryGetValue(type, out var nextTime))
                nextTime = 0f;

            if (Time.time < nextTime)
                return false;

            nextFireTimes[type] = Time.time + cooldown;
            return true;
        }

        void SpawnProjectile(Vector2 direction, float damage, bool slow)
        {
            var go = Instantiate(projectilePrefab, playerTransform.position, Quaternion.identity);
            go.SetActive(true);

            if (slow && go.TryGetComponent<SpriteRenderer>(out var sr))
                sr.color = new Color(0.4f, 0.85f, 1f);

            var projectile = go.GetComponent<Projectile>();
            projectile.Initialize(direction, damage, slow);
        }

        List<Transform> FindEnemies()
        {
            var enemies = GameObject.FindGameObjectsWithTag("Enemy");
            var list = new List<Transform>(enemies.Length);

            foreach (var enemy in enemies)
            {
                if (enemy == null)
                    continue;
                list.Add(enemy.transform);
            }

            list.Sort((a, b) =>
            {
                var distA = (a.position - playerTransform.position).sqrMagnitude;
                var distB = (b.position - playerTransform.position).sqrMagnitude;
                return distA.CompareTo(distB);
            });

            return list;
        }
    }
}
