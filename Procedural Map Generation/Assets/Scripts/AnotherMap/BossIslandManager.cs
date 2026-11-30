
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
}




