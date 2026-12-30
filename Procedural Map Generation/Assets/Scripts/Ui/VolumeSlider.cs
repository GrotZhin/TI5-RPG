using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    private enum VolumeType 
    {
        // MASTER,
        MUSIC,
        SFX,
    }

    [Header("Type")]
    [SerializeField] private VolumeType volumeType;
    
    private Slider volumeSlider;

    private void Awake()
    {
        volumeSlider = GetComponentInChildren<Slider>();
    }

    private void Start()
    {
        switch (volumeType)
        {
            case VolumeType.MUSIC:
                volumeSlider.value = AudioManager.instance.MusicVolume;
                break;
            case VolumeType.SFX:
                volumeSlider.value = AudioManager.instance.SfxVolume;
                break;
        }

    }

    public void OnSliderChange()
    {
        switch (volumeType)
        {
            case VolumeType.MUSIC:
                AudioManager.instance.MusicVolume = volumeSlider.value;
                break;
            case VolumeType.SFX:
                AudioManager.instance.SfxVolume = volumeSlider.value;
                break;
        }
    }
}