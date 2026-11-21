using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 
/// Local game manager, only makes it network stuff more accesible but is not networked
/// </summary>
/// 


public enum CLIENT_TYPE
{
    HOST,
    CLIENT
}

//public class ClientObjectContainer
//{
//    public GameObject player;
//    public CLIENT_TYPE type; 
//}


public class GameManager : MonoBehaviour 
{

    [Header("References")]
    [SerializeField] private NetworkPlayerSpawner networkPlayerSpawner;

    public static GameManager Instance { get; private set; }

    public Dictionary<CLIENT_TYPE, GameObject> playersReference = new Dictionary<CLIENT_TYPE, GameObject>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject); 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!NetworkManager.Singleton.IsServer)
            return; 

        StartCoroutine(SetUpNetworkObjectsCoroutine(10f));
    }

    // Update is called once per frame
    void Update()
    {

    }


    private IEnumerator SetUpNetworkObjectsCoroutine(float pollTime)
    {
        float timer = 0f;
        while (timer < pollTime)
        {
            timer += Time.deltaTime;

            if (PersistentClientDataHandler.Instance == null || NetworkManager.Singleton == null)
                yield return null;

            int requiredPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;
            if (requiredPlayerCount == NetworkManager.Singleton.ConnectedClientsList.Count)
            {
                Debug.Log("Spawn ALL GGOGOGOG");

                networkPlayerSpawner.SpawnNetworkObjects();
                yield break;
            }

            yield return null;
        }
    }


    //private IEnumerator PollingForPlayerReferences(float pollTime)
    //{
    //    float timer = 0f;
    //    while (timer < pollTime)
    //    {
    //        timer += Time.deltaTime;

    //        //if (PersistentClientDataHandler.Instance == null)
    //        //    Debug.Log("THE THING IS NULL");
    //        //else
    //        //    Debug.Log("THE THING IS NOT NULL");

    //        if (PersistentClientDataHandler.Instance != null || NetworkManager.Singleton != null)
    //        {
    //            Debug.Log("CALLING");
    //            if (PersistentClientDataHandler.Instance.IsRequiredPlayerCountReached())
    //            {
    //                Debug.Log("FINALL GO");

    //                networkPlayerSpawner.SpawnNetworkObjects();
    //                yield break;
    //            }
    //        }
    //        yield return null;
    //    }
    //}



    //private IEnumerator PollingForPlayerReferences(float pollTime)
    //{
    //    float timer = 0f; 
    //    while (timer < pollTime)
    //    {
    //        timer += Time.deltaTime;
    //        if (PersistentClientDataHandler.Instance != null || NetworkManager.Singleton != null)
    //        {
    //            if (PersistentClientDataHandler.Instance.playerSessionData.Count == TEMPORARY_GetPlayerRef.TotalClientsRequired)
    //            {
    //                if (NetworkManager.Singleton.IsServer)
    //                {  
    //                    StorePlayerReferences();
    //                }

    //                yield break;
    //            }
    //        }
    //        yield return null; 
    //    }
    //}

    private void StorePlayerReferences()
    {
        foreach (ulong clientId in PersistentClientDataHandler.Instance.playerSessionData.Keys)
        {
            if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out NetworkClient value))
            {
                GameObject player = value.PlayerObject.gameObject;
                CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
                if (value.ClientId == 0)
                    clientType = CLIENT_TYPE.HOST; 
                else
                    clientType = CLIENT_TYPE.CLIENT;

                playersReference.Add(clientType, player);
                
            }
        }
    }

    //Security method if its a single player instead of multiplayer 
    public GameObject GetPlayer(CLIENT_TYPE clientType)
    {
        if (!playersReference.TryGetValue(clientType, out GameObject value))
        {
            if (playersReference.TryGetValue(CLIENT_TYPE.HOST, out GameObject value1))
                return value1;
            else
                return null; 
        }
        else
        {
            return value; 
        }


    }
}
