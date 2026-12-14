using System;
using StarterAssets;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Manages player stamina consumption, regeneration, and exhaustion.
    /// Restricts sprinting through the existing third-person controller
    /// without modifying Unity Starter Assets.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(StarterAssetsInputs))]
    [RequireComponent(typeof(PlayerMovementController))]
    public sealed class PlayerStamina : MonoBehaviour
    {
        /// <summary>
        /// Raised whenever the player's stamina changes.
        /// The first argument is current stamina; the second is maximum stamina.
        /// Does not fire during initial stamina setup.
        /// </summary>
        public event Action<float, float> StaminaChanged;

        /// <summary>
        /// Raised when stamina reaches zero and sprinting becomes unavailable.
        /// Fires once per exhaustion cycle.
        /// </summary>
        public event Action Exhausted;

        /// <summary>
        /// Raised when stamina reaches the configured recovery threshold
        /// and sprinting becomes available again.
        /// Does not require stamina to be fully regenerated.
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

        private PlayerMovementController _controller;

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

        /// <summary>
        /// Initializes component references and starts the player at full stamina.
        /// Preserves the controller's configured sprint speed for later restoration.
        /// </summary>
        private void Awake()
        {
            _input = GetComponent<StarterAssetsInputs>();
            _controller = GetComponent<PlayerMovementController>();
            _health = GetComponent<PlayerHealth>();

            _originalSprintSpeed = _controller.SprintSpeed;
            _currentStamina = maxStamina;
        }

        /// <summary>
        /// Restores the sprint restriction when the component is re-enabled
        /// while the player is exhausted.
        /// </summary>
        private void OnEnable()
        {
            if (_controller != null && _isExhausted)
            {
                _controller.SprintSpeed = _controller.MoveSpeed;
            }
        }

        /// <summary>
        /// Updates stamina consumption, regeneration, and exhaustion recovery.
        /// Stops processing when the player is dead.
        /// </summary>
        private void Update()
        {
            if (_health is not null && _health.IsDead)
            {
                return;
            }

            // Sprinting requires both sprint input and movement input.
            // Exhausted players cannot consume additional stamina.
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

                if (!Mathf.Approximately(_currentStamina, previousStamina))
                {
                    StaminaChanged?.Invoke(_currentStamina, maxStamina);
                }

                // Each frame of active sprinting resets the regeneration delay.
                _regenerationTimer = regenerationDelay;

                if (_currentStamina <= 0f)
                {
                    Exhaust();
                }

                return;
            }

            // Regeneration remains paused until the delay has elapsed.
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

                if (!Mathf.Approximately(_currentStamina, previousStamina))
                {
                    StaminaChanged?.Invoke(_currentStamina, maxStamina);
                }
            }

            // Recovery uses a fraction of maximum stamina rather than
            // requiring a full refill, preventing rapid sprint toggling.
            if (_isExhausted &&
                _currentStamina >= maxStamina * recoveryThreshold)
            {
                Recover();
            }
        }

        /// <summary>
        /// Restores the controller's original sprint speed when this
        /// component is disabled.
        /// </summary>
        private void OnDisable()
        {
            if (_controller != null)
            {
                _controller.SprintSpeed = _originalSprintSpeed;
            }
        }

        /// <summary>
        /// Restricts sprinting when stamina is depleted and raises
        /// the exhaustion event.
        /// </summary>
        private void Exhaust()
        {
            _isExhausted = true;

            // Preserve walking by matching sprint speed to movement speed.
            _controller.SprintSpeed = _controller.MoveSpeed;

            Exhausted?.Invoke();
        }

        /// <summary>
        /// Restores the controller's original sprint speed and raises
        /// the recovery event.
        /// </summary>
        private void Recover()
        {
            _isExhausted = false;
            _controller.SprintSpeed = _originalSprintSpeed;

            Recovered?.Invoke();
        }
    }
}