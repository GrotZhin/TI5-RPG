using System;
using System.Collections.Generic;
using Unity.Mathematics;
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
        formacao = agent.formacaoes[0];
        animator = agent.GetComponent<Animator>();
        //animator.SetBool("IsMoving", true);
        animator.SetBool("andar", true);
        animator.Play(animator.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, 0f);
        agent.nav.SetDestination(agent.transform.position + (Random.insideUnitSphere * 5));

        if (!agent.Lider && agent.grupo.membros.Count > 1)
        {
            trocarformacao(1);
        }
    }

    public void Execute(float delta)
    {
        formacao.mover(agent, this, delta);
    }

    public void Exit()
    {
        agent.nav.ResetPath();
    }

    public void trocarformacao(int i)
    {
        if (!agent.Lider)
        {
            formacao = agent.formacaoes[i];
        }
    }
    
}
