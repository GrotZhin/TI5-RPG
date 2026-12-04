using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


public class ReceiveDamage : IState
{
    Agent agent;
    SkinnedMeshRenderer renderer;
    float damage;
    float stance;
    float time;
    bool breakStance = false;

    public ReceiveDamage(Agent agent, float damage, float stance, SkinnedMeshRenderer renderer)
    {
        this.agent = agent;
        this.damage = damage;
        this.stance = stance;
        this.renderer = renderer;

    }
    public void Enter()
    {
        agent.isDead = agent.stats.Damage(damage);
        breakStance = agent.stats.BreakStance(stance); 
        if (agent.isDead)
        {
            Debug.Log($"Die em: {agent.GetType().Name} no objeto {agent.name}", agent);
            agent.Die(agent);

        }

        if(breakStance)
        
        agent.animator.Play("damage", 0, 0f);
            
        

        agent.FlashEffect(0.2f, renderer);


    }

    public void Execute(float delta)
    {
        
        AnimatorStateInfo state = agent.animator.GetCurrentAnimatorStateInfo(0);

        if (state.IsTag("damage") && agent.animator.IsInTransition(0))
        {
            if (Random.value > 0.6f)
                agent.ChangeState(new Walk(agent));
            else
                agent.ChangeState(new GiveDamage(agent));

        }



    }

    public void Exit()
    {
        if(breakStance) agent.stats.RestaureStance();        
    }

}
