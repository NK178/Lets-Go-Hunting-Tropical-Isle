
#if UNITY_EDITOR

using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
/// <summary>
/// 
/// 
///  14/10
/// TEMP FOR NOW WHEN I SET UP LOBBY PROPERLY THEN I WILL CONVER THIS
/// </summary>

public class TempNetworkSpawner : MonoBehaviour
{
    [Tooltip("Network things that are required to spawn in.")]
    [Header("References")]
    [SerializeField] private GameObject vehicle;
    [SerializeField] private GameObject UIContainer;
    [SerializeField] private Toggle IsSoloToggle;

    [Header("TO DELETE IF FROM MENU")]
    [SerializeField] private PersistentClientDataHandler persistentClientDataHandler;


    //[SerializeField] private NetworkPlayerSpawner playerSpawner; 
    [SerializeField]
    Button m_StartHostButton;
    [SerializeField]
    Button m_StartClientButton;


    public void DisableTempSpawner()
    {
        UIContainer.gameObject.SetActive(false);
    }


    void Awake()
    {
        if (!FindAnyObjectByType<EventSystem>())
        {
            var inputType = typeof(StandaloneInputModule);
#if ENABLE_INPUT_SYSTEM && NEW_INPUT_SYSTEM_INSTALLED
                inputType = typeof(InputSystemUIInputModule);                
#endif
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), inputType);
            eventSystem.transform.SetParent(transform);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        m_StartHostButton.onClick.AddListener(StartHost);
        m_StartClientButton.onClick.AddListener(StartClient);
    }

    void StartClient()
    {
        NetworkManager.Singleton.StartClient();

        //playerSpawner.DebugSpawnClient();

        DeactivateButtons();
    }

    void StartHost()
    {
        NetworkManager.Singleton.OnServerStarted += SpawningEvent;
        NetworkManager.Singleton.StartHost();

        //playerSpawner.DebugSpawnHostAndCar();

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
        GameObject instance = Instantiate(vehicle, new Vector3(0, 3, 0), Quaternion.identity);

        NetworkObject netObj = instance.GetComponent<NetworkObject>();
        netObj.Spawn();
    }
}






//using Unity.Netcode;
//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI; 
///// <summary>
///// 
///// 
/////  14/10
///// TEMP FOR NOW WHEN I SET UP LOBBY PROPERLY THEN I WILL CONVER THIS
///// </summary>

//public class TempNetworkSpawner : MonoBehaviour
//{
//    [Tooltip("Network things that are required to spawn in.")]
//    [Header("References")]
//    [SerializeField] private GameObject vehicle;

//    [SerializeField] private GameObject UIContainer; 
//    [SerializeField]
//    Button m_StartHostButton;
//    [SerializeField]
//    Button m_StartClientButton;


//    public void DisableTempSpawner()
//    {
//        UIContainer.gameObject.SetActive(false);
//    }


//    void Awake()
//    {
//        if (!FindAnyObjectByType<EventSystem>())
//        {
//            var inputType = typeof(StandaloneInputModule);
//#if ENABLE_INPUT_SYSTEM && NEW_INPUT_SYSTEM_INSTALLED
//                inputType = typeof(InputSystemUIInputModule);                
//#endif
//            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), inputType);
//            eventSystem.transform.SetParent(transform);
//        }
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
//        DeactivateButtons();
//    }

//    void StartHost()
//    {
//        NetworkManager.Singleton.OnServerStarted += SpawningEvent;
//        NetworkManager.Singleton.StartHost();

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
//}


#endif