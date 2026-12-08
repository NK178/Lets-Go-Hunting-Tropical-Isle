using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;


public class NetworkPlayerMenuHandler : NetworkBehaviour
{
    //[SerializeField] private NetworkLobbySyncPlayer networkLobbySync; 
    [SerializeField] private string mainSceneName; 

    public event Action<string> onJoinCodeCreated;
    //public event Action onClientJoinedLobby;

    //Since the game is only 2, there will be only 2
    private static int maxPlayersInALobby = 2;


    public Action onClientReady; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        Debug.Log("WAKE UP BRUH");
        //using unity relay 
        await UnityServices.InitializeAsync();

        if (!Unity.Services.Authentication.AuthenticationService.Instance.IsSignedIn)
        {
            await Unity.Services.Authentication.AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public async void StartRelayHost()
    {
        try
        {
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayersInALobby);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            Debug.Log("CODE: " + joinCode);
            onJoinCodeCreated?.Invoke(joinCode);

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            var relayServerData = allocation.ToRelayServerData("dtls");
            transport.SetRelayServerData(relayServerData);

            //var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            //transport.UseWebSockets = true;
            //var relayServerData = allocation.ToRelayServerData("wss");
            //transport.SetRelayServerData(relayServerData);

            NetworkManager.Singleton.StartHost();   
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Relay Host Error: {e.Message}");
        }
    }

    public async void StartRelayClient(string inputCode)
    {
        if (string.IsNullOrEmpty(inputCode)) return;

        try
        {
            //Debug.Log($"Attempting to join match with code: {inputCode}");

            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(inputCode);

            //Trash
            //onClientJoinedLobby?.Invoke();

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            var relayServerData = joinAllocation.ToRelayServerData("dtls");
            transport.SetRelayServerData(relayServerData);

            ////DEBUG
            //var nm = NetworkManager.Singleton;
            //nm.OnClientConnectedCallback += id => Debug.Log($"[CLIENT] connected, my id = {id}");
            //nm.OnClientDisconnectCallback += id => Debug.Log($"[CLIENT] disconnected: {nm.DisconnectReason}");
            //nm.OnTransportFailure += () => Debug.LogError("[CLIENT] transport failure");

            //var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            //transport.UseWebSockets = true;
            //var relayServerData = joinAllocation.ToRelayServerData("wss");
            //transport.SetRelayServerData(relayServerData);

            NetworkManager.Singleton.StartClient();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Relay Client Error: {e.Message}");
        }
    }

    public void StartGame()
    {
        if (!NetworkManager.Singleton.IsHost) return;

        Debug.Log("STARTING GAME");
        NetworkManager.Singleton.SceneManager.LoadScene(mainSceneName, LoadSceneMode.Single);
    }


    [Rpc(SendTo.Server)]
    public void UpdateReadyStatusRpc(RpcParams rpcParams = default)
    {
        onClientReady?.Invoke();
    }
}
