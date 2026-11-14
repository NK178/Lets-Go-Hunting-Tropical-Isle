using NUnit.Compatibility;
using UnityEngine;

/// <summary>
/// 
/// 
/// Data that will be sent to clients in this form so that
/// the multiplayer wont lag as much 
/// 
/// 
/// Type id is a enemy type list, i gotta find somewhere to store that data 
/// </summary>
/// 



public struct EnemyPacketData
{
    public ushort id;
    public byte typeId;
    public Vector3 position;
    //public float yawRotation;
    public Vector3 eulerAngles;
    public byte animState;
    public int health;


    public EnemyPacketData(ushort code, byte type, Vector3 pos, Vector3 angles, byte anim, int hp)
    {
        id = code;
        typeId = type;
        position = pos;
        eulerAngles = angles; 
        animState = anim;
        health = hp;
    }

    public void PrintData()
    {
        Debug.Log($"ID:{0} TYPE:{typeId} POS:{position} ROT:{eulerAngles} ANIM:{animState} HP:{health}");
    }
}



//public struct EnemyPacketData
//{
//    public ushort id;
//    public byte typeId;
//    public Vector3 position;
//    public float yawRotation;  
//    public byte animState;     
//    public int health;


//    public EnemyPacketData(ushort code, byte type, Vector3 pos, float yawRot, byte anim, int hp)
//    {
//        id = code;
//        typeId = type; 
//        position = pos;
//        yawRotation = yawRot;
//        animState = anim;
//        health = hp;
//    }

//    public void PrintData()
//    {
//        Debug.Log($"ID:{0} TYPE:{typeId} POS:{position} YAW:{yawRotation} ANIM:{animState} HP:{health}");
//    }
//}


