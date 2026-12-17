using System;
using System.Collections.Generic;



public enum PartType
{
    OverclockedCore,
    CarbonFiberBarrel,
    GripTape,
    Scrap,
    LeadJacket
}


public static class PartsInventory
{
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

    public static void AddPart(PartType type, int quantity)
    {
        if (partDictionary.TryGetValue(type, out int value))
        {
            value += quantity;
            partDictionary[type] = value; 
        }
    }


}
