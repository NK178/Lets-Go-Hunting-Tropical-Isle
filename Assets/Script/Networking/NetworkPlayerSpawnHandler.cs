

using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkPlayerSpawnHandler : MonoBehaviour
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
        if (NetworkManager.Singleton == null || NetworkManager.Singleton.SceneManager == null)
            return; 

        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadCompleted; 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnLoadCompleted(string sceneName, LoadSceneMode mode,
                     List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (debugShouldDisable)
            return; 

        foreach (ulong id in clientsCompleted)
        {
            var player = Instantiate(playerPrefab);
            player.GetComponent<NetworkObject>().SpawnAsPlayerObject(id);
        }

        GameObject vehicleInstance = Instantiate(vehicle, vehicleLocation, Quaternion.identity);
        NetworkObject netObj = vehicleInstance.GetComponent<NetworkObject>();
        netObj.Spawn();
    }



}
