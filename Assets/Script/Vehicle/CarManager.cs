

using System;
using Unity.Netcode;
using UnityEngine;

/// <summary>
///  
/// 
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

    //Important variables to keep track of during ownership handover
    private NetworkVariable<CARMODE> currentCarMode = new NetworkVariable<CARMODE>(CARMODE.PLAYER_DRIVE);
    //private NetworkVariable<bool> isHostDriving = new NetworkVariable<bool>(false);

    //private CARMODE carMode;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    if (!IsServer)
    //        return;


    //    StartCoroutine(WaitForPlayersCoroutine()); 
    //    //SwitchCarMode(CARMODE.PLAYER_DRIVE);
    //}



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
        //GameManager.onAllPlayersSpawned += OnPlayersSpawned;

        //NetworkPlayerSpawner.onAllPlayersSpawned += OnPlayersSpawned; 

        //StartCoroutine(WaitForPlayersCoroutine());
    }

    private void OnDisable()
    {
        ReadyCoordinator.onEveryoneReady -= OnPlayersSpawned;

        //GameManager.onAllPlayersSpawned -= OnPlayersSpawned;
        //NetworkPlayerSpawner.onAllPlayersSpawned -= OnPlayersSpawned;
    }

    private void OnPlayersSpawned()
    {
        SwitchCarMode(CARMODE.PLAYER_DRIVE);

    }

    //// 16/10 Ngl i shld move this to section manager or smth 
    //private IEnumerator WaitForPlayersCoroutine()
    //{
    //    ////For now Ill hardcode it to 2 players (ignoring solo gameplay for now) 
    //    //int targetPlayerCount = 1;

    //    float persistentTime = 0f;



    //    int targetPlayerCount = GameManager.In

    //    while (GameObject.FindGameObjectsWithTag("Player").Length < targetPlayerCount)
    //    {
    //        yield return new WaitForSeconds(0.2f); 
    //    }
    //    yield return null;
    //    Debug.Log("[Car Initializer] All players detected! Beginning seat parenting...");

    //    //For now hardcode host as driver 

    //    SwitchCarMode(CARMODE.PLAYER_DRIVE);


    //}

    // Update is called once per frame
    void Update()
    {

    }

    private void SwitchCarMode(CARMODE newCarMode)
    {
        if (!IsServer) return;

        currentCarMode.Value = newCarMode;
        OnCarModeChangedRpc(newCarMode); 
    }

    [Rpc(SendTo.Everyone)]
    private void OnCarModeChangedRpc(CARMODE newCarMode)
    {
        //Debug.Log($"RPC received, IsServer: {IsServer}");

        Debug.Log("ARE U SENDING TWICE");
        onCarModeChanged?.Invoke(newCarMode);

        //////carMode = newCarMode;
        //if (newCarMode == CARMODE.PLAYER_DRIVE)
        //{
        //    UIEventBus.onMouseLockStatus?.Invoke(true);
        //}
        //else if (newCarMode == CARMODE.AUTO_DRIVE)
        //    UIEventBus.onMouseLockStatus?.Invoke(false);

        //if (IsServer)
        //    currentCarMode.Value = newCarMode; 

        //////carMode = newCarMode;
        //if (newCarMode == CARMODE.PLAYER_DRIVE)
        //{
        //    UIEventBus.onMouseLockStatus?.Invoke(true);
        //}
        //else if (newCarMode == CARMODE.AUTO_DRIVE)
        //    UIEventBus.onMouseLockStatus?.Invoke(false);

    }



    //private void SwitchCarMode(CARMODE newCarMode)
    //{

    //    carMode = newCarMode;
    //    onCarModeChanged?.Invoke(newCarMode);

    //    if (carMode == CARMODE.PLAYER_DRIVE)
    //        UIEventBus.onMouseLockStatus?.Invoke(true);
    //    else if (carMode == CARMODE.AUTO_DRIVE)
    //        UIEventBus.onMouseLockStatus?.Invoke(false);

    //}
        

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



//private void HandleAutoDrive()
//{

//    if (targetCheckpoint == null)
//    {
//        Debug.Log("NO CHECKPOINT");
//        return;
//    }

//    Vector3 checkpointPos = targetCheckpoint.transform.position;
//    //now how should i do this ??
//    Vector3 directionVector = (checkpointPos - transform.position).normalized;

//    propellerPower = shipWheel.GetPropellerCruiseSpeed();

//    //havnet used this function b4 
//    float angleToTarget = Vector3.SignedAngle(transform.forward, directionVector, Vector3.up);

//    float rudderTurnAcceleration = shipWheel.GetRudderAcceleration();
//    float rudderCruiseSpeed = shipWheel.GetRudderCruiseSpeed();
//    angularPower = angleToTarget * rudderCruiseSpeed * Time.deltaTime;
//}






//using System;
//using UnityEngine;

///// <summary>
/////  
///// 
///// Gonna be a main manager for the car, but car specific controls will be handled in those specific classes 
///// 
///// 
///// </summary>


//public enum CARMODE
//{
//    PLAYER_DRIVE, 
//    AUTO_DRIVE,
//    NUM_MODE
//}

//public class CarManager : MonoBehaviour
//{

//    [Header("References")]
//    [SerializeField] private CarPlayerDriveManager playerDriveManager;
//    [SerializeField] private CarAutoDriveManager   autoDriveManager;

//    public static Action<CARMODE> onCarModeChanged; 

//    private CARMODE carMode;


//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        //SwitchCarMode(CARMODE.PLAYER_DRIVE);
//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }


//    private void SwitchCarMode(CARMODE newCarMode)
//    {
//        //if (newCarMode == CARMODE.PLAYER_DRIVE)
//        //{
//        //    playerDriveManager.HandleDrivingStatus(true);
//        //    autoDriveManager.HandleDrivingStatus(false);

//        //}
//        //else if (newCarMode == CARMODE.AUTO_DRIVE)
//        //{
//        //    playerDriveManager.HandleDrivingStatus(false);
//        //    autoDriveManager.HandleDrivingStatus(true);

//        //}

//        carMode = newCarMode;
//        onCarModeChanged?.Invoke(newCarMode);

//        if (carMode == CARMODE.PLAYER_DRIVE)
//            UIEventBus.onMouseLockStatus?.Invoke(true);
//        else if (carMode == CARMODE.AUTO_DRIVE)
//            UIEventBus.onMouseLockStatus?.Invoke(false);

//    }


//    //public void HandleSignalTrigger(GAMESIGNALTYPE signalType)
//    //{

//    //    if (signalType == GAMESIGNALTYPE.START_SECTION)
//    //    {
//    //        SwitchCarMode(CARMODE.AUTO_DRIVE);
//    //    }
//    //    else if (signalType == GAMESIGNALTYPE.END_SECTION)
//    //    {
//    //        SwitchCarMode(CARMODE.PLAYER_DRIVE);
//    //    }
//    //}


//    public void OnSignalRecieved(SignalContainer signalContainer)
//    {
//        if (signalContainer.type == GAMESIGNALTYPE.START_SECTION)
//        {
//            SwitchCarMode(CARMODE.AUTO_DRIVE);
//        }
//        else if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
//        {
//            SwitchCarMode(CARMODE.PLAYER_DRIVE);
//        }
//    }


//}



////private void HandleAutoDrive()
////{

////    if (targetCheckpoint == null)
////    {
////        Debug.Log("NO CHECKPOINT");
////        return;
////    }

////    Vector3 checkpointPos = targetCheckpoint.transform.position;
////    //now how should i do this ??
////    Vector3 directionVector = (checkpointPos - transform.position).normalized;

////    propellerPower = shipWheel.GetPropellerCruiseSpeed();

////    //havnet used this function b4 
////    float angleToTarget = Vector3.SignedAngle(transform.forward, directionVector, Vector3.up);

////    float rudderTurnAcceleration = shipWheel.GetRudderAcceleration();
////    float rudderCruiseSpeed = shipWheel.GetRudderCruiseSpeed();
////    angularPower = angleToTarget * rudderCruiseSpeed * Time.deltaTime;
////}