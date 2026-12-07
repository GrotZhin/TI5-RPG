using Unity.VisualScripting;
using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    [SerializeField] private Agent[] enemy;
    [SerializeField] private int min = 18;
    [SerializeField] private int max = 27;
    [SerializeField] private float radius;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] IslandManager islandManager;
    int waveCount = 0;
    
    void Start()
    {
        SpawnEnemy();
    }
    public void SpawnEnemy()
    {

       var count = Random.Range(min, max);


        for (int i = 0; i < count; i++)
        {
            var circle = Random.insideUnitSphere * radius;
            circle.y = 0;
            var rd = Random.Range(0, enemy.Length);
            var pos = spawnPoints[i % spawnPoints.Length];

            enemy[rd].islandManager = islandManager;
            islandManager.enemies.Add(Instantiate(enemy[rd], pos.position + circle, Quaternion.identity, pos));

        }
        foreach (var enemy in spawnPoints )
        {
            var group = enemy.GetComponent<GroupFormation>();
            if(group.list.Count <= 0) continue;
           group.SetLeader();
           
        }
        waveCount ++;
        
        islandManager.CloseDoors();
        islandManager.combatStarted = true;
        if(waveCount == 2)islandManager.hasAnotherWave = true;
    }

}

