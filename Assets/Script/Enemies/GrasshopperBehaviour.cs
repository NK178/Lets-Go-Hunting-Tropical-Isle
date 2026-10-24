using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// 
/// Where enemy functions will lie 
/// considerd making a base class but actually i think not needed 
/// cld be interface instead 
/// 
/// </summary>
public static class GrasshopperBehaviour
{


    private static float rotationSpeed = 20f; 



    public static void Debug_DoSomething(ref EnemyPacketData enemyPacketData, float deltaTime)
    {
        Debug.Log("DOING SOMETING");


        enemyPacketData.yawRotation += rotationSpeed * deltaTime;

        //Debug.Log("ENMEEY: " + enemyPacketData.yawRotation);
        //Transform.Rotate(new Vector3(0, rotationSpeed * deltaTime, 0));
    }



}
