using System.Collections.Generic;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.U2D.ScriptablePacker;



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
    [SerializeField] private float tickRate = 0.05f; 

    private List<EnemyPacketData> activeEnemies;

    private float timer = 0f; 
    private bool isActive = false; 

    public static EnemyManager Instance { get; private set; }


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
        if (!NetworkManager.Singleton.IsServer || !isActive)
            return; 


        timer += Time.deltaTime;

        while(timer >= tickRate)
        {
            UpdateAllEnemies(timer);
            SendEnemyDataToClients();
            timer = 0f; 
        }
        
    }

    private void SendEnemyDataToClients()
    {

        byte[] compressedPacket = PacketManager.PackEnemies(activeEnemies);


        //22/10 SOMETHING WRONG WITH THIS PACKETS BRUH 
        if (compressedPacket != null) {

            Debug.Log($"[EnemyManager] Sending packet of size: {compressedPacket.Length} bytes");
            NetworkEnemyHandler.Instance.UpdateClientEnemyRpc(compressedPacket);

        }


    }

    private void UpdateAllEnemies(float time)
    {
        for (int i = 0; i < activeEnemies.Count; i++)
        {

            EnemyPacketData enemyData = activeEnemies[i];
            ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)enemyData.id;

            switch (enemyType)
            {

                case ENEMYARCHETYPE.GRASSHOPPER:
                    GrasshopperBehaviour.Debug_DoSomething();
                    break; 

            }

        }
    }


    public void RequestSpawnEnemy(ENEMYARCHETYPE type, Vector3 position, Quaternion rotation)
    {
        //Since i spawning from new, dont need to worry about hp and anim states for now 
        EnemyPacketData packetData = new EnemyPacketData(
            (byte)type,
            position,
            rotation.eulerAngles.y,
            0,
            10);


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
