using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemySoldierAI : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;

    [SerializeField] private Transform[] waypoints;

    [SerializeField] private Vector3 startPosition;

    [SerializeField] private float stayAtEachWaypointDuration = 5f;

    private int currentWaypointIndex = 0;


    private void Start()
    {
        startPosition = transform.position;
        StartPatroling();
    }

    private void StartPatroling()
    {
        if (waypoints.Length == 0)
        {
            Debug.LogWarning("No waypoints assigned for EnemySoldierAI.");
            return;
        }
        agent.SetDestination(waypoints[currentWaypointIndex].position);
        Invoke(nameof(MoveToNextWaypoint), stayAtEachWaypointDuration);

    }

    private void LateUpdate()
    {
        float speed = agent.velocity.magnitude;
        animator.SetFloat("Speed", speed);
    }


    private void MoveToNextWaypoint()
    {
        currentWaypointIndex = UnityEngine.Random.Range(0, waypoints.Length);
        agent.SetDestination(waypoints[currentWaypointIndex].position);
        Invoke(nameof(MoveToNextWaypoint), stayAtEachWaypointDuration);
    }
}
