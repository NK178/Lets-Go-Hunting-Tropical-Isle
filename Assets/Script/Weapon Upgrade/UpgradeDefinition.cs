using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeDefinition", menuName = "Upgrade/UpgradeDefinition")]
public class UpgradeDefinition : ScriptableObject
{

    public UPGRADETYPE type;

    public List<UpgradeTier> tiers; 

}



[System.Serializable]
public struct PartCost
{
    public PartType part;
    public int amount; 
}

public enum PartType
{
    OverclockedCore,
    CarbonFiberBarrel, 
    GripTape, 
    Scrap, 
    LeadJacket 
}

[System.Serializable]
public class UpgradeTier
{
    public UPGRADETIER tier; 
    public float value;
    public PartCost cost; 

}

