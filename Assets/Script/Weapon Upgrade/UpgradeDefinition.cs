
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeDefinition", menuName = "Weapon Upgrades/UpgradeDefinition")]
public class UpgradeDefinition : ScriptableObject
{
    public UpgradeType type;

    public List<UpgradeTierValue> upgradeTiers; 

    public float GetUpgradeValue(UpgradeTier tier)
    {
        for(int i = 0; i < upgradeTiers.Count; i++)
        {
            if (upgradeTiers[i].tier == tier)
            {
                 return upgradeTiers[i].value;     
            }
        }
        return 0f; 
    }
}

//NO LONGER NEED THIS SINCE I HAVE CRAFTING 
//[System.Serializable]
//public struct PartCost
//{
//    public PartType part;
//    public int amount; 
//}

[System.Serializable]
public class UpgradeTierValue
{
    public UpgradeTier tier; 
    public float value;
    //public PartCost[] cost; 
}

