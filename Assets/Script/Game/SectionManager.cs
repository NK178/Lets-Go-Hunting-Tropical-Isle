using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;



[System.Serializable]
public class WaveData
{
    public BaseWaveFunction waveFunction;
    public List<GameObject> spawnPoints;

}

public class SectionManager : MonoBehaviour
{

    [Header("Info")]
    [SerializeField] private int sectionIndex;

    [Header("Wave Datas")]
    [SerializeField] private List<WaveData> waveDataList;

    //[SerializeField] private List<BaseWaveFunction> waveDataList;

    [Header("Debug")]
    [SerializeField] private bool debugSkipToWave;
    [SerializeField] private int indexSkipToWave; 
    //[SerializeField] private bool enableDebugText = false;


    private BaseWaveFunction currentWaveFunction;

    private int currentWaveIndex;

    private bool isSectionOver = false;


    private bool isWaveCoroutineActive = false;

    //To alert enemy manager 
    public static Action<bool> onWaveActive;

    public static Action<SectionManager> onRegsiterSection;

    public static Action<SectionManager,GAMESIGNALTYPE> onRequestSectionAction;

    // This is a safeguard incase of registeration failure in game manager 
    public static List<SectionManager> AllSections = new List<SectionManager>(); 


    public Coroutine waveFunctionCoroutine = null;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (debugSkipToWave)
        {
            currentWaveIndex = indexSkipToWave;
        }

        AllSections.Add(this); 
        onRegsiterSection?.Invoke(this);
    }

    private void OnDestroy()
    {
        AllSections.Remove(this); 
    }

    // Update is called once per frame
    void Update()
    {

        if (isSectionOver)
            return;

        if (currentWaveFunction != null)
        {
            currentWaveFunction.Process();
        }


    }

    public void StartNextWave()
    {
        if (waveFunctionCoroutine != null)
        {
            StopCoroutine(waveFunctionCoroutine);
            waveFunctionCoroutine = null;
        }

        if (currentWaveIndex >= waveDataList.Count)
            return;

        currentWaveFunction = waveDataList[currentWaveIndex].waveFunction;
        List<GameObject> objectList = waveDataList[currentWaveIndex].spawnPoints; 
        currentWaveFunction.Initialize(objectList);

        waveFunctionCoroutine = StartCoroutine(
            currentWaveFunction.SpawnRoutine(objectList, (isRunning) =>
            {
                isWaveCoroutineActive = isRunning;
            })
        );


        currentWaveIndex++;
        isSectionOver = false;
        onWaveActive?.Invoke(true); 
    }



    public void EndWave()
    {
        //if (enableDebugText)
        //    Debug.Log("END WAVE CURR INDEX: " + currentWaveIndex + " TOTAL: " + waveDataList.Count);

        if (waveFunctionCoroutine != null)
            StopCoroutine(waveFunctionCoroutine);
        waveFunctionCoroutine = null;

        if (currentWaveFunction != null)
            currentWaveFunction.Exit();
        isWaveCoroutineActive = false; 

        //to end this part 
        if (currentWaveIndex + 1 >= waveDataList.Count)
        {
            Debug.Log("SECTION IS OVER");
            isSectionOver = true;

        }
        onWaveActive?.Invoke(false);

    }

    /// <summary>
    /// 
    ///  ONLY ALLOW SERVER TO RECIEVE CKYA, to ensure the enemies states are synced correctly 
    /// </summary>
    public void ReadGameSignal(SignalContainer signalContainer)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        onRequestSectionAction?.Invoke(this, signalContainer.type); 
        //if (signalContainer.type == GAMESIGNALTYPE.START_SECTION)
        //{


        //    //StartNextWave();
        //}
        //else if (signalContainer.type == GAMESIGNALTYPE.MID_SECTION)
        //{
        //    EndWave();
        //    StartNextWave();
        //}
        //else if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        //{
        //    EndWave();
        //}
    }


    public List<GameObject> GetActiveWaveSpawnPoints()
    {
        if (currentWaveIndex >= waveDataList.Count)
            return null;

        if (waveDataList[currentWaveIndex] != null)
            return waveDataList[currentWaveIndex].spawnPoints;
        else
            return null; 
    }


    public int GetSectionIndex()
    {
        return sectionIndex;
    }

    public void SkipToWave(int index)
    {
        Debug.Log("INDEX: " + index);
        if (index >= waveDataList.Count)
            return;
        Debug.Log("YESINDEX: " + index);

        currentWaveIndex = index; 

    }
}







//using System.Collections;
//using System.Collections.Generic;
//using Unity.Netcode;
//using UnityEngine;

//public class SectionManager : MonoBehaviour
//{


//    [SerializeField] private int sectionIndex;
//    [SerializeField] private List<BaseWaveFunction> waveDataList;

//    [SerializeField] private bool enableDebugText = false;

//    private BaseWaveFunction currentWaveFunction;

//    private int currentWaveIndex;

//    private bool isSectionOver = false;


//    public IEnumerator waveFunctionCoroutine = null; 


//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }


//    private void StartNextWave()
//    {
//        //StopAllCoroutines();

//        StopCoroutine(waveFunctionCoroutine);
//        waveFunctionCoroutine = null; 
//        if (currentWaveIndex >= waveDataList.Count)
//            return;

//        currentWaveFunction = waveDataList[currentWaveIndex];

//        currentWaveFunction.Excute(this);

//        currentWaveIndex++;

//        isSectionOver = false;
//    }


///// <summary>
///// 
/////  ONLY ALLOW SERVER TO RECIEVE CKYA, to ensure the enemies states are synced correctly 
///// </summary>
//public void ReadGameSignal(GAMESIGNALTYPE type)
//{
//    if (!NetworkManager.Singleton.IsServer) return;

//    if (type == GAMESIGNALTYPE.START_SECTION)
//    {
//        StartNextWave();
//    }
//    else if (type == GAMESIGNALTYPE.MID_SECTION)
//    {
//        EndWave();
//        StartNextWave();
//    }
//    else if (type == GAMESIGNALTYPE.END_SECTION)
//    {
//        EndWave();
//    }
//}




//    private void EndWave()
//    {

//        //if (enableDebugText)
//        //    Debug.Log("END WAVE CURR INDEX: " + currentWaveIndex + " TOTAL: " + waveDataList.Count);

//        StopCoroutine(waveFunctionCoroutine);
//        waveFunctionCoroutine = null; 
//        currentWaveFunction.Exit(this);

//        //currentWaveIndex++;
//        //to end this part 
//        if (currentWaveIndex + 1 >= waveDataList.Count)
//        {
//            Debug.Log("SECTION IS OVER");
//            isSectionOver = true;
//        }
//    }


//    public void ReadGameSignal(GAMESIGNALTYPE type)
//    {
//        if (!NetworkManager.Singleton.IsServer) return;

//        if (type == GAMESIGNALTYPE.START_SECTION)
//        {
//            StartNextWave(); 
//        }
//        else if (type == GAMESIGNALTYPE.MID_SECTION)
//        {
//            EndWave();
//            StartNextWave();
//        }
//        else if (type == GAMESIGNALTYPE.END_SECTION)
//        {
//            EndWave();
//        }
//    }





//}

