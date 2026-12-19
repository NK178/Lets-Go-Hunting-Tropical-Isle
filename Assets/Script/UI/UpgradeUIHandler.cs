using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// 
/// Theres 2 methods to access this, one is the UI, the other is code controlled 
/// 
/// </summary>
public class UpgradeUIHandler : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject upgradePanel;

    
    private bool isUpgradeMenuOpened = false; 

    private void OnEnable()
    {
        //openButton.onClick.AddListener(OnClickedButton);
        UIEventBus.onFatigueTriggerUpgradeUI += OnFatigueTriggerMenu; 
        CarManager.onCarModeChanged += OnCarModeChanged;
        InputManager.onInteract += ToggleUpgradeMenu;
    }

    private void OnDisable()
    {
        //openButton.onClick.RemoveListener(OnClickedButton);
        UIEventBus.onFatigueTriggerUpgradeUI -= OnFatigueTriggerMenu;
        CarManager.onCarModeChanged -= OnCarModeChanged;
        InputManager.onInteract -= ToggleUpgradeMenu;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isUpgradeMenuOpened = false; 
        mainPanel.gameObject.SetActive(false);
        upgradePanel.gameObject.SetActive(isUpgradeMenuOpened);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //private void OnClickedButton()
    //{
    //    isUpgradeMenuOpened = !isUpgradeMenuOpened;
    //    upgradePanel.gameObject.SetActive(isUpgradeMenuOpened); 
    //}

    private void ToggleUpgradeMenu()
    {
        isUpgradeMenuOpened = !isUpgradeMenuOpened;
        //upgradePanel.gameObject.SetActive(isUpgradeMenuOpened);

        UIEventBus.onUserToggleUpgradeUI.Invoke(isUpgradeMenuOpened); 
    }

    private void OnFatigueTriggerMenu()
    {
        isUpgradeMenuOpened = true;
        //upgradePanel.gameObject.SetActive(isUpgradeMenuOpened);
    }

    private void OnCarModeChanged(CARMODE carMode)
    {
        isUpgradeMenuOpened = false;
        if (carMode == CARMODE.PLAYER_DRIVE)
        {
            mainPanel.gameObject.SetActive(true); 
        }
        else if (carMode == CARMODE.AUTO_DRIVE)
        {
            mainPanel.gameObject.SetActive(false);
        }
    }

}
