using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "HueVariables", menuName = "Matiz/HueVariables")]
public class HueVariables : ScriptableObject
{
    public enum HueStyle { MAGENTA, CYAN, YELLOW, COLORLESS}
    public HueStyle hue = HueStyle.COLORLESS;

    [Header("Elementos da UI")]
    public UiHueCollections UIElements;

    [Header("Elementos da Tayla")]
    public TaylaHueCollection TaylaElements;

    public UnityAction SetHue;

    void HueChange(HueStyle hue)
    {
        this.hue = hue;
        if (SetHue != null)
            SetHue();
    }

    public void ChangeToMagenta() => HueChange(HueStyle.MAGENTA);
    public void ChangeToCyan() => HueChange(HueStyle.CYAN);
    public void ChangeToYellow() => HueChange(HueStyle.YELLOW);
    public void ChangeToColorless() => HueChange(HueStyle.COLORLESS);
}
