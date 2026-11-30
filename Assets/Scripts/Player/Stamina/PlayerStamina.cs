using StarterAssets;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Tracks player stamina and restricts sprinting when exhausted.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(StarterAssetsInputs))]
    [RequireComponent(typeof(ThirdPersonController))]
    public sealed class PlayerStamina : MonoBehaviour
    {
        [Header("Stamina")]
        [Tooltip("Maximum stamina available to the player.")]
        [SerializeField, Min(1f)]
        private float maxStamina = 100f;

        [Tooltip("Stamina consumed per second while sprinting.")]
        [SerializeField, Min(0f)]
        private float sprintDrainRate = 20f;

        [Tooltip("Current stamina. Initialized automatically at runtime.")]
        [SerializeField]
        private float _currentStamina;

        private StarterAssetsInputs _input;
        private ThirdPersonController _controller;
        private float _originalSprintSpeed;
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
            if (_isExhausted ||
                !_input.sprint ||
                _input.move.sqrMagnitude <= 0.01f)
            {
                return;
            }

            _currentStamina = Mathf.Max(
                0f,
                _currentStamina - sprintDrainRate * Time.deltaTime
            );

            if (_currentStamina <= 0f)
            {
                Exhaust();
            }
        }

        /// <summary>
        /// Prevents further sprinting after stamina reaches zero.
        /// </summary>
        private void Exhaust()
        {
            _isExhausted = true;
            _controller.SprintSpeed = _controller.MoveSpeed;
        }
    }
}