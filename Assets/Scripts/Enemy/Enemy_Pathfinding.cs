using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_Pathfinding : MonoBehaviour
{
    [SerializeField] private Transform movePositionTransform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float sightRange = 15f;
    [SerializeField] private float fieldOfView = 90f;
    private Vector3 direction;
    private float squaredDistance;
  
    private NavMeshAgent enemyAgent;


    private void Awake()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        playerInView();
    }

    void playerInView()
    {
        Debug.Log("Moving");
        //Draw a line to the player
        direction = playerTransform.position - transform.position;
        //
        squaredDistance = direction.sqrMagnitude;

        if (squaredDistance <= sightRange * sightRange)
        {
            float angle = Vector3.Angle(transform.forward, direction);
            if(angle <= fieldOfView/2f)
            enemyAgent.destination = playerTransform.position;
        }
 
    }
}
