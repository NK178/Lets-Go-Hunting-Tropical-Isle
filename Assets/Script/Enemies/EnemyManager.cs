

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;


[System.Serializable]
public enum ENEMYARCHETYPE
{
    GRASSHOPPER = 0,
    ANT,
    NUMTYPES
}


/// <summary>
/// 
/// Main manager for enemies 
/// Basically big boi is handled by the server, then all the data is being sent to the clients 
/// They will manage the visuals and wtver by the locals themselves 
/// 
/// </summary>
/// 

public class EnemyManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float tickRate = 0.05f; //20 times per second 

    [Header("Debug")]
    [SerializeField] private bool enableDebugDraw;



    //private List<EnemyPacketData> activeEnemies;

    private List<ServerEnemy> activeEnemies;

    private List<ServerEnemy> enemiesToDelete = new List<ServerEnemy>();

    private float timer = 0f;
    private bool isActive = false;

    public static EnemyManager Instance { get; private set; }

    //not too sure how to track this but for now i will store it here 
    private ushort enemyIdCount = 0;

    //Tracking the tick count for packet identificatio 
    private ushort tickCount = 0;




    ////ok idk how to get the position direclty 
    //private CarCombatManager carReference;


    private void OnEnable()
    {
        SectionManager.onWaveActive += OnWaveActive;
    }

    private void OnDisable()
    {
        SectionManager.onWaveActive -= OnWaveActive;

    }

    //private IEnumerator SearchForCarCoroutine()
    //{
    //    float ticks = 10f;
    //    float tick = 0f;
    //    while (tick < ticks)
    //    {
    //        tick += Time.deltaTime;
    //        GameObject targetObject = GameObject.FindGameObjectWithTag("Vehicle");
    //        if (targetObject != null)
    //        {
    //            if (targetObject.TryGetComponent<CarCombatManager>(out CarCombatManager value))
    //            {
    //                carReference = value;
    //                yield break;
    //            }
    //        }
    //        yield return null;
    //    }
    //}

    private void Awake()
    {
        //activeEnemies = new List<EnemyPacketData>();
        activeEnemies = new List<ServerEnemy>();

        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance);


        //StartCoroutine(SearchForCarCoroutine());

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
            enemyPacketDataList.Add(activeEnemies[i].enemyPacketData);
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


    public void DealDamageToEnemy(ushort id, int damage)
    {
        for (int i = 0; i < activeEnemies.Count; i++)
        {
            if (activeEnemies[i].enemyPacketData.id == id)
            {
                activeEnemies[i].enemyPacketData.health -= damage;



                ////TODO: DEATH CLEAN UP SOMEWHERE; 


                //Debug.Log($"ENEMY HP: { activeEnemies[i].enemyPacketData.health }" );

                //if (activeEnemies[i].enemyPacketData.health < 0)
                //{
                //    enemiesToDelete.Add(activeEnemies[i]);
                //}
            }
        }
    }

    private void HandleEnemyDeath()
    {

        if (enemiesToDelete == null || enemiesToDelete.Count == 0)
            return;

        for (int i = 0; i < enemiesToDelete.Count; i++)
        {
            ServerEnemy enemy = enemiesToDelete[i];
            NetworkEnemyHandler.Instance.EnemyDiedRpc(enemy.enemyPacketData.id);

            int idx = activeEnemies.IndexOf(enemy);
            activeEnemies[idx] = activeEnemies[activeEnemies.Count - 1];
            activeEnemies.RemoveAt(activeEnemies.Count - 1);
        }

        enemiesToDelete.Clear();
    }


    public void RequestSpawnEnemy(ENEMYARCHETYPE type, Vector3 enemyTargetOffset, Vector3 position, Quaternion rotation)
    {
        //Since i spawning from new, dont need to worry about hp and anim states for now 
        EnemyPacketData packetData = new EnemyPacketData(
            enemyIdCount,
            (byte)type,
            position,
            rotation.eulerAngles,
            0,
            10);

        enemyIdCount++;

        ServerEnemy enemyTemplate = CastIntoEnemyType(type);

        if (enemyTemplate != null)
        {
            enemyTemplate.enemyPacketData = packetData;

            GameObject carReference = GameManager.Instance.carReference;
            if (carReference == null)
                Debug.Log("NULL BLYAT");


            enemyTemplate.Init(carReference.gameObject.transform, enemyTargetOffset);
            activeEnemies.Add(enemyTemplate);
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




















//using System.Collections;
//using System.Collections.Generic;
//using Unity.Netcode;
//using UnityEngine;


//[System.Serializable]
//public enum ENEMYARCHETYPE
//{
//    GRASSHOPPER = 0, 
//    NUMTYPES
//}


///// <summary>
///// 
///// Main manager for enemies 
///// Basically big boi is handled by the server, then all the data is being sent to the clients 
///// They will manage the visuals and wtver by the locals themselves 
///// 
///// </summary>
///// 

//public class EnemyManager : MonoBehaviour
//{
//    [Header("Settings")]
//    [SerializeField] private float tickRate = 0.05f; //20 times per second 

//    [Header("Debug")]
//    [SerializeField] private bool enableDebugDraw;



//    //private List<EnemyPacketData> activeEnemies;

//    private List<ServerEnemy> activeEnemies;

//    private List<ServerEnemy> enemiesToDelete = new List<ServerEnemy>(); 

//    private float timer = 0f; 
//    private bool isActive = false; 

//    public static EnemyManager Instance { get; private set; }

//    //not too sure how to track this but for now i will store it here 
//    private ushort enemyIdCount = 0;

//    //Tracking the tick count for packet identificatio 
//    private ushort tickCount = 0;




//    //ok idk how to get the position direclty 
//    private CarCombatManager carReference; 


//    private void OnEnable()
//    {
//        SectionManager.onWaveActive += OnWaveActive;
//    }

//    private void OnDisable()
//    {
//        SectionManager.onWaveActive -= OnWaveActive;

//    }

//    private IEnumerator SearchForCarCoroutine()
//    {
//        float ticks = 10f;
//        float tick = 0f; 
//        while (tick < ticks)
//        {
//            tick += Time.deltaTime;
//            GameObject targetObject = GameObject.FindGameObjectWithTag("Vehicle");
//            if (targetObject != null)
//            {
//                if (targetObject.TryGetComponent<CarCombatManager>(out CarCombatManager value))
//                {
//                    carReference = value;
//                    yield break; 
//                }
//            }
//            yield return null; 
//        }
//    }

//    private void Awake()
//    {
//        //activeEnemies = new List<EnemyPacketData>();
//        activeEnemies = new List<ServerEnemy>();

//        if (Instance == null)
//            Instance = this;
//        else
//            Destroy(Instance);


//        StartCoroutine(SearchForCarCoroutine());        

//    }

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {


//    }


//    // Update is called once per frame
//    void FixedUpdate()
//    {
//        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer || !isActive)
//            return;

//        timer += Time.fixedDeltaTime;

//        while (timer >= tickRate)
//        {
//            UpdateAllEnemies(tickRate);
//            SendEnemyDataToClients();
//            timer -= tickRate;
//            tickCount++;
//        }

//    }


//    //// Update is called once per frame
//    //void Update()
//    //{
//    //    if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer || !isActive)
//    //        return;

//    //    timer += Time.deltaTime;

//    //    while (timer >= tickRate)
//    //    {
//    //        UpdateAllEnemies(tickRate);
//    //        SendEnemyDataToClients();
//    //        timer -= tickRate;
//    //        tickCount++;
//    //    }

//    //}

//    private void SendEnemyDataToClients()
//    {

//        byte[] headerPacket = PacketManager.PackHeader(tickCount);
//        byte[] compressedPacket = null;

//        List<EnemyPacketData> enemyPacketDataList = new List<EnemyPacketData>();
//        for (int i = 0; i < activeEnemies.Count; i++)
//        {
//            enemyPacketDataList.Add(activeEnemies[i].enemyPacketData);
//        }
//        if (enemyPacketDataList.Count > 0)
//            compressedPacket = PacketManager.PackEnemies(headerPacket, enemyPacketDataList);

//        if (compressedPacket != null)
//        {
//            NetworkEnemyHandler.Instance.UpdateClientEnemyRpc(compressedPacket);
//        }

//    }


//    //25/10 SOMETHING TO CONSIDER NEXT TIME FOR BETTER CODE
//    //FOR NOW I WILL JUST GET REFERENCE DIRECLTY 
//    //public class EnemyWorldContext
//    //{
//    //    public Transform combatTarget;     // refreshed by the manager
//    //    public Vector3 combatPosition;     // cached each tick
//    //    public Ship ship;
//    //    public float waterHeight;
//    //}


//    private void UpdateAllEnemies(float dt)
//    {

//        for (int i = 0; i < activeEnemies.Count; i++)
//        {
//            if (activeEnemies[i].enemyPacketData.health <= 0)
//            {
//                enemiesToDelete.Add(activeEnemies[i]);
//                continue; 
//            }
//            activeEnemies[i].Tick(dt);



//        }

//        HandleEnemyDeath();

//    }


//    public void DealDamageToEnemy(ushort id, int damage)
//    {
//        for(int i = 0; i < activeEnemies.Count; i++)
//        {
//            if (activeEnemies[i].enemyPacketData.id == id)
//            {
//                activeEnemies[i].enemyPacketData.health -= damage; 



//                ////TODO: DEATH CLEAN UP SOMEWHERE; 


//                //Debug.Log($"ENEMY HP: { activeEnemies[i].enemyPacketData.health }" );

//                //if (activeEnemies[i].enemyPacketData.health < 0)
//                //{
//                //    enemiesToDelete.Add(activeEnemies[i]);
//                //}
//            }
//        }
//    }

//    private void HandleEnemyDeath()
//    {

//        if (enemiesToDelete == null || enemiesToDelete.Count == 0)
//            return;

//        for (int i = 0; i < enemiesToDelete.Count; i++)
//        {
//            ServerEnemy enemy = enemiesToDelete[i];
//            NetworkEnemyHandler.Instance.EnemyDiedRpc(enemy.enemyPacketData.id);

//            int idx = activeEnemies.IndexOf(enemy);
//            activeEnemies[idx] = activeEnemies[activeEnemies.Count - 1];
//            activeEnemies.RemoveAt(activeEnemies.Count - 1);
//        }

//        enemiesToDelete.Clear(); 
//    }


//    public void RequestSpawnEnemy(ENEMYARCHETYPE type, Vector3 enemyTargetOffset,  Vector3 position, Quaternion rotation)
//    {
//        //Since i spawning from new, dont need to worry about hp and anim states for now 
//        EnemyPacketData packetData = new EnemyPacketData(
//            enemyIdCount,
//            (byte)type,
//            position,
//            rotation.eulerAngles,
//            0,
//            10);

//        enemyIdCount++;

//        ServerEnemy enemyTemplate = CastIntoEnemyType(type);

//        if (enemyTemplate != null)
//        {
//            enemyTemplate.enemyPacketData = packetData;

//            if (carReference == null)
//                Debug.Log("NULL BLYAT");


//            enemyTemplate.Init(carReference.gameObject.transform, enemyTargetOffset);
//            activeEnemies.Add(enemyTemplate);
//        }
//    }






//    //private void HandleDeathCleanUp(ServerEnemy enemy)
//    //{


//    //}


//    //private void SendEnemyDataToClients()
//    //{

//    //    byte[] headerPacket = PacketManager.PackHeader(tickCount); 
//    //    byte[] compressedPacket = PacketManager.PackEnemies(headerPacket, activeEnemies);

//    //    if (compressedPacket != null)
//    //    {
//    //        NetworkEnemyHandler.Instance.UpdateClientEnemyRpc(compressedPacket);
//    //    }


//    //}




//    //for (int i = 0; i < activeEnemies.Count; i++)
//    //{

//    //    EnemyPacketData enemyData = activeEnemies[i].enemyPacketData;
//    //    ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)enemyData.typeId;

//    //    switch (enemyType)
//    //    {

//    //        case ENEMYARCHETYPE.GRASSHOPPER:
//    //            //GrasshopperBehaviour.Debug_DoSomething(ref enemyData, time);
//    //            break;

//    //    }



//    //    //cos its struct, needa add it back 
//    //    activeEnemies[i].enemyPacketData = enemyData;
//    //}

//    //private void UpdateAllEnemies(float time)
//    //{
//    //    for (int i = 0; i < activeEnemies.Count; i++)
//    //    {

//    //        EnemyPacketData enemyData = activeEnemies[i];
//    //        ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)enemyData.typeId;

//    //        switch (enemyType)
//    //        {

//    //            case ENEMYARCHETYPE.GRASSHOPPER:
//    //                GrasshopperBehaviour.Debug_DoSomething(ref enemyData, time);
//    //                break; 

//    //        }



//    //        //cos its struct, needa add it back 
//    //        activeEnemies[i] = enemyData; 
//    //    }
//    //}


//    //public void RequestSpawnEnemy(ENEMYARCHETYPE type, Vector3 position, Quaternion rotation)
//    //{
//    //    //Since i spawning from new, dont need to worry about hp and anim states for now 
//    //    EnemyPacketData packetData = new EnemyPacketData(
//    //        enemyIdCount,
//    //        (byte)type,
//    //        position,
//    //        rotation.eulerAngles,
//    //        0,
//    //        10);

//    //    enemyIdCount++;

//    //    ServerEnemy enemyTemplate = CastIntoEnemyType(type); 

//    //    if (enemyTemplate != null)
//    //    {
//    //        enemyTemplate.enemyPacketData = packetData;

//    //        if (carReference == null)
//    //            Debug.Log("NULL BLYAT");


//    //        enemyTemplate.Init(carReference.gameObject.transform);
//    //        activeEnemies.Add(enemyTemplate);
//    //    }
//    //}


//    private ServerEnemy CastIntoEnemyType(ENEMYARCHETYPE type)
//    {
//        switch (type)
//        {
//            case ENEMYARCHETYPE.GRASSHOPPER:
//                return new GrasshopperEnemy(); 
//        }
//        return null; 
//    }

//    public void OnWaveActive(bool isWaveActive)
//    {
//        isActive = isWaveActive;
//    }



//    private void OnDrawGizmos()
//    {
//        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer || !isActive)
//            return;

//        if (!enableDebugDraw)
//            return;

//        foreach(ServerEnemy enemy in activeEnemies)
//        {
//            enemy.DrawDebug(); 
//        }
//    }




//}
