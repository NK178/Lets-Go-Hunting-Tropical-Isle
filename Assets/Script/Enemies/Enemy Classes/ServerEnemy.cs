using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// Base class to store features of the enemies, and holds reference for the enemy list
/// </summary>
public abstract class ServerEnemy
{
    public EnemyPacketData enemyPacketData;

    public abstract void Init(Transform target); 
    public abstract void Tick(float dt);


    //For server side debug 
    public abstract void DrawDebug(); 
}
