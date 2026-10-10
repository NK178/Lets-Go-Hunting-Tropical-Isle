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


    private CARMODE carMode = CARMODE.AUTO_DRIVE;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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