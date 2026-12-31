using System;
using System.Collections.Generic;
using UnityEngine;



//public interface ISlotContainer
//{
//    PartType? GetPart(int slotId);
//    void SetPart(int slotId, PartType? part);    
//    //bool CanAccept(int slotId, PartType part);   
//}


public interface ISlotContainer<T> where T : struct
{
    T? GetPart(int slotId);
    void SetPart(int slotId, T? part);

}

public class CraftingManager : MonoBehaviour, ISlotContainer<PartType>
{
    [Header("References")]
    [SerializeField] private UpgradeCraftingRecipeContainer craftingContainer;
    [SerializeField] private UpgradeDefinitionContainer upgradeContainer;

    private List<PartType?> partsOnTable = new List<PartType?>();

    public static Action<int, PartType?> OnUpdateCraftingSlots;
    public static Action<List<PartType?>> OnRefreshTable;

    public static event Action<ISlotContainer<PartType>> OnInitializeCrafting;

    ////Just gonna direct reference for now 
    //public static Action<ISlotContainer> OnInitalizeCrafting;

    public static Action<UpgradeType?, UpgradeTier> OnUpdateCraftingOutput;
    //public static Action OnClearTable; 


    private void OnEnable()
    {
        UIManager.OnCraftRequested += OnCraftRequested;
    }

    private void OnDisable()
    {
        UIManager.OnCraftRequested -= OnCraftRequested;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnInitializeCrafting?.Invoke(this);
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
    }


    private UpgradeType? currentCraftUpgrade = UpgradeType.FIRERATE;
    private UpgradeTier currentCraftTier = UpgradeTier.LOW;

    public void SetPart(int slotId, PartType? part)
    {
        partsOnTable[slotId] = part;
        //OnUpdateCraftingSlots?.Invoke(slotId, part);
        OnRefreshTable?.Invoke(partsOnTable);

        bool isValidCraft = false;
        UpgradeType? outputType = null;
        UpgradeTier upgradeTier = UpgradeTier.LOW;
        PartType?[,] currNormalizedParts = NormalizeTable(partsOnTable);
        foreach (UpgradeCraftingRecipe recipe in craftingContainer.recipes)
        {
            isValidCraft = CanCraft(recipe, currNormalizedParts);

            if (isValidCraft)
            {
                //TriggerValidCraft(recipe);
                outputType = recipe.output;
                upgradeTier = recipe.tier;
                break;
            }
            else
            {
                Debug.Log("CANT CRAFT");
            }
        }

        OnUpdateCraftingOutput?.Invoke(outputType, upgradeTier);

        currentCraftUpgrade = outputType;
        currentCraftTier = upgradeTier;
    }



    //private void TriggerValidCraft(UpgradeCraftingRecipe recipe)
    //{
    //    //call back to UI to make valid crafting 
    //    Debug.Log("Valid Craft");

    //    UpgradeType upgradeType = recipe.output;
    //    OnUpdateCraftingOutput?.Invoke(upgradeType);
    //}

    ///22/12 FIGURE OUT CRAFTING SYSTEM 
    //Idea is to make the whole thing start from top left, by taking the left most point and shifting everything up there. 
    private bool CanCraft(UpgradeCraftingRecipe crafting, PartType?[,] normalizedTable)
    {
        PartType?[,] normalizedRecipe = NormalizeTable(crafting.GetRecipeList());

        for (int i = 0; i < TableSize * TableSize; i++)
        {
            int col = i % TableSize;
            int row = i / TableSize;

            PartType? recipeType = normalizedRecipe[row, col];
            PartType? craftingType = normalizedTable[row, col];

            if (recipeType != craftingType)
                return false;
        }
        return true;
    }

    const int TableSize = 3;

    private PartType?[,] NormalizeTable(List<PartType?> table)
    {
        PartType?[,] output = new PartType?[TableSize, TableSize];
        int minR = TableSize, minC = TableSize;

        for (int i = 0; i < table.Count; i++)
        {
            PartType? type = table[i];
            if (type == null)
                continue;

            minR = Mathf.Min(minR, i / TableSize);
            minC = Mathf.Min(minC, i % TableSize);
        }

        for (int i = 0; i < table.Count; i++)
        {
            PartType? type = table[i];
            if (type == null)
                continue;

            int r = i / TableSize - minR;
            int c = i % TableSize - minC;
            output[r, c] = type;
        }

        return output;
    }


    //NEEDA SEND IT TO UPGRADE GUY BLYAT
    private void OnCraftRequested()
    {

        if (currentCraftUpgrade == null)
            return;

        if (!UpgradeManager.CanUpgrade((UpgradeType)currentCraftUpgrade, currentCraftTier))
            return;

        OnUpdateCraftingOutput?.Invoke(null, UpgradeTier.LOW);

        for (int i = 0; i < partsOnTable.Count; i++)
        {
            partsOnTable[i] = null;
        }
        OnRefreshTable?.Invoke(partsOnTable);

        //SET OWNED UPGRADE
        foreach (UpgradeDefinition def in upgradeContainer.list)
        {
            if (def.type == currentCraftUpgrade)
            {
                UpgradeManager.SetOwnedUpgrade(def, currentCraftTier);
            }
        }

        // 31/12 NOT SUPPOSED TO BE HERE
        //foreach (UpgradeDefinition def in upgradeContainer.list)
        //{
        //    if (def.type == currentCraftUpgrade)
        //    {
        //        UpgradeManager.AddUpgrade(def, currentCraftTier);
        //    }
        //}

        currentCraftUpgrade = null;
    }



    /////22/12 FIGURE OUT CRAFTING SYSTEM 
    ////Idea is to make the whole thing start from top left, by taking the left most point and shifting everything up there. 
    //private void CheckIfValidCraft(UpgradeCraftingRecipe recipe)
    //{
    //    //Make current crafting table setup top left rnow 
    //    PartType?[,] adjustedCurrParts = new PartType?[3, 3];

    //    ///*
    //    //   0 1 2
    //    //   | | |
    //    //   0,1,2 - 0
    //    //   3,4,5 - 1
    //    //   6,7,8 - 2
    //    // */

    //    //for (int i = 0; i < partsOnTable.Count; i++)
    //    //{
    //    //    PartType? type = partsOnTable[i];
    //    //    if (type == null)
    //    //        continue;

    //    //    int currColumnIndex = i % 3;
    //    //    int currRowIndex = i / 3;

    //    //    int adjustedRowIndex = currRowIndex / 2;
    //    //    int adjustedColumnIndex = currColumnIndex / 2;

    //    //    if (adjustedCurrParts[adjustedRowIndex, adjustedColumnIndex] == null)
    //    //        adjustedCurrParts[adjustedRowIndex, adjustedColumnIndex] = type;
    //    //    else
    //    //    {
    //    //        adjustedCurrParts[currRowIndex, currColumnIndex] = type;
    //    //    }
    //    //}

    //    int size = 3; 
    //    int minR = size, minC = size; 

    //    for (int i = 0; i < partsOnTable.Count; i++)
    //    {
    //        PartType? type = partsOnTable[i];
    //        if (type == null)
    //            continue;

    //        minR = Mathf.Min(minR, i / size);
    //        minC = Mathf.Min(minC, i % size);
    //    }

    //    for (int i = 0; i < partsOnTable.Count; i++)
    //    {
    //        PartType? type = partsOnTable[i];
    //        if (type == null)
    //            continue;

    //        int r = i / size - minR;
    //        int c = i % size - minC;
    //        adjustedCurrParts[r, c] = type;
    //    }





    //    var sb = new System.Text.StringBuilder();

    //    for (int i = 0; i < 3; i++)
    //    {
    //        for (int j = 0; j < 3; j++)
    //        {
    //            sb.Append(adjustedCurrParts[i, j]);
    //            if (j < 2) sb.Append(", ");
    //        }
    //        if (i < 2) sb.Append(" | "); 
    //    }

    //    string debugText = sb.ToString();
    //    Debug.Log(debugText); 

    //}

}








//using System;
//using System.Collections.Generic;
//using UnityEngine;



////public interface ISlotContainer
////{
////    PartType? GetPart(int slotId);
////    void SetPart(int slotId, PartType? part);    
////    //bool CanAccept(int slotId, PartType part);   
////}


//public interface ISlotContainer<T> where T : struct 
//{   
//    T? GetPart(int slotId);
//    void SetPart(int slotId, T? part);

//}



//public class CraftingManager : MonoBehaviour, ISlotContainer
//{
//    [Header("References")]
//    [SerializeField] private UpgradeCraftingRecipeContainer craftingContainer;
//    [SerializeField] private UpgradeDefinitionContainer upgradeContainer;

//    private List<PartType?> partsOnTable = new List<PartType?>();

//    public static Action<int, PartType?> OnUpdateCraftingSlots; 
//    public static Action<List<PartType?>> OnRefreshTable;

//    public static event Action<ISlotContainer<PartType>> OnInitializeCrafting;

//    ////Just gonna direct reference for now 
//    //public static Action<ISlotContainer> OnInitalizeCrafting;

//    public static Action<UpgradeType?, UpgradeTier> OnUpdateCraftingOutput;
//    //public static Action OnClearTable; 


//    private void OnEnable()
//    {
//        UIManager.OnCraftRequested += OnCraftRequested; 
//    }

//    private void OnDisable()
//    {
//        UIManager.OnCraftRequested -= OnCraftRequested;

//    }

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        OnInitalizeCrafting?.Invoke(this);
//        for (int i = 0; i < 9; i++)
//        {
//            partsOnTable.Add(null); 
//        }
//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }


//    public PartType? GetPart(int slotId)
//    {
//        return partsOnTable[slotId];
//    }


//    private UpgradeType? currentCraftUpgrade = UpgradeType.FIRERATE;
//    private UpgradeTier currentCraftTier = UpgradeTier.LOW;

//    public void SetPart(int slotId, PartType? part)
//    {
//        partsOnTable[slotId] = part;
//        //OnUpdateCraftingSlots?.Invoke(slotId, part);
//        OnRefreshTable?.Invoke(partsOnTable);

//        bool isValidCraft = false;
//        UpgradeType? outputType = null;
//        UpgradeTier upgradeTier = UpgradeTier.LOW;
//        PartType?[,] currNormalizedParts = NormalizeTable(partsOnTable);
//        foreach (UpgradeCraftingRecipe recipe in craftingContainer.recipes)
//        {
//            isValidCraft = CanCraft(recipe, currNormalizedParts);

//            if (isValidCraft)
//            {
//                //TriggerValidCraft(recipe);
//                outputType = recipe.output;
//                upgradeTier = recipe.tier; 
//                break; 
//            }
//            else
//            {
//                Debug.Log("CANT CRAFT");
//            }
//        }

//        OnUpdateCraftingOutput?.Invoke(outputType, upgradeTier);

//        currentCraftUpgrade = outputType; 
//        currentCraftTier = upgradeTier; 
//    }



//    //private void TriggerValidCraft(UpgradeCraftingRecipe recipe)
//    //{
//    //    //call back to UI to make valid crafting 
//    //    Debug.Log("Valid Craft");

//    //    UpgradeType upgradeType = recipe.output;
//    //    OnUpdateCraftingOutput?.Invoke(upgradeType);
//    //}

//    ///22/12 FIGURE OUT CRAFTING SYSTEM 
//    //Idea is to make the whole thing start from top left, by taking the left most point and shifting everything up there. 
//    private bool CanCraft(UpgradeCraftingRecipe crafting, PartType?[,] normalizedTable)
//    {
//        PartType?[,] normalizedRecipe = NormalizeTable(crafting.GetRecipeList());

//        for (int i = 0; i < TableSize * TableSize; i++)
//        {
//            int col = i % TableSize;
//            int row = i / TableSize;

//            PartType? recipeType = normalizedRecipe[row,col];
//            PartType? craftingType = normalizedTable[row,col];

//            if (recipeType != craftingType)
//                return false;
//        }
//        return true; 
//    }

//    const int TableSize = 3; 

//    private PartType?[,] NormalizeTable(List<PartType?> table)
//    {
//        PartType?[,] output = new PartType?[TableSize,TableSize];
//        int minR = TableSize, minC = TableSize;

//        for (int i = 0; i < table.Count; i++)
//        {
//            PartType? type = table[i];
//            if (type == null)
//                continue;

//            minR = Mathf.Min(minR, i / TableSize);
//            minC = Mathf.Min(minC, i % TableSize);
//        }

//        for (int i = 0; i < table.Count; i++)
//        {
//            PartType? type = table[i];
//            if (type == null)
//                continue;

//            int r = i / TableSize - minR;
//            int c = i % TableSize - minC;
//            output[r, c] = type;
//        }

//        return output; 
//    }


//    //NEEDA SEND IT TO UPGRADE GUY BLYAT
//    private void OnCraftRequested()
//    {

//        if (currentCraftUpgrade == null)
//            return; 

//        if (!UpgradeManager.CanUpgrade((UpgradeType)currentCraftUpgrade, currentCraftTier))
//            return; 

//        OnUpdateCraftingOutput?.Invoke(null, UpgradeTier.LOW);

//        for (int i = 0; i < partsOnTable.Count; i++)
//        {
//            partsOnTable[i] = null;
//        }
//        OnRefreshTable?.Invoke(partsOnTable);

//        foreach(UpgradeDefinition def in upgradeContainer.list)
//        {
//            if (def.type == currentCraftUpgrade)
//            { 
//                UpgradeManager.AddUpgrade(def, currentCraftTier);
//            }
//        }

//        currentCraftUpgrade = null;
//    }



//    /////22/12 FIGURE OUT CRAFTING SYSTEM 
//    ////Idea is to make the whole thing start from top left, by taking the left most point and shifting everything up there. 
//    //private void CheckIfValidCraft(UpgradeCraftingRecipe recipe)
//    //{
//    //    //Make current crafting table setup top left rnow 
//    //    PartType?[,] adjustedCurrParts = new PartType?[3, 3];

//    //    ///*
//    //    //   0 1 2
//    //    //   | | |
//    //    //   0,1,2 - 0
//    //    //   3,4,5 - 1
//    //    //   6,7,8 - 2
//    //    // */

//    //    //for (int i = 0; i < partsOnTable.Count; i++)
//    //    //{
//    //    //    PartType? type = partsOnTable[i];
//    //    //    if (type == null)
//    //    //        continue;

//    //    //    int currColumnIndex = i % 3;
//    //    //    int currRowIndex = i / 3;

//    //    //    int adjustedRowIndex = currRowIndex / 2;
//    //    //    int adjustedColumnIndex = currColumnIndex / 2;

//    //    //    if (adjustedCurrParts[adjustedRowIndex, adjustedColumnIndex] == null)
//    //    //        adjustedCurrParts[adjustedRowIndex, adjustedColumnIndex] = type;
//    //    //    else
//    //    //    {
//    //    //        adjustedCurrParts[currRowIndex, currColumnIndex] = type;
//    //    //    }
//    //    //}

//    //    int size = 3; 
//    //    int minR = size, minC = size; 

//    //    for (int i = 0; i < partsOnTable.Count; i++)
//    //    {
//    //        PartType? type = partsOnTable[i];
//    //        if (type == null)
//    //            continue;

//    //        minR = Mathf.Min(minR, i / size);
//    //        minC = Mathf.Min(minC, i % size);
//    //    }

//    //    for (int i = 0; i < partsOnTable.Count; i++)
//    //    {
//    //        PartType? type = partsOnTable[i];
//    //        if (type == null)
//    //            continue;

//    //        int r = i / size - minR;
//    //        int c = i % size - minC;
//    //        adjustedCurrParts[r, c] = type;
//    //    }





//    //    var sb = new System.Text.StringBuilder();

//    //    for (int i = 0; i < 3; i++)
//    //    {
//    //        for (int j = 0; j < 3; j++)
//    //        {
//    //            sb.Append(adjustedCurrParts[i, j]);
//    //            if (j < 2) sb.Append(", ");
//    //        }
//    //        if (i < 2) sb.Append(" | "); 
//    //    }

//    //    string debugText = sb.ToString();
//    //    Debug.Log(debugText); 

//    //}

//}
