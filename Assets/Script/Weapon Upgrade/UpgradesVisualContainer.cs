using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "UpgradesVisualContainer", menuName = "Weapon Upgrades/UpgradesVisualContainer")]
public class UpgradesVisualContainer : ScriptableObject
{
    public List<UpgradeVisual> list;

}

[System.Serializable]
public struct UpgradeVisual
{
    public UpgradeType type;
    public Sprite lowTierSprite;
    public Sprite highTierSprite;
}



//using System.Collections.Generic;
//using UnityEngine;

//[CreateAssetMenu(fileName = "PartVisualContainer", menuName = "Scriptable Objects/PartVisualContainer")]
//public class PartVisualContainer : ScriptableObject
//{
//    public List<PartVisual> list;
//}

//[System.Serializable]
//public struct PartVisual
//{
//    public PartType type;
//    public Sprite sprite;
//}


