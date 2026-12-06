using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "FormationWedge", menuName = "AI/FormationWedge")]
public class FormationWedge : Formation
{
    [SerializeField] float angle = 60f;
    [SerializeField] float spacing = 3f;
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
        int side = (index%2 ==0) ? 1 : -1;
        int row = (index / 2) + 1;
        float halfAngle = angle / 2;
        float rotation = side * halfAngle;

        Quaternion rot = Quaternion.Euler(0, rotation, 0);
        Vector3 direction = rot * (-leader.forward);
        Vector3 position = leader.position + direction * spacing * row;
        FixPosition(position, leader.position);
        return position;
    }
}
