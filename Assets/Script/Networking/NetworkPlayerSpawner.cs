

using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;


/// <summary>
/// Ngl can consider merging this class to somewhere but idk 
/// Cld consider merging this to game manager 
/// </summary>
public class NetworkPlayerSpawner : MonoBehaviour
{
    [Header("Spawned Items")]
    [SerializeField] private GameObject vehicle;
    [SerializeField] private GameObject playerPrefab;

    [Header("Settings")]
    [SerializeField] private Vector3 vehicleLocation;

    [Header("Debug")]
    [SerializeField] private bool debugShouldDisable; 



    private void OnEnable()
    {
        //if (NetworkManager.Singleton == null || NetworkManager.Singleton.SceneManager == null)
        //    return; 
        //NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadCompleted; 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnNetworkObjects()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost)
            return;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            var player = Instantiate(playerPrefab);
            player.GetComponent<NetworkObject>().SpawnAsPlayerObject(client.ClientId);
        }

        GameObject vehicleInstance = Instantiate(vehicle, vehicleLocation, Quaternion.identity);
        NetworkObject netObj = vehicleInstance.GetComponent<NetworkObject>();
        netObj.Spawn();
    }
}
