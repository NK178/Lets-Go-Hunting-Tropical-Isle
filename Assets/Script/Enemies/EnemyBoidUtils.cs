using System.Collections.Generic;
using UnityEngine;


// 30/11 Gonna leave this here for now, see if i move this else where 

///// TRYNA NEW METHOD 7PM 30/11

public static class EnemyBoidUtils
{
    public static Vector3 Steer(ServerEnemy self, List<ServerEnemy> all,
                                float radius, float wSep, float wAlign, float wCoh)
    {
        Vector3 myPos = self.enemyPacketData.position;
        Vector3 sep = Vector3.zero, vel = Vector3.zero, center = Vector3.zero;
        int count = 0;

        for (int i = 0; i < all.Count; i++)
        {
            ServerEnemy other = all[i];
            if (other == self) continue;

            Vector3 offset = myPos - other.enemyPacketData.position;
            //offset.y = 0f;
            float dist = offset.magnitude;
            if (dist > radius || dist < 0.001f) continue;

            float falloff = 1f - dist / radius;          // 1 when touching, 0 at the edge
            sep += (offset / dist) * falloff;
            vel += other.enemyPacketData.velocity;
            center += other.enemyPacketData.position;
            count++;
        }

        if (count == 0) return Vector3.zero;

        Vector3 align = vel / count;
        Vector3 coh = center / count - myPos;
        //align.y = 0f; coh.y = 0f;

        return sep * wSep + align.normalized * wAlign + coh.normalized * wCoh;
    }
}













///// PREIVIOSU METHOD 

//using System.Collections.Generic;
//using UnityEngine;



//public static class EnemyBoidUtils
//{
//    public static Vector3 Steer(ServerEnemy self, List<ServerEnemy> all,
//                                float radius, float wSep, float wAlign, float wCoh)
//    {
//        Vector3 myPos = self.enemyPacketData.position;
//        Vector3 sep = Vector3.zero, vel = Vector3.zero, center = Vector3.zero;
//        int count = 0;

//        for (int i = 0; i < all.Count; i++)
//        {   
//            ServerEnemy other = all[i];
//            if (other == self) continue;

//            Vector3 offset = myPos - other.enemyPacketData.position;
//            //offset.y = 0f;
//            float dist = offset.magnitude;
//            if (dist > radius || dist < 0.001f) continue;

//            sep += offset / (dist * dist);                 // stronger when closer
//            vel += other.enemyPacketData.velocity;
//            center += other.enemyPacketData.position;
//            count++;
//        }

//        if (count == 0) return Vector3.zero;

//        Vector3 align = vel / count;
//        Vector3 coh = center / count - myPos;
//        //align.y = 0f; coh.y = 0f;

//        return sep * wSep + align.normalized * wAlign + coh.normalized * wCoh;
//    }
//}
