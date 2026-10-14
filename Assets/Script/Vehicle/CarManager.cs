using System;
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

public class CarManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private CarPlayerDriveManager playerDriveManager;
    [SerializeField] private CarAutoDriveManager   autoDriveManager;

    public static Action<CARMODE> onCarModeChanged; 

    private CARMODE carMode;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //SwitchCarMode(CARMODE.PLAYER_DRIVE);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void SwitchCarMode(CARMODE newCarMode)
    {
        //if (newCarMode == CARMODE.PLAYER_DRIVE)
        //{
        //    playerDriveManager.HandleDrivingStatus(true);
        //    autoDriveManager.HandleDrivingStatus(false);

        //}
        //else if (newCarMode == CARMODE.AUTO_DRIVE)
        //{
        //    playerDriveManager.HandleDrivingStatus(false);
        //    autoDriveManager.HandleDrivingStatus(true);

        //}

        carMode = newCarMode;
        onCarModeChanged?.Invoke(newCarMode);

        if (carMode == CARMODE.PLAYER_DRIVE)
            UIEventBus.onMouseLockStatus?.Invoke(true);
        else if (carMode == CARMODE.AUTO_DRIVE)
            UIEventBus.onMouseLockStatus?.Invoke(false);

    }


    //public void HandleSignalTrigger(GAMESIGNALTYPE signalType)
    //{

    //    if (signalType == GAMESIGNALTYPE.START_SECTION)
    //    {
    //        SwitchCarMode(CARMODE.AUTO_DRIVE);
    //    }
    //    else if (signalType == GAMESIGNALTYPE.END_SECTION)
    //    {
    //        SwitchCarMode(CARMODE.PLAYER_DRIVE);
    //    }
    //}


    public void OnSignalRecieved(SignalContainer signalContainer)
    {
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