
using System.Collections;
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

    private Vector3 lastPos;
    private float lastYaw;
    private Vector3 measuredVelocity;
    private float yawRate;   // degrees per second



    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        Vector3 pos = carDataReference.rb.position;
        float yaw = carDataReference.rb.rotation.eulerAngles.y;

        measuredVelocity = (pos - lastPos) / dt;
        yawRate = Mathf.DeltaAngle(lastYaw, yaw) / dt;
        lastPos = pos;
        lastYaw = yaw;

        //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

        if (currentCheckpoint == null || !isAutoDrivingEnabled)
        {
            return;
        }


        if (transitionModeCoroutine == null)
        {
            CalculateAutoDrive();
        }

        Vector3 nextPosition = carDataReference.rb.position + (currentVelocity * Time.fixedDeltaTime);

        carDataReference.rb.MovePosition(nextPosition);
        carDataReference.rb.MoveRotation(currentRotation);


        carDataReference.cachedVelocity = currentVelocity;
    }


    public Vector3 GetMeasuredVelocity() => measuredVelocity;

    //// where will the car be in t seconds, assuming it keeps its current speed and turn rate
    //public Vector3 PredictPosition(float t)
    //{
    //    const int steps = 10;
    //    float h = t / steps;
    //    Quaternion turn = Quaternion.Euler(0f, yawRate * h, 0f);

    //    Vector3 pos = carDataReference.rb.position;
    //    Vector3 vel = measuredVelocity;
    //    for (int i = 0; i < steps; i++)
    //    {
    //        pos += vel * h;
    //        vel = turn * vel;   // rotate the velocity each step to follow the curve
    //    }
    //    return pos;
    //}


    public Vector3 PredictPosition(float t)
    {
        if (currentCheckpoint == null) return carDataReference.rb.position + measuredVelocity * t;

        const int steps = 10;
        float h = t / steps;

        Vector3 pos = carDataReference.rb.position;
        float yaw = carDataReference.rb.rotation.eulerAngles.y;
        Vector3 checkpoint = currentCheckpoint.transform.position;

        for (int i = 0; i < steps; i++)
        {
            Vector3 fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

            Vector3 toCheckpoint = checkpoint - pos;
            toCheckpoint.y = 0f;
            float angle = Vector3.SignedAngle(fwd, toCheckpoint.normalized, Vector3.up);

            // same law as the real car: yaw rate = angle * turnCruiseSpeed * fixedDeltaTime
            yaw += angle * turnCruiseSpeed * h;
            pos += fwd * forwardCruiseSpeed * h;
        }
        return pos;
    }

    //private void FixedUpdate()
    //{

    //    //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

    //    if (currentCheckpoint == null || !isAutoDrivingEnabled)
    //    {
    //        return;
    //    }


    //    if (transitionModeCoroutine == null)
    //    {
    //        CalculateAutoDrive();
    //    }


    //    // 17/10 Some dumb issues bruh 
    //    //transform.position += currentVelocity * Time.deltaTime;
    //    //transform.rotation = currentRotation;

    //    Vector3 nextPosition = carDataReference.rb.position + (currentVelocity * Time.fixedDeltaTime);

    //    carDataReference.rb.MovePosition(nextPosition);
    //    carDataReference.rb.MoveRotation(currentRotation);


    //    carDataReference.cachedVelocity = currentVelocity;
    //}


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
            currentVelocity = Vector3.Lerp(startingVelocityOnSwitch, targetAutoVelocity, time);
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
        Quaternion targetRotation = Quaternion.Euler(
                transform.rotation.eulerAngles.x,
                transform.rotation.eulerAngles.y + targetAngularPower * Time.deltaTime,
                transform.rotation.eulerAngles.z
            );


        currentVelocity = targetVelocity;
        currentRotation = targetRotation;
    }

    private float CalculateDrivingAngle()
    {
        Vector3 pos = carDataReference.rb.position;

        Vector3 checkpointPos = currentCheckpoint.transform.position;
        Vector3 directionVector = (checkpointPos - pos).normalized;

        float angleToTarget = Vector3.SignedAngle(transform.forward, directionVector, Vector3.up);

        return angleToTarget * turnCruiseSpeed;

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










//using System.Collections;
//using Unity.Hierarchy;
//using Unity.Netcode;
//using UnityEngine;



//public class CarAutoDriveManager : NetworkBehaviour
//{


//    [Header("Reference")]
//    [SerializeField] private CarDataReference carDataReference;

//    [Header("Car Settings")]
//    [SerializeField] private float carMoveSpeedAcceleration;
//    [SerializeField] private float carTurnSpeedAcceleration;
//    [SerializeField] private float forwardCruiseSpeed;
//    [SerializeField] private float turnCruiseSpeed;


//    [Header("Transition Settings")]
//    [SerializeField] private float transitionDuration;

//    private bool isAutoDrivingEnabled = false;

//    private DriveCheckpoint currentCheckpoint;
//    private Vector3 currentVelocity;
//    private Quaternion currentRotation;

//    private float angularPower;

//    private Vector3 startingVelocityOnSwitch;
//    private Quaternion startingRotationOnSwitch;

//    private IEnumerator transitionModeCoroutine = null;

//    private void OnEnable()
//    {
//        DriveTrack.onCheckpointSet += OnCheckpointSet;
//        CarManager.onCarModeChanged += OnCarModeChanged;

//    }

//    private void OnDisable()
//    {
//        DriveTrack.onCheckpointSet -= OnCheckpointSet;
//        CarManager.onCarModeChanged -= OnCarModeChanged;

//    }

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {



//    }

//    private Vector3 lastPos;
//    private float lastYaw;
//    private Vector3 measuredVelocity;
//    private float yawRate;   // degrees per second



//    private void FixedUpdate()
//    {
//        float dt = Time.fixedDeltaTime;
//        Vector3 pos = carDataReference.rb.position;
//        float yaw = carDataReference.rb.rotation.eulerAngles.y;

//        measuredVelocity = (pos - lastPos) / dt;
//        yawRate = Mathf.DeltaAngle(lastYaw, yaw) / dt;
//        lastPos = pos;
//        lastYaw = yaw;

//        //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

//        if (currentCheckpoint == null || !isAutoDrivingEnabled)
//        {
//            return;
//        }


//        if (transitionModeCoroutine == null)
//        {
//            CalculateAutoDrive();
//        }

//        Vector3 nextPosition = carDataReference.rb.position + (currentVelocity * Time.fixedDeltaTime);

//        carDataReference.rb.MovePosition(nextPosition);
//        carDataReference.rb.MoveRotation(currentRotation);


//        carDataReference.cachedVelocity = currentVelocity;
//    }


//    public Vector3 GetMeasuredVelocity() => measuredVelocity;

//    //// where will the car be in t seconds, assuming it keeps its current speed and turn rate
//    //public Vector3 PredictPosition(float t)
//    //{
//    //    const int steps = 10;
//    //    float h = t / steps;
//    //    Quaternion turn = Quaternion.Euler(0f, yawRate * h, 0f);

//    //    Vector3 pos = carDataReference.rb.position;
//    //    Vector3 vel = measuredVelocity;
//    //    for (int i = 0; i < steps; i++)
//    //    {
//    //        pos += vel * h;
//    //        vel = turn * vel;   // rotate the velocity each step to follow the curve
//    //    }
//    //    return pos;
//    //}


//    public Vector3 PredictPosition(float t)
//    {
//        if (currentCheckpoint == null) return carDataReference.rb.position + measuredVelocity * t;

//        const int steps = 10;
//        float h = t / steps;

//        Vector3 pos = carDataReference.rb.position;
//        float yaw = carDataReference.rb.rotation.eulerAngles.y;
//        Vector3 checkpoint = currentCheckpoint.transform.position;

//        for (int i = 0; i < steps; i++)
//        {
//            Vector3 fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

//            Vector3 toCheckpoint = checkpoint - pos;
//            toCheckpoint.y = 0f;
//            float angle = Vector3.SignedAngle(fwd, toCheckpoint.normalized, Vector3.up);

//            // same law as the real car: yaw rate = angle * turnCruiseSpeed * fixedDeltaTime
//            yaw += angle * turnCruiseSpeed * h;
//            pos += fwd * forwardCruiseSpeed * h;
//        }
//        return pos;
//    }

//    //private void FixedUpdate()
//    //{

//    //    //For now to test i will do transform forward, but if need abit more realistic i can add in a tiny movement vector like the ship stuff 

//    //    if (currentCheckpoint == null || !isAutoDrivingEnabled)
//    //    {
//    //        return;
//    //    }


//    //    if (transitionModeCoroutine == null)
//    //    {
//    //        CalculateAutoDrive();
//    //    }


//    //    // 17/10 Some dumb issues bruh 
//    //    //transform.position += currentVelocity * Time.deltaTime;
//    //    //transform.rotation = currentRotation;

//    //    Vector3 nextPosition = carDataReference.rb.position + (currentVelocity * Time.fixedDeltaTime);

//    //    carDataReference.rb.MovePosition(nextPosition);
//    //    carDataReference.rb.MoveRotation(currentRotation);


//    //    carDataReference.cachedVelocity = currentVelocity;
//    //}


//    private IEnumerator TransitionToAutoDriveCoroutine()
//    {
//        float time = 0f;
//        float transitionTimer = 0f;

//        while (time < 1f)
//        {
//            Vector3 targetAutoVelocity = transform.forward * forwardCruiseSpeed;

//            float currentSpeed = currentVelocity.sqrMagnitude;
//            float targetSpeed = targetAutoVelocity.sqrMagnitude;

//            Quaternion targetAutoRotation = Quaternion.Euler(
//                transform.rotation.eulerAngles.x,
//                transform.rotation.eulerAngles.y + CalculateDrivingAngle() * Time.deltaTime,
//                transform.rotation.eulerAngles.z
//            );


//            transitionTimer += Time.deltaTime;
//            time = transitionTimer / transitionDuration;
//            currentVelocity = Vector3.Lerp(startingVelocityOnSwitch, targetAutoVelocity, time);
//            currentRotation = Quaternion.Slerp(startingRotationOnSwitch, targetAutoRotation, time);

//            yield return null;
//        }

//        isAutoDrivingEnabled = true;
//        transitionModeCoroutine = null;
//    }


//    private void CalculateAutoDrive()
//    {

//        Vector3 targetVelocity = transform.forward * forwardCruiseSpeed;

//        float targetAngularPower = CalculateDrivingAngle();
//        Quaternion targetRotation = Quaternion.Euler(
//                transform.rotation.eulerAngles.x,
//                transform.rotation.eulerAngles.y + targetAngularPower * Time.deltaTime,
//                transform.rotation.eulerAngles.z
//            );


//        currentVelocity = targetVelocity;
//        currentRotation = targetRotation;
//    }

//    private float CalculateDrivingAngle()
//    {


//        Vector3 checkpointPos = currentCheckpoint.transform.position;
//        Vector3 directionVector = (checkpointPos - transform.position).normalized;

//        float angleToTarget = Vector3.SignedAngle(transform.forward, directionVector, Vector3.up);

//        return angleToTarget * turnCruiseSpeed;

//    }


//    private void OnCheckpointSet(DriveCheckpoint checkpoint)
//    {
//        currentCheckpoint = checkpoint;
//    }


//    private void OnCarModeChanged(CARMODE carMode)
//    {
//        if (!IsServer)
//            return;


//        if (carMode == CARMODE.PLAYER_DRIVE)
//            isAutoDrivingEnabled = false;
//        else if (carMode == CARMODE.AUTO_DRIVE)
//        {
//            startingVelocityOnSwitch = carDataReference.rb.linearVelocity;
//            startingRotationOnSwitch = transform.rotation;
//            isAutoDrivingEnabled = true;

//            carDataReference.ToggleKinematicMode(true);
//            carDataReference.ResetCarWheels();

//            StartCoroutine(PollingForCheckpointCoroutine());
//        }

//    }


//    private IEnumerator PollingForCheckpointCoroutine()
//    {
//        float timer = 0f;

//        while (timer < 10f)
//        {
//            timer += Time.deltaTime;
//            if (currentCheckpoint != null)
//            {
//                transitionModeCoroutine = TransitionToAutoDriveCoroutine();
//                StartCoroutine(transitionModeCoroutine);

//                yield break;
//            }
//            yield return null;
//        }
//    }


//    public Vector3 GetCurrentVelocity()
//    {
//        return currentVelocity;
//    }


//    //25
//}









