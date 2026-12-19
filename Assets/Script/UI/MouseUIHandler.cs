using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 
/// 19/12 might needa rework how mouse lock works
/// 
/// </summary>
public class MouseUIHandler : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private RectTransform mouseUI;
    [SerializeField] private RectTransform mouseNotSelfUI;

    private GameObject otherPlayerRef;
    private Transform otherWeap;

    private bool isActive = false; 

    private void OnEnable()
    {
        // (ITS CORRECT??? 19/12) 7/12 NEED TO CHANGE TO DIFF METHOD, THIS WRONG WAY TO USE IT
        UIEventBus.onMouseLockStatus += OnMouseLockStatus;
        UIEventBus.onToggleUpgradeUI += OnToggleUpgradeUI;


        ReadyCoordinator.onEveryoneReady += GetOtherPlayer;
    }

    private void OnDisable()
    {
        UIEventBus.onMouseLockStatus -= OnMouseLockStatus;
        UIEventBus.onToggleUpgradeUI -= OnToggleUpgradeUI;

        ReadyCoordinator.onEveryoneReady -= GetOtherPlayer;
    }

    // Start is called once before the first execution of Update the MonoBehaviour is created
    void Start()
    {
        mouseUI.gameObject.SetActive(false);
        mouseNotSelfUI.gameObject.SetActive(false); 
    }


    // Update is called once per frame
    void Update()
    {
        if (!isActive)
            return; 

        //FOR LOCAL SELF 
        mouseUI.position = InputManager.currentMousePosition;

        //NETWORKED BOI 
        if (!GameManager.Instance.IsGameSinglePlayer())
        {
            Vector3 aimPoint = otherWeap.position + otherWeap.forward * 10;
            Vector2 otherScreenPos = Camera.main.WorldToScreenPoint(aimPoint);
            mouseNotSelfUI.position = otherScreenPos;
        }
    }


    private void GetOtherPlayer()
    {
        if (GameManager.Instance == null)
        {
            Debug.Log("GAME MANAGER NULL");
            return; 
        }

        if (GameManager.Instance.IsGameSinglePlayer())
        {
            return; 
        }

        CLIENT_TYPE type = CLIENT_TYPE.CLIENT;
        //If not server, look for server, and vice versa
        if (!NetworkManager.Singleton.IsServer)
            type = CLIENT_TYPE.HOST;

        GameObject otherPlayer = GameManager.Instance.GetPlayer(type);
        //hardcode this for now
        Transform playerHead = otherPlayer.transform.Find("PlayerHead");
        Transform ak = playerHead.transform.Find("AK47");
        otherWeap = ak.transform.Find("Pivot Point");


    }

    private void OnMouseLockStatus(bool shouldLock)
    {
        if (shouldLock)
            Cursor.lockState = CursorLockMode.Locked;
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.None;
        }

        isActive = !shouldLock;
        mouseUI.gameObject.SetActive(!shouldLock);

        if (!GameManager.Instance.IsGameSinglePlayer())
            mouseNotSelfUI.gameObject.SetActive(!shouldLock);
    }

    private void OnToggleUpgradeUI(bool shouldUnlock)
    {

        mouseUI.gameObject.SetActive(shouldUnlock);
        Cursor.visible = shouldUnlock;
        if (shouldUnlock)
            Cursor.lockState = CursorLockMode.None;
        else
            Cursor.lockState = CursorLockMode.Locked;

    }
}


//using UnityEngine;

//public class MouseUIHandler : MonoBehaviour
//{

//    [Header("References")]
//    [SerializeField] private RectTransform mouseUI; 

//    private void OnEnable()
//    {
//        UIEventBus.onMouseLockStatus += OnMouseLockStatus; 
//    }

//    private void OnDisable()
//    {
//        UIEventBus.onMouseLockStatus -= OnMouseLockStatus;

//    }
//    // Start is called once before the first execution of Update the MonoBehaviour is created
//    void Start()
//    {
//        mouseUI.gameObject.SetActive(false); 
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        mouseUI.position = InputManager.currentMousePosition;
//    }

//    private void OnMouseLockStatus(bool shouldLock)
//    {
//        if (shouldLock)
//            Cursor.lockState = CursorLockMode.Locked;
//        else
//        {
//            Cursor.visible = false; 
//            Cursor.lockState = CursorLockMode.None;
//        }

//        mouseUI.gameObject.SetActive(!shouldLock);
//    }
//}
