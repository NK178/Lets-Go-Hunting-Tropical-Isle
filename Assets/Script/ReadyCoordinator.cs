using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;



public class ReadyCoordinator : NetworkBehaviour
{

    [SerializeField] private PersistentClientDataHandler clientData;

    public NetworkVariable<int> RequiredPlayers = new NetworkVariable<int>(1);
    private readonly HashSet<ulong> readyClients = new HashSet<ulong>();

    public static event Action onEveryoneReady; 
    //public static event Action<int> onUpdateRequireCount; 
    private bool allReadyFired;

    public static ReadyCoordinator Instance { get; private set; }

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

    /// <summary>Server only. Call once, before players start reporting ready.</summary>
    public void SetRequiredPlayers(int count)
    {
        if (!IsServer)
        {
            Debug.LogWarning("SetRequiredPlayers called on a non-server, ignored.");
            return;
        }

        //Network variable might not need to be used
        RequiredPlayers.Value = count;

        //UpdateCountRpc(RequiredPlayers.Value);
    }

    //[Rpc(SendTo.ClientsAndHost)]
    //private void UpdateCountRpc(int count)
    //{
    //    onUpdateRequireCount?.Invoke(count);
    //}

    /// <summary>Server only. Call when starting a new round/session.</summary>
    public void ResetReadyState()
    {
        if (!IsServer) return;
        readyClients.Clear();
        allReadyFired = false;
    }

    public void ReportLocalReady()
    {
        if (!IsSpawned)
        {
            Debug.LogWarning("ReadyCoordinator not spawned yet, can't report ready.");
            return;
        }

        ClientReadyRpc(); 
    }

    [Rpc(SendTo.Server)]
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
        EveryoneReadyRpc(readyClients.Count);
        Debug.Log("ALL CLIENTS CONFIRMED READY");
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void EveryoneReadyRpc(int count)               
    {
        //clientData.RequiredPlayerCount = count; 
        onEveryoneReady?.Invoke();                
    }
}
