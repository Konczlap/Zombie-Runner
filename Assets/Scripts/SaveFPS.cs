using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveFPS : MonoBehaviour
{
    [SerializeField] float showDistance = 1f;
    Transform target;
    GameObject[] bunker;
    GameObject[] things;
    float distanceToTarget = Mathf.Infinity;

    void Start()
    {
        target = FindObjectOfType<PlayerHealth>().transform;
        bunker = GameObject.FindGameObjectsWithTag("Bunker");
        things = GameObject.FindGameObjectsWithTag("Stuff");

        //bunker.SetActive(false);
        foreach (GameObject part in bunker)
        {
            part.SetActive(false);
        }
        foreach (GameObject thing in things)
        {
            thing.SetActive(false);
        }
    }

    void Update()
    {
        distanceToTarget = Vector3.Distance(target.position, transform.position);
        if (distanceToTarget <= showDistance)
        {
            foreach (GameObject part in bunker)
            {
                part.SetActive(true);
            }
            foreach (GameObject thing in things)
            {
                thing.SetActive(true);
            }
        }
        else
            return;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, showDistance);
    }
}
