using System.Collections.Generic;
using System.IO;
using UnityEngine;


/// <summary>
/// 
/// Bascially self packetmanager lmao
/// Mainly used for the enemy data 
/// 
/// </summary>
public static class PacketManager
{


    //private static byte[] currentPackage = null;


    public static byte[] PackHeader(ushort tickCount)
    {
        // dont proceed if current package already has header
        byte[] finalPackage = null;

        MemoryStream ms = new MemoryStream();
        BinaryWriter writer = new BinaryWriter(ms);

        writer.Write(tickCount);

        finalPackage = ms.ToArray();
        writer.Dispose();
        ms.Dispose();

        return finalPackage;
    }

    //22/10 some out of mem reading issue here 
    public static byte[] UnpackHeader(byte[] package, out ushort tick)
    {
        if (package == null || package.Length == 0)
        {
            Debug.LogWarning("Received null or empty enemy packet data.");
            tick = 0;
            return null;
        }

        //Need to clean up 
        MemoryStream ms = new MemoryStream(package);
        BinaryReader reader = new BinaryReader(ms);

        ushort tickCount = reader.ReadUInt16();
        int remainingLength = (int)(ms.Length - ms.Position);

        byte[] remainingData = reader.ReadBytes(remainingLength);


        reader.Dispose();
        ms.Dispose();


        tick = tickCount;
        return remainingData;
    }


    public static byte[] PackEnemies(byte[] existingPackage, List<EnemyPacketData> packetDataList)
    {
        byte[] finalPackage = null;

        if (existingPackage.Length == 0 || packetDataList.Count == 0)
            return null;

        //Need to clean up 
        MemoryStream ms = new MemoryStream();

        //reserve space for the packet header 
        ms.Write(existingPackage, 0, existingPackage.Length);

        BinaryWriter writer = new BinaryWriter(ms);

        writer.Write((ushort)packetDataList.Count);

        foreach (EnemyPacketData data in packetDataList)
        {

            writer.Write(data.id);
            writer.Write(data.typeId);
            writer.Write(data.position.x);
            writer.Write(data.position.y);
            writer.Write(data.position.z);

            writer.Write(data.velocity.x);
            writer.Write(data.velocity.y);
            writer.Write(data.velocity.z);

            writer.Write(data.eulerAngles.x);
            writer.Write(data.eulerAngles.y);
            writer.Write(data.eulerAngles.z);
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
        //Debug.Log($"[PacketManager] Received packet of size: {package.Length} bytes");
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

            float posX = reader.ReadSingle();
            float posY = reader.ReadSingle();
            float posZ = reader.ReadSingle();
            Vector3 position = new Vector3(posX, posY, posZ);

            float velX = reader.ReadSingle();
            float velY = reader.ReadSingle();
            float velZ = reader.ReadSingle();
            Vector3 velocity = new Vector3(velX, velY, velZ);

            float rotX = reader.ReadSingle();
            float rotY = reader.ReadSingle();
            float rotZ = reader.ReadSingle();
            Vector3 eulerAngles = new Vector3(rotX, rotY, rotZ);

            byte animState = reader.ReadByte();
            int health = reader.ReadInt32();

            EnemyPacketData enemyData = new EnemyPacketData(
                id,
                typeId,
                position,
                velocity,
                eulerAngles,
                animState,
                health);

            enemiesList.Add(enemyData);
        }

        reader.Dispose();
        ms.Dispose();

        return enemiesList;
    }

}









//using NUnit.Framework.Internal.Execution;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using Unity.Collections;
//using UnityEngine;


///// <summary>
///// 
///// Bascially self packetmanager lmao
///// Mainly used for the enemy data 
///// 
///// </summary>
//public static class PacketManager
//{


//    //private static byte[] currentPackage = null;


//    public static byte[] PackHeader(ushort tickCount)
//    {
//        // dont proceed if current package already has header
//        byte[] finalPackage = null;

//        MemoryStream ms = new MemoryStream();
//        BinaryWriter writer = new BinaryWriter(ms);

//        writer.Write(tickCount);

//        finalPackage = ms.ToArray();
//        writer.Dispose();
//        ms.Dispose();

//        return finalPackage; 
//    }

//    //22/10 some out of mem reading issue here 
//    public static byte[] UnpackHeader(byte[] package, out ushort tick)
//    {
//        if (package == null || package.Length == 0)
//        {
//            Debug.LogWarning("Received null or empty enemy packet data.");
//            tick = 0; 
//            return null;
//        }

//        //Need to clean up 
//        MemoryStream ms = new MemoryStream(package);
//        BinaryReader reader = new BinaryReader(ms);

//        ushort tickCount = reader.ReadUInt16();
//        int remainingLength = (int)(ms.Length - ms.Position);

//        byte[] remainingData = reader.ReadBytes(remainingLength);


//        reader.Dispose();
//        ms.Dispose();


//        tick = tickCount;
//        return remainingData;
//    }


//    public static byte[] PackEnemies(byte[] existingPackage, List<EnemyPacketData> packetDataList)
//    {
//        byte[] finalPackage = null;

//        if (existingPackage.Length == 0 || packetDataList.Count == 0)
//            return null;

//        //Need to clean up 
//        MemoryStream ms = new MemoryStream();

//        //reserve space for the packet header 
//        ms.Write(existingPackage, 0, existingPackage.Length);

//        BinaryWriter writer = new BinaryWriter(ms);

//        writer.Write((ushort)packetDataList.Count);

//        foreach (EnemyPacketData data in packetDataList)
//        {

//            writer.Write(data.id);
//            writer.Write(data.typeId);
//            writer.Write(data.position.x);
//            writer.Write(data.position.y);
//            writer.Write(data.position.z);
//            writer.Write(data.eulerAngles.x);
//            writer.Write(data.eulerAngles.y);
//            writer.Write(data.eulerAngles.z);
//            //writer.Write(data.yawRotation);
//            writer.Write(data.animState);
//            writer.Write(data.health);
//        }

//        finalPackage = ms.ToArray();

//        writer.Dispose();
//        ms.Dispose();


//        return finalPackage;
//    }

//    //22/10 some out of mem reading issue here 
//    public static List<EnemyPacketData> UnpackEnemies(byte[] package)
//    {
//        //Debug.Log($"[PacketManager] Received packet of size: {package.Length} bytes");
//        if (package == null || package.Length == 0)
//        {
//            Debug.LogWarning("Received null or empty enemy packet data.");
//            return null;
//        }

//        //Need to clean up 
//        MemoryStream ms = new MemoryStream(package);
//        BinaryReader reader = new BinaryReader(ms);

//        List<EnemyPacketData> enemiesList = new List<EnemyPacketData>();

//        ushort enemyCount = reader.ReadUInt16();


//        for (int i = 0; i < enemyCount; i++)
//        {

//            ushort id = reader.ReadUInt16();
//            byte typeId = reader.ReadByte();

//            float posX = reader.ReadSingle();
//            float posY = reader.ReadSingle();
//            float posZ = reader.ReadSingle();
//            Vector3 position = new Vector3(posX, posY, posZ);

//            float rotX = reader.ReadSingle();
//            float rotY = reader.ReadSingle();
//            float rotZ = reader.ReadSingle();
//            Vector3 eulerAngles = new Vector3(rotX, rotY, rotZ);

//            byte animState = reader.ReadByte();
//            int health = reader.ReadInt32();

//            EnemyPacketData enemyData = new EnemyPacketData(
//                id,
//                typeId,
//                position,
//                eulerAngles,
//                animState,
//                health);

//            enemiesList.Add(enemyData);
//        }

//        reader.Dispose();
//        ms.Dispose(); 

//        return enemiesList;
//    }

//}












