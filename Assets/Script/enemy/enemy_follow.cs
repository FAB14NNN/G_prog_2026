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
        if (fov.visibleTargets.Count > 0)
        {
            Transform target = fov.visibleTargets[0];

            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }
}
