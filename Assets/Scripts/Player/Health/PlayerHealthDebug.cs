#if UNITY_EDITOR

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(PlayerHealth))]
public sealed class PlayerHealthDebug : MonoBehaviour
{
    [Header("Debug Settings")]
    [SerializeField, Min(0f)]
    private float damageAmount = 25f;

    private PlayerHealth _playerHealth;

    private void Awake()
    {
        _playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        // Press H to simulate taking damage.
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            _playerHealth.TakeDamage(damageAmount);
        }
    }
}

#endif