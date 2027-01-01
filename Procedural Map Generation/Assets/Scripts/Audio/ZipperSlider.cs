using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class ZipperSlider : MonoBehaviour
{
    [SerializeField] private int teeth = 30;           
    [SerializeField] private float grainTime = 0.07f;  
    [SerializeField] private float pitchVariation = 0.03f;

    private Slider slider;
    private int length;
    private float lastValue;
    private int lastTooth;
    private bool ready;

    private void Awake() => slider = GetComponentInChildren<Slider>();

    private void Start()
    {
        EventDescription description = RuntimeManager.GetEventDescription(AudioManager.instance.Events.ZipperForward);
        description.getLength(out length);
    }

    private void OnEnable() => ready = false;

    private void Update()
    {
        float value = slider.normalizedValue;
        int tooth = Mathf.RoundToInt(value * teeth);

        if (ready && tooth != lastTooth && length > 0)
            StartCoroutine(PlayGrain(value, value > lastValue));

        lastValue = value;
        lastTooth = tooth;
        ready = true;
    }

    private IEnumerator PlayGrain(float value, bool goingForward)
    {
        EventReference sound = goingForward? AudioManager.instance.Events.ZipperForward: AudioManager.instance.Events.ZipperBack;
        float t = goingForward ? value : 1f - value;
        int grainMs = (int)(grainTime * 1000f);

        EventInstance grain = RuntimeManager.CreateInstance(sound);
        grain.setTimelinePosition(Mathf.Clamp((int)(t * length), 0, Mathf.Max(0, length - grainMs)));
        grain.setPitch(1f + Random.Range(-pitchVariation, pitchVariation));
        grain.start();
        grain.release();

        yield return new WaitForSecondsRealtime(grainTime);
        grain.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }
}