using System.Collections;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 
/// 21/11 still not too sure if i need this class ill see how
/// </summary>
public class NetworkLobbySyncPlayer : NetworkBehaviour
{

    private void OnEnable()
    {
        StartCoroutine(PollingForNetworkManager());
    }

    private void OnDisable()
    {
        NetworkManager.Singleton.OnServerStarted -= OnHostJoined;
        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientJoined;

    }


    private IEnumerator PollingForNetworkManager(){

        float time = 0f; 
        while (time < 5f){
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnServerStarted += OnHostJoined;
                NetworkManager.Singleton.OnClientConnectedCallback += OnClientJoined;
                Debug.Log("CONENCTED");
                yield break; 
            }

            yield return null;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnHostJoined()
    {
        if (!IsServer)
            return;
        StoreData(NetworkManager.ServerClientId);

        //Assume only 1 player if only host 
        UpdateRequiredPlayerCountRpc(1);
    }

    private void OnClientJoined(ulong clientId)
    {
        if (!IsServer)
            return; 
        SyncClientDataRpc(clientId);

        //if 2 players, check via client joined 
        UpdateRequiredPlayerCountRpc(2); 
    }

    [Rpc(SendTo.Server)]
    public void SyncClientDataRpc(ulong clientId)
    {
        StoreData(clientId);
    }

    public void StoreData(ulong clientId)
    {
        if (PersistentClientDataHandler.Instance == null)
            return;

        if (!PersistentClientDataHandler.Instance.playerSessionData.ContainsKey(clientId))
        {
            PersistentClientDataHandler.Instance.playerSessionData.Add(clientId, new PlayerLobbyData());
        }
    }

    [Rpc(SendTo.Everyone)]
    public void UpdateRequiredPlayerCountRpc(int count)
    {
        Debug.Log("UPDATE COUT " + count);
        PersistentClientDataHandler.Instance.RequiredPlayerCount = count;
    }
}
