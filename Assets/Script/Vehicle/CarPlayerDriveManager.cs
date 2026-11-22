
using System;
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

    [Header("Car Settings")]
    [SerializeField] private float forwardStiffness;
    [SerializeField] private bool shouldHostBeDriverFirst;

    [Header("Fatigue Settings")]
    [SerializeField] private float maxFatigue = 100f; 
    [SerializeField] private float fatigueDrainRateInSeconds = 5f; 

    [Header("Debug")]
    [SerializeField] private bool debugIsDrivingEnabled;

    private GameObject playerReference;

    private IEnumerator searchForPlayerCoroutine;

    private NetworkVariable<bool> isHostDriving = new NetworkVariable<bool>(false);
    private CARMODE carModeRef = CARMODE.PLAYER_DRIVE;
    private Vector3 lastPos;


    //The driver fatigue thingy 
    private float currentFatigue = 0f;

    public static Action<float> onDriverFatigueChanged;

    private void OnEnable()
    {
        InputManager.onMove += OnMove;
        CarManager.onCarModeChanged += OnCarModeChanged;

        //GameManager.onAllPlayersSpawned += GetPlayerReference; 
        NetworkPlayerSpawner.onAllPlayersSpawned += GetPlayerReference;

    }

    private void OnDisable()
    {
        InputManager.onMove -= OnMove;
        CarManager.onCarModeChanged -= OnCarModeChanged;

    }

    private void GetPlayerReference()
    {
        if (GameManager.Instance != null)
        {
            CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
            if (IsServer)
                clientType = CLIENT_TYPE.HOST;
            else
                clientType = CLIENT_TYPE.CLIENT;
            playerReference = GameManager.Instance.GetPlayer(clientType);

            bool ifNull = false;
            if (playerReference == null)
                ifNull = true;
            Debug.Log("GET REFERENCE: " + clientType + " ISNULL: " + ifNull);
        }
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
       
    }

    void Start()
    {
        //searchForPlayerCoroutine = SearchForPlayerCoroutine();
        //StartCoroutine(searchForPlayerCoroutine);

        //if (GameManager.Instance != null)
        //{
        //    CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
        //    if (IsServer)
        //        clientType = CLIENT_TYPE.HOST;
        //    else
        //        clientType = CLIENT_TYPE.CLIENT;
        //    playerReference = GameManager.Instance.GetPlayer(clientType);
        //}
    }

    [SerializeField] private float steerRate = 90f; 
    [SerializeField] private float maxSpeedForSteering = 25f;
    //[SerializeField] private AnimationCurve steerAngleBySpeed; // optional
    private NetworkVariable<Vector3> switchVelocity = new(); // server writes


    /// <summary>
    /// 12/10 WORK ON BETTER TRANSITION BETWEEN MOVING STATES, PRESERVING MOMENTUM, PROB HAVE TO DO IT THROUGH THE 
    /// </summary>
    void FixedUpdate()
    {

        //ugly method but will do for now, host will track, but will only use if they are the owner
        if (carModeRef == CARMODE.AUTO_DRIVE && IsServer)
        {
            Vector3 pos = carPartReference.rb.position;
            startingVelocityOnSwitch = (pos - lastPos) / Time.fixedDeltaTime;
            lastPos = pos;
        }


        //Debug.Log("STARTING VEL: " + startingVelocityOnSwitch + " ACTUAL VEL: " + carPartReference.rb.linearVelocity);

        if (!IsOwner || carModeRef != CARMODE.PLAYER_DRIVE)
            return; 

        carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(0, 0, -currentTurnAngle * 3);

        // 14/11 make this serialized sometime
        float maxSteerAngle = 35f;
        float minSteerAngle = 8f; 

        float forwardSpeed = Vector3.Dot(carPartReference.rb.linearVelocity, carPartReference.rb.transform.forward);
        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / maxSpeedForSteering);

        float currentMaxSteer = Mathf.Lerp(maxSteerAngle, minSteerAngle, speedFactor);
        float targetSteerAngle = currentMoveInput.x * currentMaxSteer;

        currentTurnAngle = Mathf.MoveTowards(currentTurnAngle, targetSteerAngle, steerRate * Time.fixedDeltaTime);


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

            Quaternion wheelRotation;
            Vector3 wheelPosition;
            wheelCollider.GetWorldPose(out wheelPosition, out wheelRotation);
            carPartReference.wheelMeshes[i].position = wheelPosition;
            carPartReference.wheelMeshes[i].rotation = wheelRotation;
        }


        //if (currentFatigue == 100f && IsOwner)
        //{
        //    currentFatigue = 0f;
        //    onDriverFatigueChanged?.Invoke(currentFatigue);
        //    //swap drivers here 
        //    bool isHostTheDrive = isHostDriving.Value;

        //    //ulong clientId = GetClientDriverId();
        //    //carPartReference.ChangeOwner(clientId);

        //    ToggleDriverBoolRpc(isHostTheDrive);


        //    //ToggleDriverBoolRpc(!isHostTheDrive);

        //    //if (isHostTheDrive)
        //    //    carPartReference.ChangeOwner(GetClientDriverId());
        //    //else
        //    //    carPartReference.ChangeOwner(NetworkManager.ServerClientId);

        //    //isHostDriving.Value = !isHostTheDrive;

        //}

        if (currentFatigue >= 100f && IsOwner)
        {
            StopFatigue();             // resets to 0 and kills the coroutine
            ToggleDriverBoolRpc(isHostDriving.Value);
        }


    }

    [Rpc(SendTo.Server)]
    private void ToggleDriverBoolRpc(bool isHostTheDriver)
    {
        isHostDriving.Value = !isHostTheDriver;

        if (isHostTheDriver)
            carPartReference.ChangeOwner(GetClientDriverId());
        else
            carPartReference.ChangeOwner(NetworkManager.ServerClientId);
    }

    private void OnMove(Vector2 moveInput)
    {
        currentMoveInput = moveInput;
    }

    //private void OnCarModeChanged(CARMODE carMode)
    //{
    //    carModeRef = carMode;

    //    if (carMode == CARMODE.PLAYER_DRIVE)
    //    {
    //        if (!IsServer)
    //            return;
    //        switchVelocity.Value = startingVelocityOnSwitch; 

    //        ////Figure out who to set driving and swap ownership 
    //        //Vector3 vel = carPartReference.cachedVelocity;

    //        if (isHostDriving.Value)
    //        {
    //            //remove client, server automatically becomes the owner
    //            if (!IsOwnedByServer)
    //                NetworkObject.RemoveOwnership();
    //            else 
    //                OnGainedOwnership();
    //            //startingVelocityOnSwitch = vel;
    //            //else OnGainedOwnership();
    //        }
    //        else
    //        {
    //            ulong clientId = GetClientDriverId();
    //            //startingVelocityOnSwitch = vel;
    //            NetworkObject.ChangeOwnership(clientId);

    //        }
    //    }
    //    else if (carMode == CARMODE.AUTO_DRIVE)
    //    {
    //        isManualDriveEnabled = false;
    //        if (IsServer)
    //        {
    //            //isHostDriving = !isHostDriving;

    //            bool value = isHostDriving.Value;
    //            isHostDriving.Value = !value; 

    //            //return back to server 
    //            if (!IsOwnedByServer)
    //                NetworkObject.RemoveOwnership();
    //        }

    //    }
    //}


    private void OnCarModeChanged(CARMODE carMode)
    {
        carModeRef = carMode;

        if (carMode == CARMODE.PLAYER_DRIVE)
        {
            if (!IsServer)
                return;
            switchVelocity.Value = startingVelocityOnSwitch;


            if (isHostDriving.Value)
            {
                //remove client, server automatically becomes the owner
                if (!IsOwnedByServer)
                    carPartReference.ChangeOwner(NetworkManager.ServerClientId);
                else
                    OnGainedOwnership();
            }
            else
            {
                ulong clientId = GetClientDriverId();
                carPartReference.ChangeOwner(clientId);
            }


            //ulong targetId = OwnerClientId;
            //if (IsOwnedByServer)
            //    targetId = GetClientDriverId();
            //else
            //    targetId = NetworkManager.ServerClientId;
            //carPartReference.ChangeOwner(targetId);
        }
        else if (carMode == CARMODE.AUTO_DRIVE)
        {
            StopFatigue();
            //isManualDriveEnabled = false;
            if (IsServer)
            {
                //isHostDriving = !isHostDriving;
                //switchVelocity.Value = Vector3.zero;
                bool value = isHostDriving.Value;
                isHostDriving.Value = !value;

                currentFatigue = 0f;


                ////return back to server 
                //if (!IsOwnedByServer)
                //    NetworkObject.RemoveOwnership();

                if (!IsOwnedByServer)
                    carPartReference.ChangeOwner(NetworkManager.ServerClientId);
                else
                {
                    Debug.Log("SNAPSHOT");
                    carPartReference.ApplySnapshotFromSelf();

                }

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
            //Debug.Log("WHO GAINED OWNERSHIP R U SERVER: " + IsServer);
            //TEMP NEEDA NOW HANDLE KINEMATIC BASED ON WHO IS DRIVER AND WHO IS NOT 
            carPartReference.ToggleKinematicMode(false);
            carPartReference.ResetCarWheels();
            //carPartReference.rb.linearVelocity = startingVelocityOnSwitch;
            //Debug.Log("VALUE: " + switchVelocity.Value);
            //carPartReference.rb.linearVelocity = switchVelocity.Value;
            //isManualDriveEnabled = true;

            //AssignPlayerSeats();

            AssignPlayerSeatsRpc();

            //handle stamina by himself 
            //StartCoroutine(StartFatigueCoroutine(fatigueDrainRateInSeconds));

            StartFatigue();
        }
    }

    private Coroutine fatigueRoutine;

    private void StartFatigue()
    {
        StopFatigue();                              // never allow two
        currentFatigue = 0f;
        onDriverFatigueChanged?.Invoke(currentFatigue);
        fatigueRoutine = StartCoroutine(StartFatigueCoroutine(fatigueDrainRateInSeconds));
    }

    private void StopFatigue()
    {
        if (fatigueRoutine != null)
        {
            StopCoroutine(fatigueRoutine);
            fatigueRoutine = null;
        }
        currentFatigue = 0f;
        onDriverFatigueChanged?.Invoke(currentFatigue);
    }



    private IEnumerator StartFatigueCoroutine(float fatigueTime)
    {
        float time = 0f;
        float startFatigue = 0f; 

        while (time < fatigueTime)
        {
            time += Time.deltaTime;
            currentFatigue = Mathf.Lerp(startFatigue, 100f, time / fatigueTime);
            onDriverFatigueChanged?.Invoke(currentFatigue);

            //insta break if going to auto mode 
            if (carModeRef == CARMODE.AUTO_DRIVE)
            {
                currentFatigue = 100f;
                onDriverFatigueChanged?.Invoke(currentFatigue);
                yield break; 
            }
            yield return null;
        }

        currentFatigue = 100f;
        onDriverFatigueChanged?.Invoke(currentFatigue); 
    }

    public override void OnLostOwnership()
    {
        base.OnLostOwnership();
        //isManualDriveEnabled = false;
        currentMoveInput = Vector2.zero;
        StopFatigue();
        //if (carModeRef == CARMODE.PLAYER_DRIVE)
        //    carPartReference.ToggleKinematicMode(true);
    }

    //private void AssignPlayerSeats()
    //{
    //    bool isHostTheDriver = isHostDriving.Value;

    //    Debug.Log("ISSERVER: " + IsServer + " ISHOSTDRIVING: " + isHostDriving.Value);
    //    //Needa fiugre out ???
    //    bool isDriver = false; 
    //    if (IsServer)
    //        isDriver = isHostDriving.Value;
    //    else
    //        isDriver = !isHostDriving.Value;


    //    if (!IsServer)
    //    {
    //        Debug.Log("is Clinet Driver: " + isDriver);
    //    }
    //    ParentPlayersToCarRpc(isDriver);
    //}

    //private void AssignPlayerSeats()
    //{
    //    //bool isHostTheDriver = isHostDriving.Value;

    //    //Debug.Log("ISSERVER: " + IsServer + " ISHOSTDRIVING: " + isHostDriving.Value);
    //    ////Needa fiugre out ???
    //    //bool isDriver = false;
    //    //if (IsServer)
    //    //    isDriver = isHostDriving.Value;
    //    //else
    //    //    isDriver = !isHostDriving.Value;


    //    //if (!IsServer)
    //    //{
    //    //    Debug.Log("is Clinet Driver: " + isDriver);
    //    //}
    //    //ParentPlayersToCarRpc(isDriver);

    //    ParentPlayersToCarRpc();
    //}

    //[Rpc(SendTo.Server)]
    //private void AssignPlayerSeatsRpc()
    //{
    //    //need to be server for parenting
    //    foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
    //    {
    //        if (client == null)
    //            Debug.Log("CLIENT NULL");

    //        if (client.PlayerObject == null)
    //            Debug.Log("PLAYER OBEJCT NULL");

    //        client.PlayerObject.TrySetParent(transform);

    //    }

    //    SeatPlayersRpc(OwnerClientId);
    //}

    [Rpc(SendTo.Server)]
    private void AssignPlayerSeatsRpc()
    {
        bool allReady = true;

        foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
        {
            if (client.PlayerObject == null)
            {
                allReady = false;
                continue;
            }
            client.PlayerObject.TrySetParent(transform);
        }

        if (!allReady)
        {
            Debug.Log("Seating skipped, players not spawned yet");
            return;                       // the call after the ready event will do it
        }

        SeatPlayersRpc(OwnerClientId);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SeatPlayersRpc(ulong driverClientId)
    {
        StartCoroutine(SeatLocalPlayer(driverClientId));
    }

    private IEnumerator SeatLocalPlayer(ulong driverClientId)
    {
        float timeout = 5f;

        NetworkObject player = null;
        while (player == null && timeout > 0f)
        {
            player = NetworkManager.LocalClient?.PlayerObject;
            timeout -= Time.deltaTime;
            yield return null;
        }
        if (player == null) yield break;

        // wait until the parent change has reached this machine
        while (player.transform.parent != transform && timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        Transform seat = NetworkManager.LocalClientId == driverClientId
            ? playerDrivePosition.transform
            : playerPassengerPosition.transform;

        TeleportPlayerToSeat(player.gameObject, seat);
    }


    //[Rpc(SendTo.ClientsAndHost)]
    //private void SeatPlayersRpc(ulong driverClientId)
    //{
    //    bool amIDriver = false;
    //    if (NetworkManager.LocalClientId == driverClientId)
    //        amIDriver = true;
    //    Transform seat = playerDrivePosition.transform;
    //    if (!amIDriver)
    //        seat = playerPassengerPosition.transform; 
    //    TeleportPlayerToSeat(playerReference, seat);
    //}

    ////Apparenlty only server can do this 
    //[Rpc(SendTo.Server)]
    //private void ParentPlayersToCarRpc(bool isDriver)
    //{
    //    foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClientsList)
    //    {
    //        NetworkObject networkObject = client.PlayerObject;
    //        networkObject.TrySetParent(transform);
    //    }
    //    AssignOwnerPlayerToSeatRpc(isDriver);
    //    AssignNonOwnerPlayerToSeatRpc(isDriver);


    //    //AssignNonOwnerPlayerToSeatRpc(!isDriver);
    //    //After set parent, need to tell the non owner to teleport himself
    //}

    //[Rpc(SendTo.ClientsAndHost)]
    //private void AssignNonOwnerPlayerToSeatRpc(bool isDriver)
    //{
    //    Debug.Log("IS HOST DRIVING: " + isHostDriving.Value +  " ISOWNER: " + IsOwner);
    //    if (IsOwner)
    //        return;
    //    //Debug.Log("AREU SERVER: " + IsServer);
    //    Transform position = playerDrivePosition.transform;
    //    if (isDriver)
    //        position = playerDrivePosition.transform;
    //    else
    //        position = playerPassengerPosition.transform;

    //    TeleportPlayerToSeat(playerReference, position);
    //}

    //[Rpc(SendTo.ClientsAndHost)]
    //private void AssignOwnerPlayerToSeatRpc(bool isDriver)
    //{
    //    if (!IsOwner)
    //        return;
    //    Transform position = playerDrivePosition.transform;
    //    if (isDriver)
    //        position = playerDrivePosition.transform;
    //    else
    //        position = playerPassengerPosition.transform;

    //    TeleportPlayerToSeat(playerReference, position);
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

    private void TeleportPlayerToSeat(GameObject player, Transform seat)
    {
        if (player.TryGetComponent<NetworkTransform>(out var netTransform))
        {
            netTransform.Teleport(seat.localPosition, seat.localRotation, player.transform.localScale);
        }
    }
}





//using System.Collections;
//using Unity.Netcode;
//using Unity.Netcode.Components;
//using UnityEngine;



//public class CarPlayerDriveManager : NetworkBehaviour
//{
//    public float enginePower = 2000.0f;
//    public float turnSpeed = 25.0f;
//    public float turnSmoothness = 5.0f;

//    private float currentTurnAngle = 0.0f;

//    private Vector2 currentMoveInput = Vector2.zero;
//    private Vector3 startingVelocityOnSwitch;


//    [Header("References")]
//    [SerializeField] private CarDataReference carPartReference;
//    [SerializeField] private GameObject playerDrivePosition;
//    [SerializeField] private GameObject playerPassengerPosition;

//    [Header("Transition Settings")]
//    [SerializeField] private float transitionDuration;

//    [Header("Car Settings")]
//    [SerializeField] private float forwardStiffness;
//    [SerializeField] private bool shouldHostBeDriverFirst;

//    [Header("Debug")]
//    [SerializeField] private bool debugIsDrivingEnabled;

//    private bool isManualDriveEnabled = false;
//    //private bool isHostDriving = true;


//    private Vector3 preservedVelocity;
//    private IEnumerator preserveMomentumCoroutine = null;
//    private GameObject playerReference;


//    private IEnumerator searchForPlayerCoroutine;

//    private NetworkVariable<bool> isHostDriving = new NetworkVariable<bool>(false);
//    private CARMODE carModeRef = CARMODE.PLAYER_DRIVE;


//    private void OnEnable()
//    {
//        InputManager.onMove += OnMove;
//        CarManager.onCarModeChanged += OnCarModeChanged;
//    }

//    private void OnDisable()
//    {
//        InputManager.onMove -= OnMove;
//        CarManager.onCarModeChanged -= OnCarModeChanged;

//    }

//    public override void OnNetworkSpawn()
//    {

//        base.OnNetworkSpawn();

//        //To allow network transform to handle the positioning, gonna disable all clients rbs 

//        if (IsServer)
//        {
//            carPartReference.rb.interpolation = RigidbodyInterpolation.Interpolate;
//            isHostDriving.Value = shouldHostBeDriverFirst;
//        }

//    }

//    void Start()
//    {
//        searchForPlayerCoroutine = SearchForPlayerCoroutine();
//        StartCoroutine(searchForPlayerCoroutine);
//    }

//    [SerializeField] private float steerRate = 90f;
//    [SerializeField] private float maxSpeedForSteering = 25f;
//    //[SerializeField] private AnimationCurve steerAngleBySpeed; // optional


//    /// <summary>
//    /// 12/10 WORK ON BETTER TRANSITION BETWEEN MOVING STATES, PRESERVING MOMENTUM, PROB HAVE TO DO IT THROUGH THE 
//    /// </summary>
//    void FixedUpdate()
//    {

//        if (!IsOwner || carModeRef != CARMODE.PLAYER_DRIVE)
//            return;

//        carPartReference.steeringWheel.transform.localEulerAngles = new Vector3(0, 0, -currentTurnAngle * 3);

//        // 14/11 make this serialized sometime
//        float maxSteerAngle = 35f;
//        float minSteerAngle = 8f;

//        float forwardSpeed = Vector3.Dot(carPartReference.rb.linearVelocity, carPartReference.rb.transform.forward);
//        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / maxSpeedForSteering);

//        float currentMaxSteer = Mathf.Lerp(maxSteerAngle, minSteerAngle, speedFactor);
//        float targetSteerAngle = currentMoveInput.x * currentMaxSteer;

//        currentTurnAngle = Mathf.MoveTowards(currentTurnAngle, targetSteerAngle, steerRate * Time.fixedDeltaTime);

//        Debug.Log("CURRENT MOVE INPUT X " + currentMoveInput.x + " Y: " + currentMoveInput.y);

//        for (int i = 0; i < carPartReference.wheelColliders.Length; i++)
//        {
//            WheelCollider wheelCollider = carPartReference.wheelColliders[i];
//            if (i < 2) // First two wheels steer
//            {
//                wheelCollider.steerAngle = currentTurnAngle;
//            }
//            else
//            {
//                wheelCollider.steerAngle = 0f; // Other two wheels remain straight
//            }

//            wheelCollider.motorTorque = currentMoveInput.y * enginePower;

//            Quaternion wheelRotation;
//            Vector3 wheelPosition;
//            wheelCollider.GetWorldPose(out wheelPosition, out wheelRotation);
//            carPartReference.wheelMeshes[i].position = wheelPosition;
//            carPartReference.wheelMeshes[i].rotation = wheelRotation;
//        }
//    }

//    private void OnMove(Vector2 moveInput)
//    {
//        currentMoveInput = moveInput;
//    }

//    private void OnCarModeChanged(CARMODE carMode)
//    {
//        carModeRef = carMode;

//        if (carMode == CARMODE.PLAYER_DRIVE)
//        {
//            if (!IsServer)
//                return;

//            //Figure out who to set driving and swap ownership 
//            Vector3 vel = carPartReference.cachedVelocity;

//            if (isHostDriving.Value)
//            {
//                //remove client, server automatically becomes the owner
//                if (!IsOwnedByServer)
//                    NetworkObject.RemoveOwnership();
//                else
//                    OnGainedOwnership();
//                startingVelocityOnSwitch = vel;
//                //else OnGainedOwnership();
//            }
//            else
//            {
//                ulong clientId = GetClientDriverId();
//                startingVelocityOnSwitch = vel;
//                NetworkObject.ChangeOwnership(clientId);

//            }
//        }
//        else if (carMode == CARMODE.AUTO_DRIVE)
//        {
//            isManualDriveEnabled = false;
//            if (IsServer)
//            {
//                //isHostDriving = !isHostDriving;

//                bool value = isHostDriving.Value;
//                isHostDriving.Value = !value;

//                //return back to server 
//                if (!IsOwnedByServer)
//                    NetworkObject.RemoveOwnership();
//            }

//        }
//    }

//    private ulong GetClientDriverId()
//    {
//        foreach (ulong id in NetworkManager.ConnectedClientsIds)
//            if (id != NetworkManager.ServerClientId) return id;
//        return NetworkManager.ServerClientId;
//    }


//    //if client gains ownership will auto call 
//    public override void OnGainedOwnership()
//    {
//        base.OnGainedOwnership();
//        if (!IsOwner) return;

//        if (carModeRef == CARMODE.PLAYER_DRIVE)
//        {

//            //TEMP NEEDA NOW HANDLE KINEMATIC BASED ON WHO IS DRIVER AND WHO IS NOT 
//            carPartReference.ToggleKinematicMode(false);
//            carPartReference.ResetCarWheels();
//            carPartReference.rb.linearVelocity = startingVelocityOnSwitch;
//            isManualDriveEnabled = true;

//            AssignPlayerSeats();
//        }
//    }

//    public override void OnLostOwnership()
//    {
//        base.OnLostOwnership();

//    }

//    private void AssignPlayerSeats()
//    {
//        bool isHostTheDriver = isHostDriving.Value;

//        //Needa fiugre out ???
//        bool isDriver = false;
//        if (IsServer)
//            isDriver = isHostDriving.Value;
//        else
//            isDriver = !isHostDriving.Value;

//        ParentPlayersToCarRpc(isDriver);
//    }

//    //Apparenlty only server can do this 
//    [Rpc(SendTo.Server)]
//    private void ParentPlayersToCarRpc(bool isDriver)
//    {
//        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClientsList)
//        {
//            NetworkObject networkObject = client.PlayerObject;
//            networkObject.TrySetParent(transform);
//        }
//        AssignOwnerPlayerToSeatRpc(isDriver);
//        AssignNonOwnerPlayerToSeatRpc(!isDriver);
//        //After set parent, need to tell the non owner to teleport himself
//    }

//    [Rpc(SendTo.ClientsAndHost)]
//    private void AssignNonOwnerPlayerToSeatRpc(bool isDriver)
//    {
//        if (IsOwner)
//            return;
//        Debug.Log("AREU SERVER: " + IsServer);
//        Transform position = playerDrivePosition.transform;
//        if (isDriver)
//            position = playerDrivePosition.transform;
//        else
//            position = playerPassengerPosition.transform;

//        TeleportPlayerToSeat(playerReference, position);
//    }


//    [Rpc(SendTo.ClientsAndHost)]
//    private void AssignOwnerPlayerToSeatRpc(bool isDriver)
//    {
//        if (!IsOwner)
//            return;
//        Transform position = playerDrivePosition.transform;
//        if (isDriver)
//            position = playerDrivePosition.transform;
//        else
//            position = playerPassengerPosition.transform;

//        TeleportPlayerToSeat(playerReference, position);
//    }

//    private IEnumerator SearchForPlayerCoroutine()
//    {

//        bool isPlayerFound = false;

//        while (!isPlayerFound)
//        {
//            if (playerReference == null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
//            {
//                if (NetworkManager.Singleton.LocalClient != null && NetworkManager.Singleton.LocalClient.PlayerObject != null)
//                {
//                    playerReference = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
//                    Debug.Log("Found local player: " + playerReference.name);
//                    isPlayerFound = true;
//                }
//            }
//            yield return null;
//        }
//    }

//    private void TeleportPlayerToSeat(GameObject player, Transform seat)
//    {
//        if (player.TryGetComponent<NetworkTransform>(out var netTransform))
//        {
//            netTransform.Teleport(seat.localPosition, seat.localRotation, player.transform.localScale);
//        }
//    }
//}
