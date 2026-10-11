
using UnityEngine;


public class CarAutoDriveManager : MonoBehaviour
{


    [Header("Reference")]
    [SerializeField] private CarPartReference carPartReference;

    [Header("Car Settings")]
    [SerializeField] private float forwardCruiseSpeed;
    [SerializeField] private float turnCruiseSpeed;

    private bool isAutoDrivingEnabled = false;


    private DriveCheckpoint currentCheckpoint;
    
    private Vector3 currentVelocity;


    private float angularPower; 

    private void OnEnable()
    {
        DriveTrack.onCheckpointSet += OnCheckpointSet;
        CarManager.onCarModeChanged += OnCarModeChanged;

    }

    private void OnDisable()
    {
        DriveTrack.onCheckpointSet -= OnCheckpointSet;
        CarManager.onCarModeChanged -= OnCarModeChanged;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void FixedUpdate()
    {

        //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

        if (currentCheckpoint == null || !isAutoDrivingEnabled)
        {
            return;
        }

        Debug.Log("DRIVING!!");

        currentVelocity = transform.forward * forwardCruiseSpeed;

        angularPower = CalculateDrivingAngle();
        Quaternion currentRotation = Quaternion.Euler(transform.rotation.eulerAngles.x,
                                                      transform.rotation.eulerAngles.y + angularPower * Time.deltaTime,
                                                      transform.rotation.eulerAngles.z);
        transform.position += currentVelocity * Time.deltaTime;
        transform.rotation = currentRotation;
    }

    private float CalculateDrivingAngle()
    {


        Vector3 checkpointPos = currentCheckpoint.transform.position;
        Vector3 directionVector = (checkpointPos - transform.position).normalized;

        float angleToTarget = Vector3.SignedAngle(transform.forward, directionVector, Vector3.up);

        return angleToTarget * turnCruiseSpeed * Time.deltaTime;

    }


    private void OnCheckpointSet(DriveCheckpoint checkpoint)
    {
        Debug.Log("CHECKPOINT LOADED");
        currentCheckpoint = checkpoint; 
    }

    private void OnCarModeChanged(CARMODE carMode)
    {
        if (carMode == CARMODE.PLAYER_DRIVE)
            isAutoDrivingEnabled = false;
        else if (carMode == CARMODE.AUTO_DRIVE)
        {
            isAutoDrivingEnabled = true;
            carPartReference.ResetCarWheels(); 
            carPartReference.ToggleKinematicMode(true); 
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