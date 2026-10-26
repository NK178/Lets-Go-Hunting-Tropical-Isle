using UnityEngine;

public class GrasshopperEnemy : ServerEnemy
{
    //stats 
    
    //Hopping Settings
    private static int numOfHopsMin = 2; 
    private static int numOfHopsMax = 5;
    private static float desiredFlightTime = 1.5f;
    private static float percentageJumpDistTarget = 0.7f;
    private static float gravityY = -9.8f; 

    //Follow Settings 
    private static float followPointYOffset = 3f;
    private static float targetXDevitation = 0.8f;

    private int numOfHops;
    private int currentNumHops;

    private float targetDeviation = 0f;

    private Transform mainTargetBody = null; 
    private Transform endTarget = null; 

    private Vector3 currentTargetPos = Vector3.zero;
    private Vector3 followPoint = Vector3.zero;

    private Vector3 currentVelocity = Vector3.zero;


    private bool isAlive = true; 


    //FOR NOW I WILL DO REF LIKE THIS 
    private CarCombatManager carCombatRef;
    private CarAutoDriveManager carAutoDriveRef; 

    public override void Init(Transform mainBody)
    {
        mainTargetBody = mainBody;
        carCombatRef = mainBody.gameObject.GetComponent<CarCombatManager>(); 
        carAutoDriveRef = mainBody.gameObject.GetComponent<CarAutoDriveManager>();
        endTarget = carCombatRef.GetCurrentCombatPosition().transform;


        //endTarget = mainBody.gameObject.GetComponent<CarCombatManager>().GetCurrentCombatPosition().transform;

        numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);
        currentNumHops = 0;


        CalculateNextTargetPoint(); 

    }


    public override void Tick(float dt)
    {
        //Debug.Log("GRASSHOPPER");

        if (!isAlive)
        {
            //TODO: CALL TO CLEAN UP 
            return;
        }

        Vector3 currentPosition = enemyPacketData.position;

        // 25/10 will do for full rotation next time, this mock rotation for testing 
        float currentYawRotation = enemyPacketData.yawRotation;
        Quaternion mockRotation = Quaternion.Euler(0, currentYawRotation, 0);


        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;

        currentVelocity.y += gravityY * Time.deltaTime;
        currentPosition += currentVelocity * Time.deltaTime;


        if (currentNumHops + 1 < numOfHops)
        {
            if (currentVelocity.sqrMagnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
                mockRotation = Quaternion.Slerp(mockRotation, targetRotation, 10f * Time.deltaTime);
            }
        }
        else
        {
            mockRotation = Quaternion.LookRotation(currentVelocity.normalized);
        }

        enemyPacketData.position = currentPosition;
        enemyPacketData.yawRotation = mockRotation.eulerAngles.y; 

    }


    public void CalculateNextTargetPoint()
    {
        Vector3 currentPosition = enemyPacketData.position; 

        currentNumHops++;

        //jump to player
        if (currentNumHops + 1 == numOfHops)
        {
            Debug.Log("JUMPING TO PLAYER");
            currentTargetPos = endTarget.position;
            //StartCoroutine(TargettingSparkEffectCoroutine(0.3f));
        }
        else
        {
            //Set a target position that follows the main body based on a percentage jump and a set height 
            float distance = (currentPosition - followPoint).magnitude;
            currentTargetPos = Vector3.MoveTowards(currentPosition, followPoint, distance * percentageJumpDistTarget);
            currentTargetPos.y = followPoint.y;

            //For deviation in movement 
            targetDeviation = Random.Range(-targetXDevitation, targetXDevitation);
            currentTargetPos += mainTargetBody.right * targetDeviation;
        }


        currentVelocity = CalculateForce(currentTargetPos, carAutoDriveRef.GetCurrentVelocity());

        if (currentNumHops == numOfHops)
            isAlive = false;
    }

    public Vector3 CalculateForce(Vector3 targetPos, Vector3 targetVelocity)
    {
        Vector3 currentPosition = enemyPacketData.position;

        Vector3 predictedPos = targetPos + (targetVelocity * desiredFlightTime);

        Vector3 directionToTarget = (predictedPos - currentPosition);
        float horizontalDistance = new Vector3(directionToTarget.x, 0, directionToTarget.z).magnitude;

        float horizontalSpeed = horizontalDistance / desiredFlightTime;

        float deltaY = predictedPos.y - currentPosition.y;
        float gravity = Mathf.Abs(gravityY);

        // Standard projectile motion formula for initial vertical velocity
        float verticalSpeed = (deltaY + 0.5f * gravity * desiredFlightTime * desiredFlightTime) / desiredFlightTime;

        Vector3 normalizeHorizontal = new Vector3(directionToTarget.x, 0, directionToTarget.z).normalized;

        return new Vector3(
            normalizeHorizontal.x * horizontalSpeed,
            verticalSpeed,
            normalizeHorizontal.z * horizontalSpeed
        );
    }


    public void CheckCollisionWithGround()
    {
        Debug.Log("COLLIDING WITH GROUND");
    }

}
