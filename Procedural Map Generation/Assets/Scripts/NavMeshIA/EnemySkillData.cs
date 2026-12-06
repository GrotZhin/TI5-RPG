using UnityEngine;

[CreateAssetMenu(fileName = "SkillData", menuName = "EnemySkill/EnemySkillData")]
public class EnemySkillData : ScriptableObject
{
    [SerializeField]
    
    private float damage;
    [SerializeField]
    private int attackPointIndex;
   
    [SerializeField]
    private float hitBox;
   


    public float HitBox => hitBox;
    public float Damage => damage;
    public int AttackPointIndex => attackPointIndex;

  


}
