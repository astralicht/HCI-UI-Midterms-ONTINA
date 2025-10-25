using UnityEngine;

public class GamePanelManager : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject soundSettingsPanel;
    public GameObject HUD;
    public GameObject almanacPanel;
    public GameObject characterInfoPanel;

    private void Start()
    {
        HUD.SetActive(true);
        menuPanel.SetActive(false);
        soundSettingsPanel.SetActive(false);
        almanacPanel.SetActive(false);
        characterInfoPanel.SetActive(false);
    }

    public void ShowPauseMenu()
    {
        HUD.SetActive(false);
        menuPanel.SetActive(true);
        soundSettingsPanel.SetActive(false);
        almanacPanel.SetActive(false);
        characterInfoPanel.SetActive(false);
    }

    public void ShowSoundSettings()
    {
        HUD.SetActive(false);
        menuPanel.SetActive(false);
        soundSettingsPanel.SetActive(true);
        almanacPanel.SetActive(false);
        characterInfoPanel.SetActive(false);
    }

    public void ShowAlamanac()
    {
        HUD.SetActive(false);
        menuPanel.SetActive(false);
        soundSettingsPanel.SetActive(false);
        almanacPanel.SetActive(true);
        characterInfoPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        HUD.SetActive(true);
        menuPanel.SetActive(false);
        soundSettingsPanel.SetActive(false);
        almanacPanel.SetActive(false);
        characterInfoPanel.SetActive(false);
    }

    public void ToggleHUD()
    {
        if (!HUD.activeSelf)
        {
            HUD.SetActive(true);
        } else
        {
            HUD.SetActive(false);
        }
    }

    public void OpenCharacterPanel()
    {
        characterInfoPanel.SetActive(true);
    }

    public void CloseCharacterPanel()
    {
        characterInfoPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
