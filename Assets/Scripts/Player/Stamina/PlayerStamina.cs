using StarterAssets;
using System;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Manages stamina consumption, regeneration, and sprint restrictions.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(StarterAssetsInputs))]
    [RequireComponent(typeof(ThirdPersonController))]
    public sealed class PlayerStamina : MonoBehaviour
    {
        /// <summary>
        /// Raised whenever stamina changes.
        /// Provides current and maximum stamina.
        /// </summary>
        public event Action<float, float> StaminaChanged;

        /// <summary>
        /// Raised when stamina reaches zero and sprinting is restricted.
        /// </summary>
        public event Action Exhausted;

        /// <summary>
        /// Raised when sufficient stamina has regenerated to allow sprinting.
        /// </summary>
        public event Action Recovered;
        
        [Header("Stamina")]
        [Tooltip("Maximum stamina available to the player.")]
        [SerializeField, Min(1f)]
        private float maxStamina = 100f;

        [Tooltip("Stamina consumed per second while sprinting.")]
        [SerializeField, Min(0f)]
        private float sprintDrainRate = 20f;

        [Tooltip("Stamina restored per second when regenerating.")]
        [SerializeField, Min(0f)]
        private float regenerationRate = 15f;

        [Tooltip("Seconds to wait after sprinting before stamina regenerates.")]
        [SerializeField, Min(0f)]
        private float regenerationDelay = 1.5f;

        [Tooltip("Fraction of maximum stamina required to recover from exhaustion.")]
        [SerializeField, Range(0.01f, 1f)]
        private float recoveryThreshold = 0.25f;

        [Tooltip("Current stamina. Initialized automatically at runtime.")]
        [SerializeField]
        private float _currentStamina;

        private StarterAssetsInputs _input;
        private ThirdPersonController _controller;
        
        private PlayerHealth _health;

        private float _originalSprintSpeed;
        private float _regenerationTimer;
        private bool _isExhausted;

        /// <summary>
        /// Gets the player's maximum stamina.
        /// </summary>
        public float MaxStamina => maxStamina;

        /// <summary>
        /// Gets the player's current stamina.
        /// </summary>
        public float CurrentStamina => _currentStamina;

        /// <summary>
        /// Gets whether the player is exhausted and unable to sprint.
        /// </summary>
        public bool IsExhausted => _isExhausted;

        private void Awake()
        {
            _input = GetComponent<StarterAssetsInputs>();
            _controller = GetComponent<ThirdPersonController>();
            _health = GetComponent<PlayerHealth>();

            _originalSprintSpeed = _controller.SprintSpeed;
            _currentStamina = maxStamina;
        }

        private void OnEnable()
        {
            if (_controller != null && _isExhausted)
            {
                _controller.SprintSpeed = _controller.MoveSpeed;
            }
        }
        
        private void OnDisable()
        {
            if (_controller != null)
            {
                _controller.SprintSpeed = _originalSprintSpeed;
            }
        }

        private void Update()
        {
            if (_health != null && _health.IsDead)
            {
                return;
            }
            
            bool isSprinting =
                !_isExhausted &&
                _input.sprint &&
                _input.move.sqrMagnitude > 0.01f;

            if (isSprinting)
            {
                float previousStamina = _currentStamina;

                _currentStamina = Mathf.Max(
                    0f,
                    _currentStamina - sprintDrainRate * Time.deltaTime
                );

                if (_currentStamina != previousStamina)
                {
                    StaminaChanged?.Invoke(_currentStamina, maxStamina);
                }

                _regenerationTimer = regenerationDelay;

                if (_currentStamina <= 0f)
                {
                    Exhaust();
                }

                return;
            }

            if (_regenerationTimer > 0f)
            {
                _regenerationTimer -= Time.deltaTime;
                return;
            }

            if (_currentStamina < maxStamina)
            {
                float previousStamina = _currentStamina;

                _currentStamina = Mathf.Min(
                    maxStamina,
                    _currentStamina + regenerationRate * Time.deltaTime
                );

                if (_currentStamina != previousStamina)
                {
                    StaminaChanged?.Invoke(_currentStamina, maxStamina);
                }
            }

            if (_isExhausted &&
                _currentStamina >= maxStamina * recoveryThreshold)
            {
                Recover();
            }
        }

        /// <summary>
        /// Restricts sprinting when stamina is depleted.
        /// </summary>
        private void Exhaust()
        {
            _isExhausted = true;
            _controller.SprintSpeed = _controller.MoveSpeed;
            
            Exhausted?.Invoke();
        }

        /// <summary>
        /// Restores sprinting after sufficient stamina has regenerated.
        /// </summary>
        private void Recover()
        {
            _isExhausted = false;
            _controller.SprintSpeed = _originalSprintSpeed;
            
            Recovered?.Invoke();
        }
    }
}