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
    }

    [SerializeField] private List<EnemyVisualData> dataList;


    private Dictionary<ENEMYARCHETYPE, EnemyVisual> dictionary; 

    public void Initialize()
    {
        dictionary = new Dictionary<ENEMYARCHETYPE, EnemyVisual>(); 

        foreach(EnemyVisualData data in dataList)
        {
            dictionary.Add(data.type, data.prefab); 
        }
    }


    public EnemyVisual GetPrefab(ENEMYARCHETYPE type)
    {
        if (dictionary.TryGetValue(type, out EnemyVisual visual))
        {
            return visual;
        }
        else
            return null; 
    }
}
