using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "FormationShield", menuName = "AI/FormationShield")]
public class FormationShield : Formation
{
    [SerializeField] float leaderDistance = 4f;
    [SerializeField] float spacing = 2f;
    bool followTarget;

    public override Vector3 GetPosition(Agent agent)
    {
        if (!agent.isLeader) return GetFormation(agent);
        NavMeshHit hit;

        if (target != null)
        {
            if ((agent.transform.position - target.position).magnitude < 3 * radius)
            {
                followTarget = true;

                Vector3 playerDirection = (agent.transform.position - target.position).normalized;
                Vector3 targetPoint = target.position + playerDirection * (leaderDistance + 1);
                Vector3 destinyPoint = agent.transform.position;

                if (NavMesh.SamplePosition(targetPoint, out hit, 2f, 1))
                {
                    destinyPoint = hit.position;
                }
                return destinyPoint;
            }
            else
                followTarget = false;
        }
        return base.GetPosition(agent);
    }

    public override Vector3 GetFormation(Agent agent)
    {
        Transform leader = agent.group.leader.transform;
        int index = agent.group.list.IndexOf(agent);
        int total = agent.group.list.Count;

        float offset = (index - (total - 1) * 0.5f) * spacing;

        Vector3 foward = leader.forward * leaderDistance;
        if (followTarget)
        {
            Vector3 direction = target.position - leader.position;
            //if (direction.magnitude > (leaderDistance))
            //    foward = leader.position + direction.normalized * (leaderDistance - 1);
            //else
            foward = direction.normalized * leaderDistance;
        }
        Vector3 lateral = leader.right * offset;
        Vector3 position = leader.position + foward + lateral;
        FixPosition(position, leader.position);
        return position;
    }
}
