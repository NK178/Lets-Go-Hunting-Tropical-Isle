using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeCraftingRecipe", menuName = "Weapon Upgrades/UpgradeCraftingRecipe")]
public class UpgradeCraftingRecipeContainer : ScriptableObject
{
    [Tooltip("Treat this row")]
    public List<UpgradeCraftingRecipe> recipes; 
}

[System.Serializable]
public class UpgradeCraftingRecipe 
{
    //public PartType?[] recipe = new PartType?[9];

    public OptionalPart[] recipe = new OptionalPart[9];
    public UpgradeType output;
    public UpgradeTier tier; 

    public List<PartType?> GetRecipeList()
    {
        List<PartType?> output = new List<PartType?>();

        for (int i = 0; i < recipe.Length; i++)
        {
            output.Add(recipe[i].Value);
        }

        return output; 
    }
}

[Serializable]
public struct OptionalPart
{
    public bool hasPart;
    public PartType part;

    public OptionalPart(PartType? p)
    {
        hasPart = p.HasValue;
        part = p.GetValueOrDefault();
    }

    public PartType? Value => hasPart ? part : (PartType?)null;

    // lets you treat it like PartType? everywhere
    public static implicit operator PartType?(OptionalPart o) => o.Value;
    public static implicit operator OptionalPart(PartType? p) => new OptionalPart(p);
}



//[System.Serializable]
//public struct UpgradeRecipeSlot
//{

//}

//[Serializable]
//public struct OptionalPart
//{
//    public int value; // 0 = none, otherwise (int)PartType + 1

//    public OptionalPart(PartType? p) { value = p.HasValue ? (int)p.Value + 1 : 0; }

//    public PartType? Value => value == 0 ? (PartType?)null : (PartType)(value - 1);

//    public static implicit operator PartType?(OptionalPart o) => o.Value;
//    public static implicit operator OptionalPart(PartType? p) => new OptionalPart(p);
//}