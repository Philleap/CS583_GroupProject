using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy_Animation : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Animator on the P.Host model (child of this GameObject).")]
    [SerializeField] private Animator enemyAnimator;

    [Header("Locomotion")]
    [Tooltip("Ground speed (m/s) at which the Pursuit clip's feet do not slide at normal playback speed (the Locomotion blend tree's top threshold).")]
    [SerializeField] private float pursuitAnimationSpeed = 3f;

    [Tooltip("Smoothing time for the Speed parameter (seconds).")]
    [SerializeField] private float speedDampTime = 0.05f;

    [Header("Actions")]
    [Tooltip("Pause the NavMeshAgent while an in-place action (wind-up, slash, hit, stagger, recovery, death) plays.")]
    [SerializeField] private bool holdPositionDuringActions = true;

    private static readonly int speedHash = Animator.StringToHash("Speed");
    private static readonly int locomotionSpeedMultiplierHash = Animator.StringToHash("LocomotionSpeedMultiplier");
    private static readonly int chargingHash = Animator.StringToHash("Charging");
    private static readonly int chargeWindupHash = Animator.StringToHash("ChargeWindup");
    private static readonly int clawSlashHash = Animator.StringToHash("ClawSlash");
    private static readonly int hitHash = Animator.StringToHash("Hit");
    private static readonly int staggerHash = Animator.StringToHash("Stagger");
    private static readonly int deadHash = Animator.StringToHash("Dead");
    private static readonly int holdPositionTag = Animator.StringToHash("HoldPosition");

    private NavMeshAgent enemyAgent;
    private bool isHoldingPosition;

    public bool IsDead { get; private set; }
    
    private bool HasValidAnimator =>
        enemyAnimator != null &&
        enemyAnimator.runtimeAnimatorController != null;

    private void Awake()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        if (enemyAnimator == null)
            enemyAnimator = GetComponentInChildren<Animator>();

        if (enemyAnimator != null)
            enemyAnimator.applyRootMotion = false;
    }

    private void Update()
    {
        if (enemyAnimator == null || enemyAnimator.runtimeAnimatorController == null)
            return;

        updateLocomotion();
        updateHoldPosition();
    }

    public void BeginCharge()
    {
        if (IsDead || !HasValidAnimator)
            return;
        enemyAnimator.SetBool(chargingHash, true);
        enemyAnimator.SetTrigger(chargeWindupHash);
    }

    public void EndCharge()
    {
        if (!HasValidAnimator)
            return;

        enemyAnimator.SetBool(chargingHash, false);
    }

    public void PlayClawSlash()
    {
        if (IsDead || !HasValidAnimator)
            return;
        enemyAnimator.SetTrigger(clawSlashHash);
    }

    public void PlayHit()
    {
        if (IsDead || !HasValidAnimator)
            return;
        enemyAnimator.SetBool(chargingHash, false);
        enemyAnimator.SetTrigger(hitHash);
    }

    public void PlayStagger()
    {
        if (IsDead || !HasValidAnimator)
            return;
        enemyAnimator.SetBool(chargingHash, false);
        enemyAnimator.SetTrigger(staggerHash);
    }

    public void PlayDeath()
    {
        if (IsDead)
            return;

        IsDead = true;

        if (HasValidAnimator)
        {
            enemyAnimator.SetBool(chargingHash, false);

            enemyAnimator.ResetTrigger(chargeWindupHash);
            enemyAnimator.ResetTrigger(clawSlashHash);
            enemyAnimator.ResetTrigger(hitHash);
            enemyAnimator.ResetTrigger(staggerHash);

            enemyAnimator.SetBool(deadHash, true);
        }

        holdPosition(true);
    }

    void updateLocomotion()
    {
        Vector3 velocity = enemyAgent.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;

        enemyAnimator.SetFloat(speedHash, speed, speedDampTime, Time.deltaTime);

        float multiplier = speed > pursuitAnimationSpeed && pursuitAnimationSpeed > 0f ? speed / pursuitAnimationSpeed : 1f;
        enemyAnimator.SetFloat(locomotionSpeedMultiplierHash, multiplier);
    }

    void updateHoldPosition()
    {
        if (!holdPositionDuringActions)
            return;

        bool shouldHold = IsDead || isActionState();
        if (shouldHold != isHoldingPosition)
            holdPosition(shouldHold);
    }

    void holdPosition(bool hold)
    {
        isHoldingPosition = hold;
        if (!enemyAgent.isOnNavMesh)
            return;

        enemyAgent.isStopped = hold;
        if (hold)
            enemyAgent.velocity = Vector3.zero;
    }

    bool isActionState()
    {
        if (enemyAnimator.GetCurrentAnimatorStateInfo(0).tagHash == holdPositionTag)
            return true;
        return enemyAnimator.IsInTransition(0) && enemyAnimator.GetNextAnimatorStateInfo(0).tagHash == holdPositionTag;
    }
}
