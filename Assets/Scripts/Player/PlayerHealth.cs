using System;
using Alchemist.Core;
using UnityEngine;

namespace Alchemist.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] float maxHealth = 100f;
        [SerializeField] float contactDamageCooldown = 0.5f;

        float currentHealth;
        float lastDamageTime = -999f;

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

        public void TakeDamage(float amount)
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
                return;

            if (Time.time - lastDamageTime < contactDamageCooldown)
                return;

            lastDamageTime = Time.time;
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
