
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 
/// Local game manager, only makes it network stuff more accesible but is not networked
/// </summary>
/// 

public enum CLIENT_TYPE
{
    HOST,
    CLIENT
}

//public class ClientObjectContainer
//{
//    public GameObject player;
//    public CLIENT_TYPE type; 
//} 


// 12/2 FUTURE TO USE INTERFACE!! USE WITH SECTIONS AND ALL THAT 
//public interface ISection
//{
//    event System.Action<ISection> Completed;
//    void Begin();
//}

public class GameManager : MonoBehaviour 
{

    [Header("References")]
    [SerializeField] private NetworkPlayerSpawner networkPlayerSpawner;

    public static GameManager Instance { get; private set; }

    //public event Action onAllPlayersSpawned; 
    public int TotalPlayerCount = 1; 
    public Dictionary<CLIENT_TYPE, GameObject> playersReference = new Dictionary<CLIENT_TYPE, GameObject>();

    public GameObject carReference = null;

    private List<SectionManager> activeSections = new List<SectionManager>();

    private int currentSectionIndex = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
    }



    private void OnEnable()
    {
        //ReadyCoordinator.onUpdateRequireCount += UpdateCount;
        SectionManager.onRegsiterSection += OnRegisterSection;
        SectionManager.onRequestSectionAction += OnRequestSectionAction;
        SceneManager.sceneUnloaded += OnSceneUnloaded;

        TempNetworkSpawner.onSectionSelected += OnDebugSkipToSection; 

        //check incase stuff missed
        foreach (SectionManager section in SectionManager.AllSections)
        {
            if (!activeSections.Contains(section))
                activeSections.Add(section); 
        }
    }

    private void OnDisable()
    {
        var nm = NetworkManager.Singleton;
        if (nm != null && nm.SceneManager != null)
            nm.SceneManager.OnLoadEventCompleted -= OnLoadCompleted;
        
        SectionManager.onRegsiterSection -= OnRegisterSection;
        SectionManager.onRequestSectionAction -= OnRequestSectionAction;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;

        TempNetworkSpawner.onSectionSelected -= OnDebugSkipToSection;

    }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);

        //This needa change it think
        if (PersistentClientDataHandler.Instance != null)
            TotalPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;

        if (NetworkManager.Singleton.IsServer && NetworkManager.Singleton.SceneManager != null)
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadCompleted;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    //maybe for me to add some stuff here 
    private void OnRequestSectionAction(SectionManager section, GAMESIGNALTYPE type)
    {
        if (type == GAMESIGNALTYPE.START_SECTION)
        {
            section.StartNextWave();
        }
        else if (type == GAMESIGNALTYPE.MID_SECTION)
        {
            section.EndWave();
            section.StartNextWave();
        }
        else if (type == GAMESIGNALTYPE.END_SECTION)
        {
            section.EndWave();
            currentSectionIndex++;
            if (currentSectionIndex == activeSections.Count)
            {
                currentSectionIndex = activeSections.Count - 1;
            }
        }
    }

    private void OnRegisterSection(SectionManager section)
    {
        activeSections.Add(section); 
    }

    private void UpdateCount(int count)
    {
        TotalPlayerCount = count; 
    }

    private void OnSceneUnloaded(Scene scene)
    {
        activeSections.Clear();
        currentSectionIndex = 0; 
    }

    private void OnDebugSkipToSection(int targetSectionIndex, GameSignal gameSignal)
    {
        currentSectionIndex = targetSectionIndex;

        SectionManager targetSection = null; 
        foreach(SectionManager section in activeSections)
        {
            if (section.GetSectionIndex() == targetSectionIndex)
            {
                targetSection = section; 
            }
        }

        GAMESIGNALTYPE signalType = gameSignal.GetSignalType();

        if (targetSection != null)
        {
            if (signalType == GAMESIGNALTYPE.START_SECTION)
            {
                targetSection.StartNextWave();
            }
            else if (signalType == GAMESIGNALTYPE.MID_SECTION)
            {
                targetSection.EndWave();
                targetSection.StartNextWave();
            }
            else if (signalType == GAMESIGNALTYPE.END_SECTION)
            {
                targetSection.EndWave();
                currentSectionIndex++;
                if (currentSectionIndex == activeSections.Count)
                {
                    currentSectionIndex = activeSections.Count - 1;
                }
            }
        }
    }

    private void OnLoadCompleted(string sceneName, LoadSceneMode mode,
                             List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {

        //11/23 This direct call is not a good pattern, gonna change it 
        networkPlayerSpawner.SpawnNetworkObjects();
    }





    //private IEnumerator SetUpNetworkObjectsCoroutine(float pollTime)
    //{
    //    float timer = 0f;
    //    while (timer < pollTime)
    //    {
    //        timer += Time.deltaTime;

    //        if (PersistentClientDataHandler.Instance == null || NetworkManager.Singleton == null)
    //            yield return null;

    //        int requiredPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;
    //        if (requiredPlayerCount == NetworkManager.Singleton.ConnectedClientsList.Count)
    //        {
    //            Debug.Log("Spawn ALL GGOGOGOG");

    //            //Will move this away if i put game manager in main menu else idk shld be fine 
    //            networkPlayerSpawner.SpawnNetworkObjects();
    //            yield break;
    //        }

    //        yield return null;
    //    }
    //}


    public void RegisterVehicle(GameObject carObject)
    {
        carReference = carObject; 
    }

    public void RegisterPlayer(ulong ownerId, GameObject playerObject)
    {
        //Debug.Log("HOST " + NetworkManager.Singleton.IsServer);

        CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
        if (ownerId == NetworkManager.ServerClientId)
            clientType = CLIENT_TYPE.HOST;
        else
            clientType = CLIENT_TYPE.CLIENT;

        if (!playersReference.TryGetValue(clientType, out GameObject value))
        {
            playersReference.Add(clientType, playerObject);
        }
        CheckReady();
    }

    public void UnregisterPlayer(ulong ownerId, GameObject playerObject)
    {
        CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
        if (ownerId == NetworkManager.ServerClientId)
            clientType = CLIENT_TYPE.HOST;
        else
            clientType = CLIENT_TYPE.CLIENT;

        if (playersReference.TryGetValue(clientType, out GameObject value))
        {
            playersReference.Remove(clientType);
        }
    }

    private bool readyFired;

    private void CheckReady()
    {
        //safety check 
        TotalPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;
        if (readyFired || playersReference.Count < TotalPlayerCount) 
            return; 

        readyFired = true;
        StartCoroutine(FireReadyNextFrame());
    }

    private IEnumerator FireReadyNextFrame()
    {
        //Alhamdulillah god gave me everything 
        //Ultra safety check this one line saves the entire code 
        yield return null;

        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClients.Values)
        {
            if (client.PlayerObject == null)
                Debug.Log("<color=red> PLAYER OBJECT IS NULL </color>");
        }

        Debug.Log("READY PLS PROCEED " + TotalPlayerCount + " " + playersReference.Count);
        //onAllPlayersSpawned?.Invoke();

        //VERY IMPORTANT IN CHECKING STUFF 
        ReadyCoordinator.Instance?.ReportLocalReady();
    }

    //Security method if its a single player instead of multiplayer 
    public GameObject GetPlayer(CLIENT_TYPE clientType)
    {
        if (!playersReference.TryGetValue(clientType, out GameObject value))
        {
            if (playersReference.TryGetValue(CLIENT_TYPE.HOST, out GameObject value1))
                return value1;
            else
                return null; 
        }
        else
        {
            return value; 
        }
    }


    public bool IsGameSinglePlayer()
    {
        if (TotalPlayerCount == 1)
            return true;
        else
            return false; 
    }
}
