using UnityEngine;

/// <summary>
/// 
/// So basically instead of spawning tons of network objects and kabooming the whole system,
/// I gonna spawn this class in instead and send it data to handle the enemy states
/// 
/// 
/// </summary>


//22/12 Needa figure this bs out soon with regards to meshRenderer and animations and all that 
public class EnemyVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Animator animator;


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
