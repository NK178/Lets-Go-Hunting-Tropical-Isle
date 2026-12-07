
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private NetworkPlayerMenuHandler playerMenuHandler; 

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private Button startMenuButton;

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
    [SerializeField] private TMP_InputField lobbyCodeInputField;
    [SerializeField] private Button enterLobbyCodeButton;

    [Header("Lobby Loading")]
    [SerializeField] private GameObject lobbyLoadingPanel;
    [SerializeField] private TMP_Text lobbyCodeText; 
    //[SerializeField] private Button startGameButton;
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionButtonText;
    [SerializeField] private GameObject hostPanel;
    [SerializeField] private GameObject clientPanel;
    [SerializeField] private TMP_Text hostText;
    [SerializeField] private TMP_Text clientText;

    // 7/12 SHLD MAKE THIS BETTER SYSTEM FOR NOW THIS WILL DO 
    [Header("Temp Method")]
    [SerializeField] private GameObject clientNotReadyOutline;
    [SerializeField] private GameObject clientNotReadyBottom;
    [SerializeField] private GameObject clientReadyOutline;
    [SerializeField] private GameObject clientReadyBottom;

    //[SerializeField] private GameObject clientTick;


    private bool isGoingToBeHost = false;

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
        startMenuButton.onClick.AddListener(OnStartButtonEnter);
        singlePlayerButton.onClick.AddListener(OnSinglePlayerEntered);
        multiPlayerButton.onClick.AddListener(OnMultiPlayerEntered);
        joinLobbyButton.onClick.AddListener(OnJoinLobbyCode);
        createLobbyButton.onClick.AddListener(OnCreateLobby);
        //randomizeCodeButton.onClick.AddListener(OnRandomizeLobbyCode);
        enterLobbyCodeButton.onClick.AddListener(OnEnterLobbyCode);
        //startGameButton.onClick.AddListener(OnStartGame);
        actionButton.onClick.AddListener(OnUserAction);

        playerMenuHandler.onJoinCodeCreated += OnLobbyCreated;
        //playerMenuHandler.onClientJoinedLobby += OnClientJoinedLobby; 

        playerMenuHandler.onClientReady += OnClientReady; 

    }

    private void OnDisable()
    {
        startMenuButton.onClick.RemoveListener(OnStartButtonEnter);
        singlePlayerButton.onClick.RemoveListener(OnSinglePlayerEntered);
        multiPlayerButton.onClick.RemoveListener(OnMultiPlayerEntered);
        joinLobbyButton.onClick.RemoveListener(OnJoinLobbyCode);
        createLobbyButton.onClick.RemoveListener(OnCreateLobby);
        //randomizeCodeButton.onClick.RemoveListener(OnRandomizeLobbyCode);
        enterLobbyCodeButton.onClick.RemoveListener(OnEnterLobbyCode);
        //startGameButton.onClick.RemoveListener(OnStartGame);
        actionButton.onClick.RemoveListener(OnUserAction);

        playerMenuHandler.onJoinCodeCreated -= OnLobbyCreated;
        //playerMenuHandler.onClientJoinedLobby -= OnClientJoinedLobby;

        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;

        playerMenuHandler.onClientReady -= OnClientReady;

    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //currentState = MENUSTATE.MAIN_MENU;
        ChangeMenuState(MENUSTATE.MAIN_MENU);

        //Disable allthat
        hostPanel.gameObject.SetActive(false); 
        clientPanel.gameObject.SetActive(false);
        //clientTick.gameObject.SetActive(false);

        clientNotReadyOutline.gameObject.SetActive(true);
        clientNotReadyBottom.gameObject.SetActive(true);
        clientReadyOutline.gameObject.SetActive(false);
        clientReadyBottom.gameObject.SetActive(false); 

        if (NetworkManager.Singleton == null)
        {
            Debug.Log("WHY U NULL");
        }
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void StartGame()
    {
        playerMenuHandler.StartGame();
    }

    private void OnLobbyCreated(string joinCode)
    {

        if (currentState != MENUSTATE.LOBBY_SELECTION)
            return;


        //lobbyCodeText.text = $"Lobby Code: {joinCode}";
        lobbyCodeText.text = $"{joinCode}";
        ChangeMenuState(MENUSTATE.LOBBY_LOADING);

    }

    private void OnClientJoinedLobby()
    {
        if (currentState != MENUSTATE.LOBBY_CODE)
            return;

        string inputCode = lobbyCodeInputField.text;
        inputCode = inputCode.Trim();
        lobbyCodeText.text = $"Lobby Code: {inputCode}";
        ChangeMenuState(MENUSTATE.LOBBY_LOADING);
    }

    private void ChangeMenuState(MENUSTATE state)
    {
        currentState = state;

        mainMenuPanel.gameObject.SetActive(false);
        gameplayPanel.gameObject.SetActive(false);
        //lobbyPanel.gameObject.SetActive(false);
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
                //lobbyPanel.gameObject.SetActive(true);
                lobbySelectionPanel.gameObject.SetActive(true);
                break;
            case MENUSTATE.LOBBY_CODE:
                lobbyCodePanel.gameObject.SetActive(true);
                break;
            case MENUSTATE.LOBBY_LOADING:
                lobbyLoadingPanel.gameObject.SetActive(true);
                break;
        }
    }


    private void OnStartButtonEnter()
    {
        ChangeMenuState(MENUSTATE.GAMEPLAY_MODE);
    }


    int cachedRequiredPlayerCount = 1; 

    private void OnSinglePlayerEntered()
    {

        //START GAME 
        //ChangeMenuState(MENUSTATE.GAMEPLAY_MODE);

        //PersistentClientDataHandler.Instance.RequiredPlayerCount = 1;
        cachedRequiredPlayerCount = 1; 
    }

    private void OnMultiPlayerEntered()
    {
        ChangeMenuState(MENUSTATE.LOBBY_SELECTION);
        cachedRequiredPlayerCount = 2;
        //PersistentClientDataHandler.Instance.RequiredPlayerCount = 2;
    }

    private void OnJoinLobbyCode()
    {
        ChangeMenuState(MENUSTATE.LOBBY_CODE);
        isGoingToBeHost = false;
    }

    private void OnCreateLobby()
    {
        //ChangeMenuState(MENUSTATE.LOBBY_CODE);

        //ChangeMenuState(MENUSTATE.LOBBY_SELECTION);
        isGoingToBeHost = true;
        //start host setup 
        playerMenuHandler.StartRelayHost();
    }

    private void OnEnterLobbyCode()
    {
        //ChangeMenuState(MENUSTATE.LOBBY_LOADING);
        string inputCode = lobbyCodeInputField.text;
        inputCode = inputCode.Trim();
        playerMenuHandler.StartRelayClient(inputCode);
    }

    private void OnRandomizeLobbyCode()
    {

    }

    private void OnStartGame()
    {
        if (!NetworkManager.Singleton.IsHost)
            return; 
        Debug.Log("START GAME");
        StartGame();
    }


    private void OnClientConnected(ulong clientId)
    {
        bool isHost = false; 
        if (clientId == NetworkManager.ServerClientId)
        {
            Debug.Log("The Host has started and connected!");
            isHost = true;
        }
        else
        {
            Debug.Log($"Remote client {clientId} connected!");
        }

        UpdatePlayerDisplayUI(clientId, isHost);
    }


    private void UpdatePlayerDisplayUI(ulong clientId, bool isHost)
    {
        //Since callback calls on client too, client side shld open both
        if (isHost)
        {
            hostPanel.gameObject.SetActive(true);
            hostText.text = clientId.ToString();


        }
        else
        {
            hostPanel.gameObject.SetActive(true);
            clientPanel.gameObject.SetActive(true);
            hostText.text = NetworkManager.ServerClientId.ToString();
            clientText.text = clientId.ToString();

            //Active UI cos havent yet 
            if (currentState == MENUSTATE.LOBBY_CODE)
            {
                string inputCode = lobbyCodeInputField.text;
                inputCode = inputCode.Trim();
                //lobbyCodeText.text = $"Lobby Code: {inputCode}";
                lobbyCodeText.text = $"{inputCode}";
                ChangeMenuState(MENUSTATE.LOBBY_LOADING);
            }
        }

        SetActionButtonText();
    }

    private void UpdateReadyStatusUI(bool isReady)
    {
        //clientTick.gameObject.SetActive(isReady);

        clientNotReadyOutline.gameObject.SetActive(!isReady);
        clientNotReadyBottom.gameObject.SetActive(!isReady);
        clientReadyOutline.gameObject.SetActive(isReady);
        clientReadyBottom.gameObject.SetActive(isReady);

    }

    private void SetActionButtonText()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            actionButtonText.text = "Start Game";
        }
        else
        {
            actionButtonText.text = "Ready Up";
        }
    }

    private bool isClientReady = false; 

    private void OnClientReady()
    {
        isClientReady = true;
        UpdateReadyStatusUI(true);
    }

    private void OnUserAction()
    {
        if (NetworkManager.Singleton.IsHost)
        {
            if (isClientReady)
            {
                //Start game 
                Debug.Log("START GAME");
                StartGame();
            }
        }
        else
        {
            playerMenuHandler.UpdateReadyStatusRpc();
            UpdateReadyStatusUI(true);
        }
    }

}
