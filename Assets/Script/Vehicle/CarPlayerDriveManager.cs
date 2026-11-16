
using JetBrains.Annotations;
using System.Collections;
using Unity.Cinemachine;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor.SettingsManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;



public class CarPlayerDriveManager : NetworkBehaviour
{
    public float enginePower = 2000.0f; 
    public float turnSpeed = 25.0f; 
    public float turnSmoothness = 5.0f; 

    private float currentTurnAngle = 0.0f;

    private Vector2 currentMoveInput = Vector2.zero;
    private Vector3 startingVelocityOnSwitch;


    [Header("References")]
    [SerializeField] private CarDataReference carPartReference;
    [SerializeField] private GameObject playerDrivePosition; 
    [SerializeField] private GameObject playerPassengerPosition; 

    [Header("Transition Settings")]
    [SerializeField] private float transitionDuration;

    [Header("Car Settings")]
    [SerializeField] private float forwardStiffness;
    [SerializeField] private bool shouldHostBeDriverFirst;

    [Header("Debug")]
    [SerializeField] private bool debugIsDrivingEnabled;

    private bool isManualDriveEnabled = false;
    //private bool isHostDriving = true;


    private Vector3 preservedVelocity;
    private IEnumerator preserveMomentumCoroutine = null;
    private GameObject playerReference;


    private IEnumerator searchForPlayerCoroutine;


    //Prob gonna have to make this a networked variable 
    //private NetworkVariable<CARMODE> currentCarMode = new NetworkVariable<CARMODE>(CARMODE.PLAYER_DRIVE);
    private NetworkVariable<bool> isHostDriving = new NetworkVariable<bool>(false);
    private CARMODE carModeRef = CARMODE.PLAYER_DRIVE; 

    //// If anyone (clients and server) can read, and the owner client can write:
    //private NetworkVariable<CARMODE> currentCarMode = new NetworkVariable<CARMODE>(
    //    CARMODE.Default, // Your default starting mode
    //    NetworkVariableReadPermission.Everyone,
    //    NetworkVariableWritePermission.Owner

    //);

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

    public override void OnNetworkSpawn()
    {

        base.OnNetworkSpawn();

        //To allow network transform to handle the positioning, gonna disable all clients rbs 

        if (IsServer)
        {
            carPartReference.rb.interpolation = RigidbodyInterpolation.Interpolate;
            isHostDriving.Value = shouldHostBeDriverFirst;
        }
        //let the auto handle it directly??
        //if (!IsServer)
        //{
        //    carPartReference.ToggleKinematicMode(true); 
        //    return;
        //}


        ////Host will always start the drive 
        //isHostDriving = false;

    }

    void Start()
    {

        //playerReference = GameObject.FindGameObjectWithTag("Player");

        searchForPlayerCoroutine = SearchForPlayerCoroutine();
        StartCoroutine(searchForPlayerCoroutine);

        //carPartReference.SetWheelStiffness(forwardStiffness);
    }

    [SerializeField] private float steerRate = 90f; 
    [SerializeField] private float maxSpeedForSteering = 25f;
    //[SerializeField] private AnimationCurve steerAngleBySpeed; // optional


    /// <summary>
    /// 12/10 WORK ON BETTER TRANSITION BETWEEN MOVING STATES, PRESERVING MOMENTUM, PROB HAVE TO DO IT THROUGH THE 
    /// </summary>
    void FixedUpdate()
    {

        //Debug.Log("ISOWNER: " + IsOwner + " MODE: " + currentCarMode.Value.ToString());
        if (!IsOwner || carModeRef != CARMODE.PLAYER_DRIVE)
            return; 

        //float targetTurnAngle = currentMoveInput.x * turnSpeed;


        //carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(0, 0, -currentTurnAngle * 3);

        ////float speed = carPartReference.rb.linearVelocity.magnitude;
        ////float speedFactor = Mathf.Lerp(1f, 0.3f, speed / turnSpeed); // maxSteerSpeed ~ 20
        ////targetTurnAngle = currentMoveInput.x * turnSpeed * speedFactor;

        //float forwardSpeed = Vector3.Dot(carPartReference.rb.linearVelocity, transform.forward);

        //Debug.Log("SPEED: " + forwardSpeed);

        //float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) /  30f);

        //float currentMaxSteer = Mathf.Lerp(35, 5, speedFactor);
        //float targetSteerAngle = currentMoveInput.x * currentMaxSteer;
        //currentTurnAngle = Mathf.Lerp(currentTurnAngle, targetSteerAngle, Time.deltaTime * turnSmoothness);


        //Debug.Log("AREW U CALLING");

        carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(0, 0, -currentTurnAngle * 3);

        ////float speed = carPartReference.rb.linearVelocity.magnitude;
        ////float speedFactor = Mathf.Lerp(1f, 0.3f, speed / turnSpeed); // maxSteerSpeed ~ 20
        ////targetTurnAngle = currentMoveInput.x * turnSpeed * speedFactor;

        //float forwardSpeed = Vector3.Dot(carPartReference.rb.linearVelocity, transform.forward);

        //Debug.Log("SPEED: " + forwardSpeed);

        //float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 30f);

        //float currentMaxSteer = Mathf.Lerp(35, 5, speedFactor);
        //float targetSteerAngle = currentMoveInput.x * currentMaxSteer;
        //currentTurnAngle = Mathf.Lerp(currentTurnAngle, targetSteerAngle, Time.deltaTime * turnSmoothness);




        //// 1. Calculate forward speed and speed factor (0 = stopped, 1 = max speed at 30 units)
        //float forwardSpeed = Vector3.Dot(carPartReference.rb.linearVelocity, transform.forward);
        //float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 30f);

        //// 2. Scale BOTH the maximum angle AND the steering responsiveness dynamically
        //// At low speed: High angle (35°) & fast response (turnSmoothness = 15)
        //// At high speed: Low angle (5°) & slow/heavy response (turnSmoothness = 4)
        //float currentMaxSteer = Mathf.Lerp(35f, 5f, speedFactor);
        //float dynamicSmoothness = Mathf.Lerp(15f, 4f, speedFactor);

        //float targetSteerAngle = currentMoveInput.x * currentMaxSteer;

        //// Apply dynamic smoothing based on current speed
        //currentTurnAngle = Mathf.Lerp(currentTurnAngle, targetSteerAngle, Time.deltaTime * dynamicSmoothness);

        //// 3. Apply to visual steering wheel
        //if (carPartReference.steeringWheel != null)
        //{
        //    carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(0, 0, -currentTurnAngle * 3f);
        //}

        // 14/11 make this serialized sometime
        float maxSteerAngle = 35f;
        float minSteerAngle = 8f; 

        float forwardSpeed = Vector3.Dot(carPartReference.rb.linearVelocity, carPartReference.rb.transform.forward);
        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / maxSpeedForSteering);

        float currentMaxSteer = Mathf.Lerp(maxSteerAngle, minSteerAngle, speedFactor);
        float targetSteerAngle = currentMoveInput.x * currentMaxSteer;

        currentTurnAngle = Mathf.MoveTowards(currentTurnAngle, targetSteerAngle, steerRate * Time.fixedDeltaTime);

        Debug.Log("CURRENT MOVE INPUT X " + currentMoveInput.x +  " Y: " + currentMoveInput.y);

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

            wheelCollider.motorTorque = currentMoveInput.y * enginePower;

            // Wheels driving (forward/backward movement)

            ////skip if preserveMomentum is still active 
            //if (preserveMomentumCoroutine == null)
            //{
            //    wheelCollider.motorTorque = currentMoveInput.y * enginePower;
            //}



            //if (Mathf.Abs(currentMoveInput.y) > 0.01f)
            //{
            //    wheelCollider.motorTorque = currentMoveInput.y * enginePower;
            //    wheelCollider.brakeTorque = 0f; 
            //}
            //else
            //{
            //    wheelCollider.motorTorque = 0f;
            //    //wheelCollider.brakeTorque = 0.01f; 
            //}

            Quaternion wheelRotation;
            Vector3 wheelPosition;
            wheelCollider.GetWorldPose(out wheelPosition, out wheelRotation);
            carPartReference.wheelMeshes[i].position = wheelPosition;
            carPartReference.wheelMeshes[i].rotation = wheelRotation;
        }


        //if (preserveMomentumCoroutine != null)
        //{
        //    Quaternion wheelRotation;
        //    carPartReference.wheelColliders[0].GetWorldPose(out _, out wheelRotation);
        //    Vector3 steerDirection = (wheelRotation * Vector3.forward).normalized;

        //    float verticalVelocity = carPartReference.rb.linearVelocity.y;

        //    Vector3 forcedVelocity = steerDirection * preservedVelocity.magnitude;
        //    forcedVelocity.y = verticalVelocity; // Preserve gravity

        //    // Apply it to the Rigidbody
        //    carPartReference.rb.linearVelocity = forcedVelocity;

        //    // Optional debug to check if it's steering correctly
        //    // Debug.DrawRay(transform.position, steerDirection * 3f, Color.red);
        //}


        //if (preserveMomentumCoroutine != null)
        //{
        //    //Quaternion wheelRotation = Quaternion.identity;
        //    //carPartReference.wheelColliders[0].GetWorldPose(out _, out wheelRotation);

        //    carPartReference.rb.linearVelocity = preservedVelocity;   

        //    //    Vector3 rotationVector = wheelRotation.eulerAngles;
        //    //    carPartReference.rb.linearVelocity = rotationVector * preservedVelocity.magnitude; 
        //    //}

        //}

        /////TO CHANGE THIS METHOD TO MOTOR TORQUE 
        //if (preserveMomentumCoroutine != null)
        //{
        //    carPartReference.rb.linearVelocity = preservedVelocity;
        //}


    }


    //private IEnumerator PreserveVehicleMomentumAfterSwitch()
    //{

    //    Vector3 initialVelocity = carPartReference.rb.linearVelocity;
    //    float transitionTimer = 0f;
    //    float time = 0f;

    //    if (Mathf.Abs(preservedVelocity.sqrMagnitude - initialVelocity.sqrMagnitude) < 0.2f)
    //        time = 1f;
    //    while (time < 1f)
    //    {

    //        preservedVelocity = Vector3.Lerp(initialVelocity, Vector3.zero, time);
    //        transitionTimer += Time.deltaTime;
    //        time = transitionTimer / transitionDuration;


    //        //carPartReference.rb.linearVelocity = currentVelocity; 
    //        yield return null; 
    //    }


    //    preserveMomentumCoroutine = null;
        
    //}

    private void OnMove(Vector2 moveInput)
    {
        currentMoveInput = moveInput;
    }   

    private void OnCarModeChanged(CARMODE carMode)
    {
        //if (IsServer)

        //    //currentCarMode.Value = carMode;
        carModeRef = carMode;

        if (carMode == CARMODE.PLAYER_DRIVE)
        {
            if (!IsServer)
                return;


            ////TEMP NEEDA NOW HANDLE KINEMATIC BASED ON WHO IS DRIVER AND WHO IS NOT 
            //carPartReference.ToggleKinematicMode(false);
            //carPartReference.ResetCarWheels();
            //carPartReference.rb.linearVelocity = startingVelocityOnSwitch;
            //isManualDriveEnabled = true;

            //Figure out who to set driving and swap ownership 
            Vector3 vel = carPartReference.cachedVelocity;

            if (isHostDriving.Value)
            {
                //remove client, server automatically becomes the owner
                if (!IsOwnedByServer)
                    NetworkObject.RemoveOwnership();
                else 
                    OnGainedOwnership();
                startingVelocityOnSwitch = vel;
                //else OnGainedOwnership();
            }
            else
            {
                ulong clientId = GetClientDriverId();
                startingVelocityOnSwitch = vel;
                NetworkObject.ChangeOwnership(clientId);

            }
        }
        else if (carMode == CARMODE.AUTO_DRIVE)
        {
            isManualDriveEnabled = false;
            if (IsServer)
            {
                //isHostDriving = !isHostDriving;

                bool value = isHostDriving.Value;
                isHostDriving.Value = !value; 

                //return back to server 
                if (!IsOwnedByServer)
                    NetworkObject.RemoveOwnership();
            }

        }
    }

    private ulong GetClientDriverId()
    {
        foreach (ulong id in NetworkManager.ConnectedClientsIds)
            if (id != NetworkManager.ServerClientId) return id;
        return NetworkManager.ServerClientId;
    }


    //if client gains ownership will auto call 
    public override void OnGainedOwnership()
    {
        base.OnGainedOwnership();
        if (!IsOwner) return;

        if (carModeRef == CARMODE.PLAYER_DRIVE)
        {

            //TEMP NEEDA NOW HANDLE KINEMATIC BASED ON WHO IS DRIVER AND WHO IS NOT 
            carPartReference.ToggleKinematicMode(false);
            carPartReference.ResetCarWheels();
            carPartReference.rb.linearVelocity = startingVelocityOnSwitch;
            isManualDriveEnabled = true;

            AssignPlayerSeats();
        }
    }

    public override void OnLostOwnership()
    {
        base.OnLostOwnership();

    }

    private void AssignPlayerSeats()
    {
        bool isHostTheDriver = isHostDriving.Value;

        //Needa fiugre out ???
        bool isDriver = false; 
        if (IsServer)
            isDriver = isHostDriving.Value;
        else
            isDriver = !isHostDriving.Value;


        ParentPlayersToCarRpc(isDriver);
        //Transform position = playerDrivePosition.transform;
        //if (isDriver)
        //    position = playerDrivePosition.transform;
        //else
        //    position = playerPassengerPosition.transform;

        //TeleportPlayerToSeat(playerReference, position);

        ////Handle self 
        ////ParentPlayerToCar(playerReference);
        //Transform position = playerDrivePosition.transform;
        //if (isDriver)
        //    position = playerDrivePosition.transform;
        //else
        //    position = playerPassengerPosition.transform;

        //TeleportPlayerToSeat(playerReference, position);

        ////AssignPlayerSeatRpc(!isDriver, IsServer); 

    }

    //Apparenlty only server can do this 
    [Rpc(SendTo.Server)]
    private void ParentPlayersToCarRpc(bool isDriver)
    {
        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClientsList)
        {
            NetworkObject networkObject = client.PlayerObject;
            networkObject.TrySetParent(transform);
        }
        AssignOwnerPlayerToSeatRpc(isDriver);
        AssignNonOwnerPlayerToSeatRpc(!isDriver);
        //After set parent, need to tell the non owner to teleport himself
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AssignNonOwnerPlayerToSeatRpc(bool isDriver)
    {
        if (IsOwner)
            return;
        Debug.Log("AREU SERVER: " + IsServer);
        Transform position = playerDrivePosition.transform;
        if (isDriver)
            position = playerDrivePosition.transform;
        else
            position = playerPassengerPosition.transform;

        TeleportPlayerToSeat(playerReference, position);
    }


    [Rpc(SendTo.ClientsAndHost)]
    private void AssignOwnerPlayerToSeatRpc(bool isDriver)
    {
        if (!IsOwner)
            return;
        Transform position = playerDrivePosition.transform;
        if (isDriver)
            position = playerDrivePosition.transform;
        else
            position = playerPassengerPosition.transform;

        TeleportPlayerToSeat(playerReference, position);
    }


    //[Rpc(SendTo.ClientsAndHost)]
    //private void AssignPlayerSeatRpc(bool isDriver, bool sentFromServer)
    //{
    //    if (IsOwner)
    //        return;
    //    Debug.Log("NON OWNER TRYNA PARENT");
    //    NonOwnerRequestParentCarRpc(playerReference, isDriver);
    //    Transform position = playerDrivePosition.transform;

    //    //if (isDriver)
    //    //    position = playerDrivePosition.transform;
    //    //else
    //    //    position = playerPassengerPosition.transform;
    //    //TeleportPlayerToSeat(playerReference, position);

    //}

    ////Owner action
    //[Rpc(SendTo.ClientsAndHost)]
    //private void NonOwnerRequestParentCarRpc(NetworkObjectReference playerRef, bool isDriver)
    //{
    //    if (!IsOwner)
    //        return;
    //    Debug.Log("ISERVEROWNED: " + IsServer);
    //    //ParentPlayerToCar(playerRef);
    //    AssignNonOwnerPlayerToSeatRpc(playerRef, isDriver);
    //}

    //[Rpc(SendTo.ClientsAndHost)]
    //private void AssignNonOwnerPlayerToSeatRpc(NetworkObjectReference playerRef, bool isDriver)
    //{
    //    if (IsOwner)
    //        return;
    //    Debug.Log("AREU SERVER: " + IsServer);
    //    Transform position = playerDrivePosition.transform;
    //    if (isDriver)
    //        position = playerDrivePosition.transform;
    //    else
    //        position = playerPassengerPosition.transform;

    //    TeleportPlayerToSeat(playerRef, position);
    //}

    private void ParentPlayerToCar(NetworkObjectReference playerRef)
    {
        if (playerRef.TryGet(out NetworkObject networkObject))
        {
            Debug.Log("SON");
            networkObject.TrySetParent(transform);
        }
    }


    //[Rpc(SendTo.ClientsAndHost)]
    //private void ClientCallForOwnershipChangeRpc() 
    //{
    //    if (IsServer)
    //        return;

    //    ChangeOwnershipToClientRpc(); 

    //}

    //[Rpc(SendTo.Server)]
    //private void ChangeOwnershipToClientRpc(RpcParams rpcParams = default)
    //{
    //    ulong senderId = rpcParams.Receive.SenderClientId;
    //    NetworkObject.ChangeOwnership(senderId);
    //}

    //private void HandleOwnershipTransfer(bool isHostDriving)
    //{

    //}


    //private void OnCarModeChanged(CARMODE carMode)
    //{
    //    if (carMode == CARMODE.PLAYER_DRIVE)
    //    {
    //        if (IsServer)
    //        {
    //            //Figure out who to set driving

    //            HandleHostSeat(isHostDriving);
    //            HandleClientSeatRpc(!isHostDriving);

    //            startingVelocityOnSwitch = carPartReference.cachedVelocity;
    //            isManualDriveEnabled = true;
    //            carPartReference.ToggleKinematicMode(false);
    //            carPartReference.ResetCarWheels();
    //            carPartReference.rb.linearVelocity = startingVelocityOnSwitch;

    //            //Swap ownership 

    //        }
    //    }
    //    else if (carMode == CARMODE.AUTO_DRIVE)
    //    {
    //        isManualDriveEnabled = false;
    //        if (IsServer)
    //        {
    //            isHostDriving = !isHostDriving; 
    //        }

    //    }

    //}




    private IEnumerator SearchForPlayerCoroutine()
    {

        bool isPlayerFound = false; 

        while (!isPlayerFound)
        {
            if (playerReference == null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                if (NetworkManager.Singleton.LocalClient != null && NetworkManager.Singleton.LocalClient.PlayerObject != null)
                {
                    playerReference = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
                    Debug.Log("Found local player: " + playerReference.name);
                    isPlayerFound = true; 
                }
            }
            yield return null; 
        }
    }



    private void HandleHostSeat(bool isDriver)
    {
        if (playerReference.TryGetComponent<NetworkObject>(out var netObject))
        {
            if (netObject.transform.parent != transform)
                netObject.TrySetParent(transform);
        }

        Transform position = playerDrivePosition.transform;

        if (isDriver)
            position = playerDrivePosition.transform;
        else
            position = playerPassengerPosition.transform;


        TeleportPlayerToSeat(playerReference, position);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void HandleClientSeatRpc(bool isDriver)
    {
        if (IsServer)
            return;

        //ParentClientToVehicleRpc(playerReference, isDriver);
    }
      
    

    //[Rpc(SendTo.Server)]
    //private void ParentClientToVehicleRpc(NetworkObjectReference playerRef, bool isDriver)
    //{
    //    if (playerRef.TryGet(out NetworkObject networkObject))
    //    {
    //        networkObject.TrySetParent(transform);
    //        AssignClientSeatRpc(playerRef, isDriver);
    //    }
    //}

    [Rpc(SendTo.ClientsAndHost)]
    private void AssignClientSeatRpc(NetworkObjectReference playerRef, bool isDriver)
    {
        if (IsServer)
            return;

        if (playerRef.TryGet(out NetworkObject networkObject))
        {
            Transform position = playerDrivePosition.transform;

            if (isDriver)
                position = playerDrivePosition.transform;
            else
                position = playerPassengerPosition.transform;
            TeleportPlayerToSeat(networkObject.gameObject, position);
        }
    }


    private void TeleportPlayerToSeat(GameObject player, Transform seat)
    {
        if (player.TryGetComponent<NetworkTransform>(out var netTransform))
        {
            netTransform.Teleport(seat.localPosition, seat.localRotation, player.transform.localScale);
        }
    }
}
