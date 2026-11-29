using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;


/// <summary>
/// 
/// 29/11 
/// Generalised pooling system , ngl just wanted to try making this but cld prove to be useful 
/// 
/// 
/// </summary>

public static class PoolRegistry
{
    //Make use of unity's pool thingy already 
    static Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

        
    public static GameObject Get(GameObject prefab)
    {
        if (pools.TryGetValue(prefab, out var pool))
            return pool.Get();
        else
            return null; 
    }

    public static void CreateNewPool(GameObject prefab, int prewarm, int maxSize)
    {
        if (pools.TryGetValue(prefab, out var pool))
            return;

        ObjectPool<GameObject> newPool = new ObjectPool<GameObject>(
            createFunc: () => CreateObject(prefab),



            );

    }


    //The functions for the object pool

    private static GameObject CreateObject(GameObject prefab, IObjectPool<GameObject> owner)
    {
        var instance = Object.Instantiate(prefab);
        instance.AddComponent<PooledTag>().owner = owner;
        return instance;
    }



}
