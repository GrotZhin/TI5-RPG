using UnityEngine;
using UnityEngine.InputSystem;

public class CheatManager : MonoBehaviour
{
    public GameObject cubes;
    bool isOn = false;
    void Start()
    {
        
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
