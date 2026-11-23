using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;



// 18/10 need to make one for the boss as well 

/// <summary>
/// 
/// For swarn spawning only 
/// 
/// </summary>
[CreateAssetMenu(fileName = "SwarmWaveFunction", menuName = "Scriptable Objects/SwarmWaveFunction")]
public class SwarmWaveFunction : BaseWaveFunction
{

    [Header("General")]
    [SerializeField] private ENEMYARCHETYPE enemyArchetype;

    [Header("Wave Settings")]
    [SerializeField] private float waveIntervalMax;
    [SerializeField] private float waveIntervalMin;
    [SerializeField] private float startingDelay = 0;
    [SerializeField] private int spawnDensityMax;
    [SerializeField] private int spawnDensityMin;


    [Header("Spawned Transform")]
    [SerializeField] private Vector3 spawnDeviationAxisMax;
    [SerializeField] private Vector3 axisSpawnOffset;

    [Header("Enemy Targetting")]
    [SerializeField] private Vector3 enemyTargetOffset; 

    [Header("Spawner Follow Target Movement")]
    [SerializeField] private bool followShipMovement;
    [SerializeField] private Vector3 followDirectionOffset;

    [SerializeField] private bool projectMovementOnSurface;
    [SerializeField] private string targetSurfaceTag;
    [SerializeField] private string targetSurfaceName;

    [Header("Spawner Follow Target Rotation")]
    [SerializeField] private bool followShipRotation;
    [SerializeField] private Vector3 followRotationOffset;

    //private Transform spawnPoint;
    private Transform targetTransform = null;
    private float startingPosY;

    private Transform targetSurface;
    private bool isCoroutineRunning = false;

    private float waveInterval;


    private List<GameObject> spawnPoints;


    //Fish = 1
    //Insect = 0.8


    /// <summary>
    /// 
    /// TODO WRITE A RANDOMIZER FOR THE SPAWN POINTS
    /// 
    /// </summary>
    /// 

    public override IEnumerator SpawnRoutine(List<GameObject> spawnPoints, System.Action<bool> onStateChanged)
    {
        //Need to handle network reference later ig 


        int spawnPointCount = spawnPoints.Count;

        yield return new WaitForSeconds(startingDelay);
        onStateChanged?.Invoke(true);

        while (true)
        {
            waveInterval = Random.Range(waveIntervalMin, waveIntervalMax);
            yield return new WaitForSeconds(waveInterval);

            int spawnPointIndex = Random.Range(0, spawnPoints.Count);
            Transform targetSpawnPoint = spawnPoints[spawnPointIndex].transform;

            Vector3 xOffset = targetSpawnPoint.right * axisSpawnOffset.x;
            Vector3 yOffset = targetSpawnPoint.up * axisSpawnOffset.y;
            Vector3 zOffset = targetSpawnPoint.forward * axisSpawnOffset.z;
            Vector3 spawnOffsetVector = xOffset + yOffset + zOffset;

            int spawnDensity = Random.Range(spawnDensityMin, spawnDensityMax + 1);

            Vector3 xDeviation = targetSpawnPoint.right * Random.Range(-spawnDeviationAxisMax.x, spawnDeviationAxisMax.x);
            Vector3 yDeviation = targetSpawnPoint.up * Random.Range(-spawnDeviationAxisMax.y, spawnDeviationAxisMax.y);
            Vector3 zDeviation = targetSpawnPoint.forward * Random.Range(-spawnDeviationAxisMax.z, spawnDeviationAxisMax.z);

            for (int i = 0; i < spawnDensity; i++)
            {
                float randomSpawnDelay = Random.Range(0f, 0.2f);

                //This will work for now 
                //Deviation between enemies spawned together in the same batch 
                float localDeviationFactor = 1.2f;
                Vector3 spawnDeviationVector = (xDeviation + yDeviation + zDeviation) * localDeviationFactor;
                Vector3 objectSpawnPoint = targetSpawnPoint.position + spawnDeviationVector + spawnOffsetVector;


                EnemyManager.Instance.RequestSpawnEnemy(enemyArchetype, enemyTargetOffset, objectSpawnPoint, targetSpawnPoint.rotation);

                /// DO NOT SPAWN HERE 
                ////Should optimise this later in some object pool 
                //EnemyVisual enemyVisual = Instantiate(enemyVisualPrefab, objectSpawnPoint, targetSpawnPoint.rotation);


                //EnemyManager.Instance.RequestSpawnEnemy(enemyArchetype, objectSpawnPoint, targetSpawnPoint.rotation);



                ////Needa add some stats here 
                //EnemyPacketData packetData = new EnemyPacketData(
                //    (byte)enemyArchetype,
                //    objectSpawnPoint,
                //    targetSpawnPoint.eulerAngles.y,
                //    0, 
                //    10);

                //EnemyManager.Instance.AddEnemyToList(packetData);

                yield return new WaitForSeconds(randomSpawnDelay);
            }

            //For one time spawning, stop coroutine immedietly if wave interval = 0 
            if (waveInterval == 0)
                break;
        }

        onStateChanged?.Invoke(false);
    }





    //public override IEnumerator SpawnRoutine(List<GameObject> spawnPoints, System.Action<bool> onStateChanged)
    //{
    //    //Need to handle network reference later ig 


    //    int spawnPointCount = spawnPoints.Count;

    //    yield return new WaitForSeconds(startingDelay);
    //    onStateChanged?.Invoke(true); 

    //    while (true)
    //    {
    //        waveInterval = Random.Range(waveIntervalMin, waveIntervalMax);
    //        yield return new WaitForSeconds(waveInterval);

    //        int spawnPointIndex = Random.Range(0, spawnPoints.Count);
    //        Transform targetSpawnPoint = spawnPoints[spawnPointIndex].transform;

    //        Vector3 xOffset = targetSpawnPoint.right * axisSpawnOffset.x;
    //        Vector3 yOffset = targetSpawnPoint.up * axisSpawnOffset.y;
    //        Vector3 zOffset = targetSpawnPoint.forward * axisSpawnOffset.z;
    //        Vector3 spawnOffsetVector = xOffset + yOffset + zOffset;

    //        int spawnDensity = Random.Range(spawnDensityMin, spawnDensityMax + 1);

    //        Vector3 xDeviation = targetSpawnPoint.right * Random.Range(-spawnDeviationAxisMax.x, spawnDeviationAxisMax.x);
    //        Vector3 yDeviation = targetSpawnPoint.up * Random.Range(-spawnDeviationAxisMax.y, spawnDeviationAxisMax.y);
    //        Vector3 zDeviation = targetSpawnPoint.forward * Random.Range(-spawnDeviationAxisMax.z, spawnDeviationAxisMax.z);

    //        for (int i = 0; i < spawnDensity; i++)
    //        {
    //            float randomSpawnDelay = Random.Range(0f, 0.2f);

    //            //This will work for now 
    //            //Deviation between enemies spawned together in the same batch 
    //            float localDeviationFactor = 1.2f;
    //            Vector3 spawnDeviationVector = (xDeviation + yDeviation + zDeviation) * localDeviationFactor;
    //            Vector3 objectSpawnPoint = targetSpawnPoint.position + spawnDeviationVector + spawnOffsetVector;


    //            /// DO NOT SPAWN HERE 
    //            ////Should optimise this later in some object pool 
    //            //EnemyVisual enemyVisual = Instantiate(enemyVisualPrefab, objectSpawnPoint, targetSpawnPoint.rotation);



    //            EnemyManager.Instance.RequestSpawnEnemy(enemyArchetype, objectSpawnPoint, targetSpawnPoint.rotation);



    //            ////Needa add some stats here 
    //            //EnemyPacketData packetData = new EnemyPacketData(
    //            //    (byte)enemyArchetype,
    //            //    objectSpawnPoint,
    //            //    targetSpawnPoint.eulerAngles.y,
    //            //    0, 
    //            //    10);

    //            //EnemyManager.Instance.AddEnemyToList(packetData);

    //            yield return new WaitForSeconds(randomSpawnDelay);
    //        }

    //        //For one time spawning, stop coroutine immedietly if wave interval = 0 
    //        if (waveInterval == 0)
    //            break;
    //    }

    //    onStateChanged?.Invoke(false);
    //}



    /// <summary>
    /// 
    /// TODO: HANDLE THE PROJECTION LATER 
    /// 
    /// </summary>
    public override void Initialize(List<GameObject> spawnPts)
    {
        if (spawnPts == null || spawnPts.Count == 0)
            return;

        //maybe i can go find the target points instead 
        targetTransform = GameObject.FindGameObjectWithTag("Vehicle").gameObject.transform;

        spawnPoints = spawnPts; 

        //startingPosY = spawnPoint.position.y;

        //if (projectMovementOnSurface)
        //{
        //    GameObject[] objects = GameObject.FindGameObjectsWithTag(targetSurfaceTag);
        //    foreach (GameObject obj in objects)
        //    {
        //        if (obj.name == targetSurfaceName)
        //        {
        //            targetSurface = obj.transform;

        //            //match the rotation as well hm 
        //            spawnPoint.transform.rotation = targetSurface.rotation;
        //            break;
        //        }
        //    }
        //}

        waveInterval = Random.Range(waveIntervalMin, waveIntervalMax);
    }

    public override void Process()
    {

        if (targetTransform == null)
            return;

        if (followShipMovement)
        {
            Vector3 newSpawnPosition = Vector3.zero;
            Vector3 positionFromShip = CalculatePositionWithTarget();

            //works well lol
            if (projectMovementOnSurface && targetSurface != null)
            {
                Collider surfaceColldier = targetSurface.GetComponent<Collider>();
                newSpawnPosition = surfaceColldier.ClosestPoint(positionFromShip);
            }
            else
            {
                newSpawnPosition = positionFromShip;
            }

            for (int i = 0; i < spawnPoints.Count; i++)
            {
                spawnPoints[i].transform.position = newSpawnPosition;
            }
        }

        if (followShipRotation)
        {
            //shld add rotational offsets in the future 
            //spawnPoint.rotation = targetTransform.rotation;

            for (int i = 0; i < spawnPoints.Count; i++)
            {
                spawnPoints[i].transform.rotation = targetTransform.rotation;
            }
        }
    }

    public override void Exit()
    {
        Debug.Log("WAVE OVER");

        for (int i = 0; i < spawnPoints.Count; i++)
        {
            Transform spawnParent = spawnPoints[i].transform;

            //delete all the childs 
            foreach (Transform child in spawnParent)
            {
                if (child != null)
                    Destroy(child.gameObject);
            }
        }
    }


    //TODO: SPLIT THE Y OFFSET WITH OF THIS FUNCTION TO SOMETHING ELSE, BASICALLY IT CAN ONLY HANDLE HORIZONTAL OFFSET BECAUSE IT FOLLOWS THE PARENT
    private Vector3 CalculatePositionWithTarget()
    {
        Vector3 newPosition = Vector3.zero;
        Vector3 localOffset = new Vector3(followDirectionOffset.x, 0f, followDirectionOffset.z);

        //interesting function 
        Vector3 rotatedOffset = targetTransform.TransformDirection(localOffset);

        newPosition = rotatedOffset;

        newPosition = rotatedOffset + new Vector3(targetTransform.position.x, followDirectionOffset.y, targetTransform.position.z);
        return newPosition;
    }



    //private Vector3 CalculatePositionWithShip()
    //{
    //    Vector3 newPosition = Vector3.zero;
    //    Vector3 localOffset = new Vector3(followDirectionOffset.x, followDirectionOffset.y, followDirectionOffset.z);

    //    //interesting function 
    //    Vector3 rotatedOffset = targetTransform.TransformDirection(localOffset);

    //    newPosition = rotatedOffset; 

    //    //newPosition = rotatedOffset + new Vector3(targetTransform.position.x, targetTransform., targetTransform.position.z);
    //    return newPosition;
    //}


    /// bool action event as the param hmmm....


    //private IEnumerator BeginSpawnCoroutine(SectionManager sectionManager)
    //{
    //    yield return new WaitForSeconds(startingDelay);
    //    isCoroutineRunning = true;
    //    sectionManager.StartCoroutine(SpawnerCoroutine(spawnPoint));
    //}

    //private IEnumerator SpawnerCoroutine(Transform spawnPoint)
    //{
    //    while (isCoroutineRunning)
    //    {
    //        waveInterval = Random.Range(waveIntervalMin, waveIntervalMax);
    //        yield return new WaitForSeconds(waveInterval);

    //        Vector3 xOffset = spawnPoint.right * axisSpawnOffset.x;
    //        Vector3 yOffset = spawnPoint.up * axisSpawnOffset.y;
    //        Vector3 zOffset = spawnPoint.forward * axisSpawnOffset.z;
    //        Vector3 spawnOffsetVector = xOffset + yOffset + zOffset;

    //        int spawnDensity = Random.Range(spawnDensityMin, spawnDensityMax + 1);

    //        Vector3 xDeviation = spawnPoint.right * Random.Range(-spawnDeviationAxisMax.x, spawnDeviationAxisMax.x);
    //        Vector3 yDeviation = spawnPoint.up * Random.Range(-spawnDeviationAxisMax.y, spawnDeviationAxisMax.y);
    //        Vector3 zDeviation = spawnPoint.forward * Random.Range(-spawnDeviationAxisMax.z, spawnDeviationAxisMax.z);

    //        for (int i = 0; i < spawnDensity; i++)
    //        {
    //            float randomSpawnDelay = Random.Range(0f, 0.2f);

    //            //This will work for now 
    //            //Deviation between enemies spawned together in the same batch 
    //            float localDeviationFactor = 1.2f;
    //            Vector3 spawnDeviationVector = (xDeviation + yDeviation + zDeviation) * localDeviationFactor;
    //            Vector3 objectSpawnPoint = spawnPoint.position + spawnDeviationVector + spawnOffsetVector;

    //            //Should optimise this later in some object pool 
    //            EnemyVisual enemyVisual = Instantiate(enemyVisualPrefab, objectSpawnPoint, spawnPoint.rotation);

    //            yield return new WaitForSeconds(randomSpawnDelay);
    //        }

    //        //For one time spawning, stop coroutine immedietly if wave interval = 0 
    //        if (waveInterval == 0)
    //            isCoroutineRunning = false;
    //    }

    //}


}





























//using System.Collections;
//using UnityEngine;



//// 18/10 need to make one for the boss as well 

///// <summary>
///// 
///// For swarn spawning only 
///// 
///// </summary>
//[CreateAssetMenu(fileName = "SwarmWaveFunction", menuName = "Scriptable Objects/SwarmWaveFunction")]
//public class SwarmWaveFunction : BaseWaveFunction
//{

//    [Header("References")]    
//    [SerializeField] private EnemyVisual enemyVisualPrefab;
//    [SerializeField] private string spawnPointName;


//    [Header("Wave Settings")]
//    [SerializeField] private float waveIntervalMax;
//    [SerializeField] private float waveIntervalMin;
//    [SerializeField] private float startingDelay = 0;
//    [SerializeField] private int spawnDensityMax;
//    [SerializeField] private int spawnDensityMin;


//    [Header("Spawned Transform")]
//    [SerializeField] private Vector3 spawnDeviationAxisMax;
//    [SerializeField] private Vector3 axisSpawnOffset;

//    [Header("Follow Target Movement")]
//    [SerializeField] private bool followShipMovement;
//    [SerializeField] private Vector3 followDirectionOffset;

//    [SerializeField] private bool projectMovementOnSurface;
//    [SerializeField] private string targetSurfaceTag;
//    [SerializeField] private string targetSurfaceName;

//    [Header("Follow Target Rotation")]
//    [SerializeField] private bool followShipRotation;
//    [SerializeField] private Vector3 followRotationOffset; 

//    private Transform spawnPoint;
//    private Transform shipTransform = null;
//    private float startingPosY;

//    private Transform targetSurface;
//    private bool isCoroutineRunning = false;

//    private float waveInterval; 

//    //Fish = 1
//    //Insect = 0.8

//    public override void Excute(SectionManager sectionManager)
//    {


//        //spawnPoint = sectionManager.transform.Find(spawnPointName);

//        sectionManager.StartCoroutine(BeginSpawnCoroutine(sectionManager));



//        //maybe i can go find the target points instead 
//        shipTransform = GameObject.FindGameObjectWithTag("Ship").gameObject.transform;

//        startingPosY = spawnPoint.position.y;

//        if (projectMovementOnSurface)
//        {
//            GameObject[] objects = GameObject.FindGameObjectsWithTag(targetSurfaceTag);
//            foreach (GameObject obj in objects)
//            {
//                if (obj.name == targetSurfaceName)
//                {
//                    targetSurface = obj.transform;

//                    //match the rotation as well hm 
//                    spawnPoint.transform.rotation = targetSurface.rotation;
//                    break;      
//                }
//            }
//        }

//        waveInterval = Random.Range(waveIntervalMin, waveIntervalMax);
//    }

//    public override void Exit(SectionManager sectionManager)
//    {
//        Debug.Log("WAVE OVER");

//        //delete all the childs 
//        foreach(Transform child in spawnPoint.transform)
//        {
//            if (child != null)
//                Destroy(child.gameObject);
//        }
//    }

//    public override void Process(SectionManager sectionManager)
//    {

//        if (shipTransform == null)
//            return;

//        if (followShipMovement)
//        {
//            Vector3 newSpawnPosition = Vector3.zero;
//            Vector3 positionFromShip = CalculatePositionWithShip();

//            //works well lol
//            if (projectMovementOnSurface && targetSurface != null)
//            {
//                Collider surfaceColldier = targetSurface.GetComponent<Collider>();
//                newSpawnPosition = surfaceColldier.ClosestPoint(positionFromShip);
//            }
//            else
//            {
//                newSpawnPosition = positionFromShip;
//            }

//            spawnPoint.position = newSpawnPosition;
//        }

//        if (followShipRotation)
//        {
//            //shld add rotational offsets in the future 
//            spawnPoint.rotation = shipTransform.rotation; 
//        }
//    }


//    private Vector3 CalculatePositionWithShip()
//    {
//        Vector3 newPosition = Vector3.zero;
//        Vector3 localOffset = new Vector3(followDirectionOffset.x, 0, followDirectionOffset.z);

//        //interesting function 
//        Vector3 rotatedOffset = shipTransform.TransformDirection(localOffset);

//        newPosition = rotatedOffset + new Vector3(shipTransform.position.x, startingPosY, shipTransform.position.z);
//        return newPosition;
//    }


//    private IEnumerator BeginSpawnCoroutine(SectionManager sectionManager)
//    {
//        yield return new WaitForSeconds(startingDelay);
//        isCoroutineRunning = true; 
//        sectionManager.StartCoroutine(SpawnerCoroutine(spawnPoint));
//    }

//    private IEnumerator SpawnerCoroutine(Transform spawnPoint)
//    {
//        while (isCoroutineRunning)
//        {
//            waveInterval = Random.Range(waveIntervalMin, waveIntervalMax);
//            yield return new WaitForSeconds(waveInterval);

//            Vector3 xOffset = spawnPoint.right * axisSpawnOffset.x;
//            Vector3 yOffset = spawnPoint.up * axisSpawnOffset.y;
//            Vector3 zOffset = spawnPoint.forward * axisSpawnOffset.z;
//            Vector3 spawnOffsetVector = xOffset + yOffset + zOffset;

//            int spawnDensity = Random.Range(spawnDensityMin, spawnDensityMax + 1);

//            Vector3 xDeviation = spawnPoint.right * Random.Range(-spawnDeviationAxisMax.x, spawnDeviationAxisMax.x);
//            Vector3 yDeviation = spawnPoint.up * Random.Range(-spawnDeviationAxisMax.y, spawnDeviationAxisMax.y);
//            Vector3 zDeviation = spawnPoint.forward * Random.Range(-spawnDeviationAxisMax.z, spawnDeviationAxisMax.z);

//            for (int i = 0; i < spawnDensity; i++)
//            {
//                float randomSpawnDelay = Random.Range(0f, 0.2f);

//                //This will work for now 
//                //Deviation between enemies spawned together in the same batch 
//                float localDeviationFactor = 1.2f;  
//                Vector3 spawnDeviationVector = (xDeviation + yDeviation + zDeviation) * localDeviationFactor;
//                Vector3 objectSpawnPoint = spawnPoint.position + spawnDeviationVector + spawnOffsetVector;

//                //Should optimise this later in some object pool 
//                EnemyVisual enemyVisual = Instantiate(enemyVisualPrefab, objectSpawnPoint, spawnPoint.rotation);

//                yield return new WaitForSeconds(randomSpawnDelay); 
//            }

//            //For one time spawning, stop coroutine immedietly if wave interval = 0 
//            if (waveInterval == 0)
//                isCoroutineRunning = false;
//        }

//    }



//}
