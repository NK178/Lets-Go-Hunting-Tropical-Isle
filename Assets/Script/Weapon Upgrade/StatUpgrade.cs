using UnityEngine;

public class StatUpgrade : IUpgrade
{
    private UpgradeDefinition def; 

    public void Apply(WeaponStats stats, UpgradeTier tier)
    {
        float value = def.GetUpgradeValue(tier);
        stats.SetBonus(def.type, value);
    }

    public void Remove(WeaponStats stats)
    {
        stats.SetBonus(def.type, 0f);
    }

    public StatUpgrade(UpgradeDefinition def)
    {
        this.def = def; 
    }

}
