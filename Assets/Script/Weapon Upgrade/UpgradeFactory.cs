using UnityEngine;

public static class UpgradeFactory
{

    //FIGURE OUT HOW TO APPLY THIS 
    public static IUpgrade Create(UpgradeDefinition def)
    {
        Debug.Log("ADDED UPGRADE");
        return new StatUpgrade(def); 
    }
}
