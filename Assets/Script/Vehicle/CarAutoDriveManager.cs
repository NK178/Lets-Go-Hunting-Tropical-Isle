
using System.Collections;
using Unity.Hierarchy;
using Unity.Netcode;
using UnityEngine;



public class CarAutoDriveManager : NetworkBehaviour
{


    [Header("Reference")]
    [SerializeField] private CarDataReference carDataReference;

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
    //    //                                              transform.rotation.eulerAngles.y + angularPower *
    //    ,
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


        if (transitionModeCoroutine == null)
        {
            CalculateAutoDrive();
        }


        // 17/10 Some dumb issues bruh 
        //transform.position += currentVelocity * Time.deltaTime;
        //transform.rotation = currentRotation;

        Vector3 nextPosition = carDataReference.rb.position + (currentVelocity * Time.fixedDeltaTime);

        carDataReference.rb.MovePosition(nextPosition);
        carDataReference.rb.MoveRotation(currentRotation);


        carDataReference.cachedVelocity = currentVelocity; 
    }


    private IEnumerator TransitionToAutoDriveCoroutine()
    {
        float time = 0f;
        float transitionTimer = 0f;

        while (time < 1f)
        {
            Vector3 targetAutoVelocity = transform.forward * forwardCruiseSpeed;

            float currentSpeed = currentVelocity.sqrMagnitude;
            float targetSpeed = targetAutoVelocity.sqrMagnitude;

            Quaternion targetAutoRotation = Quaternion.Euler(
                transform.rotation.eulerAngles.x,
                transform.rotation.eulerAngles.y + CalculateDrivingAngle() * Time.deltaTime,
                transform.rotation.eulerAngles.z
            );


            transitionTimer += Time.deltaTime;
            time = transitionTimer / transitionDuration;
            currentVelocity = Vector3.  Lerp(startingVelocityOnSwitch, targetAutoVelocity, time);
            currentRotation = Quaternion.Slerp(startingRotationOnSwitch, targetAutoRotation, time);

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
        if (!IsServer)
            return;


        if (carMode == CARMODE.PLAYER_DRIVE)
            isAutoDrivingEnabled = false;
        else if (carMode == CARMODE.AUTO_DRIVE)
        {
            startingVelocityOnSwitch = carDataReference.rb.linearVelocity;
            startingRotationOnSwitch = transform.rotation;
            isAutoDrivingEnabled = true;

            carDataReference.ToggleKinematicMode(true);
            carDataReference.ResetCarWheels();

            StartCoroutine(PollingForCheckpointCoroutine());
        }

    }


    //private void OnCarModeChanged(CARMODE carMode)
    //{
    //    if (!IsServer)
    //        return; 


    //    if (carMode == CARMODE.PLAYER_DRIVE)
    //        isAutoDrivingEnabled = false;
    //    else if (carMode == CARMODE.AUTO_DRIVE)
    //    {

    //        startingVelocityOnSwitch = carDataReference.rb.linearVelocity;
    //        startingRotationOnSwitch = transform.rotation;
    //        isAutoDrivingEnabled = true;
    //        carDataReference.ResetCarWheels(); 
    //        carDataReference.ToggleKinematicMode(true);
    //        StartCoroutine(PollingForCheckpointCoroutine());
    //    }

    //}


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

                yield break;
            }
            yield return null; 
        }
    }


    public Vector3 GetCurrentVelocity()
    {
        return currentVelocity; 
    }
}


