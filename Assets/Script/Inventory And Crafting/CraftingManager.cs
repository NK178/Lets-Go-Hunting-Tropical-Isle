using System;
using System.Collections.Generic;
using UnityEngine;


public interface ISlotContainer
{
    PartType? GetPart(int slotId);
    void SetPart(int slotId, PartType? part);    
    //bool CanAccept(int slotId, PartType part);   
}


public class CraftingManager : MonoBehaviour, ISlotContainer
{

    private List<PartType?> partsOnTable = new List<PartType?>();

    //public bool CanAccept(int slotId, PartType part)
    //{
    //    throw new System.NotImplementedException();
    //}

    public static Action<int, PartType?> OnUpdateCraftingSlots; 
    public static Action<List<PartType?>> OnRefreshTable;

    //Just gonna direct reference for now 
    public static Action<ISlotContainer> OnInitalizeCrafting; 

    public PartType? GetPart(int slotId)
    {
        return partsOnTable[slotId];
    }

    public void SetPart(int slotId, PartType? part)
    {
        partsOnTable[slotId] = part;
        //OnUpdateCraftingSlots?.Invoke(slotId, part);

        OnRefreshTable?.Invoke(partsOnTable);
    }

    void Awake()
    {
        OnInitalizeCrafting?.Invoke(this); 
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 9; i++)
        {
            partsOnTable.Add(null); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
