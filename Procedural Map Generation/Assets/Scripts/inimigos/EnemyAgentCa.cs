using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAgentCa : MonoBehaviour
{
    IState state;
    public PlayerAgent player = null;
    public float radius = 4.8f;
    public float vida = 0f;
    public SkinnedMeshRenderer renderer;
    public EnemySkillData s1, s2;
    public NavMeshAgent nav;
    public EnemyAttackCheck check;
    public bool Lider = false;
    public SphereCollider collider;
    public Grupo grupo;
    public List<Formacao> formacaoes = new List<Formacao>();
    
    void OnEnable()
    {
        grupo = formacaoes[0].CriarGrupo(this);
        //Debug.Log(string.Join(", ", grupo.membros) + gameObject.name);
        nav = GetComponent<NavMeshAgent>();
        check = GetComponent<EnemyAttackCheck>();
        collider = GetComponent<SphereCollider>();
        state = new EnemyStateIdleCa(this, renderer);
        collider = GetComponent<SphereCollider>();
        state?.Enter();
        //nav.avoidancePriority = UnityEngine.Random.Range(30, 100);
        collider.radius = radius;
    }
    
    void Update()
    {
        state?.Execute(Time.deltaTime);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<EnemyAgentCa>())
        {
            Grupo outro = other.gameObject.GetComponent<EnemyAgentCa>().grupo;

            if (outro == null || this.grupo == outro) return;

            formacaoes[0].Fundir(grupo, outro);
            
        }
        else if (other.CompareTag("Player") &&  player == null)
        {
            player = other.GetComponent<PlayerAgent>();
        }
    }
    /*private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy") && (this.state is EnemyStateMoveCa or EnemyStateFleeCa))
        {
            neighbours.Remove(other.GetComponent<EnemyAgentCa>());
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other != null)
        {
            if (player == null)
            {
                if (other.CompareTag("Player"))
                {
                    player = other.GetComponent<PlayerAgent>();
                }
            }
            if (other.CompareTag("Enemy") && (this.state is EnemyStateMoveCa or EnemyStateFleeCa))
            {
                if (!neighbours.Contains(other.GetComponent<EnemyAgentCa>()))
                {
                    neighbours.Add(other.GetComponent<EnemyAgentCa>());
                }
            }
        }
    }*/
    
    public void ChangeState(IState state)
    {
        this.state?.Exit();
        this.state = state;
        state?.Enter();
    }

    public void dano(int dano)
    {
        vida -= dano;
    }  
}
