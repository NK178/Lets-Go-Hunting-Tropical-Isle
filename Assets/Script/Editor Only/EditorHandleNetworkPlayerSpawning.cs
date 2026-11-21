
#if UNITY_EDITOR

using Unity.Netcode;
using UnityEngine;


/// <summary>
/// 
/// editor hanlder to help me deal with main menu to network disbaling of the network manager 
/// 
/// </summary>
public class EditorHandleNetworkPlayerSpawning : MonoBehaviour
{

    [SerializeField] private TempNetworkSpawner networkSpawner;

    private void Awake()
    {
        bool sessionRunning = false;
        foreach (var nm in FindObjectsByType<NetworkManager>(FindObjectsSortMode.None))
        {
            if (nm.IsListening) { sessionRunning = true; break; }
        }

        if (!sessionRunning) return;   // started directly in this scene, so keep the test tools

        // Came from the menu: shut the test tools off
        networkSpawner.DisableTempSpawner();   // hides the UI
        networkSpawner.enabled = false;        // stops Start() from wiring up the buttons
        Destroy(gameObject);
    }



    //private void Awake()
    //{
    //    var managers = FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);

    //    //To prevnet multi managers 
    //    if (managers.Length == 1)
    //    {
    //        return;
    //    }
    //    Debug.Log("DESTROY");

    //    networkSpawner.DisableTempSpawner();
    //    Destroy(networkSpawner);
    //    Destroy(gameObject);


    //}


}


#endif