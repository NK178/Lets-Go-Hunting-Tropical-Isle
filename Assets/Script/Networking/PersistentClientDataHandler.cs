using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// 
/// The guy that will get ref to the clients that spawn in 
/// 
/// </summary>


//For now, this will be blank basically 
[System.Serializable]
public class PlayerLobbyData
{
    public string playerName;
}

public class PersistentClientDataHandler : MonoBehaviour
{
    public static PersistentClientDataHandler Instance { get; private set; }

    public Dictionary<ulong, PlayerLobbyData> playerSessionData = new Dictionary<ulong, PlayerLobbyData>();

    ////NOW, THE MAIN INDICATOR OF 
    /// its local but it shld be fine 
    public int RequiredPlayerCount = 1; 

    //public NetworkVariable<int> RequiredPlayerCount = new NetworkVariable<int> { Value = 0 };   
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    


    //public void PersistentClientDataHandler.Instance.UpdateRequiredPlayerCount();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool IsRequiredPlayerCountReached()
    {
        Debug.Log("COUNT: " + RequiredPlayerCount);

        if (RequiredPlayerCount == playerSessionData.Count)
        {
            return true; 
        }
        else
        {
            return false; 
        }
    }
}
