
using System.Collections;
using System.IO;

using UnityEngine;


public class AgressiveWalk : IState
{
    Agent agent;
    private Vector2 velocity;
    private Vector2 smoothDeltaPosition;
   

    public AgressiveWalk(Agent agent)
    {
        this.agent = agent;

    }
    public void Enter()
    {
        Debug.Log("Entrei no walk stae");
        agent.animator.applyRootMotion = true;
        agent.agent.updatePosition = false;
        agent.agent.updateRotation = true;
        agent.agent.speed = 7f;

        // agent.Invoke("Move", 1);
        


        //agent.StartCoroutine(SortState(1));
    }

    private void SyncronizeAnimator()
    {
        Vector3 worldDeltaPosition = agent.agent.nextPosition - agent.transform.position;
        worldDeltaPosition.y = 0;

        float dx = Vector3.Dot(agent.transform.right, worldDeltaPosition);
        float dy = Vector3.Dot(agent.transform.forward, worldDeltaPosition);
        Vector2 deltaPosition = new Vector2(dx, dy);

        float smooth = Mathf.Min(1, Time.deltaTime / 0.1f);
        smoothDeltaPosition = Vector2.Lerp(smoothDeltaPosition, deltaPosition, smooth);

        velocity = smoothDeltaPosition / Time.deltaTime;
        if (agent.agent.remainingDistance <= agent.agent.stoppingDistance)
        {
            velocity = Vector2.Lerp(Vector2.zero, velocity, agent.agent.remainingDistance / agent.agent.stoppingDistance);
        }
        bool shouldMove = velocity.magnitude > 0.5f
            && agent.agent.remainingDistance > agent.agent.stoppingDistance;

        agent.animator.SetBool("walk", shouldMove);
        agent.animator.SetFloat("locomotion", velocity.magnitude);

        float deltaMagnitude = worldDeltaPosition.magnitude;

        if (deltaMagnitude > agent.agent.radius)
        {
            agent.transform.position = Vector3.Lerp(agent.animator.rootPosition, agent.agent.nextPosition, smooth);
        }
    }
   

    
    public void Execute(float delta)
    {
        agent.agent.SetDestination(PlayerStats.Instance.transform.position);
        SyncronizeAnimator();
    }

    public void Exit()
    {
       
    }
}
