using UnityEngine;
using UnityEngine.InputSystem;

public class CheatManager : MonoBehaviour
{
    public GameObject cubes;
    static bool isOn = false;
    void Start()
    {
        cubes.SetActive(isOn);
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.f1Key.wasPressedThisFrame)
        {
            isOn = !isOn;
            cubes.SetActive(isOn);
        }
    }
}
