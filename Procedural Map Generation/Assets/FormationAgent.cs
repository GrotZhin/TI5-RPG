using UnityEngine;
using UnityEngine.AI;

public class FormationAgent : Agent
{
    Vector3 point;
    float speed = 3.5f;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        point = transform.position;
        group = transform.parent.GetComponent<GroupFormation>();
        if (isLeader)
        {
            group.leader = this;
        }
        else
        {
            group.list.Add(this);
        }
        Invoke("Walk", 1f);
    }

    void Walk()
    {
        agent.speed = !isLeader ? speed : 1.2f;
        point = group.formation.GetPosition(this);
        agent.SetDestination(point);
        float delay = agent.remainingDistance / agent.speed;
        done.Invoke();
        Invoke("Walk", delay);
    }

    void OnDestroy()
    {
       group.Remove(this);
    }

    [ContextMenu("Self Destroy")]
    public void SelfDestroy()
    {
        Destroy(gameObject);
    }

}
