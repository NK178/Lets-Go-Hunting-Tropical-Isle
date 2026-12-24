
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;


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


//idk if i shld put here 
public class WeaponStats
{
    public float baseFireRate = 5f;         
    public float baseHeadshotLeniency = 0f; 
    public float baseReloadTime = 2f;        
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
    public static WeaponStats Stats { get; } = new WeaponStats();

    private static readonly Dictionary<UpgradeDefinition, IUpgrade> activeUpgrades = new();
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

    public static void AddUpgrade(UpgradeDefinition def, UpgradeTier tier)
    {
        //no need to store, we just borrowing the stats application
        IUpgrade upgrade = UpgradeFactory.Create(def);
        upgrade.Apply(Stats, tier);

        ownedTiers.Add(def.type, tier); 
    }

    //editor reset inventory 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void EditorReset()
    {
        ownedTiers.Clear();
    }
}

