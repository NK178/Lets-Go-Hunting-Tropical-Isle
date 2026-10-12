
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static System.TimeZoneInfo;


public class CarAutoDriveManager : MonoBehaviour
{


    [Header("Reference")]
    [SerializeField] private CarPartReference carPartReference;

    [Header("Car Settings")]
    [SerializeField] private float carMoveSpeedAcceleration;
    [SerializeField] private float carTurnSpeedAcceleration;
    [SerializeField] private float forwardCruiseSpeed;
    [SerializeField] private float turnCruiseSpeed;


    [Header("Transition Settings")]
    [SerializeField] private float transitionDuration;


    private bool isAutoDrivingEnabled = false;

    private DriveCheckpoint currentCheckpoint;
    private Vector3 currentVelocity;
    private Quaternion currentRotation;

    private float angularPower;

    private Vector3 startingVelocityOnSwitch;
    private Quaternion startingRotationOnSwitch;

    private IEnumerator transitionModeCoroutine = null;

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


    //private void FixedUpdate()
    //{

    //    //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

    //    if (currentCheckpoint == null || !isAutoDrivingEnabled)
    //    {
    //        return;
    //    }

    //    Debug.Log("DRIVING!!");

    //    //Vector3 targetVelocity = transform.forward * forwardCruiseSpeed;

    //    //float targetAngularPower = CalculateDrivingAngle();
    //    //Quaternion targetAutoRotation = Quaternion.Euler(
    //    //        transform.rotation.eulerAngles.x,
    //    //        transform.rotation.eulerAngles.y + angularPower * Time.fixedDeltaTime,
    //    //        transform.rotation.eulerAngles.z
    //    //    );


    //    ////if (transitionTimer < transitionDuration)
    //    ////{
    //    ////    transitionTimer += Time.fixedDeltaTime;
    //    ////    float t = transitionTimer / transitionDuration;

    //    ////    // Smooth velocity
    //    ////    finalMoveVelocity = Vector3.Lerp(transitionStartVelocity, targetAutoVelocity, t);

    //    ////    // Smooth rotation using Slerp (Spherical Linear Interpolation)
    //    ////    transform.rotation = Quaternion.Slerp(transitionStartRotation, targetAutoRotation, t);
    //    ////}


    //    //Quaternion currentRotation = Quaternion.Euler(transform.rotation.eulerAngles.x,
    //    //                                              transform.rotation.eulerAngles.y + angularPower * Time.deltaTime,
    //    //                                              transform.rotation.eulerAngles.z);
    //    transform.position += currentVelocity * Time.deltaTime;
    //    //transform.rotation = currentRotation;
    //}




    private void FixedUpdate()
    {

        //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

        if (currentCheckpoint == null || !isAutoDrivingEnabled)
        {
            return;
        }

        Debug.Log("DRIVING!!");


        if (transitionModeCoroutine == null)
        {
            CalculateAutoDrive();
        }

        transform.position += currentVelocity * Time.deltaTime;
        transform.rotation = currentRotation;
    }


    private IEnumerator TransitionToAutoDriveCoroutine()
    {
        float time = 0f;
        float transitionTimer = 0f;
        bool shouldLoop = true;

        Debug.Log($"[Transition] Starting transition. Initial Velocity magnitude: {startingVelocityOnSwitch.magnitude}");

        while (shouldLoop)
        {
            Vector3 targetAutoVelocity = transform.forward * forwardCruiseSpeed;

            // Note: Using magnitude instead of sqrMagnitude for more intuitive debug reading, 
            // but keeping your comparison logic intact
            float currentSpeed = currentVelocity.magnitude;
            float targetSpeed = targetAutoVelocity.magnitude;

            Quaternion targetAutoRotation = Quaternion.Euler(
                transform.rotation.eulerAngles.x,
                transform.rotation.eulerAngles.y + CalculateDrivingAngle() * Time.deltaTime,
                transform.rotation.eulerAngles.z
            );


            transitionTimer += Time.deltaTime;
            time = transitionTimer / transitionDuration;
            currentVelocity = Vector3.Lerp(startingVelocityOnSwitch, targetAutoVelocity, time);
            currentRotation = Quaternion.Slerp(startingRotationOnSwitch, targetAutoRotation, time);

            if (time > 1f)
                shouldLoop = false;

            yield return null;
        }

        isAutoDrivingEnabled = true;
        transitionModeCoroutine = null;
    }


    private void CalculateAutoDrive()
    {

        Vector3 targetVelocity = transform.forward * forwardCruiseSpeed;

        float targetAngularPower = CalculateDrivingAngle();
        Quaternion targetRotation  = Quaternion.Euler(
                transform.rotation.eulerAngles.x,
                transform.rotation.eulerAngles.y + targetAngularPower * Time.deltaTime,
                transform.rotation.eulerAngles.z
            );


        currentVelocity = targetVelocity;
        currentRotation = targetRotation;
    }




    //private IEnumerator TransitionToAutoDriveCoroutine()
    //{
    //    float time = 0f;
    //    bool shouldLoop = true;

    //    Debug.Log($"[Transition] Starting transition. Initial Velocity magnitude: {startingVelocityOnSwitch.magnitude}");

    //    while (shouldLoop)
    //    {
    //        Vector3 targetAutoVelocity = transform.forward * forwardCruiseSpeed;

    //        // Note: Using magnitude instead of sqrMagnitude for more intuitive debug reading, 
    //        // but keeping your comparison logic intact
    //        float currentSpeed = currentVelocity.magnitude;
    //        float targetSpeed = targetAutoVelocity.magnitude;

    //        Quaternion targetAutoRotation = Quaternion.Euler(
    //            transform.rotation.eulerAngles.x,
    //            transform.rotation.eulerAngles.y + CalculateDrivingAngle() * Time.fixedDeltaTime,
    //            transform.rotation.eulerAngles.z
    //        );

    //        float dotProduct = Mathf.Abs(Quaternion.Dot(transform.rotation, targetAutoRotation));

    //        bool isSpeedMet = Mathf.Abs(targetSpeed - currentSpeed) < 0.2f;
    //        bool isRotationMet = dotProduct > 0.95f;

    //        // Periodic logging to see progress without spamming every single frame
    //        Debug.Log($"[Transitioning] Time: {time:F2}s | Speed Diff: {Mathf.Abs(targetSpeed - currentSpeed):F2} (Met: {isSpeedMet}) | Dot Product: {dotProduct:F3} (Met: {isRotationMet})");

    //        if (isSpeedMet && isRotationMet)
    //        {
    //            // Fixed: Do NOT overwrite with starting velocity here, or it will snap backwards!
    //            // Let it keep the final lerped velocity/rotation or assign targetAutoVelocity directly.
    //            currentVelocity = targetAutoVelocity;
    //            transform.rotation = targetAutoRotation;

    //            Debug.Log("[Transition] Transition successfully completed!");
    //            shouldLoop = false;
    //            yield break;
    //        }
    //        else
    //        {
    //            time += Time.deltaTime;
    //            currentVelocity = Vector3.Lerp(startingVelocityOnSwitch, targetAutoVelocity, time);
    //            transform.rotation = Quaternion.Slerp(startingRotationOnSwitch, targetAutoRotation, time);
    //        }

    //        yield return null; // Important: Make sure to yield per frame so Unity doesn't freeze in an infinite loop!
    //    }
    //}


    //private IEnumerator TransitionToAutoDriveCoroutine()
    //{
    //    float time = 0f;
    //    bool shouldLoop = true; 
    //    while (shouldLoop)
    //    {
    //        Vector3 targetAutoVelocity = transform.forward * forwardCruiseSpeed;
    //        float currentSpeed = currentVelocity.sqrMagnitude;
    //        float targetSpeed = targetAutoVelocity.sqrMagnitude;
    //        Quaternion targetAutoRotation = Quaternion.Euler(
    //                transform.rotation.eulerAngles.x,
    //                transform.rotation.eulerAngles.y + CalculateDrivingAngle() * Time.fixedDeltaTime,
    //                transform.rotation.eulerAngles.z
    //            );
    //        float dotProduct = Mathf.Abs(Quaternion.Dot(transform.rotation, targetAutoRotation));


    //        bool isSpeedMet = Mathf.Abs(targetSpeed - currentSpeed) < 0.2f;
    //        bool isRotationMet = dotProduct > 0.95f;
    //        if (isSpeedMet && isRotationMet)
    //        {
    //            currentVelocity = startingVelocityOnSwitch;
    //            transform.rotation = startingRotationOnSwitch;
    //            shouldLoop = false;
    //            yield break;
    //        }
    //        else
    //        {
    //            time += Time.deltaTime;
    //            currentVelocity = Vector3.Lerp(startingVelocityOnSwitch, targetAutoVelocity, time);
    //            transform.rotation = Quaternion.Slerp(startingRotationOnSwitch, targetAutoRotation, time);
    //        }
    //    }


    //}

    //private void FixedUpdate()
    //{

    //    //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

    //    if (currentCheckpoint == null || !isAutoDrivingEnabled)
    //    {
    //        return;
    //    }

    //    Debug.Log("DRIVING!!");

    //    currentVelocity = transform.forward * forwardCruiseSpeed;

    //    angularPower = CalculateDrivingAngle();
    //    Quaternion currentRotation = Quaternion.Euler(transform.rotation.eulerAngles.x,
    //                                                  transform.rotation.eulerAngles.y + angularPower * Time.deltaTime,
    //                                                  transform.rotation.eulerAngles.z);
    //    transform.position += currentVelocity * Time.deltaTime;
    //    transform.rotation = currentRotation;
    //}

    private float CalculateDrivingAngle()
    {


        Vector3 checkpointPos = currentCheckpoint.transform.position;
        Vector3 directionVector = (checkpointPos - transform.position).normalized;

        float angleToTarget = Vector3.SignedAngle(transform.forward, directionVector, Vector3.up);

        return angleToTarget * turnCruiseSpeed * Time.deltaTime;

    }


    private void OnCheckpointSet(DriveCheckpoint checkpoint)
    {
        currentCheckpoint = checkpoint; 
    }

    private void OnCarModeChanged(CARMODE carMode)
    {
        if (carMode == CARMODE.PLAYER_DRIVE)
            isAutoDrivingEnabled = false;
        else if (carMode == CARMODE.AUTO_DRIVE)
        {

            startingVelocityOnSwitch = carPartReference.rb.linearVelocity;
            startingRotationOnSwitch = transform.rotation;
            isAutoDrivingEnabled = true;
            carPartReference.ResetCarWheels(); 
            carPartReference.ToggleKinematicMode(true);
            StartCoroutine(PollingForCheckpointCoroutine());
        }

    }


    private IEnumerator PollingForCheckpointCoroutine()
    {
        float timer = 0f; 

        while (timer < 10f)
        {
            timer += Time.deltaTime;
            if (currentCheckpoint != null)
            {
                transitionModeCoroutine = TransitionToAutoDriveCoroutine();
                StartCoroutine(transitionModeCoroutine);
                Debug.Log("LETS GO");

                yield break;
            }
            yield return null; 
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