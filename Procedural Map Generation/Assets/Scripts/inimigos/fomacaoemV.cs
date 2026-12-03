using UnityEngine;

[CreateAssetMenu(fileName = "fomacaoemV", menuName = "Formacao/fomacaoemV")]
public class fomacaoemV : Formacao
{
    [SerializeField] float angle = 180f;
    [SerializeField] float spacing = 3f;

    public override void mover(EnemyAgentCa agent, EnemyStateMoveCa State, float delta)
    {
        EnemyAgentCa lider = quemeolider(agent.grupo);
        if (lider != null && agent.player == null)
        {
            int index = agent.grupo.membros.IndexOf(agent);
            int side = (index % 2 == 0) ? 1 : -1;
            int row = (index / 2) + 1;
            float halfAngle = angle * 0.5f;
            float rotation = side * halfAngle;
            Quaternion rot = Quaternion.Euler(0, rotation, 0);
            Vector3 dir = rot * (-lider.transform.forward);
            Vector3 pos = lider.transform.position + dir * (spacing * row);
            agent.nav.SetDestination(pos);
        }
        else
        {
            if (State.chace < 60)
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
