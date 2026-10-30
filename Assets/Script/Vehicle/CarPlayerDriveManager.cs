
using System.Collections;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;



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

    [Header("Debug")]
    [SerializeField] private bool debugIsDrivingEnabled;

    private bool isManualDriveEnabled = false;


    private Vector3 preservedVelocity;
    private IEnumerator preserveMomentumCoroutine = null;

    private GameObject playerReference;


    private IEnumerator searchForPlayerCoroutine; 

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
        if (!IsServer)
        {
            carPartReference.ToggleKinematicMode(true); 
            return;
        }
        //StartCoroutine(WaitForPlayersCoroutine());
    }

    void Start()
    {

        //playerReference = GameObject.FindGameObjectWithTag("Player");

        searchForPlayerCoroutine = SearchForPlayerCoroutine();
        StartCoroutine(searchForPlayerCoroutine); 
    }



    /// <summary>
    /// 12/10 WORK ON BETTER TRANSITION BETWEEN MOVING STATES, PRESERVING MOMENTUM, PROB HAVE TO DO IT THROUGH THE 
    /// </summary>
    void FixedUpdate()
    {

        if (!IsServer)
            return; 

        if (!debugIsDrivingEnabled && !isManualDriveEnabled)
            return;

        float targetTurnAngle = currentMoveInput.x * turnSpeed;
        currentTurnAngle = Mathf.Lerp(currentTurnAngle, targetTurnAngle, Time.deltaTime * turnSmoothness);
        carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(0, 0, -currentTurnAngle * 3);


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

            //skip if preserveMomentum is still active 
            if (preserveMomentumCoroutine == null)
            {
                wheelCollider.motorTorque = currentMoveInput.y * enginePower;
            }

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

        ///TO CHANGE THIS METHOD TO MOTOR TORQUE 
        if (preserveMomentumCoroutine != null)
        {
            carPartReference.rb.linearVelocity = preservedVelocity;
        }


    }


    private IEnumerator PreserveVehicleMomentumAfterSwitch()
    {

        Vector3 initialVelocity = carPartReference.rb.linearVelocity;
        float transitionTimer = 0f;
        float time = 0f;

        if (Mathf.Abs(preservedVelocity.sqrMagnitude - initialVelocity.sqrMagnitude) < 0.2f)
            time = 1f;
        while (time < 1f)
        {

            preservedVelocity = Vector3.Lerp(initialVelocity, Vector3.zero, time);
            transitionTimer += Time.deltaTime;
            time = transitionTimer / transitionDuration;


            //carPartReference.rb.linearVelocity = currentVelocity; 
            yield return null; 
        }


        preserveMomentumCoroutine = null;
        
    }

    private void OnMove(Vector2 moveInput)
    {
        currentMoveInput = moveInput;
    }


    private void OnCarModeChanged(CARMODE carMode)
    {

        if (carMode == CARMODE.PLAYER_DRIVE)
        {
            //NEED TO PARENT HERE AS WELL
            if (IsServer)
            {

                Debug.Log("DRIVEBOI");

                if (playerReference.TryGetComponent<NetworkObject>(out var netObject))
                {
                    if (netObject.transform.parent != transform)
                        netObject.TrySetParent(transform);  
                }

                TeleportPlayerToSeat(playerReference, playerDrivePosition.transform);

                startingVelocityOnSwitch = carPartReference.cachedVelocity;

                isManualDriveEnabled = true;
                carPartReference.ToggleKinematicMode(false);
                carPartReference.ResetCarWheels();

                carPartReference.rb.linearVelocity = startingVelocityOnSwitch;
                preserveMomentumCoroutine = PreserveVehicleMomentumAfterSwitch();
                StartCoroutine(preserveMomentumCoroutine);



                //Debug.Log("DRIVEBOI");  
                //TeleportPlayerToSeat(playerReference, playerDrivePosition.transform);
                //if (playerReference.TryGetComponent<NetworkObject>(out var netObject))
                //    netObject.TrySetParent(transform);

                //startingVelocityOnSwitch = carPartReference.cachedVelocity;

                //isManualDriveEnabled = true;
                //carPartReference.ToggleKinematicMode(false);
                //carPartReference.ResetCarWheels();

                //carPartReference.rb.linearVelocity = startingVelocityOnSwitch;
                //preserveMomentumCoroutine = PreserveVehicleMomentumAfterSwitch();
                //StartCoroutine(preserveMomentumCoroutine);

            }
            else
            {
                //Since Network Transform is now owner based so ye can just do this 
                ParentClientToVehicleRpc(playerReference);
                //TeleportPlayerToSeat(playerReference, playerPassengerPosition.transform);

                //AssignPassengerRpc();
                //SetPassengerLocationRpc();
            }


            ////NEED TO PARENT HERE AS WELL
            //if (IsServer)
            //{
            //    TeleportPlayerToSeat(playerReference, playerDrivePosition.transform);
            //}
            //else
            //{
            //    //Since Network Transform is now owner based so ye can just do this 
            //    TeleportPlayerToSeat(playerReference, playerPassengerPosition.transform);

            //    //AssignPassengerRpc();
            //    //SetPassengerLocationRpc();
            //}
            //playerReference.transform.parent = transform;
            //playerReference.transform.position = playerDrivePosition.transform.position;

        }
        else if (carMode == CARMODE.AUTO_DRIVE)
        {
            isManualDriveEnabled = false;

        }

    }



    //private void OnCarModeChanged(CARMODE carMode)
    //{


    //    if (carMode == CARMODE.PLAYER_DRIVE) {

    //        startingVelocityOnSwitch = carPartReference.cachedVelocity;

    //        isManualDriveEnabled = true;
    //        carPartReference.ResetCarWheels();
    //        carPartReference.ToggleKinematicMode(false);

    //        carPartReference.rb.linearVelocity = startingVelocityOnSwitch;
    //        preserveMomentumCoroutine = PreserveVehicleMomentumAfterSwitch();
    //        StartCoroutine(preserveMomentumCoroutine);


    //        //NEED TO PARENT HERE AS WELL
    //        if (IsServer)
    //        {
    //            TeleportPlayerToSeat(playerReference, playerDrivePosition.transform);
    //            if (playerReference.TryGetComponent<NetworkObject>(out var netObject))
    //                netObject.TrySetParent(transform);
    //        }
    //        else
    //        {
    //            //Since Network Transform is now owner based so ye can just do this 
    //            ParentClientToVehicleRpc(playerReference);
    //            //TeleportPlayerToSeat(playerReference, playerPassengerPosition.transform);

    //            //AssignPassengerRpc();
    //            //SetPassengerLocationRpc();
    //        }


    //        ////NEED TO PARENT HERE AS WELL
    //        //if (IsServer)
    //        //{
    //        //    TeleportPlayerToSeat(playerReference, playerDrivePosition.transform);
    //        //}
    //        //else
    //        //{
    //        //    //Since Network Transform is now owner based so ye can just do this 
    //        //    TeleportPlayerToSeat(playerReference, playerPassengerPosition.transform);

    //        //    //AssignPassengerRpc();
    //        //    //SetPassengerLocationRpc();
    //        //}
    //        //playerReference.transform.parent = transform;
    //        //playerReference.transform.position = playerDrivePosition.transform.position;

    //    }
    //    else if (carMode == CARMODE.AUTO_DRIVE)
    //        isManualDriveEnabled = false;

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

    //private void TeleportPlayerToSeat(GameObject player, Transform seat)
    //{
    //    if (player.TryGetComponent<NetworkTransform>(out var netTransform))
    //    {
    //        netTransform.Teleport(seat.position, seat.rotation, player.transform.localScale);
    //    }
    //}

    private void TeleportPlayerToSeat(GameObject player, Transform seat)
    {
        if (player.TryGetComponent<NetworkTransform>(out var netTransform))
        {
            netTransform.Teleport(seat.localPosition, seat.localRotation, player.transform.localScale);
        }
    }

    [Rpc(SendTo.Server)]
    private void ParentClientToVehicleRpc(NetworkObjectReference playerRef)
    {
        if (playerRef.TryGet(out NetworkObject networkObject))
        {
            networkObject.TrySetParent(transform);
            AssignClientSeatRpc(playerRef); 
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AssignClientSeatRpc(NetworkObjectReference playerRef)
    {
        if (IsServer)
            return; 

        if (playerRef.TryGet(out NetworkObject networkObject))
        {
            TeleportPlayerToSeat(networkObject.gameObject, playerPassengerPosition.transform);
        }
    }

    //[Rpc(SendTo.Server)]
    //private void AssignPassengerRpc(RpcParams rpcParams = default)
    //{
    //    ulong clientId = rpcParams.Receive.SenderClientId;
    //    if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client))
    //    {
    //        GameObject passengerPlayer = client.PlayerObject.gameObject;

    //        Debug.Log($"Assigning Client {clientId} ({passengerPlayer.name}) to Passenger Seat");
    //        TeleportPlayerToSeat(passengerPlayer, playerPassengerPosition.transform);
    //    }
    //    else
    //    {
    //        Debug.LogError($"Could not find connected client for ID: {clientId}");
    //    }
    //}



    //private void TeleportPlayerToSeat(GameObject player, Transform seat)
    //{
    //    if (player.TryGetComponent<NetworkTransform>(out var netTransform))
    //    {
    //        netTransform.Teleport(seat.position, seat.rotation, player.transform.localScale);
    //    }

    //    if (player.TryGetComponent<NetworkObject>(out var netObject))
    //    {
    //        netObject.TrySetParent(transform);
    //    }
    //}




    //private void AssignDriver()
    //{
    //    TeleportPlayerToSeat(playerReference, playerDrivePosition.transform);
    //}


    //Use RPC parmas to identify the guy 

    //[Rpc(SendTo.Server)]
    //private void AssignPassengerRpc(RpcParams rpcParams = default)
    //{
    //    ulong clientId = rpcParams.Receive.SenderClientId;
    //    if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client))
    //    {
    //        GameObject passengerPlayer = client.PlayerObject.gameObject;

    //        Debug.Log($"Assigning Client {clientId} ({passengerPlayer.name}) to Passenger Seat");
    //        TeleportPlayerToSeat(passengerPlayer, playerPassengerPosition.transform);
    //    }
    //    else
    //    {
    //        Debug.LogError($"Could not find connected client for ID: {clientId}");
    //    }
    //}


    //[Rpc(SendTo.Server)]
    //private void AssignPassengerRpc()
    //{
    //    Debug.Log("ASSIGN PASSENGER SEAT");
    //    TeleportPlayerToSeat(playerReference, playerPassengerPosition.transform);
    //}

    ////For now, just make host the driver 
    //private void SetDriverSeat()
    //{
    //    Debug.Log("DRIVER SEAT");


    //}


    //[Rpc(SendTo.NotServer)]
    //private void SetPassengerLocationRpc()
    //{
    //    Debug.Log("PASSENGER SEAT");
    //    //playerReference.transform.parent = transform;
    //    //playerReference.transform.position = playerDrivePosition.transform.position;

    //}

}
