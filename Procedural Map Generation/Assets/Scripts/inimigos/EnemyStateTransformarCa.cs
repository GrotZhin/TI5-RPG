using UnityEngine;
using UnityEngine.UIElements;

public class EnemyStateTransformarCa :IState
{
    EnemyAgentCa agent;
    int chace;
    float time;
    Animator animator;
    Vector3 target, dirtmp;
    SkinnedMeshRenderer renderer;
    float rotationSpeed = 5f;
    public EnemyStateTransformarCa(EnemyAgentCa agent, SkinnedMeshRenderer renderer)
    {
        this.agent = agent;
        this.renderer = renderer;
    }

    public void Enter()
    {
        //Debug.Log("transformar");
        animator = agent.GetComponent<Animator>();
        if (!animator.GetBool("transformar"))
        {
            animator.SetBool("transformar", true);
        }
        else
        {
            animator.SetBool("transformar", false);
        }
    }

    public void Execute(float delta)
    {
        //Debug.Log(animator.GetBool("transformar"));
        if (animator.GetBool("transformar"))
        {
            //Debug.Log((animator.GetCurrentAnimatorStateInfo(0).normalizedTime == 0f) + "  " + !animator.IsInTransition(0));
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime == 0f && !animator.IsInTransition(0))
            {
                agent.ChangeState(new EnemyStateAttackCa(agent, renderer));
            }
        }
        else
        {
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime == 0f && !animator.IsInTransition(0))
            {
                agent.ChangeState(new EnemyStateIdleCa(agent, renderer));
            }
        }
    }

    public void Exit()
    {
        
    }
}
