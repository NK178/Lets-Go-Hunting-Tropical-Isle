using NUnit.Framework;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

//wld be to have some way that can auto assign all signals into this guy    

/// <summary>
/// 
/// 
/// To help handling signals through network 
/// 
/// </summary>

public class NetworkSignalManager : NetworkBehaviour
{

    [SerializeField] private List<GameSignal> allSignals; 


    public static NetworkSignalManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(Instance);  
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //public void RaiseSignalGlobally(GameSignal signal)
    //{
    //    if (!IsServer || signal == null) 
    //        return;

    //    //get the emitter 

    //    int hashId = FNVHash(signal.name);

    //    BrodcastSignalRpc(hashId);
    //}


    public void RaiseSignalGlobally(GameSignal signal, GameObject toDisable = null)
    {
        if (!IsServer || signal == null)
            return;

        string objectPathName = string.Empty;

        //get the emitter 
        if (toDisable != null)
        {
            objectPathName = GetGameObjectPath(toDisable);
        }

        int hashId = FunctionUtils.FNVHash(signal.name);

        Debug.Log("HELLO");
        BrodcastSignalRpc(hashId, objectPathName);
    }




    [Rpc(SendTo.Everyone)]
    private void BrodcastSignalRpc(int id, string objectPathName)
    {
        foreach (GameSignal signal in allSignals)
        {
            int otherId = FunctionUtils.FNVHash(signal.name);
            if (otherId == id)
            {

                Debug.Log($"RAISING SIGNAL ISSERVER: {IsServer}");
                signal.Raise();
                break; 
            }
        }

        if (!string.IsNullOrEmpty(objectPathName))
        {
            GameObject triggerObj = GameObject.Find(objectPathName);
            if (triggerObj != null)
            {
                triggerObj.SetActive(false);
            }
        }
    }


    //[Rpc(SendTo.Everyone)]
    //private void BrodcastSignalRpc(int id)
    //{
    //    foreach (GameSignal signal in allSignals)
    //    {
    //        int otherId = FNVHash(signal.name);
    //        if (otherId == id)
    //        {

    //            Debug.Log($"RAISING SIGNAL ISSERVER: {IsServer}");
    //            signal.Raise();
    //            return; 
    //        }
    //    }
    //}

    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform current = obj.transform;

        while (current.parent != null)
        {
            current = current.parent;
            path = current.name + "/" + path;
        }

        return path;
    }

    //private int FNVHash(string s)
    //{
    //    unchecked
    //    {
    //        uint hash = 2166136261;
    //        foreach (char c in s)
    //        {
    //            hash ^= c;
    //            hash *= 16777619;
    //        }
    //        return (int)hash;
    //    }
    //}

}
