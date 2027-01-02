
using System;
using System.Collections.Generic;
using UnityEngine;

//TO MOVE ELSEWHERE
public enum UpgradeType
{
    FIRERATE,
    LENIENCY,
    RELOAD,
    AMMO,
    CRIT
}

public enum UpgradeTier
{
    LOW,
    HIGH
}

public struct UpgradeData
{
    public UpgradeType type;
    public UpgradeTier tier; 

    //public UpgradeData(UpgradeType type, UpgradeTier tier)
    //{
    //    this.type = type;
    //    this.tier = tier; 
    //}
}

//idk if i shld put here 
public class WeaponStats
{
    public float baseFireRate = 0.12f;         
    public float baseHeadshotLeniency = 0f; 
    public float baseReloadTime = 0.5f;        
    public int baseMagazineSize = 30;
    public float baseCritMultiplier = 2f;

    public float percentFireRate;
    public float percentHeadshotLeniency;   
    public float percentReloadSpeed;
    public float percentMoreAmmo;
    public float percentCriticalDmg;

    public float FireRate => baseFireRate * (1f + percentFireRate);
    public float HeadshotLeniency => baseHeadshotLeniency * (1f + percentHeadshotLeniency);
    public float ReloadTime => baseReloadTime / (1f + percentReloadSpeed);
    public int MagazineSize => Mathf.RoundToInt(baseMagazineSize * (1f + percentMoreAmmo));
    public float CritMultiplier => baseCritMultiplier * (1f + percentCriticalDmg);

    public void SetBonus(UpgradeType stat, float value)
    {
        switch (stat)
        {
            case UpgradeType.FIRERATE: percentFireRate = value; break;
            case UpgradeType.LENIENCY: percentHeadshotLeniency = value; break;
            case UpgradeType.RELOAD: percentReloadSpeed = value; break;
            case UpgradeType.AMMO: percentMoreAmmo = value; break;
            case UpgradeType.CRIT: percentCriticalDmg = value; break;
        }
    }

}

public static class UpgradeManager
{
    public static bool DEBUG_RandomData = true; 
    public static int randomDataCount = 4; 

    public static WeaponStats Stats { get; } = new WeaponStats();

    private static readonly Dictionary<UpgradeDefinition, IUpgrade> activeUpgrades = new();

    //Basically, if have the high tier upgrade, auto overide the low tier upgrade 
    private static Dictionary<UpgradeType, UpgradeTier> ownedTiers = new();

    public static event Action<UpgradeDefinition, int> OnUpgradeChanged;

    //Check if its next tier of upgrade 
    public static bool CanUpgrade(UpgradeType type, UpgradeTier tier)
    {
        if (!ownedTiers.ContainsKey(type))
            return true;
        else {
            if (ownedTiers[type] == UpgradeTier.LOW && tier == UpgradeTier.HIGH)
                return true;
            else
                return false;
        }
    }

    public static void SetOwnedUpgrade(UpgradeDefinition def, UpgradeTier tier)
    {
        ownedTiers.Add(def.type, tier); 
    }

    public static void AddUpgrade(UpgradeDefinition def, UpgradeTier tier)
    {
        //no need to store, we just borrowing the stats application
        IUpgrade upgrade = UpgradeFactory.Create(def);
        upgrade.Apply(Stats, tier);
    }

    public static void RemoveUpgrade(UpgradeDefinition def)
    {
        IUpgrade upgrade = UpgradeFactory.Create(def);
        upgrade.Remove(Stats);

        //Do something to active upgrades 
        //activeUpgrades
    }

    public static List<UpgradeData> GetUpgradeList()
    {
        List<UpgradeData> list = new List<UpgradeData>();
        
        foreach(UpgradeType type in ownedTiers.Keys)
        {
            UpgradeTier tier = ownedTiers[type];
            UpgradeData data = new UpgradeData();
            data.type = type; 
            data.tier = tier;   
            list.Add(data);
        }

        return list; 
    }

    //editor reset inventory 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void EditorReset()
    {
        ownedTiers.Clear();
    }


    public static void DebugMockData()
    {
        if (!DEBUG_RandomData)
            return; 

        UpgradeType[] typeValues = (UpgradeType[])Enum.GetValues(typeof(UpgradeType));

        for (int i = 0; i < randomDataCount; i++)
        {
            int randomType = UnityEngine.Random.Range(0, typeValues.Length);

            UpgradeType upgradeType = typeValues[randomType];
            UpgradeTier upgradeTier = UpgradeTier.LOW;

            bool canUpgrade = false; 

            while (!canUpgrade)
            {
                if (CanUpgrade(upgradeType, UpgradeTier.LOW))
                {
                    upgradeTier = UpgradeTier.LOW;
                    canUpgrade = true; 
                }
                else if (CanUpgrade(upgradeType, UpgradeTier.HIGH))
                {
                    upgradeTier = UpgradeTier.HIGH;
                    canUpgrade = true;
                }
                else
                {
                    randomType = UnityEngine.Random.Range(0, typeValues.Length);
                }
            }

            if (ownedTiers.ContainsKey(upgradeType))
            {
                ownedTiers[upgradeType] = upgradeTier; 
            }
            else
                ownedTiers.Add(upgradeType, upgradeTier);
        }
    }
}

