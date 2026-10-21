using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;


/// <summary>
/// 
/// Recieves data from enemy manager server, send the data 
/// Is networked, will deal with the enemies entiredly locally (includes their update) 
/// </summary>
public class NetworkEnemyHandler : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyVisualRegistry visualRegistry;


    public static NetworkEnemyHandler Instance;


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


    //Only server calls this ig 

    //21/10 needa maintain a internal list to keep track of who has spawned or not, (ig just use the id?) 
    [Rpc(SendTo.Everyone)]
    public void UpdateClientEnemyRpc(byte[] packetData)
    {
        Debug.Log("SPAWNING ENEMY");


        List<EnemyPacketData> enemiesData = PacketManager.UnpackEnemies(packetData);

        
        
    }



   
}
