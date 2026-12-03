using UnityEngine;

public class EnemyStateDanoCa : IState
{
    EnemyAgentCa agent;
    int chace;
    float time;
    SkinnedMeshRenderer renderer;
    Animator animator;
    public EnemyStateDanoCa(EnemyAgentCa agent, SkinnedMeshRenderer renderer)
    {
        this.agent = agent;
        this.renderer = renderer;
    }

    public void Enter()
    {
        //Debug.Log("Move entrou");
        renderer.material.color = Color.black;
        agent.dano(5);
        if(agent.vida <= 0)
        {
            agent.ChangeState(new EnemyStateDeathCa(agent, renderer));
        }
        chace = Random.Range(0, 100);
        animator = agent.GetComponent<Animator>();
        animator.SetBool("Dano", true);
        animator.Play(animator.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, 0f);
        time = 1;
    }

    public void Execute(float delta)
    {
        time -= delta;
        //Debug.Log("move executando");
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && !animator.IsInTransition(0) && time <= 0 && agent.gameObject.activeSelf)
        {
            animator.SetBool("Dano", false);
            if (chace > 20 || agent.player == null)
            {
                Debug.Log("aaaaaa");
                agent.ChangeState(new EnemyStateFleeCa(agent, renderer));
            }
            else
            {
                Debug.Log("bbbbb");
                agent.ChangeState(new EnemyStateAttackCa(agent, renderer));
            }
        }
    }

    public void Exit()
    {
        Debug.Log("dano saiu  " + agent.vida);
        
        
    }
    
}
