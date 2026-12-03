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
      GetComponentInChildren<SkinnedMeshRenderer>().material.color = Color.red;

    }
    else
      group.list.Add(this);

    State = new Idle(this);
    State?.Enter();

  }


  
  public void Update()
  {
    if(isDead )return;
    State?.Execute(Time.deltaTime);
    Debug.Log(State);
  }

  void OnDestroy()
  {
    Debug.Log(PlayerStats.Instance.isBoss);
    group.Remove(this);
    if(islandManager == null) return;
    if(PlayerStats.Instance.isBoss)
    BossIslandManager.bossIslandManager.AnotherBossWave(this);
    else
    islandManager.AnotherWaveOrOpenDoor(this);


  }
 
  }

