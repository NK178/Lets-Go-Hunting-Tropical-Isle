using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// 
/// NOT IN USE ANYMORE 
/// 
/// 
/// </summary>
//COMBINE WITH THE OTHER GUY 
public class UpgradePanelsUIHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private GameObject upgradePanel;

    [SerializeField] private GameObject mainButtonPanel; 
    [SerializeField] private Button button;

    private bool isCraftingOpen = true;

    private void OnEnable()
    {
        UIEventBus.onToggleUpgradeUI += OnToggleUpgradeUI;
        button.onClick.AddListener(OnToggleUI);
    }

    private void OnDisable()
    {
        UIEventBus.onToggleUpgradeUI -= OnToggleUpgradeUI;
        button.onClick.AddListener(OnToggleUI);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainButtonPanel.gameObject.SetActive(false);

        isCraftingOpen = true;
        craftingPanel.SetActive(isCraftingOpen);
        upgradePanel.SetActive(!isCraftingOpen);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnToggleUI()
    {
        isCraftingOpen = !isCraftingOpen; 
        craftingPanel.SetActive(isCraftingOpen);
        upgradePanel.SetActive(!isCraftingOpen);

        UIEventBus.onUpgradeSettingOpened?.Invoke();
        //UIEventBus.onUpgradeSettingOpened?.Invoke(isCraftingOpen);

    }

    private void OnToggleUpgradeUI(bool toggle)
    {
        mainButtonPanel.gameObject.SetActive(toggle); 

        //reset to crafting panel aways 
        isCraftingOpen = true;
        craftingPanel.SetActive(true);
        upgradePanel.SetActive(false);

    }
}
