
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IslandManager : MonoBehaviour
{

    public List<Agent> enemies;

    public int islandId = 0;
    public static IslandManager islandManager;

    [SerializeField]
    private DoorsInScene island;
    [SerializeField]
    GameObject wallCol;
    [SerializeField]
    bool firstIsle = false;
    
    public bool hasAnotherWave = false;
    public bool combatStarted = false;
    [SerializeField] SpawnEnemies spawnEnemies;
    public SpawnEnemies SpawnEnemies => spawnEnemies;
    void Awake()
    {
        islandManager = this;
    }
    void Start()
    {
        if (firstIsle) OpenDoor();
         Debug.Log("entrei na ilha");
    }

    void LateUpdate()
    {   
      

    }
    public void CloseDoors()
    {
        Debug.Log("closeDoors");
        foreach (var item in island.doors)
        {
            if (item == null) continue;
            if (!item.isOpen) continue;

            item.isOpen = false;

            item.mesh.SetActive(true);
            item.animator.Play("DoorLock", 0, 0f);
        }
        if (wallCol != null) wallCol.SetActive(true);
    }
    [ContextMenu("OpenDoor")]
    public void OpenDoor()
    {

        foreach (var item in island.doors)
        {
            if (item == null) continue;
            if (item.isOpen) continue;
            item.isOpen = true;
            item.pair.isOpen = true;
            item.animator.Play("DoorUnlock", 0, 0f);


            StartCoroutine(DisableMesh(item.animator, item));
        }
        if (wallCol != null) wallCol.SetActive(false);
    }
    IEnumerator DisableMesh(Animator animator, DoorPos item)
    {
        yield return new WaitUntil(() =>
        animator.GetCurrentAnimatorStateInfo(0).IsName("DoorUnlock"));

        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1);
        item.mesh.SetActive(false);
        item.pair.mesh.SetActive(false);
    }

    public bool AnotherWave()
    {
        bool rd = Random.value >  0.5f;
        return rd;
    }
    
    public void AnotherWaveOrOpenDoor(Agent agent)
  {
    
      enemies.Remove(agent);

      if (enemies.Count <= 0)
      {
        if (AnotherWave() && !hasAnotherWave)
        {
          SpawnEnemies.SpawnEnemy();
          hasAnotherWave = true;
        }
        else
          OpenDoor();
      }
    
  }
}
