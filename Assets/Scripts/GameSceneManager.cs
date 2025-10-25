using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public void SwitchToMainMenuScene()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
