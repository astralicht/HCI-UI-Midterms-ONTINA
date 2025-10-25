using UnityEngine;

public class MainMenuPanelManager : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject soundSettingsPanel;

    private void Start()
    {
        menuPanel.SetActive(true);
        soundSettingsPanel.SetActive(false);
    }

    public void ShowMainMenu()
    {
        menuPanel.SetActive(true);
        soundSettingsPanel.SetActive(false);
    }

    public void ShowSoundSettings()
    {
        menuPanel.SetActive(false);
        soundSettingsPanel.SetActive(true);
        
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
