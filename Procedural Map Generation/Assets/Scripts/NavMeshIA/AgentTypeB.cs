using System.Collections;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent))]
public class AgentTypeB : Agent
{
  [SerializeField] GameObject childPrefab;
  [SerializeField] int childNumbers;
  [SerializeField] float radius;
  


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
   public override void Walk(Agent agent)
  {
    agent.ChangeState(new Walk(this));
  }
  
  public override void Die(Agent agent)
  {
    SummonChilds();
    agent.ChangeState(new DeathB(agent));
  }
  public void SummonChilds()
  {
    for(int i = 0; i < childNumbers; i++)
    {
      var circle = Random.insideUnitSphere * radius;
      circle.y = 0;
      Instantiate(childPrefab, transform.position + circle , Quaternion.identity, transform.parent);
      
    }
    

  }
  }

