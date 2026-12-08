
using System.Collections;
using Unity.Netcode;
using UnityEngine;

//THIS GUY IS ABIT WERID, SHLD FIND WAYS TO REPLACE HIM, PROB SHLD HANDLE HIKM IN MENU ACTUALLY

public class NetworkLobbySyncPlayer : NetworkBehaviour
{
    private NetworkVariable<int> requiredCount = new NetworkVariable<int>(0);

    public override void OnNetworkSpawn()
    {
        Debug.Log($"[LobbySync] spawned. IsServer={IsServer} IsClient={IsClient} value={requiredCount.Value}");
        requiredCount.OnValueChanged += OnCountChanged;
        ApplyCount(requiredCount.Value);   // initial value fires no event, so read it once

        if (IsServer)
        {
            StoreData(NetworkManager.ServerClientId);
            requiredCount.Value = NetworkManager.ConnectedClientsList.Count;

            NetworkManager.OnClientConnectedCallback += OnClientJoined;
            NetworkManager.OnClientDisconnectCallback += OnClientLeft;
        }
        else
        {
            SendMyDataRpc();   // client announces itself to the host
        }
    }

    public override void OnNetworkDespawn()
    {
        requiredCount.OnValueChanged -= OnCountChanged;

        if (IsServer && NetworkManager != null)
        {
            NetworkManager.OnClientConnectedCallback -= OnClientJoined;
            NetworkManager.OnClientDisconnectCallback -= OnClientLeft;
        }
    }

    private void OnClientJoined(ulong id)
    {
        Debug.Log("COUNT: " + NetworkManager.ConnectedClientsList.Count);
        requiredCount.Value = NetworkManager.ConnectedClientsList.Count;
    }

    private void OnClientLeft(ulong id)
    {
        PersistentClientDataHandler.Instance?.playerSessionData.Remove(id);
        requiredCount.Value = NetworkManager.ConnectedClientsList.Count;
    }

    [Rpc(SendTo.Server)]
    private void SendMyDataRpc(RpcParams rpcParams = default)
    {
        StoreData(rpcParams.Receive.SenderClientId);   
    }

    private void StoreData(ulong clientId)
    {
        var handler = PersistentClientDataHandler.Instance;
        if (handler == null) return;

        if (!handler.playerSessionData.ContainsKey(clientId))
            handler.playerSessionData.Add(clientId, new PlayerLobbyData());
    }

    private void OnCountChanged(int oldValue, int newValue) => ApplyCount(newValue);

    private void ApplyCount(int value)
    {
        if (PersistentClientDataHandler.Instance != null)
            PersistentClientDataHandler.Instance.RequiredPlayerCount = value;
        Debug.Log("COUNT: " + value + " PERSCOUT: " + PersistentClientDataHandler.Instance.RequiredPlayerCount);

    }
}









//using System.Collections;
//using Unity.Netcode;
//using UnityEngine;

///// <summary>
///// 
///// 21/11 still not too sure if i need this class ill see how
///// </summary>
//public class NetworkLobbySyncPlayer : NetworkBehaviour
//{

//    private void OnEnable()
//    {
//        StartCoroutine(PollingForNetworkManager());
//    }

//    private void OnDisable()
//    {
//        NetworkManager.Singleton.OnServerStarted -= OnHostJoined;
//        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientJoined;

//    }


//    private IEnumerator PollingForNetworkManager(){

//        float time = 0f; 
//        while (time < 5f){
//            if (NetworkManager.Singleton != null)
//            {
//                NetworkManager.Singleton.OnServerStarted += OnHostJoined;
//                NetworkManager.Singleton.OnClientConnectedCallback += OnClientJoined;
//                Debug.Log("CONENCTED");
//                yield break; 
//            }

//            yield return null;
//        }
//    }
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }


//    private void OnHostJoined()
//    {
//        if (!IsServer)
//            return;
//        StoreData(NetworkManager.ServerClientId);

//        //Assume only 1 player if only host 
//        UpdateRequiredPlayerCountRpc(1);
//    }

//    private void OnClientJoined(ulong clientId)
//    {
//        if (!IsServer)
//            return; 
//        SyncClientDataRpc(clientId);

//        //if 2 players, check via client joined 
//        UpdateRequiredPlayerCountRpc(2); 
//    }

//    [Rpc(SendTo.Server)]
//    public void SyncClientDataRpc(ulong clientId)
//    {
//        StoreData(clientId);
//    }

//    public void StoreData(ulong clientId)
//    {
//        if (PersistentClientDataHandler.Instance == null)
//            return; 

//        if (!PersistentClientDataHandler.Instance.playerSessionData.ContainsKey(clientId))
//        {
//            PersistentClientDataHandler.Instance.playerSessionData.Add(clientId, new PlayerLobbyData());
//        }
//    }

//    [Rpc(SendTo.Everyone)]
//    public void UpdateRequiredPlayerCountRpc(int count)
//    {
//        Debug.Log($"ISERVER: {IsServer} COUNT: {count}");
//        PersistentClientDataHandler.Instance.RequiredPlayerCount = count;
//    }
//}
