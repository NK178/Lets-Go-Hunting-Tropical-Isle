using UnityEngine;
using System.Collections.Generic;
using System.Data;

[System.Serializable]
public class CombatPositionData{
    public GameSignal signal;
    public COMBATPOS position; 
}

//based on car's forward direction 
public enum COMBATPOS { 
    BACK, 
    LEFT, 
    RIGHT
}


[CreateAssetMenu(fileName = "CombatPositionReference", menuName = "Scriptable Objects/CombatPositionReference")]
public class CombatPositionReference : ScriptableObject
{
    [SerializeField] private List<CombatPositionData> list;


    public Dictionary<int, COMBATPOS> dictionary;


    public void Initialize()
    {
        dictionary = new Dictionary<int, COMBATPOS>();
        foreach (CombatPositionData data in list)
        {
            int hashId = FunctionUtils.FNVHash(data.signal.name);

            dictionary.Add(hashId, data.position);
        }
    }


    //public void Initialize()
    //{
    //    dictionary = new Dictionary<int, COMBATPOS>();
    //    foreach (CombatPositionData data in list)
    //    {
    //        dictionary.Add(data.signal.GetInstanceID(), data.position); 
    //    }
    //}
}
