using UnityEngine;

[CreateAssetMenu(fileName = "HueVariables", menuName = "Matiz/HueVariables")]
public class HueVariables : ScriptableObject
{
    public enum HueStyle { MAGENTA, CYAN, YELLOW, COLORLESS}
    public HueStyle hue = HueStyle.COLORLESS;

    [Header("Elementos da UI")]
    public UiHueCollections UIElements;

    [Header("Elementos da Tayla")]
    public TaylaHueCollection TaylaElements;
}
