using System;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "FormacaoLine", menuName = "Formacao/Line")]
public class FormacaoLine : Formacao
{
  
    public override void mover(EnemyAgentCa agent, EnemyStateMoveCa State, float delta)
    {
        EnemyAgentCa lider = quemeolider(agent.grupo);
        if (lider != null && agent.player == null)
        {
            agent.nav.SetDestination(lider.transform.position - lider.transform.forward * (agent.nav.radius * 3) * (agent.grupo.membros.IndexOf(agent) * 2));
        }
        else
        {
            if (State.chace < 40)
            {
                agent.ChangeState(new EnemyStateTransformarCa(agent, State.renderer));
            }
            else
            {
                agent.nav.SetDestination(agent.player.transform.position - agent.player.transform.forward * (agent.nav.radius * 2) * (agent.grupo.membros.IndexOf(agent) * 2));
                if (agent.nav.remainingDistance <= agent.nav.stoppingDistance)
                {
                    quemeolider(agent.grupo).player = agent.player;
                    agent.ChangeState(new EnemyStateIdleCa(agent, State.renderer));
                }
            }
        }
    }
}
