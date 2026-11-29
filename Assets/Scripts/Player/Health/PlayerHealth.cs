using System;
using UnityEngine;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public sealed class PlayerHealth : MonoBehaviour
{
    public event Action<float, float> HealthChanged;
    public event Action<float> Damaged;
    public event Action<float> Healed;
    public event Action Died;
    
    [Header("Health:")]
    [SerializeField, Min(1f)]
    private float maxHealth = 100f;

    [SerializeField]
    private float _currentHealth;
    
    [Header("Death")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Behaviour[] disableOnDeath;
    
    public float MaxHealth => maxHealth;
    public float CurrentHealth => _currentHealth;

    public bool IsDead => _currentHealth <= 0f;

    private void Awake()
    {
        _currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f || float.IsNaN(amount) ||
            float.IsInfinity(amount) || IsDead)
        {
            return;
        }

        _currentHealth = Mathf.Max(0f, _currentHealth - amount);

        Debug.Log(
            $"Player took {amount} damage. " +
            $"Health: {_currentHealth}/{maxHealth}"
        );

        Damaged?.Invoke(amount);
        HealthChanged?.Invoke(_currentHealth, maxHealth);

        if (IsDead)
        {
            Die();
        }
    }
    
    public void Heal(float amount)
    {
        if (amount <= 0f || float.IsNaN(amount) ||
            float.IsInfinity(amount) || IsDead ||
            _currentHealth >= maxHealth)
        {
            return;
        }

        _currentHealth = Mathf.Min(maxHealth, _currentHealth + amount);

        Debug.Log(
            $"Player healed {amount}. " +
            $"Health: {_currentHealth}/{maxHealth}"
        );

        Healed?.Invoke(amount);
        HealthChanged?.Invoke(_currentHealth, maxHealth);
    }
    
    private void Die()
    {
        Debug.Log("Player has died.");

        if (playerAnimator is not null)
        {
            playerAnimator.SetFloat("Speed", 0f);
            playerAnimator.SetFloat("MotionSpeed", 0f);

            playerAnimator.SetBool("Jump", false);
            playerAnimator.SetBool("FreeFall", false);
            playerAnimator.SetBool("Grounded", true);
        }

        foreach (Behaviour component in disableOnDeath)
        {
            if (component is not null && component != this)
            {
                component.enabled = false;
            }
        }
        
        Died?.Invoke();
    }
}