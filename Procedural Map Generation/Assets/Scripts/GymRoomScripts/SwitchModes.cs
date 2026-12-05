using UnityEngine;

public class SwitchModes : MonoBehaviour
{
    public enum SwitchType { SCISSORS, NEEDLE}
    public SwitchType type;
    public HueVariables hueVariables;
    public static bool scissorsMode, needleMode;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (type == SwitchType.SCISSORS)
            {
                needleMode = false;
                scissorsMode = !scissorsMode;
                if (scissorsMode)
                {
                    hueVariables.hue = HueVariables.HueStyle.MAGENTA;
                }
                else
                {
                    hueVariables.hue = HueVariables.HueStyle.COLORLESS;
                }
            }
            if (type == SwitchType.NEEDLE)
            {
                needleMode = !needleMode;
                scissorsMode = false;
                if (needleMode)
                {
                    hueVariables.hue = HueVariables.HueStyle.CYAN;
                }
                else
                {
                    hueVariables.hue = HueVariables.HueStyle.COLORLESS;
                }
            }
            other.GetComponent<PlayerHueHandle>().SetHue();
        }
    }
}
