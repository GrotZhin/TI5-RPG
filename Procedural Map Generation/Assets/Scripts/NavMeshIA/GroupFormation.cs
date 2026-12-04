using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroupFormation : MonoBehaviour
{
    public List<Agent> list = new List<Agent>();
    public Agent leader;
    public Formation formation;

    public void SetLeader()
    {
        var leader = list[Random.Range(0, list.Count)];
        leader.isLeader = true;
        this.leader = leader;
    }
    public void Remove(Agent agent)
    {
        if (agent.isLeader)
        {
            if (list.Count <= 0)
            {
            leader = null;
            return;
            } 
                
            leader.isLeader = true;
            leader = list[Random.Range(0, list.Count)];
            list.Remove(agent);
        }

        else
        
            list.Remove(agent);
        
        

    }


    void Update()
    {
        if (list.Count <= 0) return;
        foreach (var agent in list)
        {
            if (Vector3.Distance(agent.transform.position, PlayerStats.Instance.transform.position) <= agent.agent.stoppingDistance)
                if (agent.State is not GiveDamage)
                    agent.ChangeState(new GiveDamage(agent));
        }
    }

}
