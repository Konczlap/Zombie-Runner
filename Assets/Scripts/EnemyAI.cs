using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    //[SerializeField] Transform target;
    //[SerializeField] EnemyHealth enemyHealth;
    [SerializeField] float chaseRange = 5f;
    [SerializeField] float turnSpeed = 5f;
    [SerializeField] float listenerRange = 10f;
    [SerializeField] AudioManager audioManager;

    NavMeshAgent navMeshAgent;
    float distanceToTarget = Mathf.Infinity;
    float distanceToDamage = Mathf.Infinity;
    bool isProvoked = false;
    EnemyHealth enemyHealth;
    EnemyAI[] enemyAI;
    Transform positionEnemyAI;
    Transform target;

    void Start()
    {
        audioManager.Loop("Idle");
        audioManager.Loop("Growling");
        enemyHealth = GetComponent<EnemyHealth>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        target = FindObjectOfType<PlayerHealth>().transform;
        enemyAI = FindObjectsOfType<EnemyAI>();
    }

    void Update()
    {
        if(enemyHealth.IsDead())
        {
            OtherEnemiesChase();
            enabled = false;
            navMeshAgent.enabled = false;
        }
        distanceToTarget = Vector3.Distance(target.position, transform.position);
        if (isProvoked)
        {
            EngageTarget();
            OtherEnemiesChase();

            // foreach (EnemyAI enemys in enemyAI)
            // {
            //     positionEnemyAI = enemys.transform;
            //     distanceToDamage = Vector3.Distance(positionEnemyAI.position, transform.position);

            //     if (distanceToDamage <= listenerRange || distanceToDamage <= enemys.listenerRange)
            //     {
            //         enemys.isProvoked = true;
            //     }
            // }
        }
        else if (distanceToTarget <= chaseRange)
        {
            isProvoked = true;
            audioManager.Play("Growling");
        }
        else
            audioManager.Play("Idle");
    }

    public void OnDamageTaken()
    {
        isProvoked = true;
    }

    void EngageTarget()
    {
        FaceTarget();
        if(distanceToTarget >= navMeshAgent.stoppingDistance)
        {
                ChaseTarget();
        }

        if(distanceToTarget <= navMeshAgent.stoppingDistance)
        {
                AttackTarget();
        }
    }

    void ChaseTarget()
    {

        GetComponent<Animator>().SetBool("attack", false);
        GetComponent<Animator>().SetTrigger("move");
        navMeshAgent.SetDestination(target.position);
        audioManager.Play("Growling");
    }

    void AttackTarget()
    {
        GetComponent<Animator>().SetBool("attack", true);
    }

    void OtherEnemiesChase()
    {
        foreach (EnemyAI enemys in enemyAI)
        {
            positionEnemyAI = enemys.transform;
            distanceToDamage = Vector3.Distance(positionEnemyAI.position, transform.position);

            if (distanceToDamage <= enemys.listenerRange) //|| distanceToDamage <= listenerRange)
            {
                enemys.isProvoked = true;
            }
        }
    }

    void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    void OnDrawGizmosSelected() 
    {
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, listenerRange);
    }
}
