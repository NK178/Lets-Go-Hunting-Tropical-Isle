using UnityEngine;

[CreateAssetMenu(fileName = "GrasshopperSetting", menuName = "Enemy/GrasshopperSetting")]
public class GrasshopperSetting : EnemySetting
{
    public int maxHopCount = 5; 
    public int minHopCount = 3; 
}
