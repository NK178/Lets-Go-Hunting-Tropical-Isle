

using System;
using Unity.Netcode;
using UnityEngine;

/// <summary>
///  
/// 28/11
/// Gonna be a main manager for the car, but car specific controls will be handled in those specific classes 
/// 
/// 
/// </summary>

public enum CARMODE
{
    PLAYER_DRIVE,
    AUTO_DRIVE,
    NUM_MODE
}

public class CarManager : NetworkBehaviour
{

    [Header("References")]
    [SerializeField] private CarPlayerDriveManager playerDriveManager;
    [SerializeField] private CarAutoDriveManager autoDriveManager;

    [Header("Driver Fatigue")]
    [SerializeField] private float maxFatigue;

    public static Action<CARMODE> onCarModeChanged;


    public override void OnNetworkSpawn()
    {

        base.OnNetworkSpawn();
        if (!IsServer)
        {
            return;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterVehicle(gameObject);

        ReadyCoordinator.onEveryoneReady += OnPlayersSpawned; 
    }

    private void OnDisable()
    {
        ReadyCoordinator.onEveryoneReady -= OnPlayersSpawned;
    }

    // 28/11 start game essentially, but shld change to shoot mode actually 
    private void OnPlayersSpawned()
    {
        SwitchCarMode(CARMODE.PLAYER_DRIVE);
    }

    // Update is called once per frame
    void Update()
    {

    }

    // 28/11 only server calls 
    private void SwitchCarMode(CARMODE newCarMode)
    {
        if (!IsServer) 
            return;

        OnCarModeChangedRpc(newCarMode); 
    }

    [Rpc(SendTo.Everyone)]
    private void OnCarModeChangedRpc(CARMODE newCarMode)
    {

        Debug.Log("<color=cyan> CAR MODE RPC </color>");
        onCarModeChanged?.Invoke(newCarMode);

    }

    public void OnSignalRecieved(SignalContainer signalContainer)
    {
        //If mid section, keep the same
        if (signalContainer.type == GAMESIGNALTYPE.START_SECTION)
        {
            SwitchCarMode(CARMODE.AUTO_DRIVE);
        }
        else if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        {
            SwitchCarMode(CARMODE.PLAYER_DRIVE);
        }
    }


}

