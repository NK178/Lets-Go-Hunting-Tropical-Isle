using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private Button startButton;

    [Header("Gameplay Menu")]
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private Button singlePlayerButton;
    [SerializeField] private Button multiPlayerButton;

    [Header("Lobby Selection")]
    [SerializeField] private GameObject lobbySelectionPanel;
    [SerializeField] private Button joinLobbyButton;
    [SerializeField] private Button createLobbyButton;

    [Header("Lobby Code")]
    [SerializeField] private GameObject lobbyCodePanel;
    [SerializeField] private Button randomizeCodeButton;
    [SerializeField] private Button enterLobbyCodeButton;

    [Header("Lobby Loading")]
    [SerializeField] private GameObject lobbyLoadingPanel;
    [SerializeField] private Button startGameButton;


    [Header("Lobby Page")]
    [SerializeField] private GameObject lobbyPanel;

    public enum MENUSTATE { 
        MAIN_MENU,
        GAMEPLAY_MODE,
        LOBBY_SELECTION, 
        LOBBY_CODE, 
        LOBBY_LOADING
    }

    private MENUSTATE currentState; 

    private void OnEnable()
    {
        startButton.onClick.AddListener(OnStartButtonEnter);
        singlePlayerButton.onClick.AddListener(OnSinglePlayerEntered);
        multiPlayerButton.onClick.AddListener(OnMultiPlayerEntered);
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(OnStartButtonEnter);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //currentState = MENUSTATE.MAIN_MENU;
        ChangeMenuState(MENUSTATE.MAIN_MENU);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnStartButtonEnter()
    {
        ChangeMenuState(MENUSTATE.GAMEPLAY_MODE);
    }

    private void OnSinglePlayerEntered()
    {
        ChangeMenuState(MENUSTATE.GAMEPLAY_MODE);
    }

    private void OnMultiPlayerEntered()
    {
        ChangeMenuState(MENUSTATE.LOBBY_SELECTION);
    }

    private void ChangeMenuState(MENUSTATE state)
    {
        currentState = state;

        mainMenuPanel.gameObject.SetActive(false);
        gameplayPanel.gameObject.SetActive(false);
        lobbyPanel.gameObject.SetActive(false);
        lobbySelectionPanel.gameObject.SetActive(false);
        lobbyCodePanel.gameObject.SetActive(false);
        lobbyLoadingPanel.gameObject.SetActive(false); 


        switch (currentState)
        {
            case MENUSTATE.MAIN_MENU:
                mainMenuPanel.gameObject.SetActive(true);
                break;
            case MENUSTATE.GAMEPLAY_MODE:
                gameplayPanel.gameObject.SetActive(true);
                break;
            case MENUSTATE.LOBBY_SELECTION:
                lobbyPanel.gameObject.SetActive(true);
                break;
        }
    }
}
