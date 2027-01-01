using UnityEngine;
using FMODUnity;
 
[CreateAssetMenu(fileName = "FmodEvents", menuName = "Audio/Fmod Events")]
public class FmodEvents : ScriptableObject
{
    [field: Header("TaylaMoviment SFX")]
    [field: SerializeField] public EventReference HeelWalk { get; private set; }
    [field: SerializeField] public EventReference Jump { get; private set; }
    [field: SerializeField] public EventReference Fallback { get; private set; }

    [field: Header("Coin SFX")]
    [field: SerializeField] public EventReference CollectCoin { get; private set; }
    [field: SerializeField] public EventReference CoinSpawn { get; private set; }

    [field: Header("Ui SFX")]
    [field: SerializeField] public EventReference ButtonSelect { get; private set; }
    [field: SerializeField] public EventReference OptionsOpen { get; private set; }
    [field: SerializeField] public EventReference OptionsClose { get; private set; }
    [field: SerializeField] public EventReference ZipperForward { get; private set; }
    [field: SerializeField] public EventReference ZipperBack { get; private set; }

    [field: Header("Ambiente SFX")]
    [field: SerializeField] public EventReference BarrierLoop { get; private set; }
    
    [field: Header("Track Sounds")]
    [field: SerializeField] public EventReference LobbyST { get; private set; }

    [field: Header("Snapshots")]
    [field: SerializeField] public EventReference PauseSnapshot { get; private set; }
}
