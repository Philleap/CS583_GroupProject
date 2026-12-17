using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Enemy_Pathfinding), typeof(Enemy_Perception))]
public class Enemy_Attack : MonoBehaviour
{
    [Header("Claw Attack")]
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float clawDamage = 20f;
    [SerializeField] private float clawHitDelay = 0.45f;
    [SerializeField] private float clawDuration = 0.9f;
    [SerializeField] private float clawCooldown = 1.5f;

    [Header("Charge Attack")]
    [SerializeField] private float chargeMinRange = 4f;
    [SerializeField] private float chargeMaxRange = 8f;
    [SerializeField] private float chargeSpeed = 7f;
    [SerializeField] private float chargeDamage = 30f;
    [SerializeField] private float chargeWindupTime = 1.2f;
    [SerializeField] private float chargeMaxTime = 1.5f;
    [SerializeField] private float chargeRecoveryTime = 1.1f;
    [SerializeField] private float chargeCooldown = 6f;

    private Enemy_Pathfinding pathfinding;
    private Enemy_Perception perception;
    private Enemy_Animation enemyAnimation;

    private bool isChargeAttack;
    private bool hasDealtDamage;
    private bool chargeStarted;
    private bool chargeFinished;
    private float attackTimer;
    private float chargeFinishTime;
    private float nextClawTime;
    private float nextChargeTime;

    public bool IsAttacking { get; private set; }
    public bool IsCharging => IsAttacking && isChargeAttack && chargeStarted && !chargeFinished;

    private void Awake()
    {
        pathfinding = GetComponent<Enemy_Pathfinding>();
        perception = GetComponent<Enemy_Perception>();
        enemyAnimation = GetComponent<Enemy_Animation>();
    }

    // The AI only requests an attack on a visible target.
    public bool TryStartAttack()
    {
        if (IsAttacking ||
            perception.PlayerTransform == null ||
            perception.PlayerHealth == null ||
            perception.PlayerHealth.IsDead)
        {
            return false;
        }

        Vector3 direction = perception.PlayerTransform.position - transform.position;
        direction.y = 0f;
        float playerDistance = direction.magnitude;

        if (playerDistance <= attackRange && Time.time >= nextClawTime)
            startAttack(false);
        else if (canCharge(playerDistance))
            startAttack(true);
        else
            return false;

        return true;
    }

    bool canCharge(float playerDistance)
    {
        if (Time.time < nextChargeTime || playerDistance < chargeMinRange || playerDistance > chargeMaxRange)
            return false;

        return !pathfinding.PathBlocked(perception.PlayerTransform.position, out _);
    }

    void startAttack(bool charge)
    {
        IsAttacking = true;
        isChargeAttack = charge;
        hasDealtDamage = false;
        chargeStarted = false;
        chargeFinished = false;
        attackTimer = 0f;
        pathfinding.Stop();

        if (enemyAnimation == null)
            return;

        if (charge)
            enemyAnimation.BeginCharge();
        else
            enemyAnimation.PlayClawSlash();
    }

    public void UpdateAttack()
    {
        if (!IsAttacking)
            return;
        
        if (perception.PlayerTransform == null ||
            perception.PlayerHealth == null ||
            perception.PlayerHealth.IsDead)
        {
            CancelAttack();
            return;
        }

        attackTimer += Time.deltaTime;

        if (!isChargeAttack)
        {
            pathfinding.Face(perception.PlayerTransform.position);

            if (!hasDealtDamage && attackTimer >= clawHitDelay)
            {
                hasDealtDamage = true;
                tryDamagePlayer(clawDamage);
            }

            if (attackTimer >= clawDuration)
                finishAttack();
            return;
        }

        if (attackTimer < chargeWindupTime)
        {
            pathfinding.Face(perception.PlayerTransform.position);
            return;
        }

        if (!chargeStarted)
        {
            chargeStarted = true;
            pathfinding.MoveTo(getChargeTarget());
        }

        if (!chargeFinished)
        {
            if (!hasDealtDamage)
                hasDealtDamage = tryDamagePlayer(chargeDamage);

            bool reachedTarget = pathfinding.WithinDistance(0.2f);
            if (reachedTarget || attackTimer >= chargeWindupTime + chargeMaxTime)
            {
                chargeFinished = true;
                chargeFinishTime = attackTimer;
                pathfinding.Stop();

                if (enemyAnimation != null)
                    enemyAnimation.EndCharge();
            }
            else
                pathfinding.SetMovement(chargeSpeed, chargeSpeed * 4f, 0f);
            return;
        }

        if (attackTimer >= chargeFinishTime + chargeRecoveryTime)
            finishAttack();
    }
    
    /// <summary>
    /// Cancels the current attack and clears its runtime state.
    /// </summary>
    public void CancelAttack()
    {
        IsAttacking = false;
        isChargeAttack = false;
        hasDealtDamage = false;
        chargeStarted = false;
        chargeFinished = false;

        attackTimer = 0f;
        chargeFinishTime = 0f;

        if (pathfinding != null && pathfinding.IsOnNavMesh)
            pathfinding.Stop();

        if (enemyAnimation != null)
            enemyAnimation.EndCharge();
    }

    void finishAttack()
    {
        if (isChargeAttack)
            nextChargeTime = Time.time + chargeCooldown;
        else
            nextClawTime = Time.time + clawCooldown;

        IsAttacking = false;
    }

    Vector3 getChargeTarget()
    {
        Vector3 feetPosition = pathfinding.FeetPosition;
        Vector3 chargeDirection = perception.PlayerTransform.position - feetPosition;
        chargeDirection.y = 0f;

        Vector3 target = perception.PlayerTransform.position + chargeDirection.normalized * 1.5f;
        if (pathfinding.PathBlocked(target, out NavMeshHit hit))
            target = hit.position;

        return target;
    }

    bool tryDamagePlayer(float damage)
    {
        if (perception.PlayerHealth == null ||
            perception.PlayerTransform == null ||
            perception.PlayerHealth.IsDead)
        {
            return false;
        }

        Vector3 toPlayer = perception.PlayerTransform.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.magnitude > attackRange || Vector3.Dot(transform.forward, toPlayer) <= 0f)
            return false;

        if (!perception.HasLineOfSight())
            return false;

        perception.PlayerHealth.TakeDamage(damage);
        return true;
    }
}
