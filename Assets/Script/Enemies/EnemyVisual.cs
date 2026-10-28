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


    [Header("Networking")]
    [SerializeField] private float teleportDistance; 
    [SerializeField] private float lerpSpeed = 100f; 

    private Vector3 targetPos = Vector3.zero;

    private bool hasTarget = false; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (!hasTarget)
            return;

        //if ((transform.position - targetPos).sqrMagnitude > teleportDistance * teleportDistance)
        //{
        //    Debug.Log("TP COS OF LAG");
        //}


        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * lerpSpeed);

    }


    //to set data like next target position
    public void RecieveData(EnemyPacketData data)
    {

        targetPos = data.position;

        if (!hasTarget)
        {
            transform.position = targetPos; 
            hasTarget = true; 
        }
    }


    //public void Tick(EnemyPacketData data, float dt)
    //{
    //    float time = dt * lerpSpeed;    
    //    transform.position = Vector3.MoveTowards(transform.position, data.position, time);

    //    transform.rotation = Quaternion.Euler(transform.eulerAngles.x,
    //                                          data.yawRotation,
    //                                          transform.eulerAngles.z);



    //    //enemyVisual.transform.position = newEnemyData.position; 

    //    //enemyVisual.transform.rotation = Quaternion.Euler(enemyVisual.transform.eulerAngles.x,
    //    //                                                  newEnemyData.yawRotation,
    //    //                                                  enemyVisual.transform.eulerAngles.z);

    //}
}
