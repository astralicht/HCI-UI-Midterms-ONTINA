using TMPro;
using UnityEngine;

public class CharacterInfo : MonoBehaviour
{
    public GameObject characterInfoPanel;
    [SerializeField] public string characterName;
    
    [TextArea(3, 10)]
    [SerializeField] public string characterStats;

    [TextArea(3, 10)]
    [SerializeField] public string characterDescription;

    public void setCharacterInfoPanel()
    {
        characterInfoPanel.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = characterName;
        characterInfoPanel.transform.Find("Stats").GetComponent<TextMeshProUGUI>().text = characterStats;
        characterInfoPanel.transform.Find("Description").GetComponent<TextMeshProUGUI>().text = characterDescription;
    }
}
