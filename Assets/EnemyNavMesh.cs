using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyNavMesh : MonoBehaviour
{
    [SerializeField] List<Transform> movePositionTransform;
    [SerializeField] float timeBetweenPattern = 1f;

    float idleTimer = 0f;
    int currentPattern = 0;
    float distanceToTarget = Mathf.Infinity;

    NavMeshAgent navMeshAgent;
    Animator animator;

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        distanceToTarget = Vector3.Distance(movePositionTransform[currentPattern].position, transform.position);
        //navMeshAgent.destination = movePositionTransform.position;
        MovementEntry();
    }

    void MovementEntry()
    {
        if (movePositionTransform.Count > 0)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer > timeBetweenPattern)
            {
                idleTimer = 0f;
                StartCoroutine(Walk());
            }
        }
    }

    IEnumerator Walk()
    {
        yield return navMeshAgent.SetDestination(movePositionTransform[currentPattern].position);
        
        if (distanceToTarget <= navMeshAgent.stoppingDistance)
        {
            animator.SetTrigger("idle");
            currentPattern = (currentPattern + 1) % movePositionTransform.Count;

        }
        else
        animator.SetTrigger("move");
    }
}
