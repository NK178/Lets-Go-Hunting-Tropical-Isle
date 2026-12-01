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
/// 


//TO PLACE ON ANY OBJECT THAT CAN BE OBJECT POOLED
public interface IPoolable { 
    void OnSpawn(); 
    void OnDespawn(); 
}


/*
 To allow spawned objects to be easily returned APPLY TO SPAWNED OBJECTS ONLY

 */
public class PooledTag : MonoBehaviour
{
    public IObjectPool<GameObject> owner;
    public void ReturnToPool() => owner.Release(gameObject);
}

[System.Serializable]
public struct PoolSettings
{
    public int prewarm;
    public int maxSize;
}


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

        ObjectPool<GameObject> newPool = null; 

        newPool = new ObjectPool<GameObject>(
            createFunc: () => CreateObject(prefab, newPool),
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyObject,
            collectionCheck: false,
            defaultCapacity: prewarm,
            maxSize: maxSize);

        pools.Add(prefab, newPool);
    }

    //The functions for the object pool
    private static GameObject CreateObject(GameObject prefab, IObjectPool<GameObject> owner)
    {
        var instance = Object.Instantiate(prefab);
        instance.AddComponent<PooledTag>().owner = owner;
        return instance;
    }

    private static void OnGet(GameObject go)
    {
        go.SetActive(true);
        go.GetComponent<IPoolable>()?.OnSpawn();
    }

    private static void OnRelease(GameObject go)
    {
        go.GetComponent<IPoolable>()?.OnDespawn();
        go.SetActive(false);
    }

    private static void OnDestroyObject(GameObject go)
    {
        Object.Destroy(go);
    }

}
