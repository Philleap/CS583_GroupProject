#if UNITY_EDITOR

using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Logs stamina events during Editor testing.
    /// </summary>
    [RequireComponent(typeof(PlayerStamina))]
    public sealed class PlayerStaminaDebug : MonoBehaviour
    {
        private PlayerStamina _stamina;

        private void Awake()
        {
            _stamina = GetComponent<PlayerStamina>();
        }

        private void OnEnable()
        {
            _stamina.StaminaChanged += OnStaminaChanged;
            _stamina.Exhausted += OnExhausted;
            _stamina.Recovered += OnRecovered;
        }

        private void OnDisable()
        {
            _stamina.StaminaChanged -= OnStaminaChanged;
            _stamina.Exhausted -= OnExhausted;
            _stamina.Recovered -= OnRecovered;
        }

        private void OnStaminaChanged(float current, float maximum)
        {
            Debug.Log($"Stamina: {current:F1}/{maximum:F1}");
        }

        private void OnExhausted()
        {
            Debug.Log("Player exhausted.");
        }

        private void OnRecovered()
        {
            Debug.Log("Player recovered.");
        }
    }
}

#endif