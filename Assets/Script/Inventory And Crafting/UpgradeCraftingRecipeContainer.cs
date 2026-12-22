using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeCraftingRecipe", menuName = "Weapon Upgrades/UpgradeCraftingRecipe")]
public class UpgradeCraftingRecipeContainer : ScriptableObject
{
    public List<UpgradeCraftingRecipe> recipes; 
}

[System.Serializable]
public class UpgradeCraftingRecipe 
{
    public PartType?[] recipe = new PartType?[9];
    public STATTYPE output;
    public UPGRADETIER tier; 
}



//public PartType?[] recipe = new PartType?[9];
//public STATTYPE output; 