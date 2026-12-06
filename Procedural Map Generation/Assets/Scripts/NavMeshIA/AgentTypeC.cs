using System.Collections;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent))]
public class AgentTypeC : Agent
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

    State = new AgressiveWalk(this);
    State?.Enter();
    animator.applyRootMotion = true;
    agent.updatePosition = false;
    agent.updateRotation = true;
    agent.speed = 7f;
  }




  public void Update()
  {
    if (isDead) return;
    State?.Execute(Time.deltaTime);
    Debug.Log(State);
  }

  void OnDestroy()
  {
    Debug.Log(PlayerStats.Instance.isBoss);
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
    agent.animator.SetBool("walk", true);
    agent.ChangeState(new AgressiveWalk(this));

  }


}

