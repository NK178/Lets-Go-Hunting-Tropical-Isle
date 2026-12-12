using System;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 
/// 
///  14/10
/// TEMP FOR NOW WHEN I SET UP LOBBY PROPERLY THEN I WILL CONVER THIS
/// </summary>


[System.Serializable]
public class TransformTemplate 
{
    public Vector3 position = Vector3.zero;
    public Vector3 rotation = Vector3.zero; 
}

[System.Serializable]
public class CarSpawnTransformSetting
{
    public int index; 
    public TransformTemplate template; 
}

public class TempNetworkSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject vehicle;
    [SerializeField] private GameObject UIContainer;
    [SerializeField] private Toggle IsSoloToggle;
    [SerializeField] private Button m_StartHostButton;
    [SerializeField] private Button m_StartClientButton;


    [Header("Debug Spawn Settings")]
    [SerializeField] private Toggle IsSetSpawningToggle;
    [SerializeField] private TMP_InputField sectionIndexInputField;
    [SerializeField] private GameObject sectionPanel; 
    [SerializeField] private GameSignalGroup signalGroup;
    [SerializeField] private List<CarSpawnTransformSetting> inputSpawnSettings = new();

    //[SerializeField] private List<CarSpawnTransformSetting> inputSpawnSettings = new();

    private List<TransformTemplate> activeSpawnSettingsList = null; 

    private int inputAreaIndex;

    [Header("Settings")]
    //[SerializeField] private 
    [SerializeField] private Vector3 debugVehicleLocation;
    [SerializeField] private Vector3 debugRotation;

    [Header("Debug")]
    [SerializeField] private bool debugSkipToSection;


    [Header("TO DELETE IF FROM MENU")]
    [SerializeField] private NetworkManager networkManager;
    //[SerializeField] private DebugNetworkPlayerCountSyncer debugCountSyncer; 
    [SerializeField] private PersistentClientDataHandler persistentClientDataHandler;

    public static Action<GameObject> onVehicleSpawned;

    //public static Action<int, GameSignal> onSectionSelected;
    public static Action<int, int> onSectionSelected;

    //public static Action<GameSignal> onSectionSelected; 



    private void OnEnable()
    {
        IsSetSpawningToggle.onValueChanged.AddListener(OnSetSpawningToggleChanged); 
    }

    private void OnDisable()
    {
        IsSetSpawningToggle.onValueChanged.RemoveListener(OnSetSpawningToggleChanged);
    }

    void Awake()
    {
        //Basically editor build check for debug 

        // 22/11 TODO: SET TO DEBUG MODE LATER !Debug.isDebugBuild)
        if (!Application.isEditor)
        {
            Destroy(gameObject);
            return;
        }


        //basically sort between either running debug on game scene directly 
        bool sessionRunning = false;
        foreach (var nm in FindObjectsByType<NetworkManager>(FindObjectsSortMode.None))
        {
            if (nm.IsListening) { sessionRunning = true; break; }
        }


        if (!sessionRunning)
            return;
        Debug.Log("DELETE TS");

        UIContainer.gameObject.SetActive(false);
        this.enabled = false;
        Destroy(networkManager.gameObject);
        Destroy(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        m_StartHostButton.onClick.AddListener(StartHost);
        m_StartClientButton.onClick.AddListener(StartClient);

        IsSetSpawningToggle.isOn = false;

        sectionPanel.SetActive(false);
        
    }

    void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        //UpdateCount(debugCountSyncer.IsSolo.Value);

        //ReadyCoordinator.Instance.SetRequiredPlayers(2);   
        //ReadyCoordinator.Instance.ResetReadyState();

        DeactivateButtons();

        //StartCoroutine(PauseCoroutine());
    }

    //private IEnumerator PauseCoroutine()
    //{
    //    yield return null;
    //    UpdateCount(IsSolo.Value);
    //}

    void StartHost()
    {
        //UpdateCount(IsSoloToggle.isOn);
        NetworkManager.Singleton.OnServerStarted += SpawningEvent;
        NetworkManager.Singleton.StartHost();

        int totalPlayerCount = 1; 
        if (!IsSoloToggle.isOn)
        {
            totalPlayerCount = 2; 
        }

        ReadyCoordinator.Instance.SetRequiredPlayers(totalPlayerCount);
        ReadyCoordinator.Instance.ResetReadyState();

        //debugCountSyncer.IsSolo.Value = IsSoloToggle.isOn; 
        DeactivateButtons();

    }

    void DeactivateButtons()
    {
        UIContainer.gameObject.SetActive(false);
        m_StartHostButton.interactable = false;
        m_StartClientButton.interactable = false;
    }

    private void SpawningEvent()
    {

        Vector3 spawnLocation = Vector3.zero;
        Vector3 spawnRotation = Vector3.zero;


        if (!IsSetSpawningToggle.isOn)
        {
            spawnLocation = Vector3.zero;
            spawnRotation = Vector3.zero; 
        }
        else
        {

            if (inputSpawnSettings == null)
                Debug.Log("INPUT SPAWN SETTING NULL FOR SOME REASON");


            if (signalGroup.areas.Count == inputAreaIndex)
            {
                Debug.Log("INDEX OUT OF RANGE");
                return; 
            }


            int totalSignalCount = 0;


            for (int j = 0; j < signalGroup.areas.Count; j++)
            {
                AreaSignal area = signalGroup.areas[j];

                totalSignalCount += area.GetSignalsTotalCount();
            }


            for (int j = 0; j < totalSignalCount; j++)
            {
                for (int k = 0; k < inputSpawnSettings.Count; k++)
                {
                    if (inputSpawnSettings[k].index == j)
                    {
                        spawnLocation = inputSpawnSettings[k].template.position;
                        spawnRotation = inputSpawnSettings[k].template.rotation;
                        break;
                    }
                }
            }


            //activeSpawnSettingsList = new List<TransformTemplate>();

            //for (int j = 0; j < signalGroup.areas.Count; j++)
            //{
            //    TransformTemplate matchedTemplate = new TransformTemplate(); 
            //    for (int k = 0; k < inputSpawnSettings.Count; k++)
            //    {
            //        if (inputSpawnSettings[k].index == j)
            //        {
            //            matchedTemplate = inputSpawnSettings[k].template;
            //            break;
            //        }
            //    }
            //    activeSpawnSettingsList.Add(matchedTemplate);
            //}

            int.TryParse(sectionIndexInputField.text, out int interpretedValue);

            inputAreaIndex = interpretedValue; 

            GameSignal targetSignal = null;
            int sectionIndex = 0;
            int waveIndex = 0;

            //spawnLocation = activeSpawnSettingsList[inputAreaIndex].position;
            //spawnRotation = activeSpawnSettingsList[inputAreaIndex].rotation;

            ////Debug.Log("COUNT: " + signalGroup.signals.Count + " SMTH: " + startingAreaIndex);


            ////int currentSpawnIndexCount = 0;
            //int loopQuantity = 0;
            //int savedCurrentIndex = 0;



            //for (int i = 0; i < signalGroup.sections.Count; i++)
            //{

            //    SectionSignals section = signalGroup.sections[i];

            //    if (section.sectionIndex == )

            //    if (savedCurrentIndex == inputAreaIndex)

            //    //loopQuantity = 0;

            //    //if (section.startSignal != null)
            //    //    loopQuantity++;

            //    //if (section.endSignal != null)
            //    //    loopQuantity++;

            //    //foreach(GameSignal midSig in section.midSignals)
            //    //{
            //    //    loopQuantity++;
            //    //}


            //    //for (int j = 0; j < loopQuantity; j++)
            //    //{
            //    //    if (startingAreaIndex == j)
            //    //}




            //    //if ()
            //    //if (startingAreaIndex == i)
            //    //{
            //    //    //TODO
            //    //    //targetSignal = signalGroup.sections[i];
            //    //    //sectionIndex = signalGroup.sections[i].sectionId;
            //    //    break;
            //    //}
            //}



            //int totalSignalCount = 0;
            //foreach(SectionSignals section in  signalGroup.sections)
            //{
            //    if (section.startSignal != null)
            //        totalSignalCount++;

            //    if (section.endSignal != null)
            //        totalSignalCount++;

            //    foreach (GameSignal mid in section.midSignals)
            //    {
            //        if (mid != null)
            //            totalSignalCount++;
            //    }
            //}


            //for (int i = 0; i < totalSignalCount; i++)
            //{
            //    if (inputAreaIndex == i)
            //    {
            //        foreach (SectionSignals section in signalGroup.sections)
            //        {
            //            if (section.IsSignalIndexOutOfRange(inputAreaIndex))
            //                continue;

            //            sectionIndex = section.sectionIndex;

            //        }


            //        targetSignal = signalGroup.sections[i];
            //    }
            //}


            int activeCount = 0;
            foreach (AreaSignal area in signalGroup.areas)
            {
                int evaluatedWaveIndex = inputAreaIndex - activeCount;

                //Debug.Log("EVEALUTED: " + evaluatedWaveIndex);
                if (area.IsSignalIndexOutOfRange(evaluatedWaveIndex))
                {
                    activeCount += area.GetSignalsTotalCount() - 1;
                    continue;
                }

                //Debug.Log("BITETHEDUST");


                //BRUH THIS WRONG WTF 
                sectionIndex = area.sectionIndex;
                waveIndex = evaluatedWaveIndex;
                break; 
            }

            //Debug.Log("NOT CALLING: " + signalGroup.sections.Count);


            //for game manager
            Debug.Log("WAVE INDEX: " + waveIndex + " INPUT: " + inputAreaIndex);
            onSectionSelected?.Invoke(sectionIndex, waveIndex);
        }
        
        GameObject instance = Instantiate(vehicle, spawnLocation, Quaternion.Euler(spawnRotation));

        NetworkObject netObj = instance.GetComponent<NetworkObject>();
        netObj.Spawn();

        onVehicleSpawned?.Invoke(instance);
    }

    private void OnSetSpawningToggleChanged(bool condition)
    {
        sectionPanel.SetActive(condition); 
    }


    //NOW WITH THE READY MANAGER, DONT USE TS TO UPDATE
    /*
     SO ONLY REQ PLAYER COUNT TO HANLDE IIN THELOBBY, BUT ACTUALLY RELY ON THE PLAYER SYNCER 
     NOW IN THE DEBUG MODE I JUST DO SYNCING ONLY 
    SO THIIS COUN TNEEDDA CHANGE BRAH DONT PUT IT IN PERSISTENT DATA HANLDING
     
     */
    private void UpdateCount(bool isSolo)
    {
        if (isSolo)
            persistentClientDataHandler.RequiredPlayerCount = 1;
        else
            persistentClientDataHandler.RequiredPlayerCount = 2;
        Debug.Log("UPDATE COUNT: " + persistentClientDataHandler.RequiredPlayerCount);
    }
}








//#if UNITY_EDITOR

//using System.Collections;
//using Unity.Netcode;
//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;
///// <summary>
///// 
///// 
/////  14/10
///// TEMP FOR NOW WHEN I SET UP LOBBY PROPERLY THEN I WILL CONVER THIS
///// </summary>

//public class TempNetworkSpawner : NetworkBehaviour
//{
//    [Tooltip("Network things that are required to spawn in.")]
//    [Header("References")]
//    [SerializeField] private GameObject vehicle;
//    [SerializeField] private GameObject UIContainer;
//    [SerializeField] private Toggle IsSoloToggle;

//    [Header("TO DELETE IF FROM MENU")]
//    [SerializeField] private NetworkManager networkManager; 
//    [SerializeField] private PersistentClientDataHandler persistentClientDataHandler;

//    private NetworkVariable<bool> IsSolo = new NetworkVariable<bool>();


//    //[SerializeField] private NetworkPlayerSpawner playerSpawner; 
//    [SerializeField]
//    Button m_StartHostButton;
//    [SerializeField]
//    Button m_StartClientButton;


//    public void DisableTempSpawner()
//    {
//    }


//    private void OnEnable() 
//    {
//        //IsSoloToggle.onValueChanged.AddListener(OnToggleChanged);
//    }

//    private void OnDisable()
//    {
//        //IsSoloToggle.onValueChanged.RemoveListener(OnToggleChanged);
//    }

//    void Awake()
//    {

//        //basically sort between either running debug on game scene directly 
//        bool sessionRunning = false;
//        foreach (var nm in FindObjectsByType<NetworkManager>(FindObjectsSortMode.None))
//        {
//            if (nm.IsListening) { sessionRunning = true; break; }
//        }

//        Debug.Log("DELETE TS");

//        if (!sessionRunning)
//            return;

//        UIContainer.gameObject.SetActive(false);
//        this.enabled = false;
//        Destroy(networkManager.gameObject);
//        Destroy(gameObject);


////        if (!FindAnyObjectByType<EventSystem>())
////        {
////            var inputType = typeof(StandaloneInputModule);
////#if ENABLE_INPUT_SYSTEM && NEW_INPUT_SYSTEM_INSTALLED
////                inputType = typeof(InputSystemUIInputModule);                
////#endif
////            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), inputType);
////            eventSystem.transform.SetParent(transform);
////        }

//    }

//    // Start is called before the first frame update
//    void Start()
//    {
//        m_StartHostButton.onClick.AddListener(StartHost);
//        m_StartClientButton.onClick.AddListener(StartClient);
//    }

//    void StartClient()
//    {
//        NetworkManager.Singleton.StartClient();
//        UpdateCount(IsSolo.Value); 
//        //playerSpawner.DebugSpawnClient();

//        DeactivateButtons();

//        StartCoroutine(PauseCoroutine()); 

//        //UpdateCount(IsSolo.Value);

//    }

//    private IEnumerator PauseCoroutine()
//    {
//        yield return null;
//        UpdateCount(IsSolo.Value);
//    }

//    void StartHost()
//    {
//        //if (IsSoloToggle.isOn)
//        //    persistentClientDataHandler.RequiredPlayerCount = 1;
//        //else
//        //    persistentClientDataHandler.RequiredPlayerCount = 2;

//        UpdateCount(IsSoloToggle.isOn);
//        NetworkManager.Singleton.OnServerStarted += SpawningEvent;
//        NetworkManager.Singleton.StartHost();
//        //UpdateTotalPlayerCountRpc(IsSoloToggle.isOn);

//        if (IsServer)
//            IsSolo.Value = IsSoloToggle.isOn;   
//        //OnToggleChanged(IsSoloToggle.isOn);
//        //playerSpawner.DebugSpawnHostAndCar();

//        DeactivateButtons();

//    }

//    void DeactivateButtons()
//    {
//        UIContainer.gameObject.SetActive(false);
//        m_StartHostButton.interactable = false;
//        m_StartClientButton.interactable = false;
//    }

//    private void SpawningEvent()
//    {
//        GameObject instance = Instantiate(vehicle, new Vector3(0, 3, 0), Quaternion.identity);

//        NetworkObject netObj = instance.GetComponent<NetworkObject>();
//        netObj.Spawn();
//    }

//    //private void OnToggleChanged(bool isSolo)
//    //{
//    //    UpdateTotalPlayerCountRpc(isSolo);
//    //    //if (NetworkManager.Singleton == null || NetworkManager.Singleton.IsListening)
//    //    //{
//    //    //    return;
//    //    //}
//    //    //else if (!IsServer)
//    //    //    return; 

//    //    //if (isSolo)
//    //    //{
//    //    //    UpdateTotalPlayerCountRpc(1);
//    //    //}
//    //    //else
//    //    //    UpdateTotalPlayerCountRpc(2); 
//    //}

//    //[Rpc(SendTo.Everyone)]
//    //private void UpdateTotalPlayerCountRpc(int count)
//    //{
//    //    Debug.Log("UPDATE COUNT: " + count); 
//    //    persistentClientDataHandler.RequiredPlayerCount = count; 
//    //}


//    [Rpc(SendTo.ClientsAndHost)]
//    private void UpdateTotalPlayerCountRpc(bool isSolo)
//    {
//        if (IsServer)
//            return; 
//        UpdateCount(isSolo);
//    }

//    private void UpdateCount(bool isSolo)
//    {
//        if (isSolo)
//            persistentClientDataHandler.RequiredPlayerCount = 1;
//        else
//            persistentClientDataHandler.RequiredPlayerCount = 2;
//        Debug.Log("UPDATE COUNT: " + persistentClientDataHandler.RequiredPlayerCount);
//    }
//}







//#endif