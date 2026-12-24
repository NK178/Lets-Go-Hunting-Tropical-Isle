using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeDefinitionContainer", menuName = "Weapon Upgrades/UpgradeDefinitionContainer")]
public class UpgradeDefinitionContainer : ScriptableObject
{
    public List<UpgradeDefinition> list;
}
