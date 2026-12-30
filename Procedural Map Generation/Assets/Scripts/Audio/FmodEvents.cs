using UnityEngine;
using FMODUnity;
public class FmodEvents : MonoBehaviour
{
    [field: Header("TaylaMoviment SFX")]
    [field: SerializeField] public EventReference HeelWalk{get;private set;}
    [field: Header("Coin SFX")]

    [field: SerializeField] public EventReference CollectCoin{get;private set;}


     public static FmodEvents instance{get;private set;}

    private void Awake()
    {
        instance = this;
    }
}
