using UnityEngine;


/// <summary>
/// 
/// 
/// Data that will be sent to clients in this form so that
/// the multiplayer wont lag as much 
/// 
/// </summary>

public struct EnemyPacketData
{
    public ushort id;
    public byte typeId;
    public Vector3 position;
    public float yawRotation;  
    public byte animState;     
    public int health;
}


