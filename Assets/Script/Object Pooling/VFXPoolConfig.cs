using UnityEngine;

[CreateAssetMenu(fileName = "VFXPoolConfig", menuName = "VFX/VFXPoolConfig")]
public class VFXPoolConfig : BasePoolConfig
{
    public GameObject prefab;
    public float cleanupTime; 
}

