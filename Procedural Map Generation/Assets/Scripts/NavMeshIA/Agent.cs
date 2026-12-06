using System.Collections;
using System.Xml.Serialization;

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.Localization.SmartFormat.Utilities;

[RequireComponent(typeof(NavMeshAgent))]
public class Agent : MonoBehaviour
{
    [HideInInspector]
    public NavMeshAgent agent;
    public bool isLeader = false;
    [HideInInspector]
    public GroupFormation group;
    public UnityEvent done;
    public EnemyStatusManager stats;
    public Animator animator;
    public EnemyAttackCheck attackCheck;
    public SkinnedMeshRenderer renderer;
    [HideInInspector]
    public bool droppedLoot;
    public bool isDead = false;
    bool waitingFlashEffect;
    [SerializeField] public IslandManager islandManager;

    IState state;
    public IState State
    {
        get => state;
        set => state = value;

    }


    public void OnAnimatorMove()
    {
        Vector3 rootPosition = animator.rootPosition;
        rootPosition.y = agent.nextPosition.y;
        agent.transform.position = rootPosition;
        agent.nextPosition = rootPosition;
    }


    public void FlashEffect(float duration, SkinnedMeshRenderer mat)
    {

        if (waitingFlashEffect) return;

        mat.material.EnableKeyword("_EMISSION");
        Color actualColor = mat.material.GetColor("_EmissionColor");
        mat.material.SetColor("_Emissive_Color", Color.white * 3f);

        StartCoroutine(ReturnColor(duration, mat, actualColor));
    }
    IEnumerator ReturnColor(float duration, SkinnedMeshRenderer mat, Color color)
    {
        waitingFlashEffect = true;
        yield return new WaitForSecondsRealtime(duration);
        mat.material.SetColor("_Emissive_Color", color);
        waitingFlashEffect = false;
    }
    public void ChangeState(IState state)
    {
        this.state?.Exit();
        this.state = state;
        state?.Enter();
    }
    public virtual void Die(Agent agent) { }
    public virtual void Walk(Agent agent) { }
    public void Remove()
    {
        Destroy(gameObject);
    }

}

