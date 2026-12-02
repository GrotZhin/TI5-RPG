using System;
using UnityEngine;

[CreateAssetMenu(fileName = "FormacaoLine", menuName = "Formacao/Line")]
public class FormacaoLine : Formacao
{
  
    public override void mover(EnemyAgentCa agent, EnemyStateMoveCa State, float delta)
    {
        State.animator.SetFloat("velocidadeanimaçao", 2);
        Debug.Log(State.formacao);
        EnemyAgentCa lider = quemeolider(agent.grupo);
        Debug.Log("A" + agent.grupo.membros.IndexOf(agent));
        agent.nav.SetDestination(lider.transform.position - lider.transform.forward * (agent.nav.radius * 2) * (agent.grupo.membros.IndexOf(agent) * 2));
    }
}
