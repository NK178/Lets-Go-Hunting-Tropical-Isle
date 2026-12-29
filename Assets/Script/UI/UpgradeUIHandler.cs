using Unity.Services.Authentication;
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
    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private GameObject upgradePanel;

    [SerializeField] private GameObject mainButtonPanel;
    [SerializeField] private Button button;

    //private bool isUpgradeMenuOpened = false;

    private bool isCraftingOpen = true;

    private void OnEnable()
    {
        UIEventBus.onToggleUpgradeUI += OnToggleUpgradeUI;

        //shldnot be using thi s
        CarManager.onCarModeChanged += OnCarModeChanged;

        button.onClick.AddListener(OnButtonToggleUI);
    }

    private void OnDisable()
    {
        UIEventBus.onToggleUpgradeUI -= OnToggleUpgradeUI;
        CarManager.onCarModeChanged -= OnCarModeChanged;

        button.onClick.RemoveListener(OnButtonToggleUI);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //isUpgradeMenuOpened = false; 
        //mainPanel.gameObject.SetActive(false);
        //craftingPanel.gameObject.SetActive(false); 
        //upgradePanel.gameObject.SetActive(isUpgradeMenuOpened);

        mainPanel.gameObject.SetActive(false);

        //isCraftingOpen = true;
        //craftingPanel.SetActive(isCraftingOpen);
        //upgradePanel.SetActive(!isCraftingOpen);

        ResetUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnToggleUpgradeUI(bool toggle)
    {
        mainButtonPanel.gameObject.SetActive(toggle);

        //reset to crafting panel aways 
        isCraftingOpen = true;
        craftingPanel.SetActive(toggle);
        upgradePanel.SetActive(false);
        mainButtonPanel.gameObject.SetActive(toggle);

    }

    //Debug to ignore the first call FOR TESTINNG
    private bool DEBUG_IgnoreFirstCall = true;
    private void OnCarModeChanged(CARMODE carMode)
    {
        //isUpgradeMenuOpened = false;
        if (carMode == CARMODE.PLAYER_DRIVE)
        {
            //if (DEBUG_IgnoreFirstCall)
            //{
            //    DEBUG_IgnoreFirstCall = false; 
            //    mainPanel.gameObject.SetActive(false);
            //}
            //else
            //{
            //    mainPanel.gameObject.SetActive(true);
            //}

            mainPanel.gameObject.SetActive(true);
        }
        else if (carMode == CARMODE.AUTO_DRIVE)
        {
            mainPanel.gameObject.SetActive(false);
            ResetUI();
        }
    }


    private void ResetUI()
    {
        isCraftingOpen = true;
        craftingPanel.SetActive(false);
        upgradePanel.SetActive(false);
        mainButtonPanel.gameObject.SetActive(false);

    }

    private void OnButtonToggleUI()
    {
        isCraftingOpen = !isCraftingOpen;
        craftingPanel.SetActive(isCraftingOpen);
        upgradePanel.SetActive(!isCraftingOpen);

    }



    //private void OnToggleUpgradeUI(bool toggle)
    //{
    //    mainButtonPanel.gameObject.SetActive(toggle);

    //    //reset to crafting panel aways 
    //    isCraftingOpen = true;
    //    craftingPanel.SetActive(true);
    //    upgradePanel.SetActive(false);
    //}

}
