using System;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] float maxHealth = 100f;
        [SerializeField] float hitDamageCooldown = 0.35f;

        float currentHealth;
        float lastHitDamageTime = -999f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDeath;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        void OnEnable()
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        /// <summary>Урон от контакта с врагами — без cooldown, накапливается каждый кадр.</summary>
        public void TakeContinuousDamage(float damagePerSecond)
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (damagePerSecond <= 0f)
                return;

            ApplyDamage(damagePerSecond * Time.deltaTime);
        }

        /// <summary>Разовый удар с небольшим cooldown.</summary>
        public void TakeDamage(float amount)
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (amount <= 0f)
                return;

            if (Time.time - lastHitDamageTime < hitDamageCooldown)
                return;

            lastHitDamageTime = Time.time;
            ApplyDamage(amount);
        }

        void ApplyDamage(float amount)
        {
            currentHealth = Mathf.Max(0f, currentHealth - amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0f)
            {
                GameManager.Instance?.SetState(GameState.GameOver);
                OnDeath?.Invoke();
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
