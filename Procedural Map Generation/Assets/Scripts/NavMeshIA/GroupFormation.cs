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
        var leader = list[Random.Range(0,list.Count)];
        leader.isLeader = true;
        this.leader = leader;
    }

    void Update()
    {
        foreach (var agent in list)
        {
            if(Vector3.Distance(agent.transform.position, PlayerStats.Instance.transform.position) <= 1f)
                if(agent.State is not GiveDamage)
                    agent.ChangeState(new GiveDamage(agent));
        }        
    }

}
