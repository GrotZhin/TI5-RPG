using UnityEngine;
using UnityEngine.UIElements;

public class EnemyStateAttackCa : IState
{
    EnemyAgentCa agent;
    float time;
    int chace;
    SkinnedMeshRenderer renderer;
    Animator animator;
    Vector3 dir;
    string ani1;
    public EnemyStateAttackCa(EnemyAgentCa agent, SkinnedMeshRenderer renderer)
    {
        this.agent = agent;
        this.renderer = renderer;
    }

    public void Enter()
    {
        agent.check.CheckCollision();
        //Debug.Log("Atack entrou");
        renderer.material.color = Color.red;
        agent.nav.updateRotation = false;
        agent.transform.LookAt(agent.player.transform.position);
        animator = agent.GetComponent<Animator>();
        animator.SetBool("atacar", true);
        chace = Random.Range(0, 100);
        time = 1;
        agent.nav.SetDestination(agent.player.transform.position + Random.insideUnitSphere);
        if (agent.Lider)
        {
            agent.grupo.elegerlider();
        }
    }

    public void Execute(float delta)
    {
        //Debug.Log("atack executando");
        agent.check.CheckCollision();
        if (animator.GetBool("transformar"))
        {
            agent.check.skill = agent.s2;
            if (animator.GetBool("atacar"))
            {
                //agent.cc.Move(dir.normalized * 0.3f * Time.timeScale);
                
                
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f && !animator.IsInTransition(0))
                {
                    agent.ChangeState(new EnemyStateTransformarCa(agent, renderer));
                    ani1 = animator.GetCurrentAnimatorStateInfo(0).shortNameHash.ToString();
                }
            }
        }
        else
        {
            agent.check.skill = agent.s1;
            agent.nav.velocity = Vector3.zero;
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.9f && !animator.IsInTransition(0) && animator.GetCurrentAnimatorStateInfo(0).shortNameHash.ToString() != ani1)
            {
                if (chace < 55)
                {
                    agent.ChangeState(new EnemyStateMoveCa(agent, renderer));
                }
                else if (chace < 65)
                {
                    agent.ChangeState(new EnemyStateAttackCa(agent, renderer));
                }
                else
                {
                    agent.ChangeState(new EnemyStateFleeCa(agent, renderer));
                }
            }
        }
        agent.nav.speed = animator.velocity.magnitude;
    }

    public void Exit()
    {
        //animator.SetBool("IsMoving", false);
        //animator.SetFloat("Input Magnitude", 0, 0, 0);
        animator.SetBool("atacar", false);
        agent.nav.ResetPath();
        agent.nav.updateRotation = true;
    }

}
