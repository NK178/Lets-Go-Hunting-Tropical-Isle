using System;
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

    //[Header("Debug")]
    //[SerializeField] private bool enableDebugDraw;


    private Dictionary<ushort, EnemyVisual> internalTrackingList; 

    public static NetworkEnemyHandler Instance;

    //private List<EnemyVisual> internalTrackingList;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance);

        //internalTrackingList = new List<EnemyVisual>();

        internalTrackingList = new Dictionary<ushort, EnemyVisual>();

        visualRegistry.Initialize();

        //after visual registry updated 
        foreach (ENEMYARCHETYPE type in Enum.GetValues(typeof(ENEMYARCHETYPE)))
        {
            if (type == ENEMYARCHETYPE.NUMTYPES)
                break; 

            //Debug.Log("TYPE: " + type.ToString());
            //if (visualRegistry == null)
            //    Debug.Log("SON");

            //if (visualRegistry.GetPrefab(type) == null)
            //    Debug.Log("WHAT WRONG WITHU ");

            //if (visualRegistry.GetPrefab(type).gameObject == null)
            //    Debug.Log("??");

            GameObject refPrefab = visualRegistry.GetPrefab(type).gameObject;
            BasePoolConfig config = visualRegistry.GetConfig(type);

            if (refPrefab != null && config != null)
            {
                PoolRegistry.CreateNewPool(refPrefab, config.poolSettings.prewarm, config.poolSettings.maxSize);
            }
        }

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    //21/10 needa maintain a internal list to keep track of who has spawned or not, (ig just use the id?) 
    [Rpc(SendTo.Everyone)]
    public void UpdateClientEnemyRpc(byte[] packetData)
    {

        byte[] unpackedPacket = PacketManager.UnpackHeader(packetData, out ushort currentTick);

        //Debug.Log($"CURRENT TICK {currentTick}");

        List<EnemyPacketData> enemiesData = PacketManager.UnpackEnemies(unpackedPacket);

        for (int i = 0; i < enemiesData.Count; i++)
        {
            EnemyPacketData newEnemyData = enemiesData[i];
            ushort targetId = newEnemyData.id;

            //If not tracked yet, spawn it in 
            if (!internalTrackingList.ContainsKey(targetId))
            {
                CreateEnemyInstance(newEnemyData);
            }


            if (internalTrackingList.TryGetValue(targetId, out EnemyVisual enemyVisual))
            {

                enemyVisual.RecieveData(newEnemyData); 







                //enemyVisual.Tick(newEnemyData, Time.deltaTime); 
                //Update enemy here

                //enemyVisual

                //enemyVisual.transform.position = newEnemyData.position; 

                //enemyVisual.transform.rotation = Quaternion.Euler(enemyVisual.transform.eulerAngles.x,
                //                                                  newEnemyData.yawRotation,
                //                                                  enemyVisual.transform.eulerAngles.z);

            }

        }
    }

    //[Rpc(SendTo.ClientsAndHost)]
    //private void CleanUpEnemiesRpc()
    //{

    //}


    //TODO OBEJCT POOLING
    [Rpc(SendTo.ClientsAndHost)]
    public void CleanUpEnemiesRpc()
    {
        foreach(EnemyVisual visual in internalTrackingList.Values)
        {
            //Destroy(visual.gameObject); 

            if (visual.TryGetComponent<PooledTag>(out PooledTag poolTag))
            {
                poolTag.ReturnToPool();
            }

        }
        internalTrackingList.Clear();
    }

    [Rpc(SendTo.Everyone)]
    public void EnemyDiedRpc(ushort deleteId)
    {
        if (internalTrackingList.TryGetValue(deleteId, out EnemyVisual enemyVisual))
        {
            internalTrackingList.Remove(deleteId);

            //Play the death anim

            enemyVisual.PlayDeathAnimation();
            CleanUpEnemy(enemyVisual);
        }

    }

    private void CleanUpEnemy(EnemyVisual enemyVisual)
    {

        enemyVisual.OnDeathAnimComplete += () =>
        {

            //Destroy(enemyVisual.gameObject);

            if (enemyVisual.TryGetComponent<PooledTag>(out PooledTag poolTag))
            {
                Debug.Log("DIED: " + enemyVisual.name);
                poolTag.ReturnToPool();
            }
        };


    }



    ////TODO OBEJCT POOLING
    //private void CleanUpEnemy(EnemyVisual enemyVisual)
    //{

    //    enemyVisual.OnDeathAnimComplete += () =>
    //    {
    //        Debug.Log("DIED: " + enemyVisual.name);

    //        Destroy(enemyVisual.gameObject);
    //    };


    //}



    //[Rpc(SendTo.Everyone)]
    //public void EnemyDiedRpc(ushort deleteId)
    //{
    //    if (internalTrackingList.TryGetValue(deleteId, out EnemyVisual enemyVisual)){

    //        internalTrackingList.Remove(deleteId);

    //        CleanUpEnemy(enemyVisual);

    //        Debug.Log("DIED: " + deleteId); 

    //        //TODO: DO LIKE DEATH ANIMATIONS HERE 
    //    }

    //}





    //private void CreateEnemyInstance(EnemyPacketData enemyData)
    //{
    //    ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)enemyData.typeId;
    //    EnemyVisual enemyVisualPrefab = visualRegistry.GetPrefab(enemyType);

    //    //TODO: NEEDA SET PROPER PARENT HERE, GOTTTA FIND PARENT SOMEWHERE 
    //    if (enemyVisualPrefab != null)
    //    {
    //        EnemyVisual instance = Instantiate(enemyVisualPrefab, Vector3.zero, Quaternion.identity);
    //        internalTrackingList.Add(enemyData.id, instance);
    //    }
    //}




    private void CreateEnemyInstance(EnemyPacketData enemyData)
    {
        ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)enemyData.typeId;
        EnemyVisual enemyVisualPrefab = visualRegistry.GetPrefab(enemyType);


        GameObject instance = PoolRegistry.Get(enemyVisualPrefab.gameObject);
        EnemyVisual visualInstance = instance.GetComponent<EnemyVisual>();  
        // 29/11 TODO: NEEDA SET PROPER PARENT HERE, GOTTTA FIND PARENT SOMEWHERE 
        if (visualInstance != null)
        {
            //EnemyVisual instance = Instantiate(enemyVisualPrefab, Vector3.zero, Quaternion.identity);
            internalTrackingList.Add(enemyData.id, visualInstance);
        }
    }


    public void HandleEnemyTakeDamage(EnemyVisual target, int damage)
    {
        bool isEnemyIdFound = false;
        ushort targetId = 0; 
        foreach (KeyValuePair<ushort, EnemyVisual> pair in internalTrackingList)
        {
            if (target == pair.Value)
            {
                targetId = pair.Key;
                isEnemyIdFound = true;
                break; 
            }
        }

        if (isEnemyIdFound) 
            EnemyManager.Instance.DealDamageToEnemy(targetId, damage); 
    }

    //private void OnDrawGizmos()
    //{
    //    if (!enableDebugDraw)
    //        return; 

    //    //foreach(EnemyVisual visual in internalTrackingList.Values)
    //    //{
    //    //    visual.D
    //    //}
    //}




    ////21/10 needa maintain a internal list to keep track of who has spawned or not, (ig just use the id?) 
    //[Rpc(SendTo.Everyone)]
    //public void UpdateClientEnemyRpc(byte[] packetData)
    //{
    //    List<EnemyPacketData> enemiesData = PacketManager.UnpackEnemies(packetData);

    //    for (int i = 0; i < enemiesData.Count; i++)
    //    {

    //        //if exist, just update else add 

    //        EnemyPacketData newEnemyData = enemiesData[i];
    //        ushort targetId = newEnemyData.id;

    //        if (!internalTrackingList.ContainsKey(targetId))
    //        {
    //            ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)newEnemyData.typeId;
    //            EnemyVisual enemyVisualPrefab = visualRegistry.GetPrefab(enemyType);

    //            //TODO: NEEDA SET PROPER PARENT HERE, GOTTTA FIND PARENT SOMEWHERE 
    //            if (enemyVisualPrefab != null)
    //            {
    //                EnemyVisual instance = Instantiate(enemyVisualPrefab, Vector3.zero, Quaternion.identity);
    //                internalTrackingList.Add(newEnemyData.id, instance);
    //            }
    //        }


    //        if (internalTrackingList.TryGetValue(targetId, out EnemyVisual enemyVisual)){


    //            //Update enemy here

    //            //enemyVisual
    //        }

    //    }
    //}




    ////Only server calls this ig 

    ////21/10 needa maintain a internal list to keep track of who has spawned or not, (ig just use the id?) 
    //[Rpc(SendTo.Everyone)]
    //public void UpdateClientEnemyRpc(byte[] packetData)
    //{

    //    Debug.Log("SPAWNING ENEMY" + packetData.Length);


    //    List<EnemyPacketData> enemiesData = null; 

    //    try
    //    {
    //        enemiesData = PacketManager.UnpackEnemies(packetData);
    //    }
    //    //using (EndOfStreamException ex)
    //    //{
    //    //    Debug.LogError($"[NetworkEnemyHandler] Truncated packet received in UpdateClientEnemyRpc: {ex.Message}");
    //    //}
    //    catch (System.Exception ex)
    //    {
    //        Debug.LogError($"[NetworkEnemyHandler] Failed to parse enemy packet: {ex}");
    //        return; 
    //    }


    //    for (int i = 0; i < enemiesData.Count; i++) {

    //        EnemyPacketData newEnemyData = enemiesData[i];
    //        //for (int j = 0; j < internalTrackingList.Count; j++)
    //        //{
    //        //    //TODO: shld change to track with Id instead, or use a hashmap or something better lol
    //        //    if (internalTrackingList[j].id == newEnemyData.id)
    //        //    {

    //        //    }
    //        //}


    //        ENEMYARCHETYPE enemyType = (ENEMYARCHETYPE)newEnemyData.typeId;

    //        EnemyVisual enemyVisualPrefab = visualRegistry.GetPrefab(enemyType);

    //        //TODO: NEEDA SET PROPER PARENT HERE, GOTTTA FIND PARENT SOMEWHERE 
    //        if (enemyVisualPrefab != null)
    //        {
    //            EnemyVisual instance = Instantiate(enemyVisualPrefab, Vector3.zero, Quaternion.identity);
    //            internalTrackingList.Add(instance);

    //        }
    //    }


    //    //foreach (EnemyPacketData data in enemiesData)
    //    //{
    //    //    data.PrintData();
    //    //}



    //}







    ////Only server calls this ig 

    ////21/10 needa maintain a internal list to keep track of who has spawned or not, (ig just use the id?) 
    //[Rpc(SendTo.Everyone)]
    //public void UpdateClientEnemyRpc(byte[] packetData)
    //{

    //    //if (packetData.Length == 0)
    //    //    return;

    //    Debug.Log("SPAWNING ENEMY" + packetData.Length);


    //    List<EnemyPacketData> enemiesData = PacketManager.UnpackEnemies(packetData);


    //    foreach (EnemyPacketData data in enemiesData)
    //    {
    //        data.PrintData(); 
    //    }



    //}




}
