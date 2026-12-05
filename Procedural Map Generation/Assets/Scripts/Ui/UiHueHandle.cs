using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UiHueHandle : MonoBehaviour
{
    public HueVariables hueVariables;
    [SerializeField]
    Image screenRect, itensSlot, weapon;
    [SerializeField]
    Image[] healthBar;

    void Awake()
    {
        hueVariables.SetHue += SetHue;
        SetHue();
    }
    private void OnDestroy()
    {
        hueVariables.SetHue -= SetHue;
    }

    public void SetHue()
    {
        var UIElements = hueVariables.UIElements;
        itensSlot.color = Color.white;
        weapon.color = Color.white;
        switch (hueVariables.hue)
        {
            case HueVariables.HueStyle.MAGENTA:
                screenRect.sprite = UIElements.magenta.screenRect;
                itensSlot.sprite = UIElements.magenta.itemSlots;
                weapon.sprite = UIElements.magenta.weapon;

                foreach(Image bar in healthBar) bar.color = UIElements.magenta.color;
                break;

            case HueVariables.HueStyle.CYAN:
                screenRect.sprite = UIElements.cyan.screenRect;
                itensSlot.sprite = UIElements.cyan.itemSlots;
                weapon.sprite = UIElements.cyan.weapon;

                foreach (Image bar in healthBar) bar.color = UIElements.cyan.color;
                break;

            case HueVariables.HueStyle.YELLOW:
                screenRect.sprite = UIElements.yellow.screenRect;
                itensSlot.sprite = UIElements.yellow.itemSlots;
                weapon.sprite = UIElements.yellow.weapon;

                foreach (Image bar in healthBar) bar.color = UIElements.yellow.color;
                break;

            case HueVariables.HueStyle.COLORLESS:
                //screenRect.sprite = UIElements.yellow.screenRect;
                itensSlot.sprite = null;
                itensSlot.color = Color.clear;
                weapon.sprite = null;
                weapon.color = Color.clear;

                //foreach (Image bar in healthBar) bar.color = UIElements.yellow.color;
                break;
        }
    }
}
