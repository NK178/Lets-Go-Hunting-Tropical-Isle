



/// <summary>
/// 
/// 22/11 CONSIDER PLACING THIS SOMEWHERE ELSE, FOR NOW THIS WILL WORK 
/// editor hanlder to help me deal with main menu to network disbaling of the network manager 
/// 
/// </summary>

using Unity.Netcode;
using UnityEngine;


public class DebugNetworkPlayerCountSyncer : NetworkBehaviour
{
    public NetworkVariable<bool> IsSolo = new NetworkVariable<bool>();

    private void Awake()
    {
        // 22/11 TODO: SET TO DEBUG MODE LATER !Debug.isDebugBuild)
        if (!Application.isEditor)
        {
            Destroy(gameObject);
            return;
        }

    }

}




///// <summary>
///// 
///// 22/11 I CAN MOVE THIS TO THE TEMP NETWORK SPAWNER INSTEAD 
///// editor hanlder to help me deal with main menu to network disbaling of the network manager 
///// 
///// </summary>


//#if UNITY_EDITOR

//using Unity.Netcode;
//using UnityEngine;


//public class DebugNetworkPlayerCountSyncer : NetworkBehaviour
//{

//    //[SerializeField] private TempNetworkSpawner networkSpawner;

//    //private void Awake()
//    //{
//    //    //basically sort between either running debug on game scene directly 
//    //    bool sessionRunning = false;
//    //    foreach (var nm in FindObjectsByType<NetworkManager>(FindObjectsSortMode.None))
//    //    {
//    //        if (nm.IsListening) { sessionRunning = true; break; }
//    //    }

//    //    if (!sessionRunning) 
//    //        return;   

//    //    networkSpawner.DisableTempSpawner();  
//    //    networkSpawner.enabled = false;       
//    //    Destroy(gameObject);
//    //}

//}


//#endif