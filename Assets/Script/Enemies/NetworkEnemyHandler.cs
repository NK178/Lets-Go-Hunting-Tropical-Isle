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
    [SerializeField] private VFXPoolConfig enemyGoopConfig;
    [SerializeField] private EnemyVisualRegistry visualRegistry;

    //[Header("Debug")]
    //[SerializeField] private bool enableDebugDraw;


    private Dictionary<ushort, EnemyVisual> internalTrackingList; 

    public static NetworkEnemyHandler Instance;

    //private List<EnemyVisual> internalTrackingList;

    private int lastTick = -1;
    private int tickWraps = 0;
    private float clockOffset;
    private bool hasOffset;


    private void OnEnable()
    {
        EnemyManager.OnPlayerKilledScoreUpdate += OnPlayerKilledEnemy;
    }

    private void OnDisable()
    {
        EnemyManager.OnPlayerKilledScoreUpdate -= OnPlayerKilledEnemy;
    }

    private void OnPlayerKilledEnemy(ulong killerId, int score)
    {
        AddPointsOnKillRpc(killerId, score); 
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AddPointsOnKillRpc(ulong killerId, int enemyDeathScore)
    {
        ScoreManager.AddIndividual((int)killerId, enemyDeathScore);
    }

    private float ToSnapTime(ushort tick)
    {
        if (lastTick >= 0 && tick < lastTick - 30000) tickWraps++;   // ushort wrapped
        lastTick = tick;

        float serverTime = (tickWraps * 65536 + tick) * EnemyManager.Instance.TickRate;
        float sample = Time.time - serverTime;

        if (!hasOffset) { clockOffset = sample; hasOffset = true; }
        else clockOffset = Mathf.Lerp(clockOffset, sample, 0.02f);   // smooths out arrival jitter

        return serverTime + clockOffset;
    }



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
            EnemyPoolConfig config = visualRegistry.GetConfig(type);

            if (refPrefab != null && config != null)
            {
                PoolRegistry.CreateNewPool(refPrefab, config.settings.prewarm, config.settings.maxSize);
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



    ////21/10 needa maintain a internal list to keep track of who has spawned or not, (ig just use the id?) 


    private List<EnemyPacketData> enemiesData = new List<EnemyPacketData>();

    [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
    public void UpdateClientEnemyRpc(byte[] packetData)
    {

        byte[] unpackedPacket = PacketManager.UnpackHeader(packetData, out ushort currentTick);

        //Debug.Log($"CURRENT TICK {currentTick}");

        enemiesData = PacketManager.UnpackEnemies(unpackedPacket);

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
                float snapTime = ToSnapTime(currentTick);

                enemyVisual.RecieveData(newEnemyData, snapTime);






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


        hasOffset = false; lastTick = -1; tickWraps = 0;
    }

    [Rpc(SendTo.Everyone)]
    public void EnemyDiedRpc(ushort deleteId, bool diedFromKill)
    {
        if (internalTrackingList.TryGetValue(deleteId, out EnemyVisual enemyVisual))
        {
            internalTrackingList.Remove(deleteId);

            // 7/12 MAYBE SHLD CYCLE PARTICLES HERE IN THE FUTURE
            //Play the death anim

            if (diedFromKill)
            {
                GameObject instance = VFXHandler.Instance.PlayEffect(enemyGoopConfig);
                instance.transform.position = enemyVisual.gameObject.transform.position;
                instance.transform.rotation = enemyVisual.gameObject.transform.rotation;
            }

            enemyVisual.PlayDeathAnimation();
            CleanUpEnemy(enemyVisual);
        }

    }



    //[Rpc(SendTo.Everyone)]
    //public void EnemyDiedRpc(ushort deleteId)
    //{
    //    if (internalTrackingList.TryGetValue(deleteId, out EnemyVisual enemyVisual))
    //    {
    //        internalTrackingList.Remove(deleteId);

    //        // 7/12 MAYBE SHLD CYCLE PARTICLES HERE IN THE FUTURE
    //        //Play the death anim
    //        GameObject instance = VFXHandler.Instance.PlayEffect(enemyGoopConfig);
    //        instance.transform.position = enemyVisual.gameObject.transform.position;
    //        instance.transform.rotation = enemyVisual.gameObject.transform.rotation;

    //        enemyVisual.PlayDeathAnimation();
    //        CleanUpEnemy(enemyVisual);
    //    }

    //}

    private void CleanUpEnemy(EnemyVisual enemyVisual)
    {
        enemyVisual.OnDeathAnimComplete += () =>
        {
            if (enemyVisual.TryGetComponent<PooledTag>(out PooledTag poolTag))
            {
                poolTag.ReturnToPool();
            }
        };


    }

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


    public void HandleEnemyTakeDamage(EnemyVisual target, ulong playerId, byte hitzone,  int damage)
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
        {
            //ulong playerId = NetworkManager.Singleton.LocalClientId;

            //TODO: EXTRA DAMAGE IF HIT HEAD 

            EnemyManager.Instance.DealDamageToEnemy(playerId, targetId, hitzone, damage);

        }
    }



    //public void HandleEnemyTakeDamage(EnemyVisual target, int damage)
    //{
    //    bool isEnemyIdFound = false;
    //    ushort targetId = 0; 
    //    foreach (KeyValuePair<ushort, EnemyVisual> pair in internalTrackingList)
    //    {
    //        if (target == pair.Value)
    //        {
    //            targetId = pair.Key;
    //            isEnemyIdFound = true;
    //            break; 
    //        }
    //    }

    //    if (isEnemyIdFound)
    //    {
    //        ulong playerId = NetworkManager.Singleton.LocalClientId;
    //        EnemyManager.Instance.DealDamageToEnemy(playerId, targetId, damage);

    //    }
    //}

    [Rpc(SendTo.ClientsAndHost)]
    public void HandleEnemyAttackWarningRpc(ushort id)
    {
        if (TryGetVisual(id, out EnemyVisual visual)){
            visual.TriggerAttackWarning();
        }
    }

    public bool TryGetVisual(ushort id, out EnemyVisual visual)
    {
        return internalTrackingList.TryGetValue(id, out visual);
    }

    public bool TryGetId(EnemyVisual visual, out ushort id)
    {
        foreach (var pair in internalTrackingList)
            if (pair.Value == visual) { id = pair.Key; return true; }
        id = 0;
        return false;
    }


}
