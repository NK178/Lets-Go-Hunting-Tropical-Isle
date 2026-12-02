
using UnityEngine;

[CreateAssetMenu(fileName = "DriveSectionConfig", menuName = "Driving/DriveSectionConfig")]
public class DriveSectionConfig : ScriptableObject
{
    public float sectionTime;

    //if fail to complete section by the section time 
    [Range(0, 1f)]
    public float percentageVehicleSlow;
}
