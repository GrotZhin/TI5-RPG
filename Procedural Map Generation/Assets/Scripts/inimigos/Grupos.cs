using System.Collections.Generic;
using System.Diagnostics;

public class Grupo
{
    public List<EnemyAgentCa> membros = new();

    public void Adicionar(EnemyAgentCa agente)
    {
        if (!membros.Contains(agente))
        {
            membros.Add(agente);
        }
    }
    public void elegerlider()
    {
        int i = UnityEngine.Random.Range(0, membros.Count);
        foreach (EnemyAgentCa agente in membros) 
        {
            if (agente == membros[i])
            {
                agente.Lider = true;
                agente.nav.avoidancePriority = 100;
            }
            else
            {
                agente.Lider = false;
                agente.nav.avoidancePriority = 50;
            }
        }
        EnemyAgentCa tmp = membros[i];
        membros.Remove(membros[i]);
        membros.Insert(0, tmp);
    }

    public void remover(EnemyAgentCa agent)
    {
        membros.Remove(agent);
        if (membros.Count > 1)
        {
            elegerlider();
        }
    }
}