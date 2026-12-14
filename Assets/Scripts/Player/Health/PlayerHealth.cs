using Omission.Common;
using System;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Manages the player's health, damage, healing, and death state.
    /// Provides events for other gameplay systems to react to health changes.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        /// <summary>
        /// Raised whenever the player's health changes.
        /// The first argument is current health; the second is maximum health.
        /// Does not fire during initial health setup.
        /// </summary>
        public event Action<float, float> HealthChanged;

        /// <summary>
        /// Raised when the player successfully receives damage.
        /// Reports the requested damage amount, which may exceed
        /// the actual health lost when health reaches zero.
        /// </summary>
        public event Action<float> Damaged;

        /// <summary>
        /// Raised when the player successfully receives healing.
        /// Reports the requested healing amount, which may exceed
        /// the actual health restored when maximum health is reached.
        /// </summary>
        public event Action<float> Healed;

        /// <summary>
        /// Raised once when the player's health reaches zero.
        /// </summary>
        public event Action Died;

        [Header("Health")]
        [Tooltip("Maximum player health. Current health is initialized to this value.")]
        [SerializeField, Min(1f)]
        private float maxHealth = 100f;

        [Tooltip("Current player health. Initialized automatically at runtime.")]
        [SerializeField]
        private float _currentHealth;

        [Header("Death")]
        [Tooltip("Animator controlling the player's visible character.")]
        [SerializeField]
        private Animator playerAnimator;

        [Tooltip("Components to disable when the player dies, such as movement and input controllers.")]
        [SerializeField]
        private Behaviour[] disableOnDeath = Array.Empty<Behaviour>();

        /// <summary>
        /// Gets the player's configured maximum health.
        /// </summary>
        public float MaxHealth => maxHealth;

        /// <summary>
        /// Gets the player's current health.
        /// </summary>
        public float CurrentHealth => _currentHealth;

        /// <summary>
        /// Gets whether the player has died.
        /// A player is considered dead when health reaches zero.
        /// </summary>
        public bool IsDead => _currentHealth <= 0f;

        /// <summary>
        /// Initializes current health to the configured maximum.
        /// </summary>
        private void Awake()
        {
            _currentHealth = maxHealth;
        }

        /// <summary>
        /// Applies damage to the player, clamping current health to zero.
        /// Invalid damage amounts and damage received after death are ignored.
        /// Triggers the death handler when health reaches zero.
        /// </summary>
        /// <param name="amount">The amount of damage to apply.</param>
        public void TakeDamage(float amount)
        {
            if (amount <= 0f || float.IsNaN(amount) ||
                float.IsInfinity(amount) || IsDead)
            {
                return;
            }
    
            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
    
            Debug.Log(
                $"Player took {amount} damage. " +
                $"Health: {_currentHealth}/{maxHealth}"
            );
    
            Damaged?.Invoke(amount);
            HealthChanged?.Invoke(_currentHealth, maxHealth);
    
            if (IsDead)
            {
                Die();
            }
        }

        /// <summary>
        /// Restores player health without exceeding maximum health.
        /// Invalid healing amounts, healing at full health, and
        /// healing after death are ignored.
        /// </summary>
        /// <param name="amount">The amount of health to restore.</param>
        public void Heal(float amount)
        {
            if (amount <= 0f || float.IsNaN(amount) ||
                float.IsInfinity(amount) || IsDead ||
                _currentHealth >= maxHealth)
            {
                return;
            }
    
            _currentHealth = Mathf.Min(maxHealth, _currentHealth + amount);
    
            Debug.Log(
                $"Player healed {amount}. " +
                $"Health: {_currentHealth}/{maxHealth}"
            );
    
            Healed?.Invoke(amount);
            HealthChanged?.Invoke(_currentHealth, maxHealth);
        }

        /// <summary>
        /// Handles player death by resetting animation parameters,
        /// disabling configured gameplay components, and notifying listeners.
        /// </summary>
        private void Die()
        {
            Debug.Log("Player has died.");
    
            // Stop the Starter Assets locomotion state before disabling its controller.
            // Keep the Animator enabled so it can transition back to idle.
            if (playerAnimator != null)
            {
                playerAnimator.SetFloat("Speed", 0f);
                playerAnimator.SetFloat("MotionSpeed", 0f);
    
                playerAnimator.SetBool("Jump", false);
                playerAnimator.SetBool("FreeFall", false);
                playerAnimator.SetBool("Grounded", true);
            }
    
            if (disableOnDeath != null)
            {
                foreach (Behaviour component in disableOnDeath)
                {
                    if (component != null && component != this)
                    {
                        component.enabled = false;
                    }
                }
            }

            Died?.Invoke();
        }
    }
}
