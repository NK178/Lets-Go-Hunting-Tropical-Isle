using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 
/// Stores the visual reference for enemies
/// Gonna be used by da Netowrk Enemy Handler 
/// 
/// </summary>

[CreateAssetMenu(fileName = "EnemyVisualRegistry", menuName = "Scriptable Objects/EnemyVisualRegistry")]
public class EnemyVisualRegistry : ScriptableObject
{

    [System.Serializable]
    public struct EnemyVisualData
    {
        public ENEMYARCHETYPE type;
        public EnemyVisual prefab;
        public EnemyPoolConfig config;
    }

    [SerializeField] private List<EnemyVisualData> dataList;


    private Dictionary<ENEMYARCHETYPE, EnemyVisualData> dictionary;

    public void Initialize()
    {
        dictionary = new Dictionary<ENEMYARCHETYPE, EnemyVisualData>();

        foreach (EnemyVisualData data in dataList)
        {
            dictionary.Add(data.type, data);
        }
    }



    public EnemyVisual GetPrefab(ENEMYARCHETYPE type)
    {
        if (dictionary.TryGetValue(type, out EnemyVisualData data))
        {
            return data.prefab;
        }
        else
            return null;
    }


    //public EnemyVisual GetPrefab(ENEMYARCHETYPE type)
    //{
    //    if (dictionary.TryGetValue(type, out EnemyVisualData data))
    //    {
    //        return data.prefab;
    //    }
    //    else
    //    {
    //        Debug.Log("????");
    //        return null;
    //    }

    //}


    public EnemyPoolConfig GetConfig(ENEMYARCHETYPE type)
    {
        if (dictionary.TryGetValue(type, out EnemyVisualData data))
        {
            return data.config;
        }
        else
            return null;
    }
    
}










//using NUnit.Framework;
//using System.Collections.Generic;
//using UnityEngine;


///// <summary>
///// 
///// Stores the visual reference for enemies
///// Gonna be used by da Netowrk Enemy Handler 
///// 
///// </summary>

//[CreateAssetMenu(fileName = "EnemyVisualRegistry", menuName = "Scriptable Objects/EnemyVisualRegistry")]
//public class EnemyVisualRegistry : ScriptableObject
//{

//    [System.Serializable]
//    public struct EnemyVisualData
//    {
//        public ENEMYARCHETYPE type;
//        public EnemyVisual prefab;
//        public ScriptableObject config; 
//    }

//    [SerializeField] private List<EnemyVisualData> dataList;


//    private Dictionary<ENEMYARCHETYPE, EnemyVisualData> dictionary; 

//    public void Initialize()
//    {
//        dictionary = new Dictionary<ENEMYARCHETYPE, EnemyVisual>(); 

//        foreach(EnemyVisualData data in dataList)
//        {
//            dictionary.Add(data.type, data.prefab); 
//        }
//    }


//    public EnemyVisual GetPrefab(ENEMYARCHETYPE type)
//    {
//        if (dictionary.TryGetValue(type, out EnemyVisual visual))
//        {
//            return visual;
//        }
//        else
//            return null; 
//    }


//    public 
//}
