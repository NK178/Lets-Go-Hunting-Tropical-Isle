

using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using System;
using Unity.VisualScripting;
using Unity.Cinemachine;


/// <summary>
/// Ngl can consider merging this class to somewhere but idk 
/// Cld consider merging this to game manager 
/// 
/// MIGHT NOT NEED THIS ACTUALLY HMMMMM 
/// </summary>
public class NetworkPlayerSpawner : NetworkBehaviour
{
    [Header("Spawned Items")]
    [SerializeField] private GameObject vehicle;
    [SerializeField] private GameObject playerPrefab;

    [Header("Settings")]
    [SerializeField] private Vector3 vehicleLocation;

    [Header("Debug")]
    [SerializeField] private bool debugShouldDisable;


    public static event Action onAllPlayersSpawned;


    //private void OnEnable()
    //{
    //    //if (NetworkManager.Singleton == null || NetworkManager.Singleton.SceneManager == null)
    //    //    return; 
    //    //NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadCompleted; 

    //}

    private void OnEnable()
    {
        //NetworkManager.Singleton.OnServerStarted += OnHostJoined;
        //NetworkManager.Singleton.OnClientStarted += OnClientJoined;
    }

    private void OnDisable()
    {
        //NetworkManager.Singleton.OnServerStarted += OnHostJoined;
        //NetworkManager.Singleton.OnClientStarted += OnClientJoined;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    //public void SpawnNetworkObjects()
    //{
    //    if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost)
    //        return;

    //    foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
    //    {
    //        if (client.ClientId != NetworkManager.ServerClientId)
    //            return;
    //        var player = Instantiate(playerPrefab);
    //        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(client.ClientId);
    //        break; 
    //    }

    //    GameObject vehicleInstance = Instantiate(vehicle, vehicleLocation, Quaternion.identity);
    //    NetworkObject netObj = vehicleInstance.GetComponent<NetworkObject>();
    //    netObj.Spawn();

    //    foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
    //    {
    //        if (client.ClientId == NetworkManager.ServerClientId)
    //            return; 
    //        var player = Instantiate(playerPrefab);
    //        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(client.ClientId);
    //        break; 
    //    }



    //}


    public void SpawnNetworkObjects()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost)
            return;

        GameObject vehicleInstance = Instantiate(vehicle, vehicleLocation, Quaternion.identity);
        NetworkObject netObj = vehicleInstance.GetComponent<NetworkObject>();
        netObj.Spawn();

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            var player = Instantiate(playerPrefab);
            player.GetComponent<NetworkObject>().SpawnAsPlayerObject(client.ClientId);
        }
    }

    //private void OnHostJoined()
    //{
    //    //for single player check 
    //    if (NetworkManager.Singleton.ConnectedClients.Count == GameManager.Instance.TotalPlayerCount)
    //        InvokeActionRpc();
    //}

    //private void OnClientJoined()
    //{
    //    //for multi player check
    //    if (NetworkManager.Singleton.ConnectedClients.Count == GameManager.Instance.TotalPlayerCount)
    //        InvokeActionRpc();
    //}

    [Rpc(SendTo.Everyone)]
    public void InvokeActionRpc()
    {
        onAllPlayersSpawned?.Invoke();
    }
}
