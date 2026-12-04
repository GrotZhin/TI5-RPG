using System.Collections;
using UnityEngine;


public class DeathA : IState
{
    Agent agent;
    SkinnedMeshRenderer renderer;
    float damage;
    float time;

    public DeathA(Agent agent)
    {
        this.agent = agent;
       

    }
    public void Enter()
    {
        Debug.Log("deathA");
        agent.animator.SetTrigger("isDead");
        time = 1;
        agent.isDead = true;
        if (!agent.droppedLoot)
        {
            agent.droppedLoot = true;
            if (MoneyOrbManager.Instance != null && agent.stats != null && agent.stats.Stats != null) MoneyOrbManager.Instance.Spawn(agent.transform.position + Vector3.up, agent.stats.Stats.CoinDrop);
        }
        agent.StartCoroutine(DisableMesh(agent.animator));
    }


    public void Execute(float delta)
    {
    
    
    }
      IEnumerator DisableMesh(Animator animator)
    {
        yield return new WaitUntil(() =>
        animator.GetCurrentAnimatorStateInfo(0).IsTag("Death"));

        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1);
        agent.Remove();
    }

    public void Exit()
    {

    }
}
