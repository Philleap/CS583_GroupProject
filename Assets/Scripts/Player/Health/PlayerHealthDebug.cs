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

    [SerializeField, Min(0f)]
    private float healAmount = 25f;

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

        // H: Simulate damage.
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            _playerHealth.TakeDamage(damageAmount);
        }

        // J: Simulate healing.
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            _playerHealth.Heal(healAmount);
        }
    }
}

#endif