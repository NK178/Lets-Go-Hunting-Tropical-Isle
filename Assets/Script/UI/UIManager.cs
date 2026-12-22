using NUnit.Framework;
using System.Collections.Generic;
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
    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += OnPlayerHealthChanged;
        CarPlayerDriveManager.onDriverFatigueChanged += OnDriverFatigueChanged;
        CarManager.onCarModeChanged += onCarModeChanged;
        ScoreManager.OnIndividualScoreChanged += onIndividualScoreChanged;
        NetworkPlayerShootingHandler.OnBulletCountUpdated += OnBulletFired;

        InputManager.onInteract += OnInteract;
        CraftingManager.OnRefreshTable += OnRefreshCraftingTable; 
        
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

    //22/12 If i use the interface magic I cld actually do this for both inventory and crafting 
    private void OnRefreshCraftingTable(List<PartType?> partList)
    {
        UIEventBus.onRefreshTable?.Invoke(partList); 
    }

}
