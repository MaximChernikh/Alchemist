using System;
using System.Collections;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] float maxHealth = 6f;
        [SerializeField] float invulnerabilityDuration = 0.5f;

        float currentHealth;
        float invulnerabilityEndTime = -999f;
        bool isDead;
        SpriteRenderer spriteRenderer;
        Coroutine invulnerabilityCoroutine;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
        public bool IsInvulnerable => Time.time < invulnerabilityEndTime;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDeath;

        void Awake()
        {
            currentHealth = maxHealth;
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void OnEnable()
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            invulnerabilityEndTime = -999f;
            isDead = false;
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

        void ApplyDamage(float amount)
        {
            if (isDead)
                return;

            currentHealth = Mathf.Max(0f, currentHealth - amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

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

        public void SetRegen(float amountPerSecond)
        {
            if (amountPerSecond <= 0f || currentHealth >= maxHealth)
                return;

            Heal(amountPerSecond * Time.deltaTime);
        }
    }
}
