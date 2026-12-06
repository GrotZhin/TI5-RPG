using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "FormationSurround", menuName = "AI/FormationSurround")]
public class FormationSurround : Formation
{
    [SerializeField]
    float formationRadius = 4f;
    Vector3 focalPoint;
    bool followTarget;

    public override Vector3 GetPosition(Agent agent)
    {
        if (!agent.isLeader) return GetFormation(agent);
        NavMeshHit hit;
        if(target != null)
        {
            if((agent.transform.position - target.position).magnitude < 3 * radius)
            {
                followTarget = true;
                Vector3 targetPoint = target.position;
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
        Vector3 randDir = Random.insideUnitSphere * radius;
        randDir.y = 0;
        Vector3 randPoint = agent.transform.position + randDir;
        Vector3 finalPoint = agent.transform.position;
        if (NavMesh.SamplePosition(randPoint, out hit, 2f, 1))
        {
            finalPoint = hit.position;
        }


        return finalPoint;
    }

    public override Vector3 GetFormation(Agent agent)
    {
        Transform leader = agent.group.leader.transform;
        int index = agent.group.list.IndexOf(agent);

        Vector3 center = leader.position + leader.forward * (-formationRadius);
        focalPoint = followTarget ? target.position : center;

        Quaternion angle = Quaternion.Euler(0, (360/(agent.group.list.Count + 1)) * (index+1), 0);
        Vector3 direction = angle * (leader.position - focalPoint).normalized * formationRadius;
        Vector3 position = focalPoint + direction;

        
        FixPosition(position, leader.position);
        return position;
    }
}
