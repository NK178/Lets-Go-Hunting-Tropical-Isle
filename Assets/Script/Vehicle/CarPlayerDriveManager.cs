
using System.Net.Sockets;
using UnityEngine;



public class CarPlayerDriveManager : MonoBehaviour
{
    public float enginePower = 2000.0f; // Engine power
    public float turnSpeed = 25.0f; // Maximum turn speed
    public float turnSmoothness = 5.0f; // Turn smoothness
    //public Transform[] wheels; // Array of Wheel Collider components
    //public Transform[] wheelMeshes; // Array of wheel meshes
    //public Transform centerOfMass; // Center of Mass point
    //public GameObject steeringWheel;

    //private Rigidbody rb; // Car's Rigidbody component
    private float currentTurnAngle = 0.0f;

    private Vector2 currentMoveInput = Vector2.zero;


    [Header("References")]
    [SerializeField] private CarPartReference carPartReference; 

    [Header("Debug")]
    [SerializeField] private bool debugIsDrivingEnabled;



    private bool isManualDriveEnabled = false; 

    private void OnEnable()
    {
        InputManager.onMove += OnMove;
        CarManager.onCarModeChanged += OnCarModeChanged; 
    }

    private void OnDisable()
    {
        InputManager.onMove -= OnMove;
        CarManager.onCarModeChanged -= OnCarModeChanged;

    }

    void Start()
    {
        //rb = GetComponent<Rigidbody>();
        //rb.centerOfMass = centerOfMass.localPosition; // Set center of mass
    }


    void FixedUpdate()
    {
        //for (int i = 0; i < wheels.Length; i++)
        //{
        //    WheelCollider wheelCollider = wheels[i].GetComponent<WheelCollider>();
        //    Debug.Log("TORQUE: " + wheelCollider.motorTorque);
        //}


        if (!debugIsDrivingEnabled && !isManualDriveEnabled)
            return;

        //if (!isManualDriveEnabled)
        //    return;


        // Calculate turn angle
        float targetTurnAngle = currentMoveInput.x * turnSpeed;
        currentTurnAngle = Mathf.Lerp(currentTurnAngle, targetTurnAngle, Time.deltaTime * turnSmoothness);

        carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(-64, 0, currentTurnAngle * 3);

        for (int i = 0; i < carPartReference.wheelColliders.Length; i++)
        {
            WheelCollider wheelCollider = carPartReference.wheelColliders[i];
            if (i < 2) // First two wheels steer
            {
                wheelCollider.steerAngle = currentTurnAngle;
            }
            else
            {
                wheelCollider.steerAngle = 0f; // Other two wheels remain straight
            }
            // Wheels driving (forward/backward movement)
            wheelCollider.motorTorque = currentMoveInput.y * enginePower;

            // Rotate wheel meshes
            Quaternion wheelRotation;
            Vector3 wheelPosition;
            wheelCollider.GetWorldPose(out wheelPosition, out wheelRotation);
            carPartReference.wheelMeshes[i].position = wheelPosition;
            carPartReference.wheelMeshes[i].rotation = wheelRotation;
        }


    }

    //void FixedUpdate()
    //{
    //    //for (int i = 0; i < wheels.Length; i++)
    //    //{
    //    //    WheelCollider wheelCollider = wheels[i].GetComponent<WheelCollider>();
    //    //    Debug.Log("TORQUE: " + wheelCollider.motorTorque);
    //    //}


    //    if (!debugIsDrivingEnabled && !isManualDriveEnabled)
    //        return;

    //    //if (!isManualDriveEnabled)
    //    //    return;


    //    // Calculate turn angle
    //    float targetTurnAngle = currentMoveInput.x * turnSpeed;
    //    currentTurnAngle = Mathf.Lerp(currentTurnAngle, targetTurnAngle, Time.deltaTime * turnSmoothness);

    //    carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(-64, 0, currentTurnAngle * 3);

    //    // Wheels rotation and steering
    //    for (int i = 0; i < wheels.Length; i++)
    //    {
    //        WheelCollider wheelCollider = wheels[i].GetComponent<WheelCollider>();
    //        if (i < 2) // First two wheels steer
    //        {
    //            wheelCollider.steerAngle = currentTurnAngle;
    //        }
    //        else
    //        {
    //            wheelCollider.steerAngle = 0f; // Other two wheels remain straight
    //        }

    //        // Wheels driving (forward/backward movement)
    //        wheelCollider.motorTorque = currentMoveInput.y * enginePower;

    //        // Rotate wheel meshes
    //        Quaternion wheelRotation;
    //        Vector3 wheelPosition;
    //        wheelCollider.GetWorldPose(out wheelPosition, out wheelRotation);
    //        wheelMeshes[i].position = wheelPosition;
    //        wheelMeshes[i].rotation = wheelRotation;
    //    }
    //}


    private void OnMove(Vector2 moveInput)
    {
        currentMoveInput = moveInput;
    }   

    private void OnCarModeChanged(CARMODE carMode)
    {
        Debug.Log("AREU CALLING");

        if (carMode == CARMODE.PLAYER_DRIVE) {
            Debug.Log("AREU CALLING");
            //rb.linearVelocity = Vector3.zero;
            isManualDriveEnabled = true;
            carPartReference.ResetCarWheels();
            carPartReference.ToggleKinematicMode(false);
        }
        else if (carMode == CARMODE.AUTO_DRIVE)
            isManualDriveEnabled = false;

    }

}
