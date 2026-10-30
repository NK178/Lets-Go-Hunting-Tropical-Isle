//using UnityEngine;

//public class GrasshopperEnemy : ServerEnemy
//{
//    // ---------------- Hopping settings ----------------
//    private static int numOfHopsMin = 3;
//    private static int numOfHopsMax = 5;
//    private static float desiredFlightTime = 2f;
//    private static float gravityY = -9.8f;

//    // ---------------- Follow settings ----------------
//    private static float followPointYOffset = 0f;   // raise to land on the roof instead of the pivot
//    private static float targetXDevitation = 0f;    // sideways deviation for intermediate hops

//    // ---------------- Steering ----------------
//    private static float airControl = 5f;           // max horizontal velocity change per second (0 = pure ballistic)
//    private static float attachEaseSpeed = 8f;      // how fast it slides to the combat position after landing on the car

//    // ---------------- Ground check ----------------
//    private static float groundCheckDist = 1f;
//    private static int groundMask = -1;             // lazily initialised

//    // ---------------- Runtime state ----------------
//    private int numOfHops;
//    private int currentNumHops;
//    private bool isFinalHop = false;

//    private bool isAlive = true;
//    private bool isHopping = false;      // true while in the air after a launch (blocks ground check)
//    private bool isAttached = false;     // landed on the car, riding along

//    private float hopTimeRemaining = 0f;
//    private Vector3 currentVelocity = Vector3.zero;

//    // Aim point stored in the car's local space so it rides along with the car
//    private Vector3 aimLocalOffset = Vector3.zero;
//    // Position on the car while attached (car local space)
//    private Vector3 attachLocalOffset = Vector3.zero;

//    private Transform mainTargetBody = null;
//    private Transform endTarget = null;

//    private CarCombatManager carCombatRef;
//    private CarAutoDriveManager carAutoDriveRef;

//    // ======================================================
//    // Init
//    // ======================================================
//    public override void Init(Transform mainBody)
//    {
//        mainTargetBody = mainBody;
//        carCombatRef = mainBody.gameObject.GetComponent<CarCombatManager>();
//        carAutoDriveRef = mainBody.gameObject.GetComponent<CarAutoDriveManager>();
//        endTarget = carCombatRef.GetCurrentCombatPosition().transform;

//        numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);
//        currentNumHops = 0;
//        isFinalHop = false;
//        isAttached = false;
//        isHopping = false;     // lets the ground check trigger the first hop

//        if (groundMask == -1)
//            groundMask = LayerMask.GetMask("Ground");
//    }

//    // ======================================================
//    // Tick (runs once per server tick, dt = tick interval)
//    // ======================================================
//    public override void Tick(float dt)
//    {
//        if (!isAlive)
//        {
//            //TODO: CALL TO CLEAN UP
//            return;
//        }

//        // ---- Landed on the car: ride along, easing toward the combat position ----
//        if (isAttached)
//        {
//            Vector3 goalLocal = mainTargetBody.InverseTransformPoint(endTarget.position);
//            attachLocalOffset = Vector3.MoveTowards(attachLocalOffset, goalLocal, attachEaseSpeed * dt);

//            enemyPacketData.position = mainTargetBody.TransformPoint(attachLocalOffset);
//            enemyPacketData.yawRotation = mainTargetBody.eulerAngles.y;
//            return;
//        }

//        // Not launched yet: wait for the ground check to start the first hop
//        if (!isHopping)
//        {
//            CheckCollisionWithGround();
//            if (!isHopping) return;
//        }

//        Vector3 pos = enemyPacketData.position;

//        // ---- Air steering (horizontal only, vertical stays ballistic) ----
//        if (hopTimeRemaining > 0.05f && airControl > 0f)
//        {
//            Vector3 desired = CalculateJumpVelocity(
//                pos,
//                GetAimPoint(),
//                carAutoDriveRef.GetCurrentVelocity(),
//                hopTimeRemaining);

//            Vector3 h = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
//            Vector3 hDesired = new Vector3(desired.x, 0f, desired.z);
//            h = Vector3.MoveTowards(h, hDesired, airControl * dt);

//            currentVelocity.x = h.x;
//            currentVelocity.z = h.z;
//        }

//        hopTimeRemaining -= dt;

//        // ---- Exact integration (matches the launch formula): position first, then velocity ----
//        pos += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
//        currentVelocity.y += gravityY * dt;
//        enemyPacketData.position = pos;

//        // ---- Rotation ----
//        Quaternion rot = Quaternion.Euler(0f, enemyPacketData.yawRotation, 0f);
//        if (currentVelocity.sqrMagnitude > 0.1f)
//        {
//            Quaternion look = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
//            rot = isFinalHop ? look : Quaternion.Slerp(rot, look, 10f * dt);
//        }
//        enemyPacketData.yawRotation = rot.eulerAngles.y;

//        // ---- Landing ----
//        if (isFinalHop)
//        {
//            // The arc was solved to reach the car at t = flight time, so that IS the landing
//            if (hopTimeRemaining <= 0f)
//            {
//                isAttached = true;
//                currentVelocity = Vector3.zero;
//                attachLocalOffset = mainTargetBody.InverseTransformPoint(pos);

//                Vector3 missLocal = attachLocalOffset - mainTargetBody.InverseTransformPoint(endTarget.position);
//                Debug.Log($"FINAL MISS (car local x=side, y=up, z=fwd): {missLocal}");
//            }
//        }
//        else
//        {
//            // Don't check the ground right after launch (still touching it)
//            if (hopTimeRemaining / desiredFlightTime < 0.9f)
//                isHopping = false;

//            if (!isHopping)
//                CheckCollisionWithGround();
//        }
//    }

//    // ======================================================
//    // Launch
//    // ======================================================
//    public void LaunchNextHop()
//    {
//        currentNumHops++;
//        isFinalHop = currentNumHops >= numOfHops;   // one rule: last hop goes for the car
//        isHopping = true;

//        if (!isFinalHop)
//        {
//            // Pick a spot on the car and store it in the car's local space
//            Vector3 followPoint = mainTargetBody.position;
//            followPoint.y += followPointYOffset;

//            Vector3 target = followPoint
//                           + mainTargetBody.right * Random.Range(-targetXDevitation, targetXDevitation);

//            aimLocalOffset = mainTargetBody.InverseTransformPoint(target);
//        }
//        else
//        {
//            Debug.Log("JUMPING TO PLAYER");
//        }

//        currentVelocity = CalculateJumpVelocity(
//            enemyPacketData.position,
//            GetAimPoint(),
//            carAutoDriveRef.GetCurrentVelocity(),
//            desiredFlightTime);

//        hopTimeRemaining = desiredFlightTime;
//    }

//    // ======================================================
//    // Helpers
//    // ======================================================

//    /// <summary>
//    /// Initial velocity needed to reach 'to' (leading a target moving at targetVelocity)
//    /// after exactly 'flightTime' seconds under gravity.
//    /// </summary>
//    private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 to, Vector3 targetVelocity, float flightTime)
//    {
//        flightTime = Mathf.Max(flightTime, 0.01f);

//        Vector3 predicted = to + targetVelocity * flightTime;
//        Vector3 delta = predicted - from;

//        // Horizontal: distance / time
//        Vector3 velocity = new Vector3(delta.x, 0f, delta.z) / flightTime;

//        // Vertical: cancel the drop caused by gravity (gravityY is negative)
//        velocity.y = (delta.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

//        return velocity;
//    }

//    /// <summary>
//    /// Live world-space aim point. Final hop follows the combat position transform;
//    /// other hops use the stored car-local offset.
//    /// </summary>
//    private Vector3 GetAimPoint()
//    {
//        return isFinalHop ? endTarget.position
//                          : mainTargetBody.TransformPoint(aimLocalOffset);
//    }

//    private void CheckCollisionWithGround()
//    {
//        if (isHopping)
//            return;

//        if (Physics.Raycast(enemyPacketData.position, Vector3.down, groundCheckDist, groundMask))
//        {
//            LaunchNextHop();   // sets isHopping = true
//        }
//    }
//}









using UnityEngine;
using static UnityEditor.PlayerSettings;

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
    private bool isFinalHop = false;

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
        //currentVelocity.y += gravityY * dt;
        //currentPosition += currentVelocity * dt;

        currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
        currentVelocity.y += gravityY * dt;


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
        enemyPacketData.animState = (byte)EnemyAnimState.MOVE; 


        //if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
        //    Debug.Log("MISS DIST: " + Vector3.Distance(currentPosition, endTarget.position));

        if (hopTimeRemaining <= 0f && hopTimeRemaining > -dt)
        {

            Vector3 err = mainTargetBody.InverseTransformVector(currentPosition - GetAimPoint());
            //Debug.Log($"MISS local (x=side, y=up, z=forward): {err}");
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
            //Debug.Log("JUMPING TO PLAYER");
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

        //Debug.Log($"CAR VEL: {carAutoDriveRef.GetCurrentVelocity()}  mag: {carAutoDriveRef.GetCurrentVelocity().magnitude}");


        if (currentNumHops == numOfHops)
            isAlive = false;
    }


    private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 to, Vector3 targetVelocity, float flightTime)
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
        if (Physics.Raycast(currentPosition, Vector3.down, maxDist, groundLayer))
        {
            //Debug.Log("JUMPING");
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







