using UnityEngine;


//[CreateAssetMenu(fileName = "EnemyPoolConfig", menuName = "Scriptable Objects/EnemyPoolConfig")]


/// <summary>
/// 
/// Base class for object pooling config, with the common data inside pool settings,
/// any unique data will be kept in the respective classes' config
/// 
/// </summary>

public class BasePoolConfig : ScriptableObject
{
    public PoolSettings poolSettings; 
}


[System.Serializable]
public struct PoolSettings
{
    public int prewarm;
    public int maxSize;
}
