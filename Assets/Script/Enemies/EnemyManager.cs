using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;



public class EnemyManager : MonoBehaviour
{

    private List<EnemyPacketData> activeEnemies;


    public static EnemyManager Instance { get; private set; }

    private void Awake()
    {
        activeEnemies = new List<EnemyPacketData>();

        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
