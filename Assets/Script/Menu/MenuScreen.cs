using UnityEngine;
using UnityEngine.UI;


public class MenuScreen : MonoBehaviour
{

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private Button startButton;

    [Header("Gameplay Menu")]
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private Button singlePlayerButton;
    [SerializeField] private Button multiPlayerButton;

    [Header("Lobby Page")]
    [SerializeField] private GameObject lobbyPanel;

    public enum MENUSTATE { 
        MAIN_MENU,
        GAMEPLAY_MODE,
        LOBBY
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
        ChangeMenuState(MENUSTATE.LOBBY);
    }

    private void ChangeMenuState(MENUSTATE state)
    {
        currentState = state;

        mainMenuPanel.gameObject.SetActive(false);
        gameplayPanel.gameObject.SetActive(false);
        lobbyPanel.gameObject.SetActive(false);

        switch (currentState)
        {
            case MENUSTATE.MAIN_MENU:
                mainMenuPanel.gameObject.SetActive(true);
                break;
            case MENUSTATE.GAMEPLAY_MODE:
                gameplayPanel.gameObject.SetActive(true);
                break;
            case MENUSTATE.LOBBY:
                lobbyPanel.gameObject.SetActive(true);
                break;
        }
    }
}
