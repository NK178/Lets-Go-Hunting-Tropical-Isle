
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeDefinition", menuName = "Weapon Upgrades/UpgradeDefinition")]
public class UpgradeDefinition : ScriptableObject
{
    public UpgradeType type;

    public List<UpgradeTier> upgradeTiers; 

    public float GetUpgradeValue(UPGRADETIER tier)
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


[System.Serializable]
public struct PartCost
{
    public PartType part;
    public int amount; 
}

[System.Serializable]
public class UpgradeTier
{
    public UPGRADETIER tier; 
    public float value;
    public PartCost[] cost; 

}

