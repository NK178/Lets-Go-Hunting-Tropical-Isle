


using Unity.Networking.Transport.Analytics;
using UnityEngine;

/// <summary>
/// 
/// 
/// </summary>

public class GrasshopperEnemy : ServerEnemy
{

    //stats 
    private static int damage = 10;

    //Movement Settings
    private static int numOfHopsMin = 3;
    private static int numOfHopsMax = 5;

    private static float desiredFlightTime = 2f;
    private static float gravityY = -9.8f;

    //Follow Settings 
    //private static float followPointYOffset = 2f;

    private static float followPointYOffset = 0f;
    private static float targetXDevitation = 2f;

    private static float movingDirectionOffset = 5f;

    private static float boidStrength = 1f;
    private static float maxBoidNudge = 10f;

    //private static Vector3 finalTargetOffsetVariance = new Vector3(0.5f, 0.15f, 0f);

    //TODO: IF MULTIPLAYER DONT DO THIS!!! OR HAVE A DIFF 
    private static Vector3 singlePlayerTargetOffsetVariance = new Vector3(2f, 0.5f, 0f);
    private static Vector3 multiPlayerTargetOffsetVariance = new Vector3(0.3f, 0.1f, 0f);

    private int numOfHops;
    private int currentNumHops;
    private bool isFinalHop = false;
    private float hopTimeRemaining = 0f;

    private Transform mainTargetBody = null;
    private Transform endTarget = null;

    private Vector3 followPoint = Vector3.zero;
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 predictedLandingPos = Vector3.zero;


    // 31/11 (AT SOME POINT SHLD CHANGE NGL) FOR NOW I WILL DO REF LIKE THIS 
    private CarCombatManager carCombatRef;
    private CarAutoDriveManager carAutoDriveRef;

    private Vector3 movingDirection = Vector3.zero;
    private Vector3 finalTargetLocalPlayer = Vector3.zero;

    private CLIENT_TYPE attackingClientType = CLIENT_TYPE.HOST;
    private GameObject targetPlayerRef = null;

    private Vector3 finalTargetOffset = new Vector3(0, 0.5f, 2f);

    //Very important guy
    //private Vector3 targetOffset = Vector3.zero;
    private Vector3 targetPosRef = Vector3.zero;

    public override bool ShouldUseBoids => true;
    private bool isAlive = true;
    private bool isHopping = false;

    private bool carRel;
    private Vector3 localPos, localVel;

    public override EnemyPacketData GetSendPacket()
    {
        var p = enemyPacketData;
        if (carRel)
        {
            p.position = localPos;
            p.velocity = localVel;
            p.animState |= EnemyPacketFlags.CarRelative;
        }
        return p;
    }


    public override void Init(Transform target, Vector3 enemyTargetOffset)
    {
        mainTargetBody = target;
        carCombatRef = target.gameObject.GetComponent<CarCombatManager>();
        carAutoDriveRef = target.gameObject.GetComponent<CarAutoDriveManager>();
        endTarget = carCombatRef.GetCurrentCombatPosition().transform;
        targetPosRef = endTarget.position;
        //numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);

        if (setting != null)
        {
            if (setting is GrasshopperSetting grassSetting)
            {
                numOfHops = Random.Range(grassSetting.minHopCount, grassSetting.maxHopCount + 1);
            }
        }
        else
        {
            //Default back to normal 
            numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);
        }

        currentNumHops = 0;
        hopTimeRemaining = 10f;
        //isHopping = true;        

        targetOffset = enemyTargetOffset;
        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;
    }

    //TODO: ATTACK PLAYER DIRECTLY WHEN OUT OF HOPS 
    public override void Tick(float dt)
    {
        if (!isAlive)
            return;
        if (carRel) { StepCarRelative(dt); return; }

        Vector3 currentPosition = enemyPacketData.position;
        Vector3 prevPos = enemyPacketData.position;
        Vector3 eularRotation = enemyPacketData.eulerAngles;
        Quaternion currentRotation = Quaternion.Euler(eularRotation.x, eularRotation.y, eularRotation.z);

        Vector3 targetDirection = Vector3.zero;

        //if (isFinalHop)
        //{
        //    //// live position of the combat point, it already rotates with the car
        //    //Vector3 liveTarget = endTarget.position;

        //    //// lead it by the car's velocity over the time left
        //    //Vector3 carVel = carAutoDriveRef.GetMeasuredVelocity();
        //    //Vector3 futureTarget = liveTarget + carVel * hopTimeRemaining;
        //    //futureTarget.y -= finalTargetYOffset;

        //    //Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
        //    //currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

        //    //HandleAttackPlayer();
        //    float finalTargetYOffset = 1.2f;

        //    Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
        //    Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
        //    futureTarget.y -= finalTargetYOffset;
        //    futureTarget.z -= 0.5f;

        //    Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
        //    currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

        //    Vector3 adjustedTargetPos = futureTarget + futureTarget.normalized * movingDirectionOffset;
        //    movingDirection = adjustedTargetPos - currentPosition;
        //    movingDirection.y = 0;

        //}

        if (!isFinalHop)
        {
            Vector3 adjustedTargetPos = targetPosRef + targetPosRef.normalized * movingDirectionOffset;
            movingDirection = adjustedTargetPos - enemyPacketData.position;
            movingDirection.y = 0;

        }

        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;

        //hopTimeRemaining -= dt;
        //currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
        //currentVelocity.y += gravityY * dt;

        float step = isFinalHop ? Mathf.Min(dt, Mathf.Max(hopTimeRemaining, 0f)) : dt;
        hopTimeRemaining -= step;
        if (isFinalHop && hopTimeRemaining < 0.0005f) hopTimeRemaining = 0f;

        currentPosition += currentVelocity * step + 0.5f * new Vector3(0f, gravityY, 0f) * step * step;
        currentVelocity.y += gravityY * step;



        Quaternion targetRotation = Quaternion.LookRotation(movingDirection, Vector3.up);

        enemyPacketData.position = currentPosition;
        enemyPacketData.velocity = currentVelocity;
        enemyPacketData.eulerAngles = targetRotation.eulerAngles;
        enemyPacketData.animState = (byte)EnemyAnimState.MOVE;

        if (isFinalHop)
            HandleAttackPlayer();

        if (hopTimeRemaining / desiredFlightTime < 0.9f)
            isHopping = false;

        //CheckCollisionWithGround();

        if (!isFinalHop)
        {
            if (TryFindLanding(prevPos, currentPosition, out Vector3 landPos))
            {
                currentPosition = landPos;
                enemyPacketData.position = landPos;
                //enemyPacketData.velocity = Vector3.zero;
                LaunchNextHop();
                enemyPacketData.velocity = currentVelocity;
                isHopping = true;
            }
            else if (hopTimeRemaining < lostGroundTimeout && !isHopping)
            {
                // safety net: ground was missed, so relaunch rather than falling forever
                LaunchNextHop();
                isHopping = true;
            }
        }

    }

    private void StepCarRelative(float dt)
    {
        float step = Mathf.Min(dt, hopTimeRemaining);
        hopTimeRemaining -= step;
        if (hopTimeRemaining < 0.0005f) hopTimeRemaining = 0f;

        localPos += localVel * step + 0.5f * new Vector3(0f, gravityY, 0f) * step * step;
        localVel.y += gravityY * step;

        // world copies for boids, rotation, debug
        enemyPacketData.position = mainTargetBody.TransformPoint(localPos);
        Vector3 worldVel = mainTargetBody.TransformDirection(localVel);
        enemyPacketData.velocity = worldVel;
        worldVel.y = 0f;
        if (worldVel.sqrMagnitude > 0.001f)
            enemyPacketData.eulerAngles = Quaternion.LookRotation(worldVel).eulerAngles;
        enemyPacketData.animState = (byte)EnemyAnimState.MOVE;

        HandleAttackPlayer();   // keep the null guard from earlier
    }


    private void HandleAttackPlayer()
    {

        //wont do the collision method check time instead 
        if (hopTimeRemaining <= 0f)
        {
            PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
            int playerNewHealth = playerHp.GetHealth() - damage;

            //Since it calls the specific player, it deals damage accurately 
            playerHp.SetHealth(playerNewHealth);

            enemyPacketData.health = 0;
            DiedFromKill = false;

        }


        ////wont do the collision method check time instead 
        //if (hopTimeRemaining / desiredFlightTime < 0.03f)
        //{
        //    PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
        //    int playerNewHealth = playerHp.GetHealth() - damage;

        //    //Since it calls the specific player, it deals damage accurately 
        //    playerHp.SetHealth(playerNewHealth);

        //    enemyPacketData.health = 0;
        //}
    }


    public void LaunchNextHop()
    {
        Debug.Log($"LAUNCH remaining={hopTimeRemaining:F2} y={enemyPacketData.position.y:F2}");
        Vector3 currentPosition = enemyPacketData.position;

        currentNumHops++;

        Vector3 futureCarPos = carAutoDriveRef.PredictPosition(desiredFlightTime);
        futureCarPos.y += followPointYOffset;

        Vector3 targetPos = endTarget.position;

        ////jump to player
        //if (currentNumHops + 1 == numOfHops)
        //{
        //    Debug.Log("JUMPING TO PLAYER");
        //    Vector3 playerEndTargetPos = PickPlayerLocationToAttack();
        //    //targetPos = futureCarPos + carAutoDriveRef.transform.TransformDirection(playerEndTargetPos);
        //    ////float finalTargetYOffset = 1.5f;
        //    ////targetPos.y -= finalTargetYOffset;
        //    //isFinalHop = true;


        //    carAutoDriveRef.PredictPose(desiredFlightTime, out Vector3 cp, out Quaternion cr);
        //    targetPos = cp + cr * playerEndTargetPos;
        //    targetPos.y -= 1.2f;     // your existing finalTargetYOffset
        //    targetPos.z -= 0.5f;     // your existing z tweak
        //    targetPosRef = targetPos;
        //    isFinalHop = true;

        //}

        if (currentNumHops + 1 == numOfHops)
        {
            Vector3 playerLocal = PickPlayerLocationToAttack();   // already car-local

            finalTargetLocalPlayer = playerLocal; 
            
            localPos = mainTargetBody.InverseTransformPoint(currentPosition);
            localVel = CalculateJumpVelocity(localPos, playerLocal, desiredFlightTime);
            hopTimeRemaining = desiredFlightTime;
            isFinalHop = true;
            carRel = true;
            onAboutToAttack?.Invoke(enemyPacketData.id);
            return;
        }
        else
        {
            //// 23/11 CURRENT METHOD I WILL USE, MAY OR MAY NOT BE GUD ENUFF ILL SEE HOW 
            //Transform car = carAutoDriveRef.transform;

            //int hopsLeft = numOfHops - currentNumHops;
            //float t = 1f / Mathf.Max(hopsLeft, 1);

            ////calcualte in local space then convert to world
            //Vector3 localNow = car.InverseTransformPoint(currentPosition);
            //Vector3 localGoal = targetOffset;
            //Vector3 localTarget = Vector3.Lerp(localNow, localGoal, t);
            //targetPos = futureCarPos + car.TransformDirection(localTarget);
            //targetPos.y = followPoint.y;
            //targetPosRef = targetPos;



            Transform car = carAutoDriveRef.transform;

            int hopsLeft = numOfHops - currentNumHops;
            float t = 1f / Mathf.Max(hopsLeft, 1);
            float xDeviation = UnityEngine.Random.Range(-targetXDevitation, targetXDevitation);

            Vector3 localNow = car.InverseTransformPoint(currentPosition);
            Vector3 localGoal = targetOffset;
            Vector3 localTarget = Vector3.Lerp(localNow, localGoal, t);

            localTarget.x += xDeviation;
            targetPos = futureCarPos + car.TransformDirection(localTarget);

            // boid nudge on the landing point (flattened so it can't change height)
            Vector3 boidNudge = new Vector3(boidSteer.x, 0f, boidSteer.z) * boidStrength;
            boidNudge = Vector3.ClampMagnitude(boidNudge, maxBoidNudge);
            //Debug.Log("BOID NUGDE: " + boidNudge);

            debugRawTarget = targetPos;
            targetPos += boidNudge;

            targetPos.y = GroundHeightAt(targetPos, followPoint.y);

            //targetPos.y = followPoint.y;
            //targetPos.x += xDeviation;

            targetPosRef = targetPos;
        }

        // Vector3 desired = (followPointVector.normalized + wallBoid * boidStrength).normalized;
        //Vector3 jumpVelocity = CalculateJumpVelocity(currentPosition, targetPos, desiredFlightTime);
        //currentVelocity = jumpVelocity + (jumpVelocity.normalized + boidSteer * boidStrength);

        currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, desiredFlightTime);
        hopTimeRemaining = desiredFlightTime;

        //debugFutureCarPos = futureCarPos;

        if (currentNumHops == numOfHops)
            isAlive = false;
    }

    private float GroundHeightAt(Vector3 p, float fallbackY)
    {
        Vector3 origin = new Vector3(p.x, p.y + 20f, p.z);
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit h, 60f, groundMask))
            return h.point.y + groundOffset;
        return fallbackY;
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

        Vector3 refPosition = mainTargetBody.InverseTransformPoint(endTarget.position);

        GameObject playerRef = GameManager.Instance.GetPlayer(attackingClientType);

        if (playerRef != null)
        {
            targetPlayerRef = playerRef;

            Vector3 selectedOffsetVariance = singlePlayerTargetOffsetVariance;
            if (!GameManager.Instance.IsGameSinglePlayer())
                selectedOffsetVariance = multiPlayerTargetOffsetVariance;

            float targetZoffset = finalTargetOffset.z + Random.Range(-selectedOffsetVariance.z, selectedOffsetVariance.z);
            float targetYoffset = finalTargetOffset.y + Random.Range(-selectedOffsetVariance.y, selectedOffsetVariance.y);
            float targetXoffset = finalTargetOffset.x + Random.Range(-selectedOffsetVariance.x, selectedOffsetVariance.x);

            //float targetZoffset = finalTargetOffset.z + singlePlayerTargetOffsetVariance.z;
            //float targetYoffset = finalTargetOffset.y + singlePlayerTargetOffsetVariance.y;
            //float targetXoffset = finalTargetOffset.x + singlePlayerTargetOffsetVariance.x;

            Vector3 fowardOffset = playerRef.transform.forward * targetZoffset;
            Vector3 verticalOffset = playerRef.transform.up * targetYoffset;
            Vector3 horizontalOffset = playerRef.transform.right * targetXoffset; 

            Vector3 localPosition = playerRef.transform.position + fowardOffset + verticalOffset + horizontalOffset;
            refPosition = mainTargetBody.InverseTransformPoint(localPosition);
            //finalTargetLocalOffset = refPosition;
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


    private static int groundMask = LayerMask.GetMask("Ground");
    private static float landRadius = 0.3f;     // roughly the grasshopper's size
    private static float groundOffset = 0f;     // pivot height above the ground; tune to your model
    private static float lostGroundTimeout = -0.3f;

    private bool TryFindLanding(Vector3 prevPos, Vector3 newPos, out Vector3 landPos)
    {
        landPos = newPos;

        // only while falling, and not right after launch
        if (currentVelocity.y >= 0f || isHopping)
            return false;

        // start above the old position so we never begin inside the ground
        Vector3 start = prevPos + Vector3.up * 0.5f;
        Vector3 end = newPos;
        Vector3 dir = end - start;
        float dist = dir.magnitude;
        if (dist < 0.0001f) return false;

        if (Physics.SphereCast(start, landRadius, dir / dist, out RaycastHit hit, dist + 0.1f, groundMask))
        {
            landPos = new Vector3(newPos.x, hit.point.y + groundOffset, newPos.z);
            return true;
        }
        return false;
    }


    private Vector3 debugRawTarget = Vector3.zero;

    public override void DrawDebug()
    {
        if (isFinalHop && mainTargetBody != null)
        {
            // local target -> world, follows the car every frame
            Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalPlayer);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(liveTarget, 0.3f);

            // line from grasshopper to the live end target
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(enemyPacketData.position, liveTarget);
        }
        else
        {
            // normal world-space hops
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(debugRawTarget, 0.5f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(debugRawTarget, predictedLandingPos);
        }
    }


    //public override void DrawDebug()
    //{
    //    Vector3 currentPosition = enemyPacketData.position;

    //    //Gizmos.color = Color.red;
    //    //Gizmos.DrawWireSphere(predictedLandingPos, 0.5f);
    //    //Gizmos.DrawLine(currentPosition, predictedLandingPos);

    //    Gizmos.color = Color.yellow;
    //    Gizmos.DrawWireSphere(debugRawTarget, 0.5f);

    //    // the nudge itself
    //    Gizmos.color = Color.cyan;
    //    Gizmos.DrawLine(debugRawTarget, predictedLandingPos);

    //    if (isFinalHop)
    //    {
    //        Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
    //        Gizmos.color = Color.cyan;
    //        Gizmos.DrawWireSphere(liveTarget, 0.15f);
    //    }

    //}

}



















//using UnityEngine;

///// <summary>
///// 
///// 
///// </summary>


//public class GrasshopperEnemy : ServerEnemy
//{

//    //stats 
//    private static int damage = 10;

//    //Movement Settings
//    private static int numOfHopsMin = 3;
//    private static int numOfHopsMax = 5;

//    //private static int numOfHopsMin = 2;
//    //private static int numOfHopsMax = 3;
//    private static float desiredFlightTime = 2f;
//    private static float gravityY = -9.8f;

//    //Follow Settings 
//    //private static float followPointYOffset = 2f;

//    private static float followPointYOffset = 0f;
//    private static float targetXDevitation = 2f;

//    private static float movingDirectionOffset = 5f;

//    private static float boidStrength = 1f;
//    private static float maxBoidNudge = 10f;

//    private int numOfHops;
//    private int currentNumHops;
//    private bool isFinalHop = false;
//    private float hopTimeRemaining = 0f;

//    private Transform mainTargetBody = null;
//    private Transform endTarget = null;

//    private Vector3 followPoint = Vector3.zero; 
//    private Vector3 currentVelocity = Vector3.zero;
//    private Vector3 predictedLandingPos = Vector3.zero;


//    // 31/11 (AT SOME POINT SHLD CHANGE NGL) FOR NOW I WILL DO REF LIKE THIS 
//    private CarCombatManager carCombatRef;
//    private CarAutoDriveManager carAutoDriveRef;

//    private Vector3 movingDirection = Vector3.zero;
//    private Vector3 finalTargetLocalOffset = Vector3.zero;

//    private CLIENT_TYPE attackingClientType = CLIENT_TYPE.HOST;
//    private GameObject targetPlayerRef = null;

//    private Vector3 finalTargetOffset = new Vector3(0, 0.5f, 1f);

//    //Very important guy
//    //private Vector3 targetOffset = Vector3.zero;
//    private Vector3 targetPosRef = Vector3.zero;

//    public override bool ShouldUseBoids => true;
//    private bool isAlive = true;
//    private bool isHopping = false;

//    private bool carRel;
//    private Vector3 localPos, localVel;

//    public override EnemyPacketData GetSendPacket()
//    {
//        var p = enemyPacketData;
//        if (carRel)
//        {
//            p.position = localPos;
//            p.velocity = localVel;
//            p.animState |= EnemyPacketFlags.CarRelative;
//        }
//        return p;
//    }


//    public override void Init(Transform target, Vector3 enemyTargetOffset)
//    {
//        mainTargetBody = target;
//        carCombatRef = target.gameObject.GetComponent<CarCombatManager>();
//        carAutoDriveRef = target.gameObject.GetComponent<CarAutoDriveManager>();
//        endTarget = carCombatRef.GetCurrentCombatPosition().transform;
//        targetPosRef = endTarget.position;
//        numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);
//        currentNumHops = 0;
//        hopTimeRemaining = 10f;
//        //isHopping = true;        

//        targetOffset = enemyTargetOffset;
//        followPoint = mainTargetBody.position;
//        followPoint.y += followPointYOffset;
//    }

//    //TODO: ATTACK PLAYER DIRECTLY WHEN OUT OF HOPS 
//    public override void Tick(float dt)
//    {
//        if (!isAlive)
//            return;
//        if (carRel) { StepCarRelative(dt); return; }

//        Vector3 currentPosition = enemyPacketData.position;
//        Vector3 prevPos = enemyPacketData.position;
//        Vector3 eularRotation = enemyPacketData.eulerAngles;
//        Quaternion currentRotation = Quaternion.Euler(eularRotation.x, eularRotation.y, eularRotation.z);

//        Vector3 targetDirection = Vector3.zero;

//        //if (isFinalHop)
//        //{
//        //    //// live position of the combat point, it already rotates with the car
//        //    //Vector3 liveTarget = endTarget.position;

//        //    //// lead it by the car's velocity over the time left
//        //    //Vector3 carVel = carAutoDriveRef.GetMeasuredVelocity();
//        //    //Vector3 futureTarget = liveTarget + carVel * hopTimeRemaining;
//        //    //futureTarget.y -= finalTargetYOffset;

//        //    //Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
//        //    //currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

//        //    //HandleAttackPlayer();
//        //    float finalTargetYOffset = 1.2f;

//        //    Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
//        //    Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
//        //    futureTarget.y -= finalTargetYOffset;
//        //    futureTarget.z -= 0.5f;

//        //    Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
//        //    currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

//        //    Vector3 adjustedTargetPos = futureTarget + futureTarget.normalized * movingDirectionOffset;
//        //    movingDirection = adjustedTargetPos - currentPosition;
//        //    movingDirection.y = 0;

//        //}

//        if (!isFinalHop)
//        {
//            Vector3 adjustedTargetPos = targetPosRef + targetPosRef.normalized * movingDirectionOffset;
//            movingDirection = adjustedTargetPos - enemyPacketData.position;
//            movingDirection.y = 0;

//        }

//        followPoint = mainTargetBody.position;
//        followPoint.y += followPointYOffset;

//        //hopTimeRemaining -= dt;
//        //currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
//        //currentVelocity.y += gravityY * dt;

//        float step = isFinalHop ? Mathf.Min(dt, Mathf.Max(hopTimeRemaining, 0f)) : dt;
//        hopTimeRemaining -= step;
//        if (isFinalHop && hopTimeRemaining < 0.0005f) hopTimeRemaining = 0f;

//        currentPosition += currentVelocity * step + 0.5f * new Vector3(0f, gravityY, 0f) * step * step;
//        currentVelocity.y += gravityY * step;



//        Quaternion targetRotation = Quaternion.LookRotation(movingDirection, Vector3.up);

//        enemyPacketData.position = currentPosition;
//        enemyPacketData.velocity = currentVelocity;
//        enemyPacketData.eulerAngles = targetRotation.eulerAngles;
//        enemyPacketData.animState = (byte)EnemyAnimState.MOVE;

//        if (isFinalHop)
//            HandleAttackPlayer();

//        if (hopTimeRemaining / desiredFlightTime < 0.9f)
//            isHopping = false;

//        //CheckCollisionWithGround();



//        if (!isFinalHop)
//        {
//            if (TryFindLanding(prevPos, currentPosition, out Vector3 landPos))
//            {
//                currentPosition = landPos;
//                enemyPacketData.position = landPos;
//                //enemyPacketData.velocity = Vector3.zero;
//                LaunchNextHop();
//                enemyPacketData.velocity = currentVelocity;
//                isHopping = true;
//            }
//            else if (hopTimeRemaining < lostGroundTimeout && !isHopping)
//            {
//                // safety net: ground was missed, so relaunch rather than falling forever
//                LaunchNextHop();
//                isHopping = true;
//            }
//        }

//    }

//    private void StepCarRelative(float dt)
//    {
//        float step = Mathf.Min(dt, hopTimeRemaining);
//        hopTimeRemaining -= step;
//        if (hopTimeRemaining < 0.0005f) hopTimeRemaining = 0f;

//        localPos += localVel * step + 0.5f * new Vector3(0f, gravityY, 0f) * step * step;
//        localVel.y += gravityY * step;

//        // world copies for boids, rotation, debug
//        enemyPacketData.position = mainTargetBody.TransformPoint(localPos);
//        Vector3 worldVel = mainTargetBody.TransformDirection(localVel);
//        enemyPacketData.velocity = worldVel;
//        worldVel.y = 0f;
//        if (worldVel.sqrMagnitude > 0.001f)
//            enemyPacketData.eulerAngles = Quaternion.LookRotation(worldVel).eulerAngles;
//        enemyPacketData.animState = (byte)EnemyAnimState.MOVE;

//        HandleAttackPlayer();   // keep the null guard from earlier
//    }


//    private void HandleAttackPlayer()
//    {

//        //wont do the collision method check time instead 
//        if (hopTimeRemaining <= 0f)
//        {
//            PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
//            int playerNewHealth = playerHp.GetHealth() - damage;

//            //Since it calls the specific player, it deals damage accurately 
//            playerHp.SetHealth(playerNewHealth);

//            enemyPacketData.health = 0;
//        }


//        ////wont do the collision method check time instead 
//        //if (hopTimeRemaining / desiredFlightTime < 0.03f)
//        //{
//        //    PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
//        //    int playerNewHealth = playerHp.GetHealth() - damage;

//        //    //Since it calls the specific player, it deals damage accurately 
//        //    playerHp.SetHealth(playerNewHealth);

//        //    enemyPacketData.health = 0;
//        //}
//    }


//    public void LaunchNextHop()
//    {
//        Debug.Log($"LAUNCH remaining={hopTimeRemaining:F2} y={enemyPacketData.position.y:F2}");
//        Vector3 currentPosition = enemyPacketData.position;

//        currentNumHops++;

//        Vector3 futureCarPos = carAutoDriveRef.PredictPosition(desiredFlightTime);
//        futureCarPos.y += followPointYOffset;

//        Vector3 targetPos = endTarget.position;

//        ////jump to player
//        //if (currentNumHops + 1 == numOfHops)
//        //{
//        //    Debug.Log("JUMPING TO PLAYER");
//        //    Vector3 playerEndTargetPos = PickPlayerLocationToAttack();
//        //    //targetPos = futureCarPos + carAutoDriveRef.transform.TransformDirection(playerEndTargetPos);
//        //    ////float finalTargetYOffset = 1.5f;
//        //    ////targetPos.y -= finalTargetYOffset;
//        //    //isFinalHop = true;


//        //    carAutoDriveRef.PredictPose(desiredFlightTime, out Vector3 cp, out Quaternion cr);
//        //    targetPos = cp + cr * playerEndTargetPos;
//        //    targetPos.y -= 1.2f;     // your existing finalTargetYOffset
//        //    targetPos.z -= 0.5f;     // your existing z tweak
//        //    targetPosRef = targetPos;
//        //    isFinalHop = true;

//        //}

//        if (currentNumHops + 1 == numOfHops)
//        {
//            Vector3 playerLocal = PickPlayerLocationToAttack();   // already car-local
//            playerLocal.y -= 1.2f;
//            playerLocal.z -= 0.5f;     // this is now car-forward, so retune it

//            localPos = mainTargetBody.InverseTransformPoint(currentPosition);
//            localVel = CalculateJumpVelocity(localPos, playerLocal, desiredFlightTime);
//            hopTimeRemaining = desiredFlightTime;
//            isFinalHop = true;
//            carRel = true;
//            return;
//        }
//        else
//        {
//            //// 23/11 CURRENT METHOD I WILL USE, MAY OR MAY NOT BE GUD ENUFF ILL SEE HOW 
//            //Transform car = carAutoDriveRef.transform;

//            //int hopsLeft = numOfHops - currentNumHops;
//            //float t = 1f / Mathf.Max(hopsLeft, 1);

//            ////calcualte in local space then convert to world
//            //Vector3 localNow = car.InverseTransformPoint(currentPosition);
//            //Vector3 localGoal = targetOffset;
//            //Vector3 localTarget = Vector3.Lerp(localNow, localGoal, t);
//            //targetPos = futureCarPos + car.TransformDirection(localTarget);
//            //targetPos.y = followPoint.y;
//            //targetPosRef = targetPos;



//            Transform car = carAutoDriveRef.transform;

//            int hopsLeft = numOfHops - currentNumHops;
//            float t = 1f / Mathf.Max(hopsLeft, 1);
//            float xDeviation = UnityEngine.Random.Range(-targetXDevitation, targetXDevitation);

//            Vector3 localNow = car.InverseTransformPoint(currentPosition);
//            Vector3 localGoal = targetOffset;
//            Vector3 localTarget = Vector3.Lerp(localNow, localGoal, t);

//            localTarget.x += xDeviation;
//            targetPos = futureCarPos + car.TransformDirection(localTarget);

//            // boid nudge on the landing point (flattened so it can't change height)
//            Vector3 boidNudge = new Vector3(boidSteer.x, 0f, boidSteer.z) * boidStrength;
//            boidNudge = Vector3.ClampMagnitude(boidNudge, maxBoidNudge);
//            //Debug.Log("BOID NUGDE: " + boidNudge);

//            debugRawTarget = targetPos;
//            targetPos += boidNudge;

//            targetPos.y = GroundHeightAt(targetPos, followPoint.y);

//            //targetPos.y = followPoint.y;
//            //targetPos.x += xDeviation;

//            targetPosRef = targetPos;
//        }

//        // Vector3 desired = (followPointVector.normalized + wallBoid * boidStrength).normalized;
//        //Vector3 jumpVelocity = CalculateJumpVelocity(currentPosition, targetPos, desiredFlightTime);
//        //currentVelocity = jumpVelocity + (jumpVelocity.normalized + boidSteer * boidStrength);

//        currentVelocity = CalculateJumpVelocity(currentPosition, targetPos, desiredFlightTime);
//        hopTimeRemaining = desiredFlightTime;

//        //debugFutureCarPos = futureCarPos;

//        if (currentNumHops == numOfHops)
//            isAlive = false;
//    }

//    private float GroundHeightAt(Vector3 p, float fallbackY)
//    {
//        Vector3 origin = new Vector3(p.x, p.y + 20f, p.z);
//        if (Physics.Raycast(origin, Vector3.down, out RaycastHit h, 60f, groundMask))
//            return h.point.y + groundOffset;
//        return fallbackY;
//    }

//    private Vector3 PickPlayerLocationToAttack()
//    {
//        //hmm for now i will do a randomiser on picking which player to jump to 
//        //however, i def coudl do some weight in on distance as well 

//        int randomIndex = Random.Range(0, 2);

//        attackingClientType = CLIENT_TYPE.HOST;
//        if (randomIndex == 0)
//            attackingClientType = CLIENT_TYPE.HOST;
//        else if (randomIndex == 1)
//            attackingClientType = CLIENT_TYPE.CLIENT;

//        //Vector3 refPosition = endTarget.localPosition;
//        Vector3 refPosition = mainTargetBody.InverseTransformPoint(endTarget.position);

//        GameObject playerRef = GameManager.Instance.GetPlayer(attackingClientType);

//        if (playerRef != null)
//        {
//            //targetPlayerRef = playerRef;
//            //finalTargetOffset
//            //refPosition.x = mainTargetBody.InverseTransformPoint(playerRef.transform.position).x;


//            targetPlayerRef = playerRef;

//            Vector3 fowardOffset = playerRef.transform.forward * finalTargetOffset.z;
//            Vector3 upwardsOffset = playerRef.transform.up * finalTargetOffset.y;

//            Vector3 localPosition = playerRef.transform.position + fowardOffset + upwardsOffset;
//            refPosition = mainTargetBody.InverseTransformPoint(localPosition);

//            //Vector3 playerPosLocalToParent = endTarget.InverseTransformPoint(playerRef.transform.position);
//            //refPosition = new Vector3(
//            //    playerPosLocalToParent.x,
//            //    endTarget.localPosition.y,
//            //    endTarget.localPosition.z
//            //);
//            finalTargetLocalOffset = refPosition;
//        }

//        return refPosition;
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


//    private static int groundMask = LayerMask.GetMask("Ground");
//    private static float landRadius = 0.3f;     // roughly the grasshopper's size
//    private static float groundOffset = 0f;     // pivot height above the ground; tune to your model
//    private static float lostGroundTimeout = -0.3f;

//    private bool TryFindLanding(Vector3 prevPos, Vector3 newPos, out Vector3 landPos)
//    {
//        landPos = newPos;

//        // only while falling, and not right after launch
//        if (currentVelocity.y >= 0f || isHopping)
//            return false;

//        // start above the old position so we never begin inside the ground
//        Vector3 start = prevPos + Vector3.up * 0.5f;
//        Vector3 end = newPos;
//        Vector3 dir = end - start;
//        float dist = dir.magnitude;
//        if (dist < 0.0001f) return false;

//        if (Physics.SphereCast(start, landRadius, dir / dist, out RaycastHit hit, dist + 0.1f, groundMask))
//        {
//            landPos = new Vector3(newPos.x, hit.point.y + groundOffset, newPos.z);
//            return true;
//        }
//        return false;
//    }


//    private Vector3 debugRawTarget = Vector3.zero;

//    public override void DrawDebug()
//    {
//        Vector3 currentPosition = enemyPacketData.position;

//        //Gizmos.color = Color.red;
//        //Gizmos.DrawWireSphere(predictedLandingPos, 0.5f);
//        //Gizmos.DrawLine(currentPosition, predictedLandingPos);

//        Gizmos.color = Color.yellow;
//        Gizmos.DrawWireSphere(debugRawTarget, 0.5f);

//        // the nudge itself
//        Gizmos.color = Color.cyan;
//        Gizmos.DrawLine(debugRawTarget, predictedLandingPos);

//        if (isFinalHop)
//        {
//            Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
//            Gizmos.color = Color.cyan;
//            Gizmos.DrawWireSphere(liveTarget, 0.15f);
//        }

//    }

//}













