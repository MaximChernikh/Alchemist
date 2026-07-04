using System.Collections.Generic;
using Alchemist.Core;
using Alchemist.Enemies;
using Alchemist.Player;
using Alchemist.Progression;
using Alchemist.Utils;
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
        float lastShieldRechargeTime;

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
                    case PotionType.ShieldPotion:
                        RechargeShield(def, level);
                        break;
                    case PotionType.Shockwave:
                        CastShockwave(def, level);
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

            GameVfxManager.EnsureExists();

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

            var prefabComp = poisonVfxPrefab.GetComponent<PoisonCloudVfx>();
            var vfx = PoisonCloudVfx.Spawn(prefabComp, playerTransform.position);
            vfx.Play(radius, new Color(0.35f, 0.9f, 0.35f, 0.5f));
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
            var prefabComp = projectilePrefab.GetComponent<Projectile>();
            var projectile = Projectile.Spawn(prefabComp, playerTransform.position, Quaternion.identity);
            
            var go = projectile.gameObject;
            if (slow && go.TryGetComponent<SpriteRenderer>(out var sr))
                sr.color = new Color(0.4f, 0.85f, 1f);
            else if (!slow && go.TryGetComponent<SpriteRenderer>(out sr))
                sr.color = Color.white;

            projectile.Initialize(direction, damage, slow);
        }

        void RechargeShield(PotionUpgrade def, int level)
        {
            float cooldown = def.GetCooldown(level);
            if (playerTransform != null && playerTransform.TryGetComponent<PlayerHealth>(out var health))
            {
                if (health.ShieldPoints < health.MaxShieldPoints && Time.time >= lastShieldRechargeTime + cooldown)
                {
                    health.AddShield(1);
                    lastShieldRechargeTime = Time.time;
                }
            }
        }

        void CastShockwave(PotionUpgrade def, int level)
        {
            if (!CanFire(PotionType.Shockwave, def.GetCooldown(level)))
                return;

            GameVfxManager.EnsureExists();

            var hits = Physics2D.OverlapCircleAll(playerTransform.position, def.GetRadius(level), GameLayers.EnemyMask);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<Enemy>(out var enemy))
                {
                    var away = (enemy.transform.position - playerTransform.position).normalized;
                    if (away.sqrMagnitude < 0.01f)
                        away = Random.insideUnitCircle.normalized;

                    enemy.TakeDamage(def.GetDamage(level));
                    enemy.GetComponent<EnemyAI>()?.ApplyKnockback(away, 12f, 0.25f);
                }
            }

            if (poisonVfxPrefab != null)
            {
                var prefabComp = poisonVfxPrefab.GetComponent<PoisonCloudVfx>();
                var vfx = PoisonCloudVfx.Spawn(prefabComp, playerTransform.position);
                vfx.Play(def.GetRadius(level), new Color(0.3f, 0.8f, 1f, 0.5f));
            }
        }

        List<Transform> FindEnemies()
        {
            var all = EnemyRegistry.All;
            var list = new List<Transform>(all.Count);

            for (var i = 0; i < all.Count; i++)
            {
                if (all[i] != null)
                    list.Add(all[i]);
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
