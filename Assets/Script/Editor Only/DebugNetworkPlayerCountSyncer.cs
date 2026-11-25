

using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// USELESS CLASS TO DELETE
/// 23/11 To fix bruh 
/// </summary>
public class DebugNetworkPlayerCountSyncer : NetworkBehaviour
{
    //public NetworkVariable<bool> IsSolo = new NetworkVariable<bool>();
    //public bool isReady = false;
    //[SerializeField] private PersistentClientDataHandler persistentClientDataHandler;

    //private readonly HashSet<ulong> readyClients = new HashSet<ulong>();
    //private bool allReadyFired;
    //private CarPlayerDriveManager carManager; // server only


    //private void Awake()
    //{
    //    // 22/11 TODO: SET TO DEBUG MODE LATER !Debug.isDebugBuild)
    //    if (!Application.isEditor)
    //    {
    //        Destroy(gameObject);
    //        return;
    //    }

    //}

    //public override void OnNetworkSpawn()
    //{
    //    ApplyCount(IsSolo.Value);
    //    IsSolo.OnValueChanged += OnSoloChanged;
    //}

    //public override void OnNetworkDespawn()
    //{
    //    IsSolo.OnValueChanged -= OnSoloChanged;
    //}

    //private void OnSoloChanged(bool prev, bool current) => ApplyCount(current);

    //private void ApplyCount(bool isSolo)
    //{
    //    persistentClientDataHandler.RequiredPlayerCount = isSolo ? 1 : 2;
    //}

    //// Called by GameManager on every machine
    //public void ReportLocalReady()
    //{
    //    if (!IsSpawned) return;
    //    ClientReadyRpc();
    //}

    //[Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    //private void ClientReadyRpc(RpcParams rpcParams = default)
    //{
    //    readyClients.Add(rpcParams.Receive.SenderClientId);

    //    if (allReadyFired || readyClients.Count < persistentClientDataHandler.RequiredPlayerCount)
    //        return;

    //    allReadyFired = true;
    //    isReady = allReadyFired; 
    //}
}




///// <summary>
///// 
///// 22/11 CONSIDER PLACING THIS SOMEWHERE ELSE, FOR NOW THIS WILL WORK 
///// editor hanlder to help me deal with main menu to network disbaling of the network manager 
///// 
///// </summary>

//using Unity.Netcode;
//using UnityEngine;


//public class DebugNetworkPlayerCountSyncer : NetworkBehaviour
//{
//    public NetworkVariable<bool> IsSolo = new NetworkVariable<bool>();

//    private void Awake()
//    {
//        // 22/11 TODO: SET TO DEBUG MODE LATER !Debug.isDebugBuild)
//        if (!Application.isEditor)
//        {
//            Destroy(gameObject);
//            return;
//        }

//    }

//}


