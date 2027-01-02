
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;



[System.Serializable]
public enum ENEMYARCHETYPE
{
    GRASSHOPPER = 0,
    ANT,
    NUMTYPES
}

// 1/12 CURRENTLY THIS SYSTEM IS NOT LINKED TO THE ENEMY DAMAGE, SO MAYBE SHOULD LINK IT SOMEHOW IN THE FUTURE
[System.Serializable]
public class EnemyStatContainer
{
    public ENEMYARCHETYPE type;
    public EnemyStats stat; 
}

/// <summary>
/// 
/// 30//11 CURR VERSION ADDING BOID BEHAVIOURS 
/// 
/// Main manager for enemies l the data is being sent to the clients 
/// They will manage the visuals and wtver by the local
/// Basically big boi is handled by the server, then als themselves 
/// 
/// </summary>
/// 

public class EnemyManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float tickRate = 0.04f;

    [Header("Data")]
    [SerializeField] private List<EnemyStatContainer> statList; 

    [Header("Debug")]
    [SerializeField] private bool enableDebugDraw;

    private List<ServerEnemy> activeEnemies;

    private List<ServerEnemy> enemiesToDelete = new List<ServerEnemy>();

    private float timer = 0f;
    private bool isActive = false;

    public static EnemyManager Instance { get; private set; }

    private Dictionary<ENEMYARCHETYPE, EnemyStats> statDictionary = new Dictionary<ENEMYARCHETYPE, EnemyStats>(); 

    //not too sure how to track this but for now i will store it here 
    private ushort enemyIdCount = 0;

    //Tracking the tick count for packet identificatio 
    private ushort tickCount = 0;

    public float TickRate => tickRate;

    public static Action<ulong, int> OnPlayerKilledScoreUpdate;

    public static Action<bool> onEnemyKilled;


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
        //activeEnemies = new List<EnemyPacketData>();
        activeEnemies = new List<ServerEnemy>();

        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance);

        foreach (EnemyStatContainer container in statList)
        {
            statDictionary.Add(container.type, container.stat);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer || !isActive)
            return;

        timer += Time.fixedDeltaTime;

        while (timer >= tickRate)
        {
            UpdateAllEnemies(tickRate);
            SendEnemyDataToClients();
            timer -= tickRate;
            tickCount++;
        }

    }

    private void SendEnemyDataToClients()
    {

        byte[] headerPacket = PacketManager.PackHeader(tickCount);
        byte[] compressedPacket = null;

        List<EnemyPacketData> enemyPacketDataList = new List<EnemyPacketData>();
        for (int i = 0; i < activeEnemies.Count; i++)
        {
            //enemyPacketDataList.Add(activeEnemies[i].enemyPacketData);
            enemyPacketDataList.Add(activeEnemies[i].GetSendPacket());
        }
        if (enemyPacketDataList.Count > 0)
            compressedPacket = PacketManager.PackEnemies(headerPacket, enemyPacketDataList);

        if (compressedPacket != null)
        {
            NetworkEnemyHandler.Instance.UpdateClientEnemyRpc(compressedPacket);
        }

    }

    //25/10 SOMETHING TO CONSIDER NEXT TIME FOR BETTER CODE
    //FOR NOW I WILL JUST GET REFERENCE DIRECLTY 
    //public class EnemyWorldContext
    //{
    //    public Transform combatTarget;     // refreshed by the manager
    //    public Vector3 combatPosition;     // cached each tick
    //    public Ship ship;
    //    public float waterHeight;
    //}

    private void UpdateAllEnemies(float dt)
    {
        CalculateBoids();
        for (int i = 0; i < activeEnemies.Count; i++)
        {
            if (activeEnemies[i].enemyPacketData.health <= 0)
            {
                enemiesToDelete.Add(activeEnemies[i]);
                continue;
            }
            activeEnemies[i].Tick(dt);



        }

        HandleEnemyDeath();

    }


    //public void DealDamageToEnemy(ushort id, int damage)
    //{
    //    for (int i = 0; i < activeEnemies.Count; i++)
    //    {
    //        if (activeEnemies[i].enemyPacketData.id == id)
    //        {
    //            activeEnemies[i].enemyPacketData.health -= damage;
    //        }
    //    }
    //}

    public void DealDamageToEnemy(ulong killerId, ushort enemyId, byte hitzone, int damage)
    {
        for (int i = 0; i < activeEnemies.Count; i++)
        {
            if (activeEnemies[i].enemyPacketData.id == enemyId)
            {
                activeEnemies[i].enemyPacketData.health -= damage;

                if (activeEnemies[i].enemyPacketData.health == 0)
                {
                    AddPointsOnKill(killerId, activeEnemies[i].enemyPacketData.typeId);

                    SendKillSignalRpc(killerId, hitzone); 

                }
            }
        }
    }



    [Rpc(SendTo.ClientsAndHost)]
    private void SendKillSignalRpc(ulong killerId, byte hitzone)
    {
        if (NetworkManager.Singleton.LocalClientId != killerId)
            return;

        EnemyHitzone targetHitzone = (EnemyHitzone)hitzone;

        bool isHeadshot = false;
        if (targetHitzone == EnemyHitzone.Head)
            isHeadshot = true; 
        onEnemyKilled?.Invoke(isHeadshot);



    }


    //This not multiplayer??
    private void AddPointsOnKill(ulong killerId, byte enemyTypeId)
    {
        ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)enemyTypeId;

        EnemyStatContainer statContainer = null; 
        foreach(EnemyStatContainer container in statList)
        {
            if (container.type == enemyType)
            {
                statContainer = container;
                break; 
            }
        }

        if (statContainer != null)
            OnPlayerKilledScoreUpdate?.Invoke(killerId, statContainer.stat.score);
        //if (statContainer != null)
        //    ScoreManager.AddIndividual(killerId, statContainer.stat.score);
    }

    private void HandleEnemyDeath()
    {

        if (enemiesToDelete == null || enemiesToDelete.Count == 0)
            return;

        for (int i = 0; i < enemiesToDelete.Count; i++)
        {
            ServerEnemy enemy = enemiesToDelete[i];
            NetworkEnemyHandler.Instance.EnemyDiedRpc(enemy.enemyPacketData.id, enemy.DiedFromKill);

            int idx = activeEnemies.IndexOf(enemy);
            activeEnemies[idx] = activeEnemies[activeEnemies.Count - 1];
            activeEnemies.RemoveAt(activeEnemies.Count - 1);
            enemy.onAboutToAttack -= HandleAttackWarning;
        }

        enemiesToDelete.Clear();
    }


    public void RequestSpawnEnemy(ENEMYARCHETYPE type, Vector3 enemyTargetOffset, Vector3 position, 
                                  Quaternion rotation, EnemySetting setting = null)
    {
        int health = statDictionary[type].health;

        //Since i spawning from new, dont need to worry about hp and anim states for now 
        EnemyPacketData packetData = new EnemyPacketData(
            enemyIdCount,
            (byte)type,
            position,
            Vector3.zero,
            rotation.eulerAngles,
            0,
            health);

        enemyIdCount++;

        ServerEnemy enemyTemplate = CastIntoEnemyType(type);

        if (enemyTemplate != null)
        {
            enemyTemplate.enemyPacketData = packetData;
            enemyTemplate.onAboutToAttack += HandleAttackWarning;

            enemyTemplate.SetSetting(setting);

            GameObject carReference = GameManager.Instance.carReference;
            //if (carReference == null)
            //    Debug.Log("NULL BLYAT");
            enemyTemplate.Init(carReference.gameObject.transform, enemyTargetOffset);
            activeEnemies.Add(enemyTemplate);
        }
    }



    //public void RequestSpawnEnemy(ENEMYARCHETYPE type, Vector3 enemyTargetOffset, Vector3 position, Quaternion rotation)
    //{

    //    int health = statDictionary[type].health; 

    //    //Since i spawning from new, dont need to worry about hp and anim states for now 
    //    EnemyPacketData packetData = new EnemyPacketData(
    //        enemyIdCount,
    //        (byte)type,
    //        position,
    //        Vector3.zero,
    //        rotation.eulerAngles,
    //        0,
    //        health);

    //    enemyIdCount++;

    //    ServerEnemy enemyTemplate = CastIntoEnemyType(type);

    //    if (enemyTemplate != null)
    //    {
    //        enemyTemplate.enemyPacketData = packetData;
    //        enemyTemplate.onAboutToAttack += HandleAttackWarning;

    //        GameObject carReference = GameManager.Instance.carReference;
    //        //if (carReference == null)
    //        //    Debug.Log("NULL BLYAT");
    //        enemyTemplate.Init(carReference.gameObject.transform, enemyTargetOffset);
    //        activeEnemies.Add(enemyTemplate);
    //    }
    //}

    public void HandleAttackWarning(ushort id)
    {
        NetworkEnemyHandler.Instance.HandleEnemyAttackWarningRpc(id);

    }

    /// <summary>
    /// 30/11 TO DO I NEEDA MAKE A CONFIG FOR BOIDS AS WELL BLYAT 
    /// 
    /// </summary>
    /// 
    //gonna put some random values for now 

    //GOOD ENOUGH FOR ANTS FOR NOW
    float boidRadius = 3f;
    float weightSeperation = 0.7f;
    float weightAlignment = 0.4f;
    float weightCohesion = 0.3f;

    ////GRASSHOPPER TESTING 
    //float boidRadius = 8f;
    //float weightSeperation = 1f;
    //float weightAlignment = 0f;
    //float weightCohesion = 0.1f;

    private void CalculateBoids()
    {
        //30/11 NOT WRITING ANY CONFIG, FOR NOW, I JUST DO THIS 

        for (int i = 0; i < activeEnemies.Count; i++)
        {
            ServerEnemy e = activeEnemies[i];
            if (!e.ShouldUseBoids) continue;

           Vector3 steer = EnemyBoidUtils.Steer(e, activeEnemies, boidRadius, weightSeperation, weightAlignment, weightCohesion);

            e.boidSteer = Vector3.ClampMagnitude(steer, 1f);
        }
    }

    public void OnWaveActive(bool isWaveActive)
    {
        isActive = isWaveActive;

        if (!isActive)
        {
            ClearUpEnemies();
        }
    }

    //FOR NOW, I WILL HAVE TO DO IT LIKE THIS UNTIL I CREATE A OBJECT POOL SYSTEM 
    private void ClearUpEnemies()
    {
        ////Incase some got stuck in the process
        //List<ServerEnemy> enemiesToCleanUp = new List<ServerEnemy>();

        //enemiesToCleanUp = activeEnemies;

        //for (int i = 0; i < enemiesToDelete.Count; i++)
        //{
        //    if (!enemiesToCleanUp.Contains(enemiesToDelete[i]))
        //    {
        //        enemiesToCleanUp.Add(enemiesToDelete[i]);
        //    }
        //}
        //Debug.Log("CLEAR UP");
        NetworkEnemyHandler.Instance.CleanUpEnemiesRpc();

        activeEnemies.Clear();
        enemiesToDelete.Clear();
    }


    private ServerEnemy CastIntoEnemyType(ENEMYARCHETYPE type)
    {
        switch (type)
        {
            case ENEMYARCHETYPE.GRASSHOPPER:
                return new GrasshopperEnemy();
            case ENEMYARCHETYPE.ANT:
                return new AntEnemy();
        }
        return null;
    }

    private void OnDrawGizmos()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer || !isActive)
            return;

        if (!enableDebugDraw)
            return;

        foreach (ServerEnemy enemy in activeEnemies)
        {
            enemy.DrawDebug();
        }
    }

}































