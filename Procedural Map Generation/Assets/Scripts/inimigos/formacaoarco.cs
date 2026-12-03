using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "formacaoarco", menuName = "Formacao/formacaoarco")]
public class formacaoarco : Formacao
{
    [SerializeField] float angle = 180f;
    [SerializeField] float radius = 3f;
    public override void mover(EnemyAgentCa agent, EnemyStateMoveCa State, float delta)
    {
        EnemyAgentCa lider = quemeolider(agent.grupo);
        if (lider != null && agent.player == null)
        {
            Quaternion rot = quaternion.Euler(0, (angle / agent.grupo.membros.Count) * agent.grupo.membros.IndexOf(agent), 0);
            Vector3 dir = rot * (-lider.transform.right * radius);
            Vector3 pos = lider.transform.position - dir;
            agent.nav.SetDestination(pos);
        }
        else
        {
            Quaternion rot = quaternion.Euler(0, (angle / agent.grupo.membros.Count) * agent.grupo.membros.IndexOf(agent), 0);
            Vector3 dir = rot * (-agent.player.transform.right * radius);
            Vector3 pos = agent.player.transform.position - dir;
            agent.nav.SetDestination(pos);
            if (agent.nav.remainingDistance <= agent.nav.stoppingDistance)
            {
                quemeolider(agent.grupo).player = agent.player;
                agent.ChangeState(new EnemyStateIdleCa(agent, State.renderer));
            }
        }
    }
}
