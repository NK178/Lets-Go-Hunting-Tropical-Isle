using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
///  Technically a logic handler that can coordinate between UIs, can get kinda confusing tho 
/// </summary>
public class UIManager : MonoBehaviour
{

    //this is local 
    private bool shouldEnableFatigueUI = false;
    private bool ShouldOpenUpgradeMenu = false;

    private CARMODE carModeReference = CARMODE.PLAYER_DRIVE;

    public static event Action OnCraftRequested;


    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += OnPlayerHealthChanged;
        CarPlayerDriveManager.onDriverFatigueChanged += OnDriverFatigueChanged;
        CarManager.onCarModeChanged += onCarModeChanged;
        ScoreManager.OnIndividualScoreChanged += onIndividualScoreChanged;
        NetworkPlayerShootingHandler.OnBulletCountUpdated += OnBulletFired;

        InputManager.onInteract += OnInteract;

        CraftingOutputUI.onCraftingOutputClicked += OnCraftingOutputClicked;

        CraftingManager.OnRefreshTable += OnRefreshCraftingTable;
        CraftingManager.OnUpdateCraftingOutput += OnValidCraftLayout;

        //CraftingManager.OnClearTable += OnClearTable;
        //CraftingManager.OnEmptyOutput += OnEmptyCraftOutput; 
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= OnPlayerHealthChanged;
        CarPlayerDriveManager.onDriverFatigueChanged -= OnDriverFatigueChanged;
        CarManager.onCarModeChanged -= onCarModeChanged;
        ScoreManager.OnIndividualScoreChanged -= onIndividualScoreChanged;
        NetworkPlayerShootingHandler.OnBulletCountUpdated -= OnBulletFired;

        InputManager.onInteract -= OnInteract;
        CraftingManager.OnRefreshTable -= OnRefreshCraftingTable;
        CraftingOutputUI.onCraftingOutputClicked -= OnCraftingOutputClicked;
        CraftingManager.OnUpdateCraftingOutput -= OnValidCraftLayout;

        //CraftingManager.OnClearTable -= OnClearTable;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIEventBus.onFatigueBarChanged(0f, shouldEnableFatigueUI);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnInteract()
    {
        if (carModeReference == CARMODE.PLAYER_DRIVE)
        {
            //send signal to toggle Upgrade menu 
            UIEventBus.onToggleUpgradeUI?.Invoke(ShouldOpenUpgradeMenu);
            ShouldOpenUpgradeMenu = !ShouldOpenUpgradeMenu; 
        }
    }

    private void OnPlayerHealthChanged(CLIENT_TYPE clientType, int playerHp)
    {
        UIEventBus.onHealthChanged(clientType, playerHp);
    }
    
    private void OnDriverFatigueChanged(float fatigue)
    {
        if (fatigue > 0f)
            shouldEnableFatigueUI = true;
        else if (fatigue == 0f)
            shouldEnableFatigueUI = false;

        UIEventBus.onFatigueBarChanged(fatigue, shouldEnableFatigueUI);

        if (GameManager.Instance.IsGameSinglePlayer() && fatigue >= 100f)
        {
            //UIEventBus.onFatigueTriggerUpgradeUI();

            ShouldOpenUpgradeMenu = true;
            UIEventBus.onToggleUpgradeUI?.Invoke(ShouldOpenUpgradeMenu);
            ShouldOpenUpgradeMenu = !ShouldOpenUpgradeMenu;
        }
    }


    private void onCarModeChanged(CARMODE carmode)
    {
        carModeReference = carmode; 
        if (carmode == CARMODE.PLAYER_DRIVE)
        {
            UIEventBus.onMouseLockStatus?.Invoke(true);

            UIEventBus.onToggleShootUI?.Invoke(false); 
        }
        else if (carmode == CARMODE.AUTO_DRIVE)
        {
            UIEventBus.onMouseLockStatus?.Invoke(false);
            UIEventBus.onToggleShootUI?.Invoke(true);
        }
    }

    private void onIndividualScoreChanged(int playerId, int score)
    {
        UIEventBus.onIndividualScoreChanged?.Invoke(playerId, score); 
    }

    private void OnBulletFired(int ammoCount)
    {
        UIEventBus.onPlayerAmmoUpdated?.Invoke(ammoCount);

    }

    private void OnCraftingOutputClicked()
    {
        OnCraftRequested?.Invoke();
    }

    private void OnValidCraftLayout(UpgradeType? type, UpgradeTier tier)
    {
        //UIEventBus.onValidCraftLayout?.Invoke(type);

        UIEventBus.onSetCraftOutput?.Invoke(type, tier); 
    }

    private void OnClearTable()
    {
        
    }

    //22/12 If i use the interface magic I cld actually do this for both inventory and crafting 
    private void OnRefreshCraftingTable(List<PartType?> partList)
    {
        UIEventBus.onRefreshTable?.Invoke(partList); 
    }


}
