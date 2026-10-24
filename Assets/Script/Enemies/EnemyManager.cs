using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;



[System.Serializable]
public enum ENEMYARCHETYPE
{
    GRASSHOPPER = 0, 
    NUMTYPES
}


/// <summary>
/// 
/// Main manager for enemies 
/// Basically big boi is handled by the server, then all the data is being sent to the clients 
/// They will manage the visuals and wtver by the locals themselves 
/// 
/// </summary>

public class EnemyManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float tickRate = 0.05f; //20 times per second 

    private List<EnemyPacketData> activeEnemies;

    private float timer = 0f; 
    private bool isActive = false; 

    public static EnemyManager Instance { get; private set; }

    //not too sure how to track this but for now i will store it here 
    private ushort enemyIdCount = 0;

    //Tracking the tick count for packet identificatio 
    private ushort tickCount = 0; 


    private void OnEnable()
    {
        SectionManager.onWaveActive += OnWaveActive;
    }

    private void OnDisable()
    {
        SectionManager.onWaveActive -= OnWaveActive;

    }

    private void Awake()
    {
        activeEnemies = new List<EnemyPacketData>();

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
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer || !isActive)
            return;


        timer += Time.deltaTime;

        while (timer >= tickRate)
        {
            UpdateAllEnemies(timer);
            SendEnemyDataToClients();
            timer = 0f;
            tickCount++;
        }

    }

    private void SendEnemyDataToClients()
    {

        byte[] headerPacket = PacketManager.PackHeader(tickCount); 
        byte[] compressedPacket = PacketManager.PackEnemies(headerPacket, activeEnemies);


        //22/10 SOMETHING WRONG WITH THIS PACKETS BRUH 
        if (compressedPacket != null)
        {
            Debug.Log($"[EnemyManager] Sending packet of size: {compressedPacket.Length} bytes");
            NetworkEnemyHandler.Instance.UpdateClientEnemyRpc(compressedPacket);

        }


    }



    //private void SendEnemyDataToClients()
    //{

    //    byte[] compressedPacket = PacketManager.PackEnemies(activeEnemies);


    //    //22/10 SOMETHING WRONG WITH THIS PACKETS BRUH 
    //    if (compressedPacket != null) {

    //        Debug.Log($"[EnemyManager] Sending packet of size: {compressedPacket.Length} bytes");
    //        NetworkEnemyHandler.Instance.UpdateClientEnemyRpc(compressedPacket);

    //    }


    //}

    private void UpdateAllEnemies(float time)
    {
        for (int i = 0; i < activeEnemies.Count; i++)
        {

            EnemyPacketData enemyData = activeEnemies[i];
            ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)enemyData.typeId;

            switch (enemyType)
            {

                case ENEMYARCHETYPE.GRASSHOPPER:
                    GrasshopperBehaviour.Debug_DoSomething(ref enemyData, time);
                    break; 

            }



            //cos its struct, needa add it back 
            activeEnemies[i] = enemyData; 
        }
    }


    public void RequestSpawnEnemy(ENEMYARCHETYPE type, Vector3 position, Quaternion rotation)
    {
        //Since i spawning from new, dont need to worry about hp and anim states for now 
        EnemyPacketData packetData = new EnemyPacketData(
            enemyIdCount,
            (byte)type,
            position,
            rotation.eulerAngles.y,
            0,
            10);

        enemyIdCount++;
        activeEnemies.Add(packetData); 
    }


    public void OnWaveActive(bool isWaveActive)
    {
        isActive = isWaveActive;
    }




    //public void AddEnemyToList(EnemyPacketData enemyData)
    //{
    //    Debug.Log("ADDING AS A ENEMY");
    //    activeEnemies.Add(enemyData);
    //}



}
