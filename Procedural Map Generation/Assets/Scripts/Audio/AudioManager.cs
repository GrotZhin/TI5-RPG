using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;
public class AudioManager : MonoBehaviour
{
    [Header("Eventos")]
    [SerializeField] private FmodEvents events;
    public FmodEvents Events => events;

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

    [Header("Track Sounds")]
    [SerializeField] private string lobby;
    private EventInstance TrackInstance;
    private FMOD.GUID CurrentTrack;
    private EventInstance PauseInstance;

   public static AudioManager instance{get;private set;}

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

       // MasterBus = RuntimeManager.GetBus("bus:/");
        MusicBus = RuntimeManager.GetBus("bus:/Music");
        SfxBus = RuntimeManager.GetBus("bus:/SFX");

        // carrega o que foi salvo; na primeira vez usa o valor do Inspector
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", MusicVolume);
        SfxVolume = PlayerPrefs.GetFloat("SfxVolume", SfxVolume);
    }

    private void OnEnable()
    {
        if (instance == this) SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnDestroy()
    {
        if (instance != this) return;

        SaveVolumes();
        SetPaused(false);
        StopTrackSound();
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

    public void PlayOneShotWithParam(EventReference sound, Vector3 worldPos, string paramName, float paramValue)
    {
    EventInstance instance = RuntimeManager.CreateInstance(sound);
    instance.set3DAttributes(RuntimeUtils.To3DAttributes(worldPos));
    instance.setParameterByName(paramName, paramValue);
    instance.start();
    instance.release();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;

        SetPaused(false); // nao leva o abafado pra outra cena

        if (scene.name == lobby)
            PlayTrackSound(events.LobbyST);
        else
            StopTrackSound();
    }

    public void PlayTrackSound(EventReference music)
    {
        if (TrackInstance.isValid() && CurrentTrack.Equals(music.Guid)) return;

        StopTrackSound();
        CurrentTrack= music.Guid;
        TrackInstance = RuntimeManager.CreateInstance(music);
        TrackInstance.start();
    }

    public void StopTrackSound()
    {
        if (!TrackInstance.isValid()) return;

        TrackInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        TrackInstance.release();
        TrackInstance.clearHandle();
    }
    public void SetTrackLayer(string parameterName, float value)
    {
        if (TrackInstance.isValid())
            TrackInstance.setParameterByName(parameterName, value);
    }

    public void SetPaused(bool paused)
    {
        if (paused)
        {
            if (PauseInstance.isValid()) return;

            PauseInstance = RuntimeManager.CreateInstance(events.PauseSnapshot);
            PauseInstance.start();
        }
        else
        {
            if (!PauseInstance.isValid()) return;

            SaveVolumes();
            PauseInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            PauseInstance.release();
            PauseInstance.clearHandle();
        }
    }

    private void OnApplicationQuit() => SaveVolumes();

    public void SaveVolumes()
    {
        PlayerPrefs.SetFloat("MusicVolume", MusicVolume);
        PlayerPrefs.SetFloat("SfxVolume", SfxVolume);
        PlayerPrefs.Save();
    }
}