
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIslandManager : IslandManager
{

    public static BossIslandManager bossIslandManager;
    [SerializeField] Animator anim;

    [SerializeField] GameObject elevator;

    public int waveCount = 0;

    void Awake()
    {
        bossIslandManager = this;
    }
    void Start()
    {

        PlayerStats.Instance.isBoss = true;
    }



    public void CallElevator()
    {
        elevator.SetActive(true);
    }
   public void AnotherBossWave(Agent agent)
    {
        enemies.Remove(agent);
        if (enemies.Count <= 0)
            if (waveCount < 4)
            {
                waveCount++;
                SpawnEnemies.SpawnEnemy();

            }
            else
            {
                CallElevator();
                OpenDoor();
            }
    }
}




