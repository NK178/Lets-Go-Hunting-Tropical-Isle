
using UnityEngine;


public class GrasshopperEnemy : ServerEnemy
{
    //stats 
    private static int damage = 10;
    
    //Movement Settings
    private static int numOfHopsMin = 3;
    private static int numOfHopsMax = 5;
    private static float desiredFlightTime = 2f;
    private static float percentageJumpDistTarget = 0.7f;
    private static float gravityY = -9.8f;

    //Follow Settings 
    private static float followPointYOffset = 2f;
    private static float targetXDevitation = 0f;

    //Attackin
    private static float sphereCastRadius = 1.5f;


    private int numOfHops;
    private int currentNumHops;
    private bool isFinalHop = false;

    private Transform mainTargetBody = null;
    private Transform endTarget = null;

    private Vector3 followPoint = Vector3.zero;
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 predictedLandingPos = Vector3.zero;
    private Vector3 debugFutureCarPos = Vector3.zero;

    private float hopTimeRemaining = 0f;

    private bool isAlive = true;
    private bool isHopping = false;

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
    }

    //TODO: ATTACK PLAYER DIRECTLY WHEN OUT OF HOPS 
    public override void Tick(float dt)
    {
        if (!isAlive)
            return;

        Vector3 currentPosition = enemyPacketData.position;

        // 25/10 will do for full rotation next time, this mock rotation for testing 
        float currentYawRotation = enemyPacketData.yawRotation;
        Quaternion mockRotation = Quaternion.Euler(0, currentYawRotation, 0);


        if (isFinalHop)
        {
            //DO STEERING HERE 
            mockRotation = Quaternion.LookRotation(currentVelocity.normalized);

            HandleAttackPlayer();
        }
        else
        {
            Quaternion targetRotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
            mockRotation = Quaternion.Slerp(mockRotation, targetRotation, 10f * dt);
        }

        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;

        hopTimeRemaining -= dt;

        currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
        currentVelocity.y += gravityY * dt;

        enemyPacketData.position = currentPosition;
        enemyPacketData.yawRotation = mockRotation.eulerAngles.y;
        enemyPacketData.animState = (byte)EnemyAnimState.MOVE;


        if (hopTimeRemaining / desiredFlightTime < 0.9f)
            isHopping = false;

        CheckCollisionWithGround();

    }


    private CLIENT_TYPE attackingClientType = CLIENT_TYPE.HOST;
    private GameObject targetPlayerRef = null;

    private void HandleAttackPlayer()
    {
        //wont do the collision method check time instead 
        if (hopTimeRemaining / desiredFlightTime < 0.03f)
        {
            PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
            int playerNewHealth = playerHp.GetHealth() - damage;

            Debug.Log($"ATTACKING {attackingClientType.ToString()}");

            //Since it calls the specific player, it deals damage accurately 
            playerHp.SetHealth(playerNewHealth);

            enemyPacketData.health = 0;
        }
    }



    //private void CheckCollisionWithPlayer()
    //{
    //    Vector3 currentPosition = enemyPacketData.position;
    //    int playerMask = 1 << LayerMask.NameToLayer("Player");


    //    Collider[] hitColliders = Physics.OverlapSphere(currentPosition, sphereCastRadius, playerMask);

    //    if (hitColliders.Length > 0)
    //    {
    //        Collider hitTarget = hitColliders[0];
    //        enemyPacketData.health = 0;

    //        PlayerHealth playerHp = hitTarget.gameObject.GetComponent<PlayerHealth>();

    //        int playerNewHealth = playerHp.GetHealth() - damage;
    //        playerHp.SetHealth(playerNewHealth);

    //        Debug.Log("COLLIDED WITH: " + hitTarget.gameObject.name);
    //    }

    //}



    public void LaunchNextHop()
    {

        Vector3 currentPosition = enemyPacketData.position;

        currentNumHops++;

        Vector3 futureCarPos = carAutoDriveRef.PredictPosition(desiredFlightTime);
        futureCarPos.y += followPointYOffset;
        Vector3 targetPos = endTarget.position;

        //jump to player
        if (currentNumHops + 1 == numOfHops)
        {
            Debug.Log("JUMPING TO PLAYER");
            Vector3 playerEndTargetPos = PickPlayerLocationToAttack();
            targetPos = futureCarPos + carAutoDriveRef.transform.TransformDirection(playerEndTargetPos);
            isFinalHop = true;

        }
        else
        {
            targetPos = Vector3.Lerp(currentPosition, futureCarPos, percentageJumpDistTarget);
            targetPos.y = followPoint.y;
        }

        // velocity already accounted for, so pass zero
        currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, desiredFlightTime);
        hopTimeRemaining = desiredFlightTime;



        debugFutureCarPos = futureCarPos;

        if (currentNumHops == numOfHops)
            isAlive = false;
    }


    private Vector3 PickPlayerLocationToAttack()
    {
        //hmm for now i will do a randomiser on picking which player to jump to 
        //however, i def coudl do some weight in on distance as well 

        int randomIndex = Random.Range(0, 2);

        attackingClientType = CLIENT_TYPE.HOST;
        if (randomIndex == 0)
            attackingClientType = CLIENT_TYPE.HOST;
        else if (randomIndex == 1)
            attackingClientType = CLIENT_TYPE.CLIENT;

        Vector3 refPosition = endTarget.localPosition;



        GameObject playerRef = GameManager.Instance.GetPlayer(attackingClientType);

        if (playerRef != null)
        {
            targetPlayerRef = playerRef;
            Vector3 playerPosLocalToParent = endTarget.InverseTransformPoint(playerRef.transform.position);
            refPosition = new Vector3(
                playerPosLocalToParent.x,
                endTarget.localPosition.y,
                endTarget.localPosition.z
            );
        }

        return refPosition; 
    }



    private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 predicted, float flightTime)
    {
        flightTime = Mathf.Max(flightTime, 0.01f);

        Vector3 delta = predicted - from;
        predictedLandingPos = predicted;

        Vector3 velocity = new Vector3(delta.x, 0f, delta.z) / flightTime;
        velocity.y = (delta.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

        return velocity;
    }

    private void CheckCollisionWithGround()
    {
        if (isHopping)
            return;

        if (hopTimeRemaining > 0f)
            return;



        Vector3 currentPosition = enemyPacketData.position;
        float maxDist = 1f;
        int groundLayer = LayerMask.GetMask("Ground");
        if (Physics.Raycast(currentPosition, Vector3.down, maxDist, groundLayer))
        {
            //Debug.Log("JUMPING");
            LaunchNextHop();
            isHopping = true;
        }
    }

    //private Vector3 GetAimPoint()
    //{
    //    return isFinalHop ? endTarget.position
    //                      : currentTargetPos;
    //}

    public override void DrawDebug()
    {
        Vector3 currentPosition = enemyPacketData.position;

        //Gizmos.color = Color.red;
        //Gizmos.DrawLine(currentPosition, currentTargetPos);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(predictedLandingPos, 0.5f);
        Gizmos.DrawLine(currentPosition, predictedLandingPos);


        Gizmos.color = Color.green;
        Gizmos.DrawLine(currentPosition, mainTargetBody.position);


        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(currentPosition, sphereCastRadius);


        //Debug.Log($"PREDICT: {predictedLandingPos} CAR CURR: {mainTargetBody.position}");
        //Debug.Log($"PREDICT: {predictedLandingPos} DEBUG TARGET: {debugTargetPos}");

        //Gizmos.color = Color.blue;
        //Gizmos.DrawLine(currentPosition, followPoint);
    }

}








//public void LaunchNextHop()
//{
//    currentNumHops++;

//    Vector3 currentPosition = enemyPacketData.position;


//    Vector3 targetPos = endTarget.position;

//    //final hop count as the last hop 
//    if (currentNumHops + 1== numOfHops)
//    {
//        //Debug.Log("JUMPING TO PLAYER");
//        targetPos = endTarget.position;
//        //StartCoroutine(TargettingSparkEffectCoroutine(0.3f));
//    }
//    else
//    {
//        //Set a target position that follows the main body based on a percentage jump and a set height 
//        float distance = (currentPosition - followPoint).magnitude;
//        targetPos = Vector3.MoveTowards(currentPosition, followPoint, distance * percentageJumpDistTarget);


//        //////For deviation in movement   
//        //currentTargetPos = followPoint;
//        //targetDeviation = Random.Range(-targetXDevitation, targetXDevitation);
//        //currentTargetPos += mainTargetBody.right * targetDeviation;
//    }



//    //debugTargetPos = targetPos;

//    // where the car will be when we land
//    Vector3 futureCarPos = followPoint + carAutoDriveRef.GetCurrentVelocity() * desiredFlightTime;
//    //debugFutureCarPos = futureCarPos;
//    //Vector3 futureCarPos = carAutoDriveRef.PredictPosition(desiredFlightTime);
//    futureCarPos.y += followPointYOffset;
//    debugFutureCarPos = futureCarPos;

//    // 50% of the way from us to that future point
//    targetPos = Vector3.Lerp(currentPosition, futureCarPos, percentageJumpDistTarget);
//    targetPos.y = followPoint.y;    

//    debugTargetPos = targetPos;

//    // velocity already accounted for, so pass zero
//    currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, Vector3.zero, desiredFlightTime);
//    hopTimeRemaining = desiredFlightTime;


//    //currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, carAutoDriveRef.GetCurrentVelocity(), desiredFlightTime);
//    //hopTimeRemaining = desiredFlightTime;

//    //Debug.Log("CURR VEL: " + carAutoDriveRef.GetCurrentVelocity());
//    //Debug.Log("MAIN BODY POS: " + mainTargetBody.position); 

//    //Debug.Log($"CAR VEL: {carAutoDriveRef.GetCurrentVelocity()}  mag: {carAutoDriveRef.GetCurrentVelocity().magnitude}");




//    if (currentNumHops == numOfHops)
//        isAlive = false;
//}








////TODO: ATTACK PLAYER DIRECTLY WHEN OUT OF HOPS 
//public override void Tick(float dt)
//{

//    if (!isAlive)
//    {
//        return;
//    }

//    Vector3 currentPosition = enemyPacketData.position;
//    //Vector3 targetPosition = GetAimPoint();

//    // 25/10 will do for full rotation next time, this mock rotation for testing 
//    float currentYawRotation = enemyPacketData.yawRotation;
//    Quaternion mockRotation = Quaternion.Euler(0, currentYawRotation, 0);

//    //if (hopTimeRemaining > 0.05f)
//    //{
//    //    Vector3 desired = CalculateJumpVelocity(
//    //        currentPosition,
//    //        targetPosition,
//    //        carAutoDriveRef.GetCurrentVelocity(),
//    //        hopTimeRemaining);

//    //    Vector3 h = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
//    //    Vector3 hDesired = new Vector3(desired.x, 0f, desired.z);
//    //    h = Vector3.MoveTowards(h, hDesired, airControl * dt);
//    //    currentVelocity.x = h.x;
//    //    currentVelocity.z = h.z;
//    //}

//    followPoint = mainTargetBody.position;
//    followPoint.y += followPointYOffset;

//    hopTimeRemaining -= dt;
//    //currentVelocity.y += gravityY * dt;
//    //currentPosition += currentVelocity * dt;

//    currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
//    currentVelocity.y += gravityY * dt;


//    if (currentNumHops + 1 < numOfHops)
//    {
//        if (currentVelocity.sqrMagnitude > 0.1f)
//        {
//            Quaternion targetRotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
//            mockRotation = Quaternion.Slerp(mockRotation, targetRotation, 10f * dt);
//        }
//    }
//    else
//    {
//        mockRotation = Quaternion.LookRotation(currentVelocity.normalized);
//    }

//    enemyPacketData.position = currentPosition;
//    enemyPacketData.yawRotation = mockRotation.eulerAngles.y;
//    enemyPacketData.animState = (byte)EnemyAnimState.MOVE;


//    //if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
//    //    Debug.Log("MISS DIST: " + Vector3.Distance(currentPosition, endTarget.position));

//    if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
//    {

//        //Vector3 err = mainTargetBody.InverseTransformVector(currentPosition - GetAimPoint());
//        //Debug.Log($"MISS local (x=side, y=up, z=forward): {err}");
//    }

//    if (hopTimeRemaining / desiredFlightTime < 0.9f)
//        isHopping = false;

//    CheckCollisionWithGround();

//}

































//using UnityEngine;


//public class GrasshopperEnemy : ServerEnemy
//{
//    //stats 

//    //Hopping Settings

//    //private static int numOfHopsMin = 15;
//    //private static int numOfHopsMax = 20;

//    private static int damage = 10; 


//    private static int numOfHopsMin = 3;
//    private static int numOfHopsMax = 5;
//    private static float desiredFlightTime = 2f;
//    private static float percentageJumpDistTarget = 0.7f;
//    private static float gravityY = -9.8f;

//    //Follow Settings 
//    //private static float followPointYOffset = 3f;
//    private static float followPointYOffset = 2f;
//    //private static float targetXDevitation = 2.5f;
//    private static float targetXDevitation = 0f;
//    private static float finalHopTargetYOffset = 0f; 


//    private static float sphereCastRadius = 1.5f; 

//    private static float airControl = 5f;

//    private int numOfHops;
//    private int currentNumHops;
//    private bool isFinalHop = false;

//    private float targetDeviation = 0f;

//    private Transform mainTargetBody = null;
//    private Transform endTarget = null;

//    //private Vector3 currentTargetPos = Vector3.zero;
//    private Vector3 followPoint = Vector3.zero;

//    private Vector3 currentVelocity = Vector3.zero;

//    private Vector3 predictedLandingPos = Vector3.zero;

//    private Vector3 debugTargetPos = Vector3.zero;

//    private float hopTimeRemaining = 0f;

//    private bool isAlive = true;


//    //FOR NOW I WILL DO REF LIKE THIS 
//    private CarCombatManager carCombatRef;
//    private CarAutoDriveManager carAutoDriveRef;

//    public override void Init(Transform mainBody)
//    {
//        mainTargetBody = mainBody;
//        carCombatRef = mainBody.gameObject.GetComponent<CarCombatManager>();
//        carAutoDriveRef = mainBody.gameObject.GetComponent<CarAutoDriveManager>();
//        endTarget = carCombatRef.GetCurrentCombatPosition().transform;

//        numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);
//        currentNumHops = 0;


//        followPoint = mainTargetBody.position;
//        followPoint.y += followPointYOffset;


//        //LaunchNextHop(); 

//    }

//    //TODO: ATTACK PLAYER DIRECTLY WHEN OUT OF HOPS 
//    public override void Tick(float dt)
//    {
//        if (!isAlive)
//            return;

//        Vector3 currentPosition = enemyPacketData.position;

//        // 25/10 will do for full rotation next time, this mock rotation for testing 
//        float currentYawRotation = enemyPacketData.yawRotation;
//        Quaternion mockRotation = Quaternion.Euler(0, currentYawRotation, 0);


//        if (isFinalHop)
//        {
//            //DO STEERING HERE 
//            mockRotation = Quaternion.LookRotation(currentVelocity.normalized);

//            CheckCollisionWithPlayer();
//        }
//        else
//        {
//            Quaternion targetRotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
//            mockRotation = Quaternion.Slerp(mockRotation, targetRotation, 10f * dt);
//        }


//        //if (hopTimeRemaining > 0.05f)
//        //{
//        //    Vector3 desired = CalculateJumpVelocity(
//        //        currentPosition,
//        //        targetPosition,
//        //        carAutoDriveRef.GetCurrentVelocity(),
//        //        hopTimeRemaining);

//        //    Vector3 h = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
//        //    Vector3 hDesired = new Vector3(desired.x, 0f, desired.z);
//        //    h = Vector3.MoveTowards(h, hDesired, airControl * dt);
//        //    currentVelocity.x = h.x;
//        //    currentVelocity.z = h.z;
//        //}

//        followPoint = mainTargetBody.position;
//        followPoint.y += followPointYOffset;

//        hopTimeRemaining -= dt;

//        currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
//        currentVelocity.y += gravityY * dt;

//        enemyPacketData.position = currentPosition;
//        enemyPacketData.yawRotation = mockRotation.eulerAngles.y;
//        enemyPacketData.animState = (byte)EnemyAnimState.MOVE; 


//        if (hopTimeRemaining / desiredFlightTime < 0.9f)
//            isHopping = false;


//        //Debug.Log("HOP TIME: " + hopTimeRemaining);


//        //if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
//        //{
//        //    Debug.Log($"SOLVER ERR (me vs predicted): {Vector3.Distance(enemyPacketData.position, predictedLandingPos):F2}");
//        //    Debug.Log($"CAR PREDICTION ERR (car vs futureCarPos): {Vector3.Distance(mainTargetBody.position + Vector3.up * followPointYOffset, debugFutureCarPos):F2}");

//        //    Vector3 local = mainTargetBody.InverseTransformPoint(enemyPacketData.position);
//        //    Debug.Log($"LOCAL MISS x(side)={local.x:F2} z(fwd)={local.z:F2}");
//        //}

//        CheckCollisionWithGround();


//    }

//    private Vector3 debugFutureCarPos = Vector3.zero;

//    //public void LaunchNextHop()
//    //{
//    //    currentNumHops++;

//    //    Vector3 currentPosition = enemyPacketData.position;


//    //    Vector3 targetPos = endTarget.position;

//    //    //final hop count as the last hop 
//    //    if (currentNumHops + 1== numOfHops)
//    //    {
//    //        //Debug.Log("JUMPING TO PLAYER");
//    //        targetPos = endTarget.position;
//    //        //StartCoroutine(TargettingSparkEffectCoroutine(0.3f));
//    //    }
//    //    else
//    //    {
//    //        //Set a target position that follows the main body based on a percentage jump and a set height 
//    //        float distance = (currentPosition - followPoint).magnitude;
//    //        targetPos = Vector3.MoveTowards(currentPosition, followPoint, distance * percentageJumpDistTarget);


//    //        //////For deviation in movement   
//    //        //currentTargetPos = followPoint;
//    //        //targetDeviation = Random.Range(-targetXDevitation, targetXDevitation);
//    //        //currentTargetPos += mainTargetBody.right * targetDeviation;
//    //    }



//    //    //debugTargetPos = targetPos;

//    //    // where the car will be when we land
//    //    Vector3 futureCarPos = followPoint + carAutoDriveRef.GetCurrentVelocity() * desiredFlightTime;
//    //    //debugFutureCarPos = futureCarPos;
//    //    //Vector3 futureCarPos = carAutoDriveRef.PredictPosition(desiredFlightTime);
//    //    futureCarPos.y += followPointYOffset;
//    //    debugFutureCarPos = futureCarPos;

//    //    // 50% of the way from us to that future point
//    //    targetPos = Vector3.Lerp(currentPosition, futureCarPos, percentageJumpDistTarget);
//    //    targetPos.y = followPoint.y;    

//    //    debugTargetPos = targetPos;

//    //    // velocity already accounted for, so pass zero
//    //    currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, Vector3.zero, desiredFlightTime);
//    //    hopTimeRemaining = desiredFlightTime;


//    //    //currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, carAutoDriveRef.GetCurrentVelocity(), desiredFlightTime);
//    //    //hopTimeRemaining = desiredFlightTime;

//    //    //Debug.Log("CURR VEL: " + carAutoDriveRef.GetCurrentVelocity());
//    //    //Debug.Log("MAIN BODY POS: " + mainTargetBody.position); 

//    //    //Debug.Log($"CAR VEL: {carAutoDriveRef.GetCurrentVelocity()}  mag: {carAutoDriveRef.GetCurrentVelocity().magnitude}");




//    //    if (currentNumHops == numOfHops)
//    //        isAlive = false;
//    //}



//    private void CheckCollisionWithPlayer()
//    {
//        Vector3 currentPosition = enemyPacketData.position;
//        int playerMask = 1 << LayerMask.NameToLayer("Player");


//        Collider[] hitColliders = Physics.OverlapSphere(currentPosition, sphereCastRadius, playerMask);

//        if (hitColliders.Length > 0)
//        {
//            Collider hitTarget = hitColliders[0];
//            enemyPacketData.health = 0;

//            PlayerHealth playerHp = hitTarget.gameObject.GetComponent<PlayerHealth>();

//            int playerNewHealth = playerHp.GetHealth() - damage;
//            playerHp.SetHealth(playerNewHealth); 

//            Debug.Log("COLLIDED WITH: " + hitTarget.gameObject.name);
//        }

//    }



//    public void LaunchNextHop()
//    {

//        Vector3 currentPosition = enemyPacketData.position;

//        currentNumHops++;

//        Vector3 futureCarPos = carAutoDriveRef.PredictPosition(desiredFlightTime);
//        futureCarPos.y += followPointYOffset;
//        Vector3 targetPos = endTarget.position;

//        //jump to player
//        if (currentNumHops + 1 == numOfHops)
//        {
//            Debug.Log("JUMPING TO PLAYER");
//            targetPos = futureCarPos + carAutoDriveRef.transform.TransformDirection(endTarget.localPosition);
//            isFinalHop = true; 

//        }
//        else
//        {
//            //Set a target position that follows the main body based on a percentage jump and a set height 
//            targetPos = Vector3.Lerp(currentPosition, futureCarPos, percentageJumpDistTarget);
//            targetPos.y = followPoint.y;
//        }


//        debugTargetPos = targetPos;

//        // velocity already accounted for, so pass zero
//        currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, desiredFlightTime);
//        hopTimeRemaining = desiredFlightTime;



//        debugFutureCarPos = futureCarPos;

//        if (currentNumHops == numOfHops)
//            isAlive = false;
//    }



//    private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 predicted, float flightTime)
//    {
//        flightTime = Mathf.Max(flightTime, 0.01f);

//        Vector3 delta = predicted - from;
//        predictedLandingPos = predicted;

//        Vector3 velocity = new Vector3(delta.x, 0f, delta.z) / flightTime;
//        velocity.y = (delta.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

//        return velocity;
//    }



//    //private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 to, Vector3 targetVelocity, float flightTime)
//    //{
//    //    flightTime = Mathf.Max(flightTime, 0.01f);

//    //    Vector3 predicted = to + targetVelocity * flightTime;
//    //    Vector3 delta = predicted - from;
//    //    predictedLandingPos = predicted;

//    //    Vector3 velocity = new Vector3(delta.x, 0f, delta.z) / flightTime;
//    //    velocity.y = (delta.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

//    //    return velocity;
//    //}

//    private bool isHopping = false;

//    private void CheckCollisionWithGround()
//    {
//        if (isHopping)
//            return;

//        if (hopTimeRemaining > 0f)
//            return; 



//        Vector3 currentPosition = enemyPacketData.position;
//        float maxDist = 1f;
//        int groundLayer = LayerMask.GetMask("Ground");
//        if (Physics.Raycast(currentPosition, Vector3.down, maxDist, groundLayer))
//        {
//            //Debug.Log("JUMPING");
//            LaunchNextHop();
//            isHopping = true;
//        }
//    }

//    //private Vector3 GetAimPoint()
//    //{
//    //    return isFinalHop ? endTarget.position
//    //                      : currentTargetPos;
//    //}

//    public override void DrawDebug()
//    {
//        Vector3 currentPosition = enemyPacketData.position;

//        //Gizmos.color = Color.red;
//        //Gizmos.DrawLine(currentPosition, currentTargetPos);

//        Gizmos.color = Color.red;
//        Gizmos.DrawWireSphere(predictedLandingPos, 0.5f);
//        Gizmos.DrawLine(currentPosition, predictedLandingPos);


//        Gizmos.color = Color.green;
//        Gizmos.DrawLine(currentPosition, mainTargetBody.position);


//        Gizmos.color = Color.red;
//        Gizmos.DrawWireSphere(currentPosition, sphereCastRadius);


//        //Debug.Log($"PREDICT: {predictedLandingPos} CAR CURR: {mainTargetBody.position}");
//        //Debug.Log($"PREDICT: {predictedLandingPos} DEBUG TARGET: {debugTargetPos}");

//        //Gizmos.color = Color.blue;
//        //Gizmos.DrawLine(currentPosition, followPoint);
//    }

//}








////public void LaunchNextHop()
////{
////    currentNumHops++;

////    Vector3 currentPosition = enemyPacketData.position;


////    Vector3 targetPos = endTarget.position;

////    //final hop count as the last hop 
////    if (currentNumHops + 1== numOfHops)
////    {
////        //Debug.Log("JUMPING TO PLAYER");
////        targetPos = endTarget.position;
////        //StartCoroutine(TargettingSparkEffectCoroutine(0.3f));
////    }
////    else
////    {
////        //Set a target position that follows the main body based on a percentage jump and a set height 
////        float distance = (currentPosition - followPoint).magnitude;
////        targetPos = Vector3.MoveTowards(currentPosition, followPoint, distance * percentageJumpDistTarget);


////        //////For deviation in movement   
////        //currentTargetPos = followPoint;
////        //targetDeviation = Random.Range(-targetXDevitation, targetXDevitation);
////        //currentTargetPos += mainTargetBody.right * targetDeviation;
////    }



////    //debugTargetPos = targetPos;

////    // where the car will be when we land
////    Vector3 futureCarPos = followPoint + carAutoDriveRef.GetCurrentVelocity() * desiredFlightTime;
////    //debugFutureCarPos = futureCarPos;
////    //Vector3 futureCarPos = carAutoDriveRef.PredictPosition(desiredFlightTime);
////    futureCarPos.y += followPointYOffset;
////    debugFutureCarPos = futureCarPos;

////    // 50% of the way from us to that future point
////    targetPos = Vector3.Lerp(currentPosition, futureCarPos, percentageJumpDistTarget);
////    targetPos.y = followPoint.y;    

////    debugTargetPos = targetPos;

////    // velocity already accounted for, so pass zero
////    currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, Vector3.zero, desiredFlightTime);
////    hopTimeRemaining = desiredFlightTime;


////    //currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, carAutoDriveRef.GetCurrentVelocity(), desiredFlightTime);
////    //hopTimeRemaining = desiredFlightTime;

////    //Debug.Log("CURR VEL: " + carAutoDriveRef.GetCurrentVelocity());
////    //Debug.Log("MAIN BODY POS: " + mainTargetBody.position); 

////    //Debug.Log($"CAR VEL: {carAutoDriveRef.GetCurrentVelocity()}  mag: {carAutoDriveRef.GetCurrentVelocity().magnitude}");




////    if (currentNumHops == numOfHops)
////        isAlive = false;
////}








//////TODO: ATTACK PLAYER DIRECTLY WHEN OUT OF HOPS 
////public override void Tick(float dt)
////{

////    if (!isAlive)
////    {
////        return;
////    }

////    Vector3 currentPosition = enemyPacketData.position;
////    //Vector3 targetPosition = GetAimPoint();

////    // 25/10 will do for full rotation next time, this mock rotation for testing 
////    float currentYawRotation = enemyPacketData.yawRotation;
////    Quaternion mockRotation = Quaternion.Euler(0, currentYawRotation, 0);

////    //if (hopTimeRemaining > 0.05f)
////    //{
////    //    Vector3 desired = CalculateJumpVelocity(
////    //        currentPosition,
////    //        targetPosition,
////    //        carAutoDriveRef.GetCurrentVelocity(),
////    //        hopTimeRemaining);

////    //    Vector3 h = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
////    //    Vector3 hDesired = new Vector3(desired.x, 0f, desired.z);
////    //    h = Vector3.MoveTowards(h, hDesired, airControl * dt);
////    //    currentVelocity.x = h.x;
////    //    currentVelocity.z = h.z;
////    //}

////    followPoint = mainTargetBody.position;
////    followPoint.y += followPointYOffset;

////    hopTimeRemaining -= dt;
////    //currentVelocity.y += gravityY * dt;
////    //currentPosition += currentVelocity * dt;

////    currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
////    currentVelocity.y += gravityY * dt;


////    if (currentNumHops + 1 < numOfHops)
////    {
////        if (currentVelocity.sqrMagnitude > 0.1f)
////        {
////            Quaternion targetRotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
////            mockRotation = Quaternion.Slerp(mockRotation, targetRotation, 10f * dt);
////        }
////    }
////    else
////    {
////        mockRotation = Quaternion.LookRotation(currentVelocity.normalized);
////    }

////    enemyPacketData.position = currentPosition;
////    enemyPacketData.yawRotation = mockRotation.eulerAngles.y;
////    enemyPacketData.animState = (byte)EnemyAnimState.MOVE;


////    //if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
////    //    Debug.Log("MISS DIST: " + Vector3.Distance(currentPosition, endTarget.position));

////    if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
////    {

////        //Vector3 err = mainTargetBody.InverseTransformVector(currentPosition - GetAimPoint());
////        //Debug.Log($"MISS local (x=side, y=up, z=forward): {err}");
////    }

////    if (hopTimeRemaining / desiredFlightTime < 0.9f)
////        isHopping = false;

////    CheckCollisionWithGround();

////}
