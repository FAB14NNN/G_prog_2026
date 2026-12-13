using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class enemy_follow : MonoBehaviour
{

    enm_fov fov;
    NavMeshAgent agent;
    void Start()
    {
        fov = GetComponent<enm_fov>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        Debug.Log("Visible targets: " + fov.visibleTargets.Count);

        if (fov.visibleTargets.Count > 0)
        {
            Transform target = fov.visibleTargets[0];

            agent.isStopped = false;

            bool result = agent.SetDestination(target.position);

            Debug.Log("Chasing player: " + result);
        }
        else
        {
            agent.isStopped = true;
        }
    }
}
