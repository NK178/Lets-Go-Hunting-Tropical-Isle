using UnityEngine;

public class GrasshopperEnemy : ServerEnemy
{
    //stats 

    //Hopping Settings
    private static int numOfHopsMin = 3;
    private static int numOfHopsMax = 5;
    private static float desiredFlightTime = 2f;
    private static float percentageJumpDistTarget = 1f;
    private static float gravityY = -9.8f;

    //Follow Settings 
    //private static float followPointYOffset = 3f;
    private static float followPointYOffset = 0f;
    //private static float targetXDevitation = 2.5f;
    private static float targetXDevitation = 0f;

    private static float airControl = 5f;

    private int numOfHops;
    private int currentNumHops;
    private bool isFinalHop = true; 

    private float targetDeviation = 0f;

    private Transform mainTargetBody = null;
    private Transform endTarget = null;

    private Vector3 currentTargetPos = Vector3.zero;
    private Vector3 followPoint = Vector3.zero;

    private Vector3 currentVelocity = Vector3.zero;

    private float hopTimeRemaining = 0f;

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

        numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);
        currentNumHops = 0;


        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;


        //LaunchNextHop(); 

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
        Vector3 targetPosition = GetAimPoint(); 

        // 25/10 will do for full rotation next time, this mock rotation for testing 
        float currentYawRotation = enemyPacketData.yawRotation;
        Quaternion mockRotation = Quaternion.Euler(0, currentYawRotation, 0);

        //if (hopTimeRemaining > 0.05f)
        //{
        //    Vector3 desired = CalculateJumpVelocity(
        //        currentPosition,
        //        targetPosition,
        //        carAutoDriveRef.GetCurrentVelocity(),
        //        hopTimeRemaining);

        //    Vector3 h = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        //    Vector3 hDesired = new Vector3(desired.x, 0f, desired.z);
        //    h = Vector3.MoveTowards(h, hDesired, airControl * dt);
        //    currentVelocity.x = h.x;
        //    currentVelocity.z = h.z;
        //}

        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;

        hopTimeRemaining -= dt;
        currentVelocity.y += gravityY * dt;
        currentPosition += currentVelocity * dt;

        //currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
        //currentVelocity.y += gravityY * dt;   


        if (currentNumHops + 1 < numOfHops)
        {
            if (currentVelocity.sqrMagnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
                mockRotation = Quaternion.Slerp(mockRotation, targetRotation, 10f * dt);
            }
        }
        else
        {
            mockRotation = Quaternion.LookRotation(currentVelocity.normalized);
        }

        enemyPacketData.position = currentPosition;
        enemyPacketData.yawRotation = mockRotation.eulerAngles.y;



        //if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
        //    Debug.Log("MISS DIST: " + Vector3.Distance(currentPosition, endTarget.position));

        if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
        {

            Vector3 err = mainTargetBody.InverseTransformVector(currentPosition - GetAimPoint());
            Debug.Log($"MISS local (x=side, y=up, z=forward): {err}");
        }

        if (hopTimeRemaining / desiredFlightTime < 0.9f)
            isHopping = false;

        CheckCollisionWithGround(); 

    }




    public void LaunchNextHop()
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
            //float distance = (currentPosition - followPoint).magnitude;
            //currentTargetPos = Vector3.MoveTowards(currentPosition, followPoint, distance * percentageJumpDistTarget);
            //currentTargetPos.y = followPoint.y;

            ////For deviation in movement 
            currentTargetPos = followPoint;
            targetDeviation = Random.Range(-targetXDevitation, targetXDevitation);
            currentTargetPos += mainTargetBody.right * targetDeviation;
        }

        currentVelocity = CalculateJumpVelocity(currentPosition, currentTargetPos, carAutoDriveRef.GetCurrentVelocity(), desiredFlightTime);
        hopTimeRemaining = desiredFlightTime;

        //Debug.Log("CURR VEL: " + carAutoDriveRef.GetCurrentVelocity());
        //Debug.Log("MAIN BODY POS: " + mainTargetBody.position); 

        Debug.Log($"CAR VEL: {carAutoDriveRef.GetCurrentVelocity()}  mag: {carAutoDriveRef.GetCurrentVelocity().magnitude}");


        if (currentNumHops == numOfHops)
            isAlive = false;
    }


    private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 to, Vector3 targetVelocity,  float flightTime)
    {
        flightTime = Mathf.Max(flightTime, 0.01f);

        Vector3 predicted = to + targetVelocity * flightTime;
        Vector3 delta = predicted - from;

        Vector3 velocity = new Vector3(delta.x, 0f, delta.z) / flightTime;
        velocity.y = (delta.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

        return velocity;
    }


    private bool isHopping = false; 

    private void CheckCollisionWithGround()
    {
        if (isHopping)
            return; 


        Vector3 currentPosition = enemyPacketData.position;
        float maxDist = 1f;
        int groundLayer = LayerMask.GetMask("Ground");
        if (Physics.Raycast(currentPosition, Vector3.down, maxDist, groundLayer)){
            Debug.Log("JUMPING");
            LaunchNextHop();
            isHopping = true; 
        }
    }

    private Vector3 GetAimPoint()
    {
        return isFinalHop ? endTarget.position
                          : currentTargetPos;
    }

    //public void CheckCollisionWithGround()
    //{
    //    Debug.Log("COLLIDING WITH GROUND");
    //}


    //public void CalculateNextTargetPoint()
    //{
    //    Vector3 currentPosition = enemyPacketData.position;

    //    currentNumHops++;

    //    //jump to player
    //    if (currentNumHops + 1 == numOfHops)
    //    {
    //        Debug.Log("JUMPING TO PLAYER");
    //        currentTargetPos = endTarget.position;
    //        //StartCoroutine(TargettingSparkEffectCoroutine(0.3f));
    //    }
    //    else
    //    {
    //        //Set a target position that follows the main body based on a percentage jump and a set height 
    //        float distance = (currentPosition - followPoint).magnitude;
    //        currentTargetPos = Vector3.MoveTowards(currentPosition, followPoint, distance * percentageJumpDistTarget);
    //        currentTargetPos.y = followPoint.y;

    //        //For deviation in movement 
    //        targetDeviation = Random.Range(-targetXDevitation, targetXDevitation);
    //        currentTargetPos += mainTargetBody.right * targetDeviation;
    //    }

    //    CalculateJumpVelocity(currentPosition, currentTargetPos, carAutoDriveRef.GetCurrentVelocity(), desiredFlightTime);

    //    //Debug.Log("AUTO VEL: " + carAutoDriveRef.GetCurrentVelocity());
    //    //currentVelocity = CalculateForce(currentTargetPos, carAutoDriveRef.GetCurrentVelocity());

    //    if (currentNumHops == numOfHops)
    //        isAlive = false;
    //}





}







/*using UnityEngine;

public class GrasshopperEnemy : ServerEnemy
{
    //stats 
    
    //Hopping Settings
    private static int numOfHopsMin = 2; 
    private static int numOfHopsMax = 5;
    private static float desiredFlightTime = 0.7f;
    private static float percentageJumpDistTarget = 0.7f;
    private static float gravityY = -9.8f; 

    //Follow Settings 
    private static float followPointYOffset = 3f;
    private static float targetXDevitation = 2.5f;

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


        currentVelocity.y += gravityY * dt;
        currentPosition += currentVelocity * dt;


        if (currentNumHops + 1 < numOfHops)
        {
            if (currentVelocity.sqrMagnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
                mockRotation = Quaternion.Slerp(mockRotation, targetRotation, 10f * dt);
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


        Debug.Log("AUTO VEL: " + carAutoDriveRef.GetCurrentVelocity());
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
*/