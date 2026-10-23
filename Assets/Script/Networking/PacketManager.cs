using NUnit.Framework.Internal.Execution;
using System;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEngine;


/// <summary>
/// 
/// Bascially self packetmanager lmao
/// Mainly used for the enemy data 
/// 
/// </summary>
public static class PacketManager
{


    public static byte[] PackEnemies(List<EnemyPacketData> packetDataList)
    {
        byte[] finalPackage = null;

        if (packetDataList.Count == 0)
            return finalPackage;

        //Need to clean up 
        MemoryStream ms = new MemoryStream();
        BinaryWriter writer = new BinaryWriter(ms);

        //set enemy count as header
        writer.Write((ushort)packetDataList.Count);

        foreach (EnemyPacketData data in packetDataList) {

            writer.Write(data.id);
            writer.Write(data.typeId);
            writer.Write(data.position.x);
            writer.Write(data.position.y);
            writer.Write(data.position.z);
            writer.Write(data.yawRotation);
            writer.Write(data.animState);
            writer.Write(data.health); 
        }

        finalPackage = ms.ToArray();

        writer.Dispose(); 
        ms.Dispose(); 


        return finalPackage; 

    }


    //22/10 some out of mem reading issue here 
    public static List<EnemyPacketData> UnpackEnemies(byte[] package)
    {
        Debug.Log($"[PacketManager] Received packet of size: {package.Length} bytes");
        if (package == null || package.Length == 0)
        {
            Debug.LogWarning("Received null or empty enemy packet data.");
            return null;
        }

        //Need to clean up 
        MemoryStream ms = new MemoryStream(package);
        BinaryReader reader = new BinaryReader(ms);

        List<EnemyPacketData> enemiesList = new List<EnemyPacketData>();

        ushort enemyCount = reader.ReadUInt16();


        for (int i = 0; i < enemyCount; i++)
        {

            ushort id = reader.ReadUInt16();
            byte typeId = reader.ReadByte();

            float x = reader.ReadSingle();
            float y = reader.ReadSingle();
            float z = reader.ReadSingle();
            Vector3 position = new Vector3(x, y, z);
            float yawRotation = reader.ReadSingle();
            byte animState = reader.ReadByte();
            int health = reader.ReadInt32();

            EnemyPacketData enemyData = new EnemyPacketData(
                typeId,
                position,
                yawRotation,
                animState,
                health);

            enemiesList.Add(enemyData);
        }

        return enemiesList;
    }




    ////22/10 some out of mem reading issue here 
    //public static List<EnemyPacketData> UnpackEnemies(byte[] package)
    //{
    //    if (package == null || package.Length == 0)
    //    {
    //        Debug.LogWarning("Received null or empty enemy packet data.");
    //        return null;
    //    }

    //    //Need to clean up 
    //    MemoryStream ms = new MemoryStream();
    //    BinaryReader reader = new BinaryReader(ms);

    //    List<EnemyPacketData> enemiesList = new List<EnemyPacketData>();

    //    ushort enemyCount = reader.ReadUInt16();


    //    for(int i = 0; i < enemyCount; i++)
    //    {
    //        ushort id = reader.ReadUInt16();
    //        byte typeId = reader.ReadByte();

    //        float x = reader.ReadSingle();
    //        float y = reader.ReadSingle();
    //        float z = reader.ReadSingle();
    //        Vector3 position = new Vector3(x,y,z);  
    //        float yawRotation = reader.ReadSingle();
    //        byte animState = reader.ReadByte(); 
    //        int health = reader.ReadInt32();

    //        EnemyPacketData enemyData = new EnemyPacketData(
    //            typeId, 
    //            position, 
    //            yawRotation,
    //            animState, 
    //            health);

    //        enemiesList.Add(enemyData); 
    //    }

    //    return enemiesList;
    //}
}

//public struct EnemyPacketData
//{
//    public ushort id;
//    public byte typeId;
//    public Vector3 position;
//    public float yawRotation;
//    public byte animState;
//    public int health;

//}
