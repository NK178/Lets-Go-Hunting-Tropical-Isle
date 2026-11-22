

/// <summary>
/// 
/// 22/11 I CAN MOVE THIS TO THE TEMP NETWORK SPAWNER INSTEAD 
/// editor hanlder to help me deal with main menu to network disbaling of the network manager 
/// 
/// </summary>


#if UNITY_EDITOR

using Unity.Netcode;
using UnityEngine;


public class EditorHandleNetworkPlayerSpawning : MonoBehaviour
{

    [SerializeField] private TempNetworkSpawner networkSpawner;

    private void Awake()
    {
        //basically sort between either running debug on game scene directly 
        bool sessionRunning = false;
        foreach (var nm in FindObjectsByType<NetworkManager>(FindObjectsSortMode.None))
        {
            if (nm.IsListening) { sessionRunning = true; break; }
        }

        if (!sessionRunning) 
            return;   

        networkSpawner.DisableTempSpawner();  
        networkSpawner.enabled = false;       
        Destroy(gameObject);
    }

}


#endif