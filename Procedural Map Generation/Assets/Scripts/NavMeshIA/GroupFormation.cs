using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;

public class GroupFormation : MonoBehaviour
{
    public List<Agent> list = new List<Agent>();
    
    public Agent leader;
    public Formation formation;
    [SerializeField]Formation[] formationList;

    void Start()
    {
        formation = formationList[Random.Range(0,formationList.Length)];

    }
    public void SetLeader()
    {
        var leader = list[Random.Range(0, list.Count)];
        leader.isLeader = true;
        this.leader = leader;
        StartCoroutine(SortOneToAttack());
        
    }
    public IEnumerator SortOneToAttack()
    {
        Debug.LogError("call me");
        yield return new WaitForSecondsRealtime(5);
        var agent = list[Random.Range(0, list.Count)];
        if(agent.State is not GiveDamage && !agent.isDead)
            agent.ChangeState(new GiveDamage(agent));
        StartCoroutine(SortOneToAttack());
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
            leader = list[Random.Range(0, list.Count)];
            leader.isLeader = true;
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
                if (agent.State is not GiveDamage && !agent.isDead)
                    agent.ChangeState(new GiveDamage(agent));
            
        }
    }

}
