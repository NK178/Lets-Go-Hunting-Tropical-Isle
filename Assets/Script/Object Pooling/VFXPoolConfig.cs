using UnityEngine;

[CreateAssetMenu(fileName = "VFXPoolConfig", menuName = "VFX/VFXPoolConfig")]
public class VFXPoolConfig : ScriptableObject
{
    public GameObject prefab;
    public PoolSettings settings; 
    public float cleanupTime; 
}

