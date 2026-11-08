using System;
using UnityEngine;

public class CarDataReference : MonoBehaviour
{


    [Header("References")]
    public Rigidbody rb;
    public GameObject steeringWheel;
    [SerializeField] private Transform centerOfMass;
    [SerializeField] private Transform[] wheels;
    public Transform[] wheelMeshes;

    public WheelCollider[] wheelColliders;


    public Vector3 cachedVelocity; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.centerOfMass = centerOfMass.localPosition;


        wheelColliders = new WheelCollider[wheels.Length];

        for(int i = 0; i <  wheelColliders.Length; i++)
        {
            wheelColliders[i] = wheels[i].GetComponent<WheelCollider>();    
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }


    //For auto drive 
    public void ToggleKinematicMode(bool isKinematic)
    {
        rb.linearVelocity = Vector3.zero; 
        rb.isKinematic = isKinematic;
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            wheelColliders[i].enabled = !isKinematic;
        }
    }


    public void ResetCarWheels()
    {

        for (int i = 0; i < wheelColliders.Length; i++)
        {
            WheelCollider wheelCollider = wheelColliders[i];
            wheelCollider.steerAngle = 0f;
            wheelCollider.motorTorque = 0f;

            wheelMeshes[i].localPosition = Vector3.zero;
            wheelMeshes[i].localRotation = Quaternion.identity;
        }

    }

    public void SetWheelStiffness(float stiffness)
    {
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            WheelCollider wheelCollider = wheelColliders[i].GetComponent<WheelCollider>();
            WheelFrictionCurve forwardFriction = wheelCollider.forwardFriction;
            forwardFriction.stiffness = stiffness;
            wheelCollider.forwardFriction = forwardFriction;
        }
    }

    //public void ResetCarWheels()
    //{

    //    for (int i = 0; i < wheelColliders.Length; i++)
    //    {
    //        WheelCollider wheelCollider = wheelColliders[i];
    //        wheelCollider.steerAngle = 0f;
    //        wheelCollider.motorTorque = 0f;

    //        Quaternion wheelRotation;
    //        Vector3 wheelPosition;
    //        wheelCollider.GetWorldPose(out wheelPosition, out wheelRotation);
    //        wheelMeshes[i].position = wheelPosition;
    //        wheelMeshes[i].rotation = wheelRotation;
    //    }

    //}



}
