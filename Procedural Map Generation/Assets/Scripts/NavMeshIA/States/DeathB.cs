using System.Collections;
using UnityEngine;


public class DeathB : IState
{
    Agent agent;


    float time;

    public DeathB(Agent agent)
    {
        this.agent = agent;


    }
    public void Enter()
    {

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
        if (agent is AgentTypeB agentB)
            agentB.SummonChilds();
        agent.Remove();
    }

    public void Exit()
    {

    }
}
