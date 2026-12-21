using System;
using System.Collections.Generic;
using UnityEngine;


public enum PartType
{
    OverclockedCore,
    CarbonFiberBarrel,
    GripTape,
    Scrap,
    LeadJacket
}


/// <summary>
/// TODO, SET MAX QUANTITY OF EACH ITEM IN THE THING
/// </summary>

public static class PartsInventory
{

    public static int maxItemCount = 0;

    private static Dictionary<PartType, int> partDictionary = new Dictionary<PartType, int>();

    public static void Init()
    {
        partDictionary.Clear();
        foreach (PartType p in Enum.GetValues(typeof(PartType)))
        {
            partDictionary.Add(p, 0);
        }
    }

    public static int TryGetQuantity(PartType type)
    {
        if (partDictionary.TryGetValue(type, out int value))
        {
            return value;
        }
        else
            return 0; 
    }

    //public static void AddPart(PartType type, int quantity)
    //{
    //    if (partDictionary.Count >= maxItemCount)
    //    {
    //        Debug.Log("HIT MAX INVENTORY COUNT");
    //        return; 
    //    }

    //    if (partDictionary.TryGetValue(type, out int value))
    //    {
    //        value += quantity;
    //        partDictionary[type] = value; 
    //    }
    //}

    public static void AddPart(PartType type, int quantity)
    {
        if (!partDictionary.ContainsKey(type)) return;

        int space = maxItemCount - GetCurrentItemCount();
        if (space <= 0)
        {
            Debug.Log("HIT MAX INVENTORY COUNT");
            return;
        }

        partDictionary[type] += Mathf.Min(quantity, space);
    }

    public static int GetCurrentItemCount()
    {
        int total = 0;
        foreach (var kv in partDictionary) total += kv.Value;
        return total;
    }


    public static void DebugFill(int totalItems)
    {
        var types = (PartType[])Enum.GetValues(typeof(PartType));
        for (int i = 0; i < totalItems; i++)
        {
            if (GetCurrentItemCount() >= maxItemCount) 
                break;
            AddPart(types[UnityEngine.Random.Range(0, types.Length)], 1);

        }
    }




}
