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
    }
}