using UnityEngine;
using UnityEngine.AI;

public class Enemy_Pathfinding : MonoBehaviour
{
    [SerializeField] private Transform movePositionTransform;

    private NavMeshAgent enemyAgent;

    private void Awake()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        Debug.Log("Moving");
        enemyAgent.destination = movePositionTransform.position;
    }
}
