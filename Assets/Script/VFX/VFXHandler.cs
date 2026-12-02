using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 
/// Basically manager class to handle the effects, and make use of object pool system
/// easier than calling in each individual class itself 
/// 
/// </summary>
/// 

public class VFXHandler : MonoBehaviour
{

    [SerializeField] private List<VFXPoolConfig> vfxConfigs;

    public static VFXHandler Instance { private set; get; }

    private void OnEnable()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance); 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (VFXPoolConfig config in vfxConfigs)
        {
            PoolRegistry.CreateNewPool(config.prefab, config.settings.prewarm, config.settings.maxSize);
        }
    }

    public GameObject PlayEffect(VFXPoolConfig config)
    {
        GameObject instance = PoolRegistry.Get(config.prefab);

        if (config.cleanupTime != 0)
        {
            StartCoroutine(ReturnAfter(instance, config.cleanupTime));
        }
        return instance;
    }



    private IEnumerator ReturnAfter(GameObject go, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (go != null && go.activeSelf)
        {
            go.GetComponent<PooledTag>().ReturnToPool();
        } 
    }

}
