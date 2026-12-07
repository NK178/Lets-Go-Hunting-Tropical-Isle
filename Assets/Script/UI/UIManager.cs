using Unity.Netcode;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;


/// <summary>
///  13/10 TODO 
/// </summary>
public class UIManager : MonoBehaviour
{

    //this is local 
    private bool shouldEnableFatigueUI = false; 

    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += OnPlayerHealthChanged;
        CarPlayerDriveManager.onDriverFatigueChanged += OnDriverFatigueChanged;
        CarManager.onCarModeChanged += onCarModeChanged;
        ScoreManager.OnIndividualScoreChanged += onIndividualScoreChanged;
        NetworkPlayerShootingHandler.OnBulletCountUpdated += OnBulletFired;
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= OnPlayerHealthChanged;
        CarPlayerDriveManager.onDriverFatigueChanged -= OnDriverFatigueChanged;
        CarManager.onCarModeChanged -= onCarModeChanged;
        ScoreManager.OnIndividualScoreChanged -= onIndividualScoreChanged;
        NetworkPlayerShootingHandler.OnBulletCountUpdated -= OnBulletFired;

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
            UIEventBus.onFatigueTriggerUpgradeUI();
        }
    }


    private void onCarModeChanged(CARMODE carmode)
    {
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

    //private void OnBulletFired(ulong playerId, int ammoCount)
    //{
    //    UIEventBus.onPlayerAmmoUpdated?.Invoke(playerId, ammoCount);

    //}
}
