using UnityEngine;
using FMODUnity;
using FMOD.Studio;
public class AudioManager : MonoBehaviour
{
    [Header("Volume")]
   // [Range(0,1)]
   // public float MasterVolume =1;
    [Range(0,1)]
    public float MusicVolume =1;
    [Range(0,1)]
    public float SfxVolume =1;
    //private Bus MasterBus;
    private Bus MusicBus;
    private Bus SfxBus;
   public static AudioManager instance{get;private set;}

    private void Awake()
    {
        instance = this;

       // MasterBus = RuntimeManager.GetBus("bus:/");
        MusicBus = RuntimeManager.GetBus("bus:/Music");
        SfxBus = RuntimeManager.GetBus("bus:/SFX");
    }
    
    private void Update()
    {
        //MasterBus.setVolume(MasterVolume);
        MusicBus.setVolume(MusicVolume);
        SfxBus.setVolume(SfxVolume);
    }

    public void PlayOneShot(EventReference sound,Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound,worldPos);
    }


}
