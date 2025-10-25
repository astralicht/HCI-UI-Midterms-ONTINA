using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSceneManager : MonoBehaviour
{
    public void SwitchToGameScene()
    {
        SceneManager.LoadScene("Game");
    }
}
