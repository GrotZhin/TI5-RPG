
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIslandManager : IslandManager
{

    public static BossIslandManager bossIslandManager;
    [SerializeField] Animator anim;
    public bool isBoss = false;
    [SerializeField] GameObject elevator;
   
    public int waveCount = 0;
    
    void Awake()
    {
        bossIslandManager = this;
    }
    void Start()
    {
        Debug.Log("entrei na do boss");
        
        PlayerStats.Instance.isBoss = true;
    }

   

    public void CallElevator()
    {
        elevator.SetActive(true);
    }
}




