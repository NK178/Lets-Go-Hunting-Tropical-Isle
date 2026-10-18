using UnityEngine;

/// <summary>
/// 
/// So basically instead of spawning tons of network objects and kabooming the whole system,
/// I gonna spawn this class in instead and send it data to handle the enemy states
/// 
/// 
/// </summary>


public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;

    private EnemyPacketData enemyData;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
