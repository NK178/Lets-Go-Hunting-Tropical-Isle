using UnityEngine;

public static class UpgradeFactory
{
    //for now i only have stat upgrade so lets do this ig 
    public static IUpgrade Create(UpgradeDefinition def)
    {
        return new StatUpgrade(def); 
    }
}
