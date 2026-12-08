using UnityEngine;

[CreateAssetMenu(fileName = "EnemyPoolConfig", menuName = "Enemy/EnemyPoolConfig")]
public class EnemyPoolConfig : ScriptableObject
{
    public GameObject prefab;
    public PoolSettings settings;

}

