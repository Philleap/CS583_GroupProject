using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField, Min(1f)]
    private float _maxHealth = 100f;

    [SerializeField]
    private float _currentHealth;

    public float MaxHealth => _maxHealth;
    public float CurrentHealth => _currentHealth;

    public bool IsDead => _currentHealth <= 0f;

    private void Awake()
    {
        _currentHealth = _maxHealth;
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
            $"Health: {_currentHealth}/{_maxHealth}"
        );
    }
    
#if UNITY_EDITOR
    [ContextMenu("Test/Take 25 Damage")]
    private void TestDamage()
    {
        TakeDamage(25f);
    }
#endif
}