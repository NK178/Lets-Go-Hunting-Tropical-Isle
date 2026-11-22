using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    //public event Action onAllPlayersSpawned; 
    public int TotalPlayerCount = 1; 
    public Dictionary<CLIENT_TYPE, GameObject> playersReference = new Dictionary<CLIENT_TYPE, GameObject>();

    public static event Action onAllPlayersSpawned;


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

        if (PersistentClientDataHandler.Instance != null)
            TotalPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;

        if (NetworkManager.Singleton.IsServer && NetworkManager.Singleton.SceneManager != null)
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadCompleted;
    }

    private void OnDisable()
    {
        var nm = NetworkManager.Singleton;
        if (nm != null && nm.SceneManager != null)
            nm.SceneManager.OnLoadEventCompleted -= OnLoadCompleted;
    }

    private void OnLoadCompleted(string sceneName, LoadSceneMode mode,
                             List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {

        networkPlayerSpawner.SpawnNetworkObjects();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //if (PersistentClientDataHandler.Instance != null)
        //    TotalPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;

        //Debug.Log($"GMCOUNT: {TotalPlayerCount} REQ: {PersistentClientDataHandler.Instance.RequiredPlayerCount}");

        //if (NetworkManager.Singleton.IsServer)
        //{
        //    StartCoroutine(SetUpNetworkObjectsCoroutine(10f));
        //}
    }

    // Update is called once per frame
    void Update()
    {

    }


    //private IEnumerator SetUpNetworkObjectsCoroutine(float pollTime)
    //{
    //    float timer = 0f;
    //    while (timer < pollTime)
    //    {
    //        timer += Time.deltaTime;

    //        if (PersistentClientDataHandler.Instance == null || NetworkManager.Singleton == null)
    //            yield return null;

    //        int requiredPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;
    //        if (requiredPlayerCount == NetworkManager.Singleton.ConnectedClientsList.Count)
    //        {
    //            Debug.Log("Spawn ALL GGOGOGOG");

    //            //Will move this away if i put game manager in main menu else idk shld be fine 
    //            networkPlayerSpawner.SpawnNetworkObjects();
    //            yield break;
    //        }

    //        yield return null;
    //    }
    //}

    public void RegisterPlayer(ulong ownerId, GameObject playerObject)
    {
        Debug.Log("HOST " + NetworkManager.Singleton.IsServer);

        CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
        if (ownerId == NetworkManager.ServerClientId)
            clientType = CLIENT_TYPE.HOST;
        else
            clientType = CLIENT_TYPE.CLIENT;

        if (!playersReference.TryGetValue(clientType, out GameObject value))
        {
            playersReference.Add(clientType, playerObject);
        }
        CheckReady();
    }

    public void UnregisterPlayer(ulong ownerId, GameObject playerObject)
    {
        CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
        if (ownerId == NetworkManager.ServerClientId)
            clientType = CLIENT_TYPE.HOST;
        else
            clientType = CLIENT_TYPE.CLIENT;

        if (playersReference.TryGetValue(clientType, out GameObject value))
        {
            playersReference.Remove(clientType);
        }
    }

    //private void CheckReady()
    //{
    //    if (playersReference.Count == TotalPlayerCount)
    //    {
    //        Debug.Log("READY PLS PROCEED " + TotalPlayerCount + " " + playersReference.Count);
    //        onAllPlayersSpawned?.Invoke();
    //    }
    //}

    private bool readyFired;

    private void CheckReady()
    {
        //safety check 
        TotalPlayerCount = PersistentClientDataHandler.Instance.RequiredPlayerCount;
        if (readyFired || playersReference.Count < TotalPlayerCount) 
            return;

        readyFired = true;
        StartCoroutine(FireReadyNextFrame());
    }

    private IEnumerator FireReadyNextFrame()
    {
        //Alhamdulillah god gave me everything 
        //Ultra safety check this one line saves the entire code 
        yield return null;

        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClients.Values)
        {
            if (client.PlayerObject == null)
                Debug.Log("<color=red> PLAYER OBJECT IS NULL </color>");
        }

        Debug.Log("READY PLS PROCEED " + TotalPlayerCount + " " + playersReference.Count);
        onAllPlayersSpawned?.Invoke();
    }

    //private void StorePlayerReferences()
    //{
    //    foreach (ulong clientId in PersistentClientDataHandler.Instance.playerSessionData.Keys)
    //    {
    //        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out NetworkClient value))
    //        {
    //            GameObject player = value.PlayerObject.gameObject;
    //            CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
    //            if (value.ClientId == 0)
    //                clientType = CLIENT_TYPE.HOST; 
    //            else
    //                clientType = CLIENT_TYPE.CLIENT;

    //            playersReference.Add(clientType, player);

    //        }
    //    }
    //}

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
