using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public interface ISlotContainer
{
    PartType? GetPart(int slotId);
    void SetPart(int slotId, PartType? part);    
    //bool CanAccept(int slotId, PartType part);   
}


public class CraftingManager : MonoBehaviour, ISlotContainer
{
    [Header("References")]
    [SerializeField] private UpgradeCraftingRecipeContainer craftingContainer;

    private List<PartType?> partsOnTable = new List<PartType?>();

    //public bool CanAccept(int slotId, PartType part)
    //{
    //    throw new System.NotImplementedException();
    //}

    public static Action<int, PartType?> OnUpdateCraftingSlots; 
    public static Action<List<PartType?>> OnRefreshTable;

    //Just gonna direct reference for now 
    public static Action<ISlotContainer> OnInitalizeCrafting;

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



    public PartType? GetPart(int slotId)
    {
        return partsOnTable[slotId];
    }.

    public void SetPart(int slotId, PartType? part)
    {
        partsOnTable[slotId] = part;
        //OnUpdateCraftingSlots?.Invoke(slotId, part);
        OnRefreshTable?.Invoke(partsOnTable);


        foreach(UpgradeCraftingRecipe recipe in craftingContainer.recipes)
        {
            CheckIfValidCraft(recipe);

        }
    }

    ///22/12 FIGURE OUT CRAFTING SYSTEM 
    //Idea is to make the whole thing start from top left, by taking the left most point and shifting everything up there. 
    private void CheckIfValidCraft(UpgradeCraftingRecipe recipe)
    {
        //Make current crafting table setup top left rnow 
        PartType?[,] adjustedCurrParts = new PartType?[3, 3];

        int leftMostColumn = 0;
        int topMostRow = 0;
        int topMostRowIndex = 0;
        //index of the 3 left most parts 0,3,6
        //index of the 3 top most parts 0,1,2

        /*
           0,1,2
           3,4,5
           6,7,8    
         */
        for (int i = 0; i < partsOnTable.Count; i++)
        {
            PartType? type = partsOnTable[i];
            if (type == null)
            {
                topMostRowIndex = i + 1;
                continue;
            }

            if (topMostRowIndex >= i)
                topMostRowIndex = i;

            //float floatIndex = (float)i;

            //float leftover = floatIndex / 2f;
            //if (leftover <= 1f)
            //    topMostRow = 0;
            //else if (leftover > 1f && leftover < 2f)
            //    topMostRow = 1;
            //else if (leftover >= 2f)
            //    topMostRow = 2;
        }

    }

}
