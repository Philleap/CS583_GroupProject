using System;
using Omission.Common;
using UnityEngine;
using UnityEngine.AI;

namespace Omission.Enemy
{
    /// <summary>
    /// Manages enemy health and coordinates death across enemy systems.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyHealth : MonoBehaviour, IDamageable
    {
        public event Action<float, float> HealthChanged;
        public event Action<float> Damaged;
        public event Action Died;

        [Header("Health")]
        [SerializeField, Min(1f)]
        private float maxHealth = 100f;

        [SerializeField]
        private float currentHealth;

        private Enemy_AI ai;
        private Enemy_Attack attack;
        private Enemy_Animation animationController;
        private NavMeshAgent agent;
        private Collider bodyCollider;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public bool IsDead => currentHealth <= 0f;

        private void Awake()
        {
            currentHealth = maxHealth;

            ai = GetComponent<Enemy_AI>();
            attack = GetComponent<Enemy_Attack>();
            animationController = GetComponent<Enemy_Animation>();
            agent = GetComponent<NavMeshAgent>();
            bodyCollider = GetComponent<Collider>();
        }

        /// <summary>
        /// Applies valid damage and triggers death once at zero health.
        /// </summary>
        /// <param name="amount">The amount of damage to apply.</param>
        public void TakeDamage(float amount)
        {
            if (amount <= 0f || float.IsNaN(amount) ||
                float.IsInfinity(amount) || IsDead)
            {
                return;
            }

            currentHealth = Mathf.Max(0f, currentHealth - amount);

            Damaged?.Invoke(amount);
            HealthChanged?.Invoke(currentHealth, maxHealth);

            if (IsDead)
            {
                Die();
            }
            else if (animationController != null &&
                     (attack == null || !attack.IsAttacking))
            {
                animationController.PlayHit();
            }
        }

        /// <summary>
        /// Stops enemy gameplay behavior while preserving the death animation.
        /// </summary>
        private void Die()
        {
            if (ai != null)
                ai.enabled = false;

            if (attack != null)
            {
                attack.CancelAttack();
                attack.enabled = false;
            }

            if (agent != null &&
                agent.isActiveAndEnabled &&
                agent.isOnNavMesh)
            {
                agent.ResetPath();
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
            }

            if (animationController != null)
                animationController.PlayDeath();

            if (bodyCollider != null)
                bodyCollider.enabled = false;

            Died?.Invoke();
        }
    }
}