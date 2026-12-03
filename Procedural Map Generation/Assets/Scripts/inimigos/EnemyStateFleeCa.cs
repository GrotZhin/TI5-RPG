using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class EnemyStateFleeCa : IState
{
    EnemyAgentCa agent;
    int chace;
    float time;
    Animator animator;
    Vector3 dir;
    SkinnedMeshRenderer renderer;
    float rotationSpeed = 5f;
    public EnemyStateFleeCa(EnemyAgentCa agent, SkinnedMeshRenderer renderer)
    {
        this.agent = agent;
        this.renderer = renderer;
    }

    public void Enter()
    {
        renderer.material.color = Color.purple;
        chace = Random.Range(0, 100);
        time = Random.Range(5, 10);
        animator = agent.GetComponent<Animator>();
        animator.SetBool("andar", true);
    }

    public void Execute(float delta)
    {
        //Debug.Log("move executando");

        if (agent.player)
        {
            if ((agent.player.transform.position - agent.transform.position).magnitude > 5f)
            {
                if (chace < 20)
                {
                    agent.ChangeState(new EnemyStateIdleCa(agent, renderer));
                }
                
                else
                {
                    agent.ChangeState(new EnemyStateMoveCa(agent, renderer));
                }
                return;
            }
            animator.SetFloat("velocidadeanimaçao", 3);
            agent.nav.SetDestination(agent.transform.position + (agent.player.transform.position - agent.transform.position).normalized * -1);
            if (agent.nav.remainingDistance >= agent.nav.stoppingDistance)
            {
                animator.SetFloat("velocidadeanimaçao", 2);
                agent.nav.speed = animator.velocity.magnitude;
            }
        }
        else
        {
            agent.ChangeState(new EnemyStateMoveCa(agent, renderer));
        }
    }

    public void Exit()
    {
        animator.SetFloat("velocidadeanimaçao", 1);
    }

}
