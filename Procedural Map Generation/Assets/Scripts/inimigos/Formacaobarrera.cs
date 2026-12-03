using UnityEngine;

[CreateAssetMenu(fileName = "Formacaobarrera", menuName = "Formacao/Formacaobarrera")]
public class Formacaobarrera : Formacao
{
    [SerializeField] float leaderDistance = 4f;
    [SerializeField] float spacing = 3f;

    public override void mover(EnemyAgentCa agent, EnemyStateMoveCa State, float delta)
    {
        Transform lider = quemeolider(agent.grupo).transform;
        int index = agent.grupo.membros.IndexOf(agent);
        int total = agent.grupo.membros.Count;
        float offset = (index - (total - 1) * 0.5f) * spacing;
        Vector3 backward = -lider.forward * leaderDistance;
        Vector3 lateral = lider.right * offset;
        Vector3 pos = lider.position + backward + lateral;
        agent.nav.SetDestination(pos);
        if (agent.player != null)
        {
            quemeolider(agent.grupo).player = agent.player;
            if ((agent.player.transform.position - agent.transform.position).magnitude < 1.5f)
            {
                agent.ChangeState(new EnemyStateAttackCa(agent, State.renderer));
                return;
            }
        }
    }
}
