using Omission.Common;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Temporary damageable target used to verify firearm behavior.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FirearmTestTarget : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)]
        private float maxHealth = 100f;

        [SerializeField]
        private float _currentHealth;

        /// <summary>
        /// Initializes current health to the configured maximum.
        /// </summary>
        private void Awake()
        {
            _currentHealth = maxHealth;
        }

        /// <summary>
        /// Applies valid damage to the test target and deactivates it when health reaches zero.
        /// </summary>
        /// <param name="amount">Requested amount.</param>
        public void TakeDamage(float amount)
        {
            if (amount <= 0f ||
                float.IsNaN(amount) ||
                float.IsInfinity(amount) ||
                _currentHealth <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Max(
                0f,
                _currentHealth - amount
            );

            Debug.Log(
                $"Target health: {_currentHealth}/{maxHealth}"
            );

            if (_currentHealth <= 0f)
            {
                Debug.Log("Test target destroyed.");
                gameObject.SetActive(false);
            }
        }
    }
}