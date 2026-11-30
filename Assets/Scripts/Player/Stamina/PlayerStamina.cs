using StarterAssets;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Tracks player stamina and consumes it while sprinting.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(StarterAssetsInputs))]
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

        /// <summary>
        /// Gets the player's maximum stamina.
        /// </summary>
        public float MaxStamina => maxStamina;

        /// <summary>
        /// Gets the player's current stamina.
        /// </summary>
        public float CurrentStamina => _currentStamina;

        private void Awake()
        {
            _input = GetComponent<StarterAssetsInputs>();
            _currentStamina = maxStamina;
        }

        private void Update()
        {
            if (!_input.sprint || _input.move.sqrMagnitude <= 0.01f)
            {
                return;
            }

            _currentStamina = Mathf.Max(
                0f,
                _currentStamina - sprintDrainRate * Time.deltaTime
            );
        }
    }
}