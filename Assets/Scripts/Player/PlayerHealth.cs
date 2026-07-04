using System;
using System.Collections;
using Alchemist.Core;
using Alchemist.Utils;
using UnityEngine;

namespace Alchemist.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] float maxHealth = 6f;
        [SerializeField] float invulnerabilityDuration = 0.5f;

        float currentHealth;
        int shield;
        float invulnerabilityEndTime = -999f;
        bool isDead;
        SpriteRenderer spriteRenderer;
        Coroutine invulnerabilityCoroutine;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public int Shield => shield;
        public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
        public bool IsInvulnerable => Time.time < invulnerabilityEndTime;
        public int ShieldPoints { get => shield; private set => shield = value; }
        public int MaxShieldPoints { get; private set; } = 1;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDeath;

        GameObject shieldVisual;

        void Awake()
        {
            currentHealth = maxHealth;
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Start()
        {
            shieldVisual = new GameObject("ShieldVisual");
            shieldVisual.transform.SetParent(transform, false);
            var sr = shieldVisual.AddComponent<SpriteRenderer>();
            sr.sprite = Alchemist.Utils.SpriteFactory.CreateCircle(new Color(0.3f, 0.85f, 1f, 0.4f), 36, 32f);
            sr.sortingOrder = 9;
            shieldVisual.transform.localScale = Vector3.one * 1.25f;
            UpdateShieldVisual();
        }

        void UpdateShieldVisual()
        {
            if (shieldVisual != null)
                shieldVisual.SetActive(ShieldPoints > 0);
        }

        void OnEnable()
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            shield = 0;
            invulnerabilityEndTime = -999f;
            isDead = false;
            UpdateShieldVisual();
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            if (spriteRenderer != null)
                spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
        }

        /// <summary>Урон от контакта с врагами — с проверкой неуязвимости.</summary>
        public void TakeContinuousDamage(float damagePerSecond)
        {
            if (isDead)
                return;

            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (damagePerSecond <= 0f)
                return;

            if (IsInvulnerable)
                return;

            ApplyDamage(damagePerSecond * Time.fixedDeltaTime);
        }

        /// <summary>Разовый удар — мгновенно применяет урон и активирует неуязвимость.</summary>
        public void TakeDamage(float amount)
        {
            if (isDead)
                return;

            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (amount <= 0f)
                return;

            if (IsInvulnerable)
                return;

            ApplyDamage(amount);
        }

        void Update()
        {
            if (shieldVisual != null && shieldVisual.activeSelf)
            {
                shieldVisual.transform.Rotate(0f, 0f, 60f * Time.deltaTime);
            }
        }

        void ApplyDamage(float amount)
        {
            if (isDead)
                return;

            if (ShieldPoints > 0)
            {
                ShieldPoints = Mathf.Max(0, ShieldPoints - 1);
                UpdateShieldVisual();
                
                GameVfxManager.EnsureExists();
                GameVfxManager.Instance.ShakeCamera(0.2f, 0.2f);
                GameVfxManager.Instance.SpawnBurst(transform.position, 12, new Color(0.3f, 0.85f, 1f), 0.2f);
                
                // trigger standard 0.5s invulnerability and flash effect
                invulnerabilityEndTime = Time.time + invulnerabilityDuration;
                if (invulnerabilityCoroutine != null)
                    StopCoroutine(invulnerabilityCoroutine);
                invulnerabilityCoroutine = StartCoroutine(InvulnerabilityEffect());
                OnHealthChanged?.Invoke(currentHealth, maxHealth); // notify HUD
                return;
            }

            currentHealth = Mathf.Max(0f, currentHealth - amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            GameVfxManager.EnsureExists();
            GameVfxManager.Instance.ShakeCamera(0.3f, 0.35f);
            GameVfxManager.Instance.SpawnBurst(transform.position, 10, Color.red, 0.22f);
            DamageNumber.Create(transform.position, $"-{Mathf.RoundToInt(amount)}", Color.red);

            if (currentHealth <= 0f)
            {
                isDead = true;
                GameManager.Instance?.SetState(GameState.GameOver);
                OnDeath?.Invoke();
                return;
            }

            // Активируем неуязвимость на 0.5 сек
            invulnerabilityEndTime = Time.time + invulnerabilityDuration;
            
            // Визуальный эффект — полупрозрачный спрайт
            if (invulnerabilityCoroutine != null)
                StopCoroutine(invulnerabilityCoroutine);
            invulnerabilityCoroutine = StartCoroutine(InvulnerabilityEffect());
        }

        IEnumerator InvulnerabilityEffect()
        {
            if (spriteRenderer != null)
            {
                float elapsed = 0f;
                while (elapsed < invulnerabilityDuration)
                {
                    elapsed += Time.deltaTime;
                    // Мигание: от полупрозрачного к полному и обратно
                    float alpha = 0.5f + 0.5f * Mathf.Sin(elapsed / invulnerabilityDuration * Mathf.PI * 4f);
                    spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
                    yield return null;
                }
                // Возвращаемся в полную видимость
                spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
            }
            else
            {
                yield return new WaitForSeconds(invulnerabilityDuration);
            }
        }

        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void AddShield(int amount)
        {
            shield += amount;
            UpdateShieldVisual();
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void SetRegen(float amountPerSecond)
        {
            if (amountPerSecond <= 0f || currentHealth >= maxHealth)
                return;

            Heal(amountPerSecond * Time.deltaTime);
        }
    }
}
