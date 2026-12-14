#if UNITY_EDITOR

using UnityEngine;
using UnityEngine.InputSystem;

namespace Omission.Player
{
    /// <summary>
    /// Editor-only testing component for the player health system.
    /// Provides keyboard shortcuts for simulating damage and healing
    /// without requiring enemies or interactable objects.
    /// </summary>
    /// <remarks>
    /// H: Apply configured damage.
    /// J: Apply configured healing.
    /// </remarks>
    [RequireComponent(typeof(PlayerHealth))]
    public sealed class PlayerHealthDebug : MonoBehaviour
    {
        [Header("Debug Settings")]
        [Tooltip("Amount of damage applied when pressing H.")]
        [SerializeField, Min(0f)]
        private float damageAmount = 25f;

        [Tooltip("Amount of health restored when pressing J.")]
        [SerializeField, Min(0f)]
        private float healAmount = 25f;

        private PlayerHealth _playerHealth;

        /// <summary>
        /// Caches required components and initializes local state.
        /// </summary>
        private void Awake()
        {
            _playerHealth = GetComponent<PlayerHealth>();
        }

        /// <summary>
        /// Restores active event subscriptions and component state.
        /// </summary>
        private void OnEnable()
        {
            if (_playerHealth == null)
            {
                _playerHealth = GetComponent<PlayerHealth>();
            }
    
            _playerHealth.HealthChanged += OnHealthChanged;
            _playerHealth.Damaged += OnDamaged;
            _playerHealth.Healed += OnHealed;
            _playerHealth.Died += OnPlayerDied;
        }

        /// <summary>
        /// Handles editor shortcuts for applying damage and healing.
        /// </summary>
        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }
    
            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                _playerHealth.TakeDamage(damageAmount);
            }
    
            if (Keyboard.current.jKey.wasPressedThisFrame)
            {
                _playerHealth.Heal(healAmount);
            }
        }

        /// <summary>
        /// Releases active subscriptions or resets component state.
        /// </summary>
        private void OnDisable()
        {
            if (_playerHealth == null)
            {
                return;
            }
    
            _playerHealth.HealthChanged -= OnHealthChanged;
            _playerHealth.Damaged -= OnDamaged;
            _playerHealth.Healed -= OnHealed;
            _playerHealth.Died -= OnPlayerDied;
        }

        /// <summary>
        /// Logs the resulting health whenever health changes.
        /// </summary>
        /// <param name="current">Current resource value.</param>
        /// <param name="maximum">Maximum resource value.</param>
        private void OnHealthChanged(float current, float maximum)
        {
            Debug.Log($"[Health Event] {current}/{maximum}");
        }

        /// <summary>
        /// Logs the requested damage amount.
        /// </summary>
        /// <param name="amount">Requested amount.</param>
        private void OnDamaged(float amount)
        {
            Debug.Log($"[Damage Event] {amount} damage requested.");
        }

        /// <summary>
        /// Logs the requested healing amount.
        /// </summary>
        /// <param name="amount">Requested amount.</param>
        private void OnHealed(float amount)
        {
            Debug.Log($"[Healing Event] {amount} healing requested.");
        }

        /// <summary>
        /// Logs when the player dies.
        /// </summary>
        private void OnPlayerDied()
        {
            Debug.Log("[Death Event] Player died.");
        }
    }
}

#endif