using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class EnemyStateMoveCa: IState
{
    EnemyAgentCa agent;
    public int chace;
    public float time;
    public Animator animator;
    public Formacao formacao;
    public SkinnedMeshRenderer renderer;
    float rotationSpeed = 5f;
    public EnemyStateMoveCa(EnemyAgentCa agent, SkinnedMeshRenderer renderer)
    {
        this.agent = agent;
        this.renderer = renderer;
    }

    public void Enter()
    {
        //Debug.Log("Move entrou");
        renderer.material.color = Color.blue;
        chace = Random.Range(0, 100);
        time = Random.Range(5, 10);
        animator = agent.GetComponent<Animator>();
        //animator.SetBool("IsMoving", true);
        animator.SetBool("andar", true);
        agent.nav.SetDestination(agent.transform.position + (Random.insideUnitSphere * 5));
        

        
    }

    public void Execute(float delta)
    {
        if (!agent.Lider && agent.grupo.membros.Count > 1)
        {
            trocarformacao(agent.formacaoes[0].qualformacao);
            animator.SetFloat("velocidadeanimaçao", 2);
        }
        else if (agent.Lider)
        {
            formacao = agent.formacaoes[0];
        }
        formacao.mover(agent, this, delta);
        if (agent.nav.remainingDistance >= agent.nav.stoppingDistance)
        {
            animator.SetFloat("velocidadeanimaçao", 2);
            agent.nav.speed = animator.velocity.magnitude;
        }
        else
        {
            float velocidadeAtual = animator.velocity.magnitude;
            float velocidadeAnimacao = animator.GetFloat("velocidadeanimaçao");

            if (velocidadeAtual > 0.001f &&
                float.IsFinite(velocidadeAtual) &&
                float.IsFinite(agent.nav.speed) &&
                float.IsFinite(velocidadeAnimacao))
            {
                float resultado = (agent.nav.speed * velocidadeAnimacao) / velocidadeAtual;

                if (float.IsFinite(resultado))
                {
                    animator.SetFloat("velocidadeanimaçao", resultado);
                }
            }
        }
    }

    public void Exit()
    {
        agent.nav.ResetPath();
        animator.SetFloat("velocidadeanimaçao", 1);
    }

    public void trocarformacao(int i)
    {
        if (!agent.Lider)
        {
            formacao = agent.formacaoes[i];
        }
    }
    
}
