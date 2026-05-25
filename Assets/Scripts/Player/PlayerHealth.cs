using UnityEngine;
using System;

namespace Claude.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float regenDelay = 5f;
        [SerializeField] private float regenRate = 10f;

        [Header("Effects")]
        [SerializeField] private float hitFlashDuration = 0.3f;

        private float currentHealth;
        private float lastDamageTime;
        private bool isDead;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public float HealthPercent => currentHealth / maxHealth;
        public bool IsDead => isDead;

        public event Action<float> OnHealthChanged;
        public event Action OnPlayerDeath;
        public event Action<Vector3> OnDamageTaken;

        private void Start()
        {
            currentHealth = maxHealth;
        }

        private void Update()
        {
            if (isDead) return;

            // CoD-style health regeneration
            if (Time.time - lastDamageTime >= regenDelay && currentHealth < maxHealth)
            {
                currentHealth = Mathf.Min(maxHealth, currentHealth + regenRate * Time.deltaTime);
                OnHealthChanged?.Invoke(HealthPercent);
            }
        }

        public void TakeDamage(float damage, Vector3 hitDirection)
        {
            if (isDead) return;

            currentHealth -= damage;
            lastDamageTime = Time.time;

            OnHealthChanged?.Invoke(HealthPercent);
            OnDamageTaken?.Invoke(hitDirection);

            if (currentHealth <= 0)
            {
                currentHealth = 0;
                Die();
            }
        }

        private void Die()
        {
            isDead = true;
            OnPlayerDeath?.Invoke();
            Debug.Log("Player has died!");
        }

        public void Heal(float amount)
        {
            if (isDead) return;
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(HealthPercent);
        }

        public void Revive()
        {
            isDead = false;
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(HealthPercent);
        }
    }
}
