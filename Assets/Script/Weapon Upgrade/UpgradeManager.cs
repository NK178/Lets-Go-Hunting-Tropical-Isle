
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

public enum UPGRADETIER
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


 //abit complicated but sure ig 
public class UpgradeManager : MonoBehaviour
{

    private Dictionary<UpgradeDefinition, IUpgrade> activeUpgrades = new();

    public WeaponStats Stats { get; } = new WeaponStats(); 

    public static UpgradeManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(this); 
    }


    // Start is called once before the first execution of Updateafter the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TryCrafting(UpgradeDefinition def, UPGRADETIER tier)
    {
        //Todo 
    }

    
}
