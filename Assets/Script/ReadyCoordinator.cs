using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;



public class ReadyCoordinator : NetworkBehaviour
{
    public static ReadyCoordinator Instance { get; private set; }

    [SerializeField] private PersistentClientDataHandler clientData;

    // Server writes, everyone reads. Default 1 = solo.
    public NetworkVariable<int> RequiredPlayers = new NetworkVariable<int>(1);

    // --- Server-only state ---
    private readonly HashSet<ulong> readyClients = new HashSet<ulong>();
    private bool allReadyFired;
    private CarPlayerDriveManager carManager;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        Instance = this;

        // Value is already correct here on clients (it arrives with the spawn)
        MirrorRequiredPlayers(RequiredPlayers.Value);
        RequiredPlayers.OnValueChanged += OnRequiredChanged;
    }

    public override void OnNetworkDespawn()
    {
        RequiredPlayers.OnValueChanged -= OnRequiredChanged;
    }

    public override void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
        base.OnDestroy();
    }

    private void OnRequiredChanged(int previous, int current)
    {
        MirrorRequiredPlayers(current);
    }

    private void MirrorRequiredPlayers(int count)
    {
        if (clientData != null)
            clientData.RequiredPlayerCount = count;
    }

    // ------------------------------------------------------------------
    // Fed by whoever bootstraps the session (TempNetworkSpawner or lobby)
    // ------------------------------------------------------------------

    /// <summary>Server only. Call once, before players start reporting ready.</summary>
    public void SetRequiredPlayers(int count)
    {
        if (!IsServer)
        {
            Debug.LogWarning("SetRequiredPlayers called on a non-server, ignored.");
            return;
        }

        RequiredPlayers.Value = count;
        MirrorRequiredPlayers(count); // host's NetworkVariable callback may lag a frame
    }

    /// <summary>Server only. Call when starting a new round/session.</summary>
    public void ResetReadyState()
    {
        if (!IsServer) return;
        readyClients.Clear();
        allReadyFired = false;
    }

    // ------------------------------------------------------------------
    // Car registration (car calls this from its OnNetworkSpawn on the server)
    // ------------------------------------------------------------------

    public void RegisterCar(CarPlayerDriveManager car)
    {
        if (!IsServer) return;

        carManager = car;

        //// Everyone was ready before the car existed, so fire now
        //if (allReadyFired)
        //    carManager.OnPlayersSpawned();
    }

    // ------------------------------------------------------------------
    // Ready handshake (GameManager calls ReportLocalReady on every machine)
    // ------------------------------------------------------------------

    public void ReportLocalReady()
    {
        if (!IsSpawned)
        {
            Debug.LogWarning("ReadyCoordinator not spawned yet, can't report ready.");
            return;
        }

        ClientReadyRpc(); // local call on host, network hop on clients
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void ClientReadyRpc(RpcParams rpcParams = default)
    {
        readyClients.Add(rpcParams.Receive.SenderClientId);
        TryFireAllReady();
    }

    private void TryFireAllReady()
    {
        if (allReadyFired) return;
        if (readyClients.Count < RequiredPlayers.Value) return;

        allReadyFired = true;
        Debug.Log("ALL CLIENTS CONFIRMED READY");

        //if (carManager != null)
        //    carManager.OnPlayersSpawned();
        // else: RegisterCar will fire it when the car shows up
    }
}
