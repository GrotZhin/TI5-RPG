using UnityEngine;

public class EnemyStateDeathCa : IState
{
    EnemyAgentCa agent;
    int chace;
    float time;
    SkinnedMeshRenderer renderer;
    Animator animator;
    public EnemyStateDeathCa(EnemyAgentCa agent, SkinnedMeshRenderer renderer)
    {
        this.agent = agent;
        this.renderer = renderer;

    }

    public void Enter()
    {

        if (agent.Lider)
        {
            agent.grupo.elegerlider();
        }
        renderer.material.color = Color.black;
        animator = agent.GetComponent<Animator>();

        time = 1;
        animator.SetBool("morte", true);
    }

    public void Execute(float delta)
    {
        time -= Time.deltaTime;
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && !animator.IsInTransition(0) && time <= 0)
        {
            agent.grupo.remover(agent);
            agent.gameObject.SetActive(false);
        }
    }

    public void Exit()
    {


    }

}
