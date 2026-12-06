
using System;
using UnityEngine;
using UnityEngine.Splines;


/// <summary>
/// 
/// 24/11 to do for this 
/// 
/// </summary>
public class AntEnemy : ServerEnemy
{

    ////////////////////////////////////////////////////  THE NEW STUFF 

    public override bool ShouldUseBoids => true;

    //FOR NOW I WILL DO REF LIKE THIS 
    private CarCombatManager carCombatRef;
    private CarAutoDriveManager carAutoDriveRef;

    private static int damage = 10;
    private static float gravityY = -9.8f;
    private static float raycastDistance = 5f;
    private static LayerMask clingWallLayer = LayerMask.GetMask("AntWall");

    //private Transform playerRef;
    private static float followPointYOffset = 0f;
    private static float targetPositionVarience = 1f;
    private static Vector3 followOffset = new Vector3(0, 3.5f, 2);
    private static float surfaceOffset;

    //What is this for????
    private static float movingDirectionOffset = 0f;

    private static float fastMoveSpeed = 20f;
    private static float cruiseMoveSpeed = 12f;
    private static float triggerAttackDistance = 2f;

    private static float attackWaitTime = 2f;
    private static float windUpTime = 0.5f;
    private static float attackFlightTime = 1.5f;

    private Vector3 worldFollowPoint;
    private Vector3 wallFollowPoint;

    private Vector3 wallNormal;
    private Vector3 wallHitPoint;

    private Vector3 lastCarPos = Vector3.zero;

    private bool shouldAttack;
    private bool hasAttacked;

    private Vector3 finalTargetLocalOffset = Vector3.zero;

    //Sectioning system for ants 
    //hopefully by pure random chance a group of ants will follow a section 
    //Split into 5 sections?? count from the spawner's position not in the middle 

    private static int totalWallSections = 5;
    private static float sectionOffsetIncrement = 2.5f;
    private int randomWallSectionIndex = 0;

    //Because i dont really got a good way of doing this, i will hardcoded and see how for now 
    private static int[] groupUpWallSectionsIndex = {1,4};

    private static float chanceToMovePercent = 0.7f;
    private static float minChangeWaitTime = 2f; 
    private static float maxChangeWaitTime = 3f; 

    //ONE INTERESTING THING I CAN DO IS TO CHANGE THE PERCENTAGE CHANCE TO ATTACK!!!!

    private enum STATE
    {
        APPROACH,
        STALK,
        WINDUP,
        LEAP
    }

    private STATE currentState = STATE.APPROACH;

    private Transform mainTargetBody = null;
    private Transform endTarget = null;

    private Vector3 followPoint = Vector3.zero;
    private Vector3 currentVelocity = Vector3.zero;

    private Vector3 finalTargetOffset = new Vector3(0, 0.5f, 0.5f);

    private float stateTimer = 0f;
    private float hopTimeRemaining = 0f;

    private CLIENT_TYPE attackingClientType = CLIENT_TYPE.HOST;
    private GameObject targetPlayerRef = null;

    private bool isAttacking = false;


    private static float leapFreezeTime = 0.25f;

    private static float boidStrength = 0.6f;

    //////////////////////////////////////////////////////////

    //private Vector3 predictedLandingPos = Vector3.zero;
    //private Vector3 debugFutureCarPos = Vector3.zero;
    //private Vector3 targetPosRef = Vector3.zero;
    //private bool isAlive = true;


    private bool carRel;
    private Vector3 localPos, localVel;



    //DEBUG

    private Vector3 dbgPrevVel;
    private float dbgLogTimer;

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
        //targetPosRef = endTarget.position;

        targetOffset = enemyTargetOffset;
        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;

        Vector3 currentPosition = enemyPacketData.position;
        Vector3 currentEulerAngle = enemyPacketData.eulerAngles;
        Quaternion rotation = Quaternion.Euler(currentEulerAngle);
        Vector3 transformRight = rotation * Vector3.right;
        Vector3 transformUp = rotation * Vector3.up;

        //double raycast to find the wall 
        bool wallFound = false;
        bool isRightWall = false;
        carRel = false;

        RaycastHit hitInfo;
        if (Physics.Raycast(currentPosition, transformRight, out hitInfo, raycastDistance, clingWallLayer))
            wallFound = isRightWall = true;

        if (!wallFound)
        {
            if (Physics.Raycast(currentPosition, -transformRight, out hitInfo, raycastDistance, clingWallLayer))
                wallFound = true;
        }

        if (wallFound && hitInfo.collider != null)
        {
            Debug.Log("WALL FOUND");
            //enemyPacketData.eulerAngles = Quaternion.FromToRotation(transformUp, hitInfo.normal).eulerAngles;
            //currentPosition = hitInfo.point + offsetVector;

            Vector3 offsetVector = transformUp * surfaceOffset;

            wallNormal = hitInfo.normal;
            wallHitPoint = hitInfo.point;

            Vector3 wallForward = Vector3.ProjectOnPlane(Vector3.up, wallNormal).normalized;
            Quaternion wallRot = Quaternion.LookRotation(wallForward, wallNormal);

            enemyPacketData.eulerAngles = wallRot.eulerAngles;
            enemyPacketData.position = hitInfo.point + wallNormal * surfaceOffset;

        }

        if (!wallFound)
        {
            Debug.Log("WALL NOT FOUND");
            enemyPacketData.health = 0;
            //Destroy(gameObject);
            return;
        }

        shouldAttack = hasAttacked = false;

        randomWallSectionIndex = UnityEngine.Random.Range(1, totalWallSections);
        //randomWallSectionIndex = totalWallSections; 
    }


    public override void Tick(float dt)
    {
        //if (!isAlive)
        //    return;

        if (carRel) 
        { 
            StepCarRelative(dt); 
            return; 
        }
        Vector3 currentPosition = enemyPacketData.position;
        Vector3 currentEulerAngle = enemyPacketData.eulerAngles;
        Quaternion rotation = Quaternion.Euler(currentEulerAngle);
        Vector3 transformRight = rotation * Vector3.right;
        Vector3 transformUp = rotation * Vector3.up;

        if (currentState != STATE.LEAP)
        {
            //FOR CHANGIN SECTIONS 
            if ((currentState == STATE.APPROACH || currentState == STATE.STALK) && hasChangedSection)
            {
                //ROLL RNG TO DECIDE WHETHER TO SHIFT POS AND CONTINUE STALKING 
                bool shldMoveSection = false;
                float random = UnityEngine.Random.Range(0f, 1f);
                if (random <= chanceToMovePercent)
                    shldMoveSection = true;

                if (shldMoveSection)
                {
                    Debug.Log("MOVING");
                    int randomIndex = UnityEngine.Random.Range(0, 2);
                    randomWallSectionIndex = groupUpWallSectionsIndex[randomIndex];
                    hasChangedSection = true;
                }

            }
            currentVelocity = HandleWallMovement();


            dbgLogTimer += dt;
            if (dbgLogTimer > 0.5f)
            {
                dbgLogTimer = 0f;
                float d = (wallFollowPoint - enemyPacketData.position).magnitude;
                Debug.Log($"ANT state={currentState} dist={d:F2} speed={currentVelocity.magnitude:F1} " +
                          $"carSpeed={carAutoDriveRef.GetMeasuredVelocity().magnitude:F1}");
            }
            dbgPrevVel = currentVelocity;
        }

        HandleStates(dt);


        if (carRel)
        {
            StepCarRelative(dt);
            return;
        }

        Vector3 face = Vector3.ProjectOnPlane(currentVelocity, wallNormal);
        if (face.sqrMagnitude > 0.5f)
            rotation = Quaternion.LookRotation(face.normalized, wallNormal);


        //Vector3 projectedFollowPoint = wallFollowPoint + wallFollowPoint.normalized * 1.5f;
        //Vector3 followPointVector = projectedFollowPoint - currentPosition;
        //Vector3 toFollow = Vector3.ProjectOnPlane(followPointVector, wallNormal);

        //if (currentState == STATE.LEAP && currentVelocity.sqrMagnitude > 0.01f)
        //    rotation = Quaternion.LookRotation(currentVelocity.normalized, Vector3.up);
        //else if (toFollow.sqrMagnitude > 0.0001f)
        //    rotation = Quaternion.LookRotation(toFollow.normalized, wallNormal);

        //// ONE position update
        //if (currentState == STATE.LEAP)
        //{
        //    currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
        //    currentVelocity.y += gravityY * dt;
        //}
        //else
        //{
        //    currentPosition += currentVelocity * dt;
        //}

        if (currentState == STATE.LEAP)
        {
            float step = Mathf.Min(dt, hopTimeRemaining);
            hopTimeRemaining -= step;
            if (hopTimeRemaining < 0.0005f) hopTimeRemaining = 0f;

            currentPosition += currentVelocity * step + 0.5f * new Vector3(0f, gravityY, 0f) * step * step;
            currentVelocity.y += gravityY * step;
        }
        else
        {
            currentPosition += currentVelocity * dt;
        }

        enemyPacketData.position = currentPosition;          
        enemyPacketData.velocity = currentVelocity;
        enemyPacketData.eulerAngles = rotation.eulerAngles;
        enemyPacketData.animState = currentState == STATE.LEAP
            ? (byte)EnemyAnimState.ATTACK
            : (byte)EnemyAnimState.MOVE;

        //if (currentState == STATE.LEAP)
        //    HandleAttackPlayer();

    }




    private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 predicted, float flightTime)
    {
        flightTime = Mathf.Max(flightTime, 0.01f);

        Vector3 delta = predicted - from;
        //predictedLandingPos = predicted;

        Vector3 velocity = new Vector3(delta.x, 0f, delta.z) / flightTime;
        velocity.y = (delta.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

        return velocity;
    }



    private Vector3 HandleWallMovement()
    {
        Vector3 currentPosition = enemyPacketData.position;
        Vector3 resultingVelocity = Vector3.zero;

        //Calculating wall follow point 
        worldFollowPoint = mainTargetBody.position + followOffset;
        Vector3 vectorToFollowPoint = worldFollowPoint - wallHitPoint;
        float distToFollowPoint = Vector3.Dot(vectorToFollowPoint, wallNormal);
        Vector3 wallUpVector = Vector3.ProjectOnPlane(Vector3.up, wallNormal).normalized;
        wallFollowPoint = worldFollowPoint - (wallNormal * distToFollowPoint);

        //Varience based on above calculations 
        //wallFollowPoint += wallUpVector * targetPositionVarience;


        wallFollowPoint += wallUpVector * randomWallSectionIndex * sectionOffsetIncrement;


        Vector3 followPointVector = wallFollowPoint - currentPosition;
        Vector3 wallBoid = Vector3.ProjectOnPlane(boidSteer, wallNormal);

        Vector3 desired = (followPointVector.normalized + wallBoid * boidStrength).normalized;

        float distance = followPointVector.magnitude;
        float currentMoveSpeed = 0f;

        ////trigger attack 
        //if (distance < triggerAttackDistance)
        //    shouldCruise = true;

        if (currentState == STATE.APPROACH)
            currentMoveSpeed = fastMoveSpeed;
        else
            currentMoveSpeed = cruiseMoveSpeed;

        resultingVelocity = desired * currentMoveSpeed;

        //Debug.Log("RESVEL: " + resultingVelocity);

        return resultingVelocity;
    }

    private void HandleAttackPlayer()
    {
        if (hopTimeRemaining > 0f) return;

        if (targetPlayerRef != null)
        {
            PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
            int playerNewHealth = playerHp.GetHealth() - damage;

            playerHp.SetHealth(playerNewHealth);

            enemyPacketData.health = 0;

            Vector3 hitTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Vector3 err = enemyPacketData.position - hitTarget;

            lastCarPos = mainTargetBody.position;
        }
    }


    private Vector3 PickPlayerLocationToAttack()
    {
        //hmm for now i will do a randomiser on picking which player to jump to 
        //however, i def coudl do some weight in on distance as well 

        int randomIndex = UnityEngine.Random.Range(0, 2);

        attackingClientType = CLIENT_TYPE.HOST;
        if (randomIndex == 0)
            attackingClientType = CLIENT_TYPE.HOST;
        else if (randomIndex == 1)
            attackingClientType = CLIENT_TYPE.CLIENT;

        Vector3 refPosition = Vector3.zero;
        GameObject playerRef = GameManager.Instance.GetPlayer(attackingClientType);

        if (playerRef != null)
        {
            targetPlayerRef = playerRef;

            Vector3 fowardOffset = playerRef.transform.forward * finalTargetOffset.z; 
            Vector3 upwardsOffset = playerRef.transform.up * finalTargetOffset.y; 

            Vector3 localPosition = playerRef.transform.position + fowardOffset + upwardsOffset;
            refPosition = mainTargetBody.InverseTransformPoint(localPosition);
            //refPosition = mainTargetBody.InverseTransformPoint(playerRef.transform.position);

            //refPosition.y += 1.0f; // chest height, tune to your player's pivot
            finalTargetLocalOffset = refPosition;
        }

        return refPosition;
    }

    //Prevent changing too much, but not neccesary a bad thing 
    private bool hasChangedSection = false;
    //private static float minChangeWaitTime = 2f;
    //private static float maxChangeWaitTime = 3f;

    private void HandleStates(float dt)
    {
        if (isAttacking)
            return;

        Vector3 currentPosition = enemyPacketData.position;

        if (currentState == STATE.APPROACH)
        {
            Vector3 followPointVector = wallFollowPoint - currentPosition;
            float distance = followPointVector.magnitude;

            if (distance < triggerAttackDistance)
            {
                currentState = STATE.STALK;
            }


        }
        else if (currentState == STATE.STALK)
        {
            stateTimer += dt;
            if (stateTimer > attackWaitTime)
            {
                currentState = STATE.WINDUP;
                stateTimer = 0f;
            }
        }
        else if (currentState == STATE.WINDUP)
        {
            stateTimer += dt;
            if (stateTimer > windUpTime)
            {
                PickPlayerLocationToAttack();            // sets finalTargetLocalOffset, already car-local
                currentState = STATE.LEAP;
                isAttacking = true;
                hopTimeRemaining = attackFlightTime;
                stateTimer = 0f;

                Vector3 localEnd = finalTargetLocalOffset + Vector3.up * finalTargetYOffset;
                localPos = mainTargetBody.InverseTransformPoint(enemyPacketData.position);  // wall (world) to car-local
                localVel = CalculateJumpVelocity(localPos, localEnd, attackFlightTime);
                carRel = true;
            }
        }
        //else if (currentState == STATE.WINDUP)
        //{
        //    stateTimer += dt;
        //    if (stateTimer > windUpTime)
        //    {
        //        PickPlayerLocationToAttack();
        //        currentState = STATE.LEAP;
        //        isAttacking = true;
        //        hopTimeRemaining = attackFlightTime;
        //        stateTimer = 0f;

        //        //Vector3 launchTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset)
        //        //                       + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
        //        //currentVelocity = CalculateJumpVelocity(enemyPacketData.position, launchTarget, hopTimeRemaining);


        //        Vector3 launchTarget = PredictLeapTarget(attackFlightTime);
        //        currentVelocity = CalculateJumpVelocity(enemyPacketData.position, launchTarget, attackFlightTime);
        //    }
        //}

    }

    float finalTargetYOffset = 0f;

    public override void DrawDebug()
    {

        Vector3 currentPosition = enemyPacketData.position;
        Vector3 currentEulerAngle = enemyPacketData.eulerAngles;
        Quaternion rotation = Quaternion.Euler(currentEulerAngle);
        Vector3 transformRight = rotation * Vector3.right;
        Vector3 transformUp = rotation * Vector3.up;

        //Gizmos.color = Color.red;
        //Gizmos.DrawLine(currentPosition, currentPosition + transformRight * raycastDistance);

        //Gizmos.DrawLine(currentPosition, currentPosition + -transformRight * raycastDistance);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(currentPosition, wallFollowPoint);


        if (isAttacking)
        {
            Gizmos.color = Color.red;
            Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
            futureTarget.y += finalTargetYOffset;
            //Gizmos.DrawLine(currentPosition, futureTarget);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(liveTarget, 0.15f);   
            Gizmos.color = Color.red;
            Gizmos.DrawLine(currentPosition, futureTarget);
        }
    }


    private Vector3 PredictLeapTarget(float t)
    {
        carAutoDriveRef.PredictPose(t, out Vector3 carPos, out Quaternion carRot);
        return carPos + carRot * finalTargetLocalOffset + Vector3.up * finalTargetYOffset;
    }

    private void StepCarRelative(float dt)
    {
        float step = Mathf.Min(dt, hopTimeRemaining);
        hopTimeRemaining -= step;
        if (hopTimeRemaining < 0.0005f) hopTimeRemaining = 0f;

        localPos += localVel * step + 0.5f * new Vector3(0f, gravityY, 0f) * step * step;
        localVel.y += gravityY * step;

        // world copies for boids, debug and the server's own logic
        enemyPacketData.position = mainTargetBody.TransformPoint(localPos);
        Vector3 worldVel = mainTargetBody.TransformDirection(localVel);
        enemyPacketData.velocity = worldVel;

        if (worldVel.sqrMagnitude > 0.01f)
            enemyPacketData.eulerAngles = Quaternion.LookRotation(worldVel.normalized, Vector3.up).eulerAngles;

        enemyPacketData.animState = (byte)EnemyAnimState.ATTACK;

        HandleAttackPlayer();
    }
}



























