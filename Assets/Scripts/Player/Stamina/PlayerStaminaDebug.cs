#if UNITY_EDITOR

using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Editor-only testing component for the player stamina system.
    /// Logs stamina changes, exhaustion, and recovery events
    /// without requiring a HUD.
    /// </summary>
    [RequireComponent(typeof(PlayerStamina))]
    public sealed class PlayerStaminaDebug : MonoBehaviour
    {
        private PlayerStamina _stamina;

        /// <summary>
        /// Retrieves the player stamina component for event monitoring.
        /// </summary>
        private void Awake()
        {
            _stamina = GetComponent<PlayerStamina>();
        }

        /// <summary>
        /// Subscribes to stamina events when the component is enabled.
        /// </summary>
        private void OnEnable()
        {
            _stamina.StaminaChanged += OnStaminaChanged;
            _stamina.Exhausted += OnExhausted;
            _stamina.Recovered += OnRecovered;
        }

        /// <summary>
        /// Unsubscribes from stamina events when the component is disabled.
        /// </summary>
        private void OnDisable()
        {
            _stamina.StaminaChanged -= OnStaminaChanged;
            _stamina.Exhausted -= OnExhausted;
            _stamina.Recovered -= OnRecovered;
        }

        /// <summary>
        /// Logs the current and maximum stamina values.
        /// </summary>
        /// <param name="current">The player's current stamina.</param>
        /// <param name="maximum">The player's maximum stamina.</param>
        private void OnStaminaChanged(float current, float maximum)
        {
            Debug.Log($"Stamina: {current:F1}/{maximum:F1}");
        }

        /// <summary>
        /// Logs when the player becomes exhausted.
        /// </summary>
        private void OnExhausted()
        {
            Debug.Log("Player exhausted.");
        }

        /// <summary>
        /// Logs when the player recovers from exhaustion.
        /// </summary>
        private void OnRecovered()
        {
            Debug.Log("Player recovered.");
        }
    }
}

#endif