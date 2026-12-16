using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Enemy_Pathfinding), typeof(Enemy_Perception), typeof(Enemy_Attack))]
public class Enemy_AI : MonoBehaviour
{
    private enum EnemyState
    {
        Patrol,
        Pursuit,
        Attack,
        LastKnownPosition,
        ReturnToPatrol
    }

    [Header("Last Known Position")]
    [SerializeField] private float searchWaitTime = 3f;
    [SerializeField] private float searchTurnSpeed = 90f;

    private Enemy_Pathfinding pathfinding;
    private Enemy_Perception perception;
    private Enemy_Attack attack;
    private Enemy_Animation enemyAnimation;
    private EnemyState currentState = EnemyState.Patrol;
    private Vector3 lastKnownPosition;
    private float searchTimer;

    private void Awake()
    {
        pathfinding = GetComponent<Enemy_Pathfinding>();
        perception = GetComponent<Enemy_Perception>();
        attack = GetComponent<Enemy_Attack>();
        enemyAnimation = GetComponent<Enemy_Animation>();
    }

    private void Update()
    {
        if (!pathfinding.IsOnNavMesh || (enemyAnimation != null && enemyAnimation.IsDead))
            return;

        bool playerVisible = perception.PlayerInView();
        if (playerVisible)
            lastKnownPosition = perception.PlayerTransform.position;

        switch (currentState)
        {
            case EnemyState.Patrol:
                if (playerVisible)
                    currentState = EnemyState.Pursuit;
                else
                    pathfinding.Patrol();
                break;

            case EnemyState.Pursuit:
                if (!playerVisible)
                {
                    searchTimer = 0f;
                    pathfinding.ResetPatrolWait();
                    pathfinding.MoveTo(lastKnownPosition);
                    currentState = EnemyState.LastKnownPosition;
                }
                else if (attack.TryStartAttack())
                    currentState = EnemyState.Attack;
                else
                    pathfinding.MoveTo(lastKnownPosition);
                break;

            case EnemyState.Attack:
                attack.UpdateAttack();
                if (!attack.IsAttacking)
                    currentState = EnemyState.Pursuit;
                break;

            case EnemyState.LastKnownPosition:
                if (playerVisible)
                    currentState = EnemyState.Pursuit;
                else
                    searchLastKnownPosition();
                break;

            case EnemyState.ReturnToPatrol:
                if (playerVisible)
                    currentState = EnemyState.Pursuit;
                else
                {
                    pathfinding.ReturnToPatrol();
                    if (pathfinding.HasArrived())
                        currentState = EnemyState.Patrol;
                }
                break;
        }

        if (!attack.IsCharging)
            pathfinding.SetMovement(currentState == EnemyState.Patrol || currentState == EnemyState.ReturnToPatrol);
    }

    void searchLastKnownPosition()
    {
        if (!pathfinding.HasArrived())
            return;

        pathfinding.Turn(searchTurnSpeed);
        searchTimer += Time.deltaTime;
        if (searchTimer >= searchWaitTime)
        {
            searchTimer = 0f;
            currentState = EnemyState.ReturnToPatrol;
        }
    }
}
