using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "FormationArch", menuName = "AI/FormationArch")]
public class FormationArch : Formation
{
    [SerializeField]
    float formationRadius = 3f;
    [SerializeField]
    float angle = 180f;

    public override Vector3 GetPosition(Agent agent)
    {
        if (!agent.isLeader) return GetFormation(agent);
        NavMeshHit hit;

        if (target != null)
        {
            if ((agent.transform.position - target.position).magnitude < 3 * radius)
            {
                Vector3 targetPoint = target.position;
                Vector3 destinyPoint = agent.transform.position;

                if (NavMesh.SamplePosition(targetPoint, out hit, 2f, 1))
                {
                    destinyPoint = hit.position;
                }
                return destinyPoint;
            }
        }
        return base.GetPosition(agent);
    }

    public override Vector3 GetFormation(Agent agent)
    {
        Transform leader = agent.group.leader.transform;
        int index = agent.group.list.IndexOf(agent);

        Quaternion rotation = Quaternion.Euler(0, (angle/(agent.group.list.Count)) * index, 0);
        Vector3 direction = rotation * (-leader.right * formationRadius);
        Vector3 position = leader.position - direction;

        
        FixPosition(position, leader.position);
        return position;
    }
}
