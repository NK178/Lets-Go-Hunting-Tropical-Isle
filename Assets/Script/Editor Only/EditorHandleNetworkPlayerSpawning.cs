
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
        var managers = FindObjectsByType<NetworkManager>(FindObjectsSortMode.None);

        //To prevnet multi managers 
        if (managers.Length == 1)
        {
            return;
        }
        Debug.Log("DESTROY");

        networkSpawner.DisableTempSpawner();
        Destroy(networkSpawner);
        Destroy(gameObject);


    }


}


#endif