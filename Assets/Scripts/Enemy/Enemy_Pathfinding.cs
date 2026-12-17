using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy_Pathfinding : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 3.5f;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float stoppingDistance = 0.5f;

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolSpeed = 1.25f;
    [SerializeField] private float patrolWaitTime = 2f;

    [Header("Debug")]
    [SerializeField] private bool showPath = false;

    private NavMeshAgent enemyAgent;
    private int currentPatrolIndex;
    private float waitTimer;
    private Vector3 spawnPosition;

    public bool IsOnNavMesh => enemyAgent.isOnNavMesh;
    public Vector3 FeetPosition => transform.position - Vector3.up * enemyAgent.baseOffset;

    private void Awake()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        spawnPosition = transform.position;
    }

    public void SetMovement(bool walking)
    {
        SetMovement(walking ? patrolSpeed : movementSpeed, acceleration, stoppingDistance);
    }

    public void SetMovement(float speed, float acceleration, float stoppingDistance)
    {
        enemyAgent.speed = speed;
        enemyAgent.angularSpeed = turnSpeed;
        enemyAgent.acceleration = acceleration;
        enemyAgent.stoppingDistance = stoppingDistance;
        enemyAgent.updateRotation = true;
    }

    public void MoveTo(Vector3 destination)
    {
        enemyAgent.SetDestination(destination);
    }

    public void Stop()
    {
        enemyAgent.ResetPath();
    }

    public bool PathBlocked(Vector3 destination, out NavMeshHit hit)
    {
        return NavMesh.Raycast(FeetPosition, destination, out hit, NavMesh.AllAreas);
    }

    public bool WithinDistance(float distance)
    {
        return !enemyAgent.pathPending && enemyAgent.remainingDistance <= distance;
    }

    public void ResetPatrolWait()
    {
        waitTimer = 0f;
    }

    public void Patrol()
    {
        ReturnToPatrol();

        if (!HasArrived())
            return;

        waitTimer += Time.deltaTime;
        if (waitTimer >= patrolWaitTime && patrolPoints != null && patrolPoints.Length > 0)
        {
            waitTimer = 0f;
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            ReturnToPatrol();
        }
    }

    public void ReturnToPatrol()
    {
        moveToPatrolPoint(getPatrolPoint());
    }

    public void Turn(float degreesPerSecond)
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }

    public void Face(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
    }

    void moveToPatrolPoint(Vector3 target)
    {
        if (flatDistance(enemyAgent.destination, target) > 0.5f)
            MoveTo(target);
    }

    public bool HasArrived()
    {
        if (enemyAgent.pathPending || enemyAgent.remainingDistance > enemyAgent.stoppingDistance + 0.1f)
            return false;

        if (enemyAgent.velocity.sqrMagnitude > 0.05f * 0.05f)
            return false;

        return flatDistance(FeetPosition, enemyAgent.destination) <= enemyAgent.stoppingDistance + 0.3f;
    }

    Vector3 getPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 || patrolPoints[currentPatrolIndex] == null)
            return spawnPosition;

        return patrolPoints[currentPatrolIndex].position;
    }

    float flatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private void LateUpdate()
    {
        if (!showPath || !IsOnNavMesh || !enemyAgent.hasPath)
            return;

        Vector3[] corners = enemyAgent.path.corners;

        for (int i = 0; i < corners.Length - 1; i++)
        {
            Debug.DrawLine(corners[i], corners[i + 1], Color.red);
        }
    }
}
