using System;
using UnityEngine;


/// <summary>
/// Base class to store features of the enemies, and holds reference for the enemy list
/// </summary>
public abstract class ServerEnemy
{
    public EnemyPacketData enemyPacketData;

    //Server side knowledge 
    public Vector3 targetOffset = Vector3.zero;
    public Vector3 boidSteer = Vector3.zero;
    //public bool useBoids = false; 

    public abstract void Init(Transform target, Vector3 enemyTargetOffset); 
    public abstract void Tick(float dt);
    public virtual bool ShouldUseBoids => false;
    public bool DiedFromKill = true;

    public Action<ushort> onAboutToAttack;

    protected EnemySetting setting = null; 
    
    public void SetSetting(EnemySetting setting)
    {
        this.setting = setting; 
    }

    //public bool ballistic = false;

    public virtual EnemyPacketData GetSendPacket() => enemyPacketData;

    //For server side debug 
    public abstract void DrawDebug(); 
}
