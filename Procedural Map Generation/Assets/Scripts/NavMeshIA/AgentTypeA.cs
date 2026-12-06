using System.Collections;

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent))]
public class AgentTypeA : Agent
{

  void Awake()
  {
    agent = GetComponent<NavMeshAgent>();

    group = transform.parent.GetComponent<GroupFormation>();


    if (isLeader)
    {
      group.leader = this;
      group.list.Add(this);

    }
    else
      group.list.Add(this);

    State = new Idle(this);
    State?.Enter();

  }



  public void Update()
  {
    if (isDead) return;
    State?.Execute(Time.deltaTime);
    //Debug.Log(State);
  }

  void OnDestroy()
  {

    group.Remove(this);
    if (islandManager == null) return;
    if (PlayerStats.Instance.isBoss)
      BossIslandManager.bossIslandManager.AnotherBossWave(this);
    else
      islandManager.AnotherWaveOrOpenDoor(this);


  }
  public override void Die(Agent agent)
  {
    agent.ChangeState(new DeathA(agent));
  }
     public override void Walk(Agent agent)
  {
    agent.ChangeState(new Walk(this));
  }
}

