using UnityEngine;
using UnityEngine.SceneManagement;

public class RunSetupFunctions : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("FirstRoom");
    }
}
