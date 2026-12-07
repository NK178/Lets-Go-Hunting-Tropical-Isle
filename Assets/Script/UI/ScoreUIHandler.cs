using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;


[System.Serializable]
public class ScoreUIContainer
{
    public GameObject mainPanel;
    public TMP_Text scoreText;
}

public class ScoreUIHandler : MonoBehaviour
{

    [Header("Reference")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private ScoreUIContainer hostContainer;
    [SerializeField] private ScoreUIContainer clientContainer;

    [Header("Debug")]
    [SerializeField] private bool debugEnable; 
    [SerializeField] private bool debugEnableUI; 

    private void OnEnable()
    {
        UIEventBus.onIndividualScoreChanged += OnIndividualScoreChanged;      
        UIEventBus.onToggleScoreUI += ToggleUI;      
    }

    private void OnDisable()
    {
        UIEventBus.onIndividualScoreChanged -= OnIndividualScoreChanged;
        UIEventBus.onToggleScoreUI -= ToggleUI;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (debugEnable)
        {
            mainPanel.gameObject.SetActive(debugEnableUI);
        }
        else
            mainPanel.gameObject.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnIndividualScoreChanged(int playerId, int score)
    {
        ulong id = (ulong)playerId;
        if (id == NetworkManager.ServerClientId)
        {
            hostContainer.scoreText.text = score.ToString();       
        }
        else
        {
            clientContainer.scoreText.text = score.ToString();
        }
    }


    private void ToggleUI(bool toggle)
    {
        mainPanel.gameObject.SetActive(toggle);

    }



}
