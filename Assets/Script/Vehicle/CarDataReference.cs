using System;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

/// <summary>
/// 
/// 
/// Gonna turn this into a helper class ig, for stuff including switching 
/// </summary>
/// 

//To send car data over during swap 
public struct CarSnapshot : INetworkSerializable
{
    public Vector3 pos, vel, angVel;
    public Quaternion rot;
    public void NetworkSerialize<T>(BufferSerializer<T> s) where T : IReaderWriter
    {
        s.SerializeValue(ref pos); s.SerializeValue(ref rot);
        s.SerializeValue(ref vel); s.SerializeValue(ref angVel);
    }
}


public class CarDataReference : NetworkBehaviour
{

    [Header("Car Components")]
    [SerializeField] private NetworkRigidbody networkRb;
    public Rigidbody rb;
    public GameObject steeringWheel;
    [SerializeField] private Transform centerOfMass;
    [SerializeField] private Transform[] wheels;
    public Transform[] wheelMeshes;
    public WheelCollider[] wheelColliders;
    public Vector3 cachedVelocity;

    //Swaping ownership stuff 
    private NetworkVariable<CarSnapshot> handoffSnapshot = new();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.centerOfMass = centerOfMass.localPosition;


        wheelColliders = new WheelCollider[wheels.Length];

        for (int i = 0; i < wheelColliders.Length; i++)
        {
            wheelColliders[i] = wheels[i].GetComponent<WheelCollider>();
        }
    }


    // Update is called once per frame
    void Update()
    {

    }

    public void ChangeOwner(ulong clientId)
    {
        if (OwnerClientId == clientId)
            return;

        if (!IsOwner)
        {
            if (IsServer)
                RequestHandOffRpc(clientId, RpcTarget.Single(OwnerClientId, RpcTargetUse.Temp));
            return;
        }


        //if (IsServer)
        //{
        //    RequestHandOffRpc(clientId, RpcTarget.Single(OwnerClientId, RpcTargetUse.Temp));
        //    return;

        //}

        CarSnapshot snapShot = new CarSnapshot
        {
            pos = rb.position,
            rot = rb.rotation,
            vel = rb.linearVelocity,
            angVel = rb.angularVelocity
        };

        //WHEN HAND OFF SWITCH TO KINEMATIC 
        ToggleKinematicMode(true);
        ResetCarWheels();

        if (IsServer)
            ApplyHandOff(snapShot, clientId);
        else 
            HandOffServerRpc(snapShot, clientId);

        //handoffSnapshot.Value = snapShot; 
        //NetworkObject.ChangeOwnership(clientId);
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void RequestHandOffRpc(ulong newOwnerId, RpcParams rpcParams = default)
    {
        ChangeOwner(newOwnerId); 
    }


    [Rpc(SendTo.Server)]
    private void HandOffServerRpc(CarSnapshot snap, ulong newOwnerId)
    {
        Debug.Log("WOI CAN U CALL");
        ApplyHandOff(snap, newOwnerId);
    }

    private void ApplyHandOff(CarSnapshot snap, ulong newOwnerId)
    {
        //write before change over 
        handoffSnapshot.Value = snap;             

        //if server apply direclty 
        if (newOwnerId == OwnerClientId)
        {
            onCarSnapshotApplied?.Invoke(snap);

        }
        else
        {
            NetworkObject.ChangeOwnership(newOwnerId);
        }   
    }

    //since owner already, so just apply to self 
    public void ApplySnapshotFromSelf()
    {
        CarSnapshot snapShot = new CarSnapshot
        {
            pos = rb.position,
            rot = rb.rotation,
            vel = rb.linearVelocity,
            angVel = rb.angularVelocity
        };

        //Debug.Log("VEL: " + rb.linearVelocity + " SON: " + snapShot.vel + " ISSERVER: " + IsServer);
        handoffSnapshot.Value = snapShot;
        onCarSnapshotApplied?.Invoke(snapShot);
    }
    public event Action<CarSnapshot> onCarSnapshotApplied; 

    //private void ApplySnapshot(CarSnapshot s)
    //{
    //    onCarSnapshotApplied?.Invoke(s);    
    //    //rb.position = s.pos;
    //    //rb.rotation = s.rot;
    //    //ToggleKinematicMode(false);   // or leave kinematic if the new mode is auto-drive
    //    //rb.linearVelocity = s.vel;
    //    //rb.angularVelocity = s.angVel;
    //}


    //if client gains ownership will auto call 
    public override void OnGainedOwnership()
    {
        base.OnGainedOwnership();
        onCarSnapshotApplied?.Invoke(handoffSnapshot.Value); 
    }

    public override void OnLostOwnership()
    {
        base.OnLostOwnership();
    }


    //[Rpc(SendTo.ClientsAndHost)]
    //private void SendSnapshotToNewOwner(CarSnapshot newSnapShot)
    //{
    //    if (!IsOwner)
    //        return;

    //    pendingSnapshot = newSnapShot;
    //}


    //For auto drive 
    public void ToggleKinematicMode(bool isKinematic)
    {
        networkRb.SetIsKinematic(isKinematic);

        if (!rb.isKinematic)
            rb.linearVelocity = Vector3.zero;

        //rb.isKinematic = isKinematic;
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





//using System;
//using UnityEngine;




//public class CarDataReference : MonoBehaviour
//{


//    [Header("References")]
//    public Rigidbody rb;
//    public GameObject steeringWheel;
//    [SerializeField] private Transform centerOfMass;
//    [SerializeField] private Transform[] wheels;
//    public Transform[] wheelMeshes;

//    public WheelCollider[] wheelColliders;


//    public Vector3 cachedVelocity; 

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        rb.centerOfMass = centerOfMass.localPosition;


//        wheelColliders = new WheelCollider[wheels.Length];

//        for(int i = 0; i <  wheelColliders.Length; i++)
//        {
//            wheelColliders[i] = wheels[i].GetComponent<WheelCollider>();    
//        }
//    }


//    // Update is called once per frame
//    void Update()
//    {

//    }


//    //For auto drive 
//    public void ToggleKinematicMode(bool isKinematic)
//    {
//        rb.linearVelocity = Vector3.zero; 
//        rb.isKinematic = isKinematic;
//        for (int i = 0; i < wheelColliders.Length; i++)
//        {
//            wheelColliders[i].enabled = !isKinematic;
//        }
//    }


//    public void ResetCarWheels()
//    {

//        for (int i = 0; i < wheelColliders.Length; i++)
//        {
//            WheelCollider wheelCollider = wheelColliders[i];
//            wheelCollider.steerAngle = 0f;
//            wheelCollider.motorTorque = 0f;

//            wheelMeshes[i].localPosition = Vector3.zero;
//            wheelMeshes[i].localRotation = Quaternion.identity;
//        }

//    }

//    public void SetWheelStiffness(float stiffness)
//    {
//        for (int i = 0; i < wheelColliders.Length; i++)
//        {
//            WheelCollider wheelCollider = wheelColliders[i].GetComponent<WheelCollider>();
//            WheelFrictionCurve forwardFriction = wheelCollider.forwardFriction;
//            forwardFriction.stiffness = stiffness;
//            wheelCollider.forwardFriction = forwardFriction;
//        }
//    }

//    //public void ResetCarWheels()
//    //{

//    //    for (int i = 0; i < wheelColliders.Length; i++)
//    //    {
//    //        WheelCollider wheelCollider = wheelColliders[i];
//    //        wheelCollider.steerAngle = 0f;
//    //        wheelCollider.motorTorque = 0f;

//    //        Quaternion wheelRotation;
//    //        Vector3 wheelPosition;
//    //        wheelCollider.GetWorldPose(out wheelPosition, out wheelRotation);
//    //        wheelMeshes[i].position = wheelPosition;
//    //        wheelMeshes[i].rotation = wheelRotation;
//    //    }

//    //}



//}
