using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
[CreateAssetMenu(fileName = "normal", menuName = "Formacao/normal")]
public class Formacao : ScriptableObject
{
    public int qualformacao = 1;
    public List<Grupo> grupos = new List<Grupo>();
    public virtual void mover(EnemyAgentCa agent, EnemyStateMoveCa State, float delta)
    {
        if (agent.player)
        {
            if ((agent.player.transform.position - agent.transform.position).magnitude < 1.5f)
            {
                if (State.chace > 80)
                {
                    agent.ChangeState(new EnemyStateMoveCa(agent, agent.renderer));
                }
                else
                {
                    agent.ChangeState(new EnemyStateAttackCa(agent, State.renderer));
                }
                return;
            }
            if ((agent.nav.pathEndPosition - agent.player.transform.position).magnitude > 2)
            {
                agent.nav.SetDestination(agent.player.transform.position + UnityEngine.Random.insideUnitSphere);
            }
        }
        else
        {
            if (agent.nav.remainingDistance <= agent.nav.stoppingDistance)
            {
                if (UnityEngine.Random.Range(0, 100) < 10)
                {
                    agent.ChangeState(new EnemyStateIdleCa(agent, State.renderer));
                }
                else
                {
                    agent.nav.SetDestination(agent.transform.position + (UnityEngine.Random.insideUnitSphere * 15));
                }
            }
            else
            {
                //dir = this.agent.control.Move();
                //dir.y = 0;
                //agent.nav.velocity = this.agent.control.Move(1, agent.nav.desiredVelocity);
                //Debug.Log(agent.nav.velocity + "  " + this.agent.control.Move(1, agent.nav.desiredVelocity));
            }
        }
        State.time -= delta;
        //agent.nav.speed = State.animator.velocity.magnitude;
    }

    public Grupo CriarGrupo(EnemyAgentCa objeto)
    {
        Grupo novo = new Grupo();

        novo.Adicionar(objeto);
        grupos.Add(novo);
        novo.elegerlider();
        return novo;
    }
    public void Fundir(Grupo a, Grupo b)
    {
        if (a == b) return;

        foreach (var membro in b.membros)
        {
            a.Adicionar(membro);
            membro.grupo = a;
        }
        
        grupos.Remove(b);
        b.membros.Clear();
        a.elegerlider();
        quemeolider(a);
    }

   public EnemyAgentCa quemeolider(Grupo g)
    {
        foreach(EnemyAgentCa membro in g.membros)
        {
            if (membro.Lider)
            {
                //Debug.Log(membro.name);
                return membro;
            }
            
        }
        return null;
    }
}
