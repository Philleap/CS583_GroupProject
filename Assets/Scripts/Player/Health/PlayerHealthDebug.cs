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
    
    private void OnEnable()
    {
        _playerHealth = GetComponent<PlayerHealth>();

        _playerHealth.HealthChanged += OnHealthChanged;
        _playerHealth.Damaged += OnDamaged;
        _playerHealth.Healed += OnHealed;
        _playerHealth.Died += OnPlayerDied;
    }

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
    
    private void OnHealthChanged(float current, float maximum)
    {
        Debug.Log($"[Health Event] {current}/{maximum}");
    }

    private void OnDamaged(float amount)
    {
        Debug.Log($"[Damage Event] {amount} HP lost.");
    }

    private void OnHealed(float amount)
    {
        Debug.Log($"[Healing Event] {amount} HP restored.");
    }

    private void OnPlayerDied()
    {
        Debug.Log("[Death Event] Player died.");
    }
}

#endif