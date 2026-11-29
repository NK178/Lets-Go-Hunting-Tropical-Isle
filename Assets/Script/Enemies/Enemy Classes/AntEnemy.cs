using System;
using UnityEngine;


/// <summary>
/// 
/// 24/11 to do for this 
/// 
/// </summary>
public class AntEnemy : ServerEnemy
{



    //[Header("Movement")]
    //[SerializeField] private float fastMoveSpeed;
    //[SerializeField] private float cruiseMoveSpeed;
    //[SerializeField] private float triggerAttackDistance;

    [Header("Targetting")]
    [SerializeField] private string shipStarboardName;
    [SerializeField] private string shipPortName;

    //[SerializeField] private Vector3 followOffset;
    [SerializeField] private Vector3 targettingOffset;

    [Range(0f, 5f)]
    [SerializeField] private float zAxisShipTargetVarienceRange;

    //need some varience in targetting location 
    [Range(0f, 5f)]
    [SerializeField] private float targetPositionVarienceRange;

    [Header("Wall Mechanics")]
    [SerializeField] private string clingWallTagName;
    //[SerializeField] private LayerMask clingWallLayer;
    //[SerializeField] private float raycastDistance;
    [SerializeField] private float surfaceOffset;

    [Header("Attack Mechanics")]
    //[SerializeField] private float attackWaitTime;
    [SerializeField] private float attackLeapFlightTime;
    [SerializeField] private float leapGravity;


    [Header("Boid Behaviour")]
    [Header("Boid Seperation")]
    [SerializeField] private float boidDetectionRadius;
    [SerializeField] private float seperationDistance;
    [SerializeField] private float seperationStrength;
    [Range(0f, 1f)][SerializeField] private float seperationFactor;

    [Header("Boid Alignment")]
    [SerializeField] private float alignmentDistance;
    [SerializeField] private float alignmentStrength;
    [Range(0f, 1f)][SerializeField] private float alignmentFactor;

    [Header("Boid Cohesion")]
    [SerializeField] private float cohesionDistance;
    [SerializeField] private float cohesionStrength;
    [Range(0f, 1f)][SerializeField] private float cohesionFactor;


    private bool shouldAttack;
    private bool hasAttacked;

    //private Transform endTarget;
    private Transform targetSurface;
    //private Ship shipRef;
    //private GameObject wallRef;

    //private Vector3 currentVelocity;

    private Vector3 worldFollowPoint;
    private Vector3 wallFollowPoint;

    private Vector3 wallNormal;
    private Vector3 wallHitPoint;



    //once reach the end, can start attack timer 
    private bool canAttack;


    ////////////////////////////////////////////////////  THE NEW STUFF 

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

    //What is this for????
    private static float movingDirectionOffset = 0f;

    private static float fastMoveSpeed = 20f;
    private static float cruiseMoveSpeed = 12f;
    private static float triggerAttackDistance = 2f;

    private static float attackWaitTime = 0.5f;
    private static float windUpTime = 0.5f;
    private static float attackFlightTime = 1.5f;


    private enum STATE { 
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
    private Vector3 predictedLandingPos = Vector3.zero;
    private Vector3 debugFutureCarPos = Vector3.zero;

    private float stateTimer = 0f;
    private float hopTimeRemaining = 0f;

    private CLIENT_TYPE attackingClientType = CLIENT_TYPE.HOST;
    private GameObject targetPlayerRef = null;

    private Vector3 targetPosRef = Vector3.zero;
    private bool isAlive = true;
    private bool isAttacking = false; 


    //////////////////////////////////////////////////////////



    public override void Init(Transform target, Vector3 enemyTargetOffset)
    {
        mainTargetBody = target;
        carCombatRef = target.gameObject.GetComponent<CarCombatManager>();
        carAutoDriveRef = target.gameObject.GetComponent<CarAutoDriveManager>();
        endTarget = carCombatRef.GetCurrentCombatPosition().transform;
        targetPosRef = endTarget.position;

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

            targetSurface = hitInfo.collider.transform;
            //find this vector 
            //wallPerpenNormal = Vector3.Cross(wallNormal, hitInfo.collider.transform.forward);
        }

        if (!wallFound)
        {
            Debug.Log("WALL NOT FOUND");
            //Destroy(gameObject);
            return;
        }

        //string endTargetName = string.Empty;

        ////Do some left right logic here 
        //if (isRightWall)
        //    endTargetName = shipStarboardName;
        //else
        //    endTargetName = shipPortName;

        //GameObject[] shipTargetPoints = GameObject.FindGameObjectsWithTag("ShipPoint");
        //foreach (GameObject targetPt in shipTargetPoints)
        //{
        //    string pointName = targetPt.name;
        //    if (pointName.Contains(endTargetName))
        //    {
        //        Debug.Log("END TARGET: " + pointName);
        //        endTarget = targetPt.transform;
        //        break;
        //    }
        //}


        canAttack = shouldAttack = hasAttacked = false;

        //shipTransform = GameObject.FindGameObjectWithTag("Ship").transform;
        //shipRef = shipTransform.GetComponent<Ship>();
        //targetPositionVarience = Random.Range(-targetPositionVarienceRange, targetPositionVarienceRange);
    }


    public override void Tick(float dt)
    {

        //this one is handled outside 
        //if (!isActive)
        //    return;

        //if (!isAlive && gameObject != null)
        //{
        //}

        //run down timer when in range
        if (canAttack && !shouldAttack)
        {
            //attackWaitTime -= dt;
            //if (attackWaitTime < 0)
            //    shouldAttack = true;
        }

        Vector3 currentPosition = enemyPacketData.position;
        Vector3 currentEulerAngle = enemyPacketData.eulerAngles;
        Quaternion rotation = Quaternion.Euler(currentEulerAngle);
        Vector3 transformRight = rotation * Vector3.right;  
        Vector3 transformUp = rotation * Vector3.up;



        //if (currentState == STATE.LEAP)
        //{
        //    hopTimeRemaining = Mathf.Max(0f, hopTimeRemaining - dt);   // decrement first

        //    Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
        //    Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;

        //    Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
        //    currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-40f * dt)); // k 15 -> 40+
        //}


        if (currentState == STATE.LEAP)
        {


            hopTimeRemaining -= dt;
            if (hopTimeRemaining < 0)
                hopTimeRemaining = 0;

            ////For camera offset
            //float finalTargetYOffset = 3f;

            Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
            futureTarget.y += finalTargetYOffset;
            //futureTarget.z += 0.5f;

            //if (hopTimeRemaining < 0.05f)
            //    currentVelocity = (futureTarget - currentPosition) / Mathf.Max(dt, 0.0001f);



            if (currentState == STATE.LEAP && hopTimeRemaining < 0.25f)
            {
                Vector3 aim = mainTargetBody.TransformPoint(finalTargetLocalOffset); // the sphere
                float pull = 1f - Mathf.Exp(-30f * dt);
                currentPosition = Vector3.Lerp(currentPosition, aim, pull);
            }

            Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
            currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-40f * dt));

            //currentVelocity.y += gravityY * dt;

            // 28/11 This is look direction, i will handle it later
            //Vector3 adjustedTargetPos = futureTarget + futureTarget.normalized * movingDirectionOffset;
            //movingDirection = adjustedTargetPos - currentPosition;
            //movingDirection.y = 0;
            //HandleAttackPlayer();


        }
        else
        {

            ////Start from the largest distance which should be the 
            //RaycastHit[] hitTargets = Physics.SphereCastAll(currentPosition, cohesionDistance, transformUp);
            ////List<GameObject> otherBoids = new List<GameObject>();


            //List<GameObject> cohesionBoids = new List<GameObject>();
            //List<GameObject> alignmentBoids = new List<GameObject>();
            //List<GameObject> seperationBoids = new List<GameObject>();
            //foreach (RaycastHit target in hitTargets)
            //{
            //    GameObject targetObject = target.collider.gameObject;

            //    //Need to be enemy visuals
            //    if (targetObject.TryGetComponent<EnemyVisual>(out EnemyVisual enemy))
            //    {
            //        if (enemy.IsAttacking())
            //            continue;
            //        float sqrDistance = (targetObject.transform.position - transform.position).sqrMagnitude;

            //        if (sqrDistance < cohesionDistance * cohesionDistance)
            //            cohesionBoids.Add(targetObject);

            //        if (sqrDistance < alignmentDistance * alignmentDistance)
            //            alignmentBoids.Add(targetObject);

            //        if (sqrDistance < seperationDistance * seperationDistance)
            //            seperationBoids.Add(targetObject);
            //    }
            //}

            //Vector3 seperationVector = BoidSeperation(seperationBoids) * seperationFactor;
            //Vector3 alignmentVector = BoidAlignment(alignmentBoids) * alignmentFactor;
            //currentVelocity = HandleWallMovement() + seperationVector + alignmentVector

            //currentVelocity = HandleWallMovement() + seperationVector + alignmentVector;


            //Set it up without the boid first 
            currentVelocity = HandleWallMovement();
        }

        HandleStates(dt);

        //Add extra cos of rotation changing 
        Vector3 projectedFollowPoint = wallFollowPoint + wallFollowPoint.normalized * 1.5f;
        Vector3 followPointVector = projectedFollowPoint - currentPosition;

        Vector3 toFollow = Vector3.ProjectOnPlane(followPointVector, wallNormal);
        rotation = Quaternion.LookRotation(toFollow.normalized, wallNormal);

        currentPosition += currentVelocity * dt;
        currentEulerAngle = rotation.eulerAngles;

        enemyPacketData.position = currentPosition;
        enemyPacketData.eulerAngles = currentEulerAngle;

        if (currentState == STATE.LEAP)
        {
            HandleAttackPlayer();
        }

            //Vector3 aim = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            //Debug.Log($"miss {(enemyPacketData.position - aim).magnitude:F2}");
            //if (hasReachedTheEdge())
            //    isAlive = false;

}

    //            if (isFinalHop)
    //        {
    //            //// live position of the combat point, it already rotates with the car
    //            //Vector3 liveTarget = endTarget.position;

        //            //// lead it by the car's velocity over the time left
        //            //Vector3 carVel = carAutoDriveRef.GetMeasuredVelocity();
        //            //Vector3 futureTarget = liveTarget + carVel * hopTimeRemaining;
        //            //futureTarget.y -= finalTargetYOffset;

        //            //Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
        //            //currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

        //            //HandleAttackPlayer();
        //            float finalTargetYOffset = 1.2f;

        //    Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
        //    Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
        //    futureTarget.y -= finalTargetYOffset;
        //            futureTarget.z -= 0.5f;

        //            Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
        //    currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

        //            Vector3 adjustedTargetPos = futureTarget + futureTarget.normalized * movingDirectionOffset;
        //    movingDirection = adjustedTargetPos - currentPosition;
        //            movingDirection.y = 0;
        //            HandleAttackPlayer();
        //}


    private Vector3 finalTargetLocalOffset = Vector3.zero;


    //private void HandleLeapAttack(float dt)
    //{
    //    //Vector3 resultingVector = Vector3.zero;
    //    //Vector3 shipVelocity = shipRef.GetCurrentVelocity();

    //    //Vector3 currentPosition = enemyPacketData.position;
    //    //Vector3 liveTarget = endTarget.position;
    //    //float finalTargetYOffset = 1.2f;

    //    //// lead it by the car's velocity over the time left
    //    //Vector3 carVel = carAutoDriveRef.GetMeasuredVelocity();
    //    //Vector3 futureTarget = liveTarget + carVel * hopTimeRemaining;
    //    //futureTarget.y -= finalTargetYOffset;

    //    //Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
    //    //currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

    //    //HandleAttackPlayer();


    //    Vector3 currentPosition = enemyPacketData.position;
    //    float finalTargetYOffset = 1.2f;

    //    Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
    //    Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
    //    futureTarget.y -= finalTargetYOffset;
    //    futureTarget.z -= 0.5f;

    //    Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
    //    currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

    //    // 28/11 This is look direction, i will handle it later
    //    //Vector3 adjustedTargetPos = futureTarget + futureTarget.normalized * movingDirectionOffset;
    //    //movingDirection = adjustedTargetPos - currentPosition;
    //    //movingDirection.y = 0;
    //    HandleAttackPlayer();


    //    //float randomZAxisVarience = Random.Range(-zAxisShipTargetVarienceRange, zAxisShipTargetVarienceRange);
    //    //Vector3 zAxisVarienceVector = endTarget.transform.forward * randomZAxisVarience;
    //    //Vector3 targetOffset = targettingOffset + zAxisVarienceVector;
    //    //Vector3 targetPosition = endTarget.transform.position + targetOffset;


    //    ////maybe at some point, I can make this relative to the height of the insect
    //    //float randomZAxisVarience = Random.Range(-zAxisShipTargetVarienceRange, zAxisShipTargetVarienceRange);
    //    //Vector3 zAxisVarienceVector = endTarget.transform.forward * randomZAxisVarience;
    //    //Vector3 targetOffset = targettingOffset + zAxisVarienceVector;
    //    //Vector3 targetPosition = endTarget.transform.position + targetOffset;

    //    //resultingVector = CalculateForce(targetPosition, shipVelocity);
    //    //hasAttacked = true;
    //    //return resultingVector;

    //    //            if (isFinalHop)
    //    //        {
    //    //            //// live position of the combat point, it already rotates with the car
    //    //            //Vector3 liveTarget = endTarget.position;

    //    //            //// lead it by the car's velocity over the time left
    //    //            //Vector3 carVel = carAutoDriveRef.GetMeasuredVelocity();
    //    //            //Vector3 futureTarget = liveTarget + carVel * hopTimeRemaining;
    //    //            //futureTarget.y -= finalTargetYOffset;

    //    //            //Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
    //    //            //currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

    //    //            //HandleAttackPlayer();
    //    //            float finalTargetYOffset = 1.2f;

    //    //    Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
    //    //    Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
    //    //    futureTarget.y -= finalTargetYOffset;
    //    //            futureTarget.z -= 0.5f;

    //    //            Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
    //    //    currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

    //    //            Vector3 adjustedTargetPos = futureTarget + futureTarget.normalized * movingDirectionOffset;
    //    //    movingDirection = adjustedTargetPos - currentPosition;
    //    //            movingDirection.y = 0;
    //    //            HandleAttackPlayer();
    //    //}

    //}



    private Vector3 CalculateJumpVelocity(Vector3 from, Vector3 predicted, float flightTime)
    {
        flightTime = Mathf.Max(flightTime, 0.01f);

        Vector3 delta = predicted - from;
        predictedLandingPos = predicted;

        Vector3 velocity = new Vector3(delta.x, 0f, delta.z) / flightTime;
        velocity.y = (delta.y - 0.5f * gravityY * flightTime * flightTime) / flightTime;

        return velocity;
    }




    //public Vector3 CalculateForce(Vector3 targetPos, Vector3 targetVelocity)
    //{
    //    Vector3 predictedPos = targetPos + (targetVelocity * attackLeapFlightTime);

    //    Vector3 directionToTarget = (predictedPos - transform.position);
    //    float horizontalDistance = new Vector3(directionToTarget.x, 0, directionToTarget.z).magnitude;

    //    float horizontalSpeed = horizontalDistance / attackLeapFlightTime;

    //    float deltaY = predictedPos.y - transform.position.y;
    //    float gravity = Mathf.Abs(leapGravity);

    //    // Standard projectile motion formula for initial vertical velocity
    //    float verticalSpeed = (deltaY + 0.5f * gravity * attackLeapFlightTime * attackLeapFlightTime) / attackLeapFlightTime;

    //    Vector3 normalizeHorizontal = new Vector3(directionToTarget.x, 0, directionToTarget.z).normalized;

    //    return new Vector3(
    //        normalizeHorizontal.x * horizontalSpeed,
    //        verticalSpeed,
    //        normalizeHorizontal.z * horizontalSpeed
    //    );
    //}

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

        //Varience 
        wallFollowPoint += wallUpVector * targetPositionVarience;
        Vector3 followPointVector = wallFollowPoint - currentPosition;

        float distance = followPointVector.magnitude;
        float currentMoveSpeed = 0f;

        ////trigger attack 
        //if (distance < triggerAttackDistance)
        //    shouldCruise = true;

        if (currentState == STATE.APPROACH)
            currentMoveSpeed = fastMoveSpeed;
        else
            currentMoveSpeed = cruiseMoveSpeed;

        resultingVelocity = followPointVector.normalized * currentMoveSpeed;

        //Debug.Log("RESVEL: " + resultingVelocity);

        return resultingVelocity;
    }

    private Vector3 lastCarPos = Vector3.zero; 

    private void HandleAttackPlayer()
    {
        //wont do the collision method check time instead 
        //if (hopTimeRemaining / attackFlightTime < 0.03f)
        //{

        Vector3 aim = mainTargetBody.TransformPoint(finalTargetLocalOffset);
        bool arrived = (enemyPacketData.position - aim).sqrMagnitude < 0.15f * 0.15f;

        if (hopTimeRemaining <= 0f && (arrived || hopTimeRemaining < -0.1f))
        {
            PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
            int playerNewHealth = playerHp.GetHealth() - damage;

            //Since it calls the specific player, it deals damage accurately 
            playerHp.SetHealth(playerNewHealth);

            enemyPacketData.health = 0;

            Vector3 hitTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Vector3 err = enemyPacketData.position - hitTarget;

            //Vector3 aim = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Debug.Log($"miss {(enemyPacketData.position - aim).magnitude:F2}");
            Debug.Log($"err {err}  carVel {carAutoDriveRef.GetMeasuredVelocity()}  realVel {(mainTargetBody.position - lastCarPos) / Time.deltaTime}");
            lastCarPos = mainTargetBody.position;
        }

        //if (hopTimeRemaining <= 0f)
        //{
        //    PlayerHealth playerHp = targetPlayerRef.gameObject.GetComponent<PlayerHealth>();
        //    int playerNewHealth = playerHp.GetHealth() - damage;

        //    //Since it calls the specific player, it deals damage accurately 
        //    playerHp.SetHealth(playerNewHealth);

        //    enemyPacketData.health = 0;

        //    Vector3 hitTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
        //    Vector3 err = enemyPacketData.position - hitTarget;

        //    Vector3 aim = mainTargetBody.TransformPoint(finalTargetLocalOffset);
        //    Debug.Log($"miss {(enemyPacketData.position - aim).magnitude:F2}");
        //    Debug.Log($"err {err}  carVel {carAutoDriveRef.GetMeasuredVelocity()}  realVel {(mainTargetBody.position - lastCarPos) / Time.deltaTime}");
        //    lastCarPos = mainTargetBody.position;
        //}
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

        //Vector3 refPosition = endTarget.localPosition;
        //Vector3 refPosition = mainTargetBody.InverseTransformPoint(endTarget.position);

        Vector3 refPosition = Vector3.zero; 

        GameObject playerRef = GameManager.Instance.GetPlayer(attackingClientType);

        //if (playerRef != null)
        //{
        //    targetPlayerRef = playerRef;
        //    refPosition.x = mainTargetBody.InverseTransformPoint(playerRef.transform.position).x;
        //    finalTargetLocalOffset = refPosition;
        //}

        if (playerRef != null)
        {
            targetPlayerRef = playerRef;
            Vector3 localPosition = playerRef.transform.position + playerRef.transform.forward * 0.5f;
            refPosition = mainTargetBody.InverseTransformPoint(localPosition);
            //refPosition = mainTargetBody.InverseTransformPoint(playerRef.transform.position);

            //refPosition.y += 1.0f; // chest height, tune to your player's pivot
            finalTargetLocalOffset = refPosition;
        }

        return refPosition;
    }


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
                PickPlayerLocationToAttack();

                currentState = STATE.LEAP;
                hopTimeRemaining = attackFlightTime;
                stateTimer = 0f;
            }
        }
        else if (currentState == STATE.LEAP)
        {
            //call leap 
            isAttacking = true;

            PickPlayerLocationToAttack();
            currentState = STATE.LEAP;
            hopTimeRemaining = attackFlightTime;
            stateTimer = 0f;

            Vector3 launchTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset)
                                   + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
            currentVelocity = CalculateJumpVelocity(enemyPacketData.position, launchTarget, hopTimeRemaining);
        }

    }



    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //protected override void Start()
    //{
    //    base.Start();
    //    //double raycast to find the wall 
    //    bool wallFound = false;
    //    bool isRightWall = false;
    //    RaycastHit hitInfo;
    //    if (Physics.Raycast(transform.position, transform.right, out hitInfo, raycastDistance, clingWallLayer))
    //        wallFound = isRightWall = true;

    //    if (!wallFound)
    //    {
    //        if (Physics.Raycast(transform.position, -transform.right, out hitInfo, raycastDistance, clingWallLayer))
    //            wallFound = true;
    //    }

    //    if (wallFound && hitInfo.collider != null)
    //    {
    //        //Debug.Log("WALL FOUND");
    //        transform.rotation = Quaternion.FromToRotation(transform.up, hitInfo.normal);
    //        Vector3 offsetVector = transform.up * surfaceOffset;
    //        transform.position = hitInfo.point + offsetVector;
    //        wallNormal = hitInfo.normal;
    //        wallHitPoint = hitInfo.point;

    //        targetSurface = hitInfo.collider.transform;
    //        //find this vector 
    //        //wallPerpenNormal = Vector3.Cross(wallNormal, hitInfo.collider.transform.forward);
    //    }

    //    if (!wallFound)
    //    {
    //        Debug.Log("WALL NOT FOUND");
    //        Destroy(gameObject);
    //        return;
    //    }

    //    string endTargetName = string.Empty;

    //    //Do some left right logic here 
    //    if (isRightWall)
    //        endTargetName = shipStarboardName;
    //    else
    //        endTargetName = shipPortName;

    //    GameObject[] shipTargetPoints = GameObject.FindGameObjectsWithTag("ShipPoint");
    //    foreach (GameObject targetPt in shipTargetPoints)
    //    {
    //        string pointName = targetPt.name;
    //        if (pointName.Contains(endTargetName))
    //        {
    //            Debug.Log("END TARGET: " + pointName);
    //            endTarget = targetPt.transform;
    //            break;
    //        }
    //    }


    //    canAttack = shouldAttack = hasAttacked = false;

    //    shipTransform = GameObject.FindGameObjectWithTag("Ship").transform;
    //    shipRef = shipTransform.GetComponent<Ship>();
    //    targetPositionVarience = Random.Range(-targetPositionVarienceRange, targetPositionVarienceRange);
    //}


    //void FixedUpdate()
    //{
    //    if (!isActive)
    //        return;

    //    if (!isAlive && gameObject != null)
    //    {
    //        isActive = false;
    //        Destroy(gameObject);
    //        return;
    //    }

    //    //run down timer when in range
    //    if (canAttack && !shouldAttack)
    //    {
    //        attackWaitTime -= Time.deltaTime;
    //        if (attackWaitTime < 0)
    //            shouldAttack = true;
    //    }



    //    if (shouldAttack)
    //    {
    //        if (!hasAttacked)
    //            currentVelocity = HandleLeapAttack();
    //        currentVelocity.y += leapGravity * Time.deltaTime;

    //        transform.rotation = Quaternion.LookRotation(currentVelocity.normalized);

    //        if (animator != null)
    //            animator.enabled = false;
    //    }
    //    else
    //    {

    //        //Start from the largest distance which should be the 
    //        RaycastHit[] hitTargets = Physics.SphereCastAll(transform.position, cohesionDistance, transform.up);
    //        //List<GameObject> otherBoids = new List<GameObject>();


    //        List<GameObject> cohesionBoids = new List<GameObject>();
    //        List<GameObject> alignmentBoids = new List<GameObject>();
    //        List<GameObject> seperationBoids = new List<GameObject>();
    //        foreach (RaycastHit target in hitTargets)
    //        {
    //            GameObject targetObject = target.collider.gameObject;
    //            //Include all bugs that arent in the middle of attacking 
    //            if (targetObject.TryGetComponent<InsectWallEnemy>(out InsectWallEnemy enemy))
    //            {
    //                if (enemy.IsAttacking())
    //                    continue;
    //                float sqrDistance = (targetObject.transform.position - transform.position).sqrMagnitude;

    //                if (sqrDistance < cohesionDistance * cohesionDistance)
    //                    cohesionBoids.Add(targetObject);

    //                if (sqrDistance < alignmentDistance * alignmentDistance)
    //                    alignmentBoids.Add(targetObject);

    //                if (sqrDistance < seperationDistance * seperationDistance)
    //                    seperationBoids.Add(targetObject);
    //            }
    //        }

    //        Vector3 seperationVector = BoidSeperation(seperationBoids) * seperationFactor;
    //        Vector3 alignmentVector = BoidAlignment(alignmentBoids) * alignmentFactor;
    //        //currentVelocity = HandleWallMovement() + seperationVector + alignmentVector

    //        currentVelocity = HandleWallMovement() + seperationVector + alignmentVector;
    //        //Debug.Log("alignment: " + alignmentVector);
    //    }

    //    transform.position += currentVelocity * Time.deltaTime;

    //    if (hasReachedTheEdge())
    //        isAlive = false;

    //    Debug.DrawLine(transform.position, wallFollowPoint, Color.red);
    //    Debug.DrawLine(transform.position, worldFollowPoint, Color.yellow);

    //    //Debug.DrawLine(transform.position, transform.position + transform.right * raycastDistance, Color.red);
    //    //Debug.DrawLine(transform.position, transform.position + -transform.right * raycastDistance, Color.red);
    //}



    //private Vector3 BoidSeperation(List<GameObject> boids)
    //{
    //    if (boids.Count == 0)
    //        return Vector3.zero;

    //    Vector3 resultingVector = Vector3.zero;

    //    float sqrSeperationDistance = seperationDistance * seperationDistance;
    //    foreach (GameObject boid in boids)
    //    {
    //        Vector3 direction = (boid.transform.position - transform.position).normalized;
    //        float sqrDistance = (boid.transform.position - transform.position).sqrMagnitude;

    //        if (sqrDistance < sqrSeperationDistance)
    //        {
    //            resultingVector += -direction * seperationStrength;
    //            float proximityMultiplier = 1.0f - (Mathf.Sqrt(sqrDistance) / seperationDistance);
    //            resultingVector += direction * (seperationStrength * proximityMultiplier);
    //        }
    //    }

    //    resultingVector = Vector3.ProjectOnPlane(resultingVector, wallNormal);
    //    return resultingVector;
    //}

    //private Vector3 BoidAlignment(List<GameObject> boids)
    //{
    //    if (boids.Count == 0)
    //        return Vector3.zero;
    //    Vector3 resultingVector = Vector3.zero;

    //    float sqrAlignmentDistance = alignmentDistance * alignmentDistance;

    //    int boidInRange = 0;

    //    Vector3 averageVelocity = Vector3.zero;
    //    foreach (GameObject boid in boids)
    //    {
    //        float sqrDistance = (boid.transform.position - transform.position).sqrMagnitude;

    //        if (sqrDistance < sqrAlignmentDistance)
    //        {
    //            averageVelocity += boid.GetComponent<InsectWallEnemy>().GetCurrentVelocity();
    //            boidInRange++;
    //        }
    //    }

    //    if (boidInRange == 0)
    //        return resultingVector;

    //    averageVelocity /= boidInRange;

    //    Vector3 projectedVector = Vector3.ProjectOnPlane(averageVelocity, wallNormal);
    //    resultingVector = projectedVector.normalized * alignmentStrength;


    //    //Debug.Log($"MY VELOCITY: {GetCurrentVelocity()} RESULT VECTOR: {resultingVector}"); 
    //    return resultingVector;
    //}

    //private bool hasReachedTheEdge()
    //{
    //    MeshRenderer meshRenderer = targetSurface.GetComponent<MeshRenderer>();
    //    Collider surfaceCollider = targetSurface.GetComponent<Collider>();
    //    Vector3 meshExtents = meshRenderer.localBounds.extents;
    //    Vector3 meshCenter = meshRenderer.localBounds.center;

    //    Vector3 projectedPoint = surfaceCollider.ClosestPoint(transform.position);
    //    Vector3 localPoint = targetSurface.InverseTransformPoint(projectedPoint);

    //    float margin = 0.03f;
    //    bool offEdgeZ = Mathf.Abs(localPoint.z - meshCenter.z) >= meshExtents.z - margin;

    //    if (offEdgeZ)
    //    {
    //        return true;
    //    }
    //    return false;
    //}


    //private Vector3 HandleWallMovement()
    //{
    //    Vector3 resultingVelocity = Vector3.zero;

    //    //Calculating wall follow point 
    //    worldFollowPoint = shipTransform.position + followOffset;
    //    Vector3 vectorToFollowPoint = worldFollowPoint - wallHitPoint;
    //    float distToFollowPoint = Vector3.Dot(vectorToFollowPoint, wallNormal);
    //    Vector3 wallUpVector = Vector3.ProjectOnPlane(Vector3.up, wallNormal).normalized;
    //    wallFollowPoint = worldFollowPoint - (wallNormal * distToFollowPoint);

    //    //Varience 
    //    wallFollowPoint += wallUpVector * targetPositionVarience;
    //    Vector3 followPointVector = wallFollowPoint - transform.position;

    //    float distance = followPointVector.magnitude;
    //    float currentMoveSpeed = 0f;

    //    //trigger attack 
    //    if (distance < triggerAttackDistance)
    //        canAttack = true;

    //    Debug.Log($"DISTANCE: {distance} Trigger: {triggerAttackDistance}");

    //    if (canAttack)
    //        currentMoveSpeed = cruiseMoveSpeed;
    //    else
    //        currentMoveSpeed = fastMoveSpeed;

    //    resultingVelocity = followPointVector.normalized * currentMoveSpeed;

    //    return resultingVelocity;
    //}

    //private Vector3 HandleLeapAttack()
    //{
    //    //Debug.Log("LEAPING");
    //    Vector3 resultingVector = Vector3.zero;
    //    Vector3 shipVelocity = shipRef.GetCurrentVelocity();

    //    //maybe at some point, I can make this relative to the height of the insect
    //    float randomZAxisVarience = Random.Range(-zAxisShipTargetVarienceRange, zAxisShipTargetVarienceRange);
    //    Vector3 zAxisVarienceVector = endTarget.transform.forward * randomZAxisVarience;
    //    Vector3 targetOffset = targettingOffset + zAxisVarienceVector;
    //    Vector3 targetPosition = endTarget.transform.position + targetOffset;

    //    resultingVector = CalculateForce(targetPosition, shipVelocity);
    //    hasAttacked = true;
    //    return resultingVector;
    //}


    //public Vector3 CalculateForce(Vector3 targetPos, Vector3 targetVelocity)
    //{
    //    Vector3 predictedPos = targetPos + (targetVelocity * attackLeapFlightTime);

    //    Vector3 directionToTarget = (predictedPos - transform.position);
    //    float horizontalDistance = new Vector3(directionToTarget.x, 0, directionToTarget.z).magnitude;

    //    float horizontalSpeed = horizontalDistance / attackLeapFlightTime;

    //    float deltaY = predictedPos.y - transform.position.y;
    //    float gravity = Mathf.Abs(leapGravity);

    //    // Standard projectile motion formula for initial vertical velocity
    //    float verticalSpeed = (deltaY + 0.5f * gravity * attackLeapFlightTime * attackLeapFlightTime) / attackLeapFlightTime;

    //    Vector3 normalizeHorizontal = new Vector3(directionToTarget.x, 0, directionToTarget.z).normalized;

    //    return new Vector3(
    //        normalizeHorizontal.x * horizontalSpeed,
    //        verticalSpeed,
    //        normalizeHorizontal.z * horizontalSpeed
    //    );
    //}



    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Ship"))
    //    {
    //        Ship shipRef = other.gameObject.GetComponentInParent<Ship>();
    //        if (shipRef != null)
    //        {
    //            shipRef.DealDamage(enemyData.damage);
    //            Destroy(gameObject);
    //        }
    //    }

    //}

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

        //Gizmos.color = Color.green;

        //Gizmos.DrawLine(currentPosition, wallFollowPoint);


        if (isAttacking)
        {
            Gizmos.color = Color.red;
            Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
            futureTarget.y += finalTargetYOffset;
            //Gizmos.DrawLine(currentPosition, futureTarget);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(liveTarget, 0.15f);   // aim point right now, no lead
            Gizmos.color = Color.red;
            Gizmos.DrawLine(currentPosition, futureTarget);
        }

       

        //Gizmos.color = Color.red;


        //Gizmos.color = Color.yellow;

        //// Draw the starting sphere
        ////Gizmos.DrawWireSphere(transform.position, boidDetectionRadius);

        //// Draw the cast path (optional: change '10f' to your desired visual distance)
        //Vector3 endPoint = transform.position + (transform.up * 1f);
        //Gizmos.DrawLine(transform.position, endPoint);

        ////// Draw the end of the visual range
        ////Gizmos.DrawWireSphere(endPoint, boidDetectionRadius);


        //if (targetSurface == null) return;

        //Collider surfaceColldier = targetSurface.GetComponent<Collider>();
        ////Vector3 projectedPoint = surfaceColldier.ClosestPoint(transform.position);
        //Vector3 halfSize = surfaceColldier.bounds.extents;
        //Vector3 rightEdgeLocal = new Vector3(0, 0, halfSize.z);
        //Vector3 rightEdgeWorld = targetSurface.TransformPoint(rightEdgeLocal);

        //Gizmos.color = Color.green;
        ////Gizmos.DrawSphere(rightEdgeWorld, 0.2f);
    }

    //public override void DrawDebug()
    //{
    //    Vector3 currentPosition = enemyPacketData.position;

    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(predictedLandingPos, 0.5f);
    //    Gizmos.DrawLine(currentPosition, predictedLandingPos);


    //    Gizmos.color = Color.green;
    //    Gizmos.DrawLine(currentPosition, mainTargetBody.position);


    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(currentPosition, sphereCastRadius);
    //}



    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.yellow;

    //    // Draw the starting sphere
    //    //Gizmos.DrawWireSphere(transform.position, boidDetectionRadius);

    //    // Draw the cast path (optional: change '10f' to your desired visual distance)
    //    Vector3 endPoint = transform.position + (transform.up * 1f);
    //    Gizmos.DrawLine(transform.position, endPoint);

    //    //// Draw the end of the visual range
    //    //Gizmos.DrawWireSphere(endPoint, boidDetectionRadius);


    //    if (targetSurface == null) return;

    //    Collider surfaceColldier = targetSurface.GetComponent<Collider>();
    //    //Vector3 projectedPoint = surfaceColldier.ClosestPoint(transform.position);
    //    Vector3 halfSize = surfaceColldier.bounds.extents;
    //    Vector3 rightEdgeLocal = new Vector3(0, 0, halfSize.z);
    //    Vector3 rightEdgeWorld = targetSurface.TransformPoint(rightEdgeLocal);

    //    Gizmos.color = Color.green;
    //    //Gizmos.DrawSphere(rightEdgeWorld, 0.2f);
    //}
    //}


}



//using System.Collections.Generic;
//using UnityEngine;

////basically my boi will instanly find the wall and cling to it 
//public class InsectWallEnemy : Enemy
//{
//    [Header("Movement")]
//    [SerializeField] private float fastMoveSpeed;
//    [SerializeField] private float cruiseMoveSpeed;
//    [SerializeField] private float triggerAttackDistance;

//    [Header("Targetting")]
//    [SerializeField] private string shipStarboardName;
//    [SerializeField] private string shipPortName;

//    [SerializeField] private Vector3 followOffset;
//    [SerializeField] private Vector3 targettingOffset;

//    [Range(0f, 5f)]
//    [SerializeField] private float zAxisShipTargetVarienceRange;

//    //need some varience in targetting location 
//    [Range(0f, 5f)]
//    [SerializeField] private float targetPositionVarienceRange;

//    [Header("Wall Mechanics")]
//    [SerializeField] private string clingWallTagName;
//    [SerializeField] private LayerMask clingWallLayer;
//    [SerializeField] private float raycastDistance;
//    [SerializeField] private float surfaceOffset;

//    [Header("Attack Mechanics")]
//    [SerializeField] private float attackWaitTime;
//    [SerializeField] private float attackLeapFlightTime;
//    [SerializeField] private float leapGravity;


//    [Header("Boid Behaviour")]
//    [Header("Boid Seperation")]
//    [SerializeField] private float boidDetectionRadius;
//    [SerializeField] private float seperationDistance;
//    [SerializeField] private float seperationStrength;
//    [Range(0f, 1f)][SerializeField] private float seperationFactor;

//    [Header("Boid Alignment")]
//    [SerializeField] private float alignmentDistance;
//    [SerializeField] private float alignmentStrength;
//    [Range(0f, 1f)][SerializeField] private float alignmentFactor;

//    [Header("Boid Cohesion")]
//    [SerializeField] private float cohesionDistance;
//    [SerializeField] private float cohesionStrength;
//    [Range(0f, 1f)][SerializeField] private float cohesionFactor;


//    private bool shouldAttack;
//    private bool hasAttacked;

//    private Transform endTarget;
//    private Transform shipTransform;
//    private Transform targetSurface;
//    private Ship shipRef;
//    //private GameObject wallRef;

//    private Vector3 currentVelocity;

//    private Vector3 worldFollowPoint;
//    private Vector3 wallFollowPoint;

//    private Vector3 wallNormal;
//    private Vector3 wallHitPoint;

//    private float targetPositionVarience;


//    //once reach the end, can start attack timer 
//    private bool canAttack;

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    protected override void Start()
//    {
//        base.Start();
//        //double raycast to find the wall 
//        bool wallFound = false;
//        bool isRightWall = false;
//        RaycastHit hitInfo;
//        if (Physics.Raycast(transform.position, transform.right, out hitInfo, raycastDistance, clingWallLayer))
//            wallFound = isRightWall = true;

//        if (!wallFound)
//        {
//            if (Physics.Raycast(transform.position, -transform.right, out hitInfo, raycastDistance, clingWallLayer))
//                wallFound = true;
//        }

//        if (wallFound && hitInfo.collider != null)
//        {
//            //Debug.Log("WALL FOUND");
//            transform.rotation = Quaternion.FromToRotation(transform.up, hitInfo.normal);
//            Vector3 offsetVector = transform.up * surfaceOffset;
//            transform.position = hitInfo.point + offsetVector;
//            wallNormal = hitInfo.normal;
//            wallHitPoint = hitInfo.point;

//            targetSurface = hitInfo.collider.transform;
//            //find this vector 
//            //wallPerpenNormal = Vector3.Cross(wallNormal, hitInfo.collider.transform.forward);
//        }

//        if (!wallFound)
//        {
//            Debug.Log("WALL NOT FOUND");
//            Destroy(gameObject);
//            return;
//        }

//        string endTargetName = string.Empty;

//        //Do some left right logic here 
//        if (isRightWall)
//            endTargetName = shipStarboardName;
//        else
//            endTargetName = shipPortName;

//        GameObject[] shipTargetPoints = GameObject.FindGameObjectsWithTag("ShipPoint");
//        foreach (GameObject targetPt in shipTargetPoints)
//        {
//            string pointName = targetPt.name;
//            if (pointName.Contains(endTargetName))
//            {
//                Debug.Log("END TARGET: " + pointName);
//                endTarget = targetPt.transform;
//                break;
//            }
//        }


//        canAttack = shouldAttack = hasAttacked = false;

//        shipTransform = GameObject.FindGameObjectWithTag("Ship").transform;
//        shipRef = shipTransform.GetComponent<Ship>();
//        targetPositionVarience = Random.Range(-targetPositionVarienceRange, targetPositionVarienceRange);
//    }


//    void FixedUpdate()
//    {
//        if (!isActive)
//            return;

//        if (!isAlive && gameObject != null)
//        {
//            isActive = false;
//            Destroy(gameObject);
//            return;
//        }

//        //run down timer when in range
//        if (canAttack && !shouldAttack)
//        {
//            attackWaitTime -= Time.deltaTime;
//            if (attackWaitTime < 0)
//                shouldAttack = true;
//        }



//        if (shouldAttack)
//        {
//            if (!hasAttacked)
//                currentVelocity = HandleLeapAttack();
//            currentVelocity.y += leapGravity * Time.deltaTime;

//            transform.rotation = Quaternion.LookRotation(currentVelocity.normalized);

//            if (animator != null)
//                animator.enabled = false;
//        }
//        else
//        {

//            //Start from the largest distance which should be the 
//            RaycastHit[] hitTargets = Physics.SphereCastAll(transform.position, cohesionDistance, transform.up);
//            //List<GameObject> otherBoids = new List<GameObject>();


//            List<GameObject> cohesionBoids = new List<GameObject>();
//            List<GameObject> alignmentBoids = new List<GameObject>();
//            List<GameObject> seperationBoids = new List<GameObject>();
//            foreach (RaycastHit target in hitTargets)
//            {
//                GameObject targetObject = target.collider.gameObject;
//                //Include all bugs that arent in the middle of attacking 
//                if (targetObject.TryGetComponent<InsectWallEnemy>(out InsectWallEnemy enemy))
//                {
//                    if (enemy.IsAttacking())
//                        continue;
//                    float sqrDistance = (targetObject.transform.position - transform.position).sqrMagnitude;

//                    if (sqrDistance < cohesionDistance * cohesionDistance)
//                        cohesionBoids.Add(targetObject);

//                    if (sqrDistance < alignmentDistance * alignmentDistance)
//                        alignmentBoids.Add(targetObject);

//                    if (sqrDistance < seperationDistance * seperationDistance)
//                        seperationBoids.Add(targetObject);
//                }
//            }

//            Vector3 seperationVector = BoidSeperation(seperationBoids) * seperationFactor;
//            Vector3 alignmentVector = BoidAlignment(alignmentBoids) * alignmentFactor;
//            //currentVelocity = HandleWallMovement() + seperationVector + alignmentVector

//            currentVelocity = HandleWallMovement() + seperationVector + alignmentVector;
//            //Debug.Log("alignment: " + alignmentVector);
//        }

//        transform.position += currentVelocity * Time.deltaTime;

//        if (hasReachedTheEdge())
//            isAlive = false;

//        Debug.DrawLine(transform.position, wallFollowPoint, Color.red);
//        Debug.DrawLine(transform.position, worldFollowPoint, Color.yellow);

//        //Debug.DrawLine(transform.position, transform.position + transform.right * raycastDistance, Color.red);
//        //Debug.DrawLine(transform.position, transform.position + -transform.right * raycastDistance, Color.red);
//    }



//    private Vector3 BoidSeperation(List<GameObject> boids)
//    {
//        if (boids.Count == 0)
//            return Vector3.zero;

//        Vector3 resultingVector = Vector3.zero;

//        float sqrSeperationDistance = seperationDistance * seperationDistance;
//        foreach (GameObject boid in boids)
//        {
//            Vector3 direction = (boid.transform.position - transform.position).normalized;
//            float sqrDistance = (boid.transform.position - transform.position).sqrMagnitude;

//            if (sqrDistance < sqrSeperationDistance)
//            {
//                resultingVector += -direction * seperationStrength;
//                float proximityMultiplier = 1.0f - (Mathf.Sqrt(sqrDistance) / seperationDistance);
//                resultingVector += direction * (seperationStrength * proximityMultiplier);
//            }
//        }

//        resultingVector = Vector3.ProjectOnPlane(resultingVector, wallNormal);
//        return resultingVector;
//    }

//    private Vector3 BoidAlignment(List<GameObject> boids)
//    {
//        if (boids.Count == 0)
//            return Vector3.zero;
//        Vector3 resultingVector = Vector3.zero;

//        float sqrAlignmentDistance = alignmentDistance * alignmentDistance;

//        int boidInRange = 0;

//        Vector3 averageVelocity = Vector3.zero;
//        foreach (GameObject boid in boids)
//        {
//            float sqrDistance = (boid.transform.position - transform.position).sqrMagnitude;

//            if (sqrDistance < sqrAlignmentDistance)
//            {
//                averageVelocity += boid.GetComponent<InsectWallEnemy>().GetCurrentVelocity();
//                boidInRange++;
//            }
//        }

//        if (boidInRange == 0)
//            return resultingVector;

//        averageVelocity /= boidInRange;

//        Vector3 projectedVector = Vector3.ProjectOnPlane(averageVelocity, wallNormal);
//        resultingVector = projectedVector.normalized * alignmentStrength;


//        //Debug.Log($"MY VELOCITY: {GetCurrentVelocity()} RESULT VECTOR: {resultingVector}"); 
//        return resultingVector;
//    }

//    private bool hasReachedTheEdge()
//    {
//        MeshRenderer meshRenderer = targetSurface.GetComponent<MeshRenderer>();
//        Collider surfaceCollider = targetSurface.GetComponent<Collider>();
//        Vector3 meshExtents = meshRenderer.localBounds.extents;
//        Vector3 meshCenter = meshRenderer.localBounds.center;

//        Vector3 projectedPoint = surfaceCollider.ClosestPoint(transform.position);
//        Vector3 localPoint = targetSurface.InverseTransformPoint(projectedPoint);

//        float margin = 0.03f;
//        bool offEdgeZ = Mathf.Abs(localPoint.z - meshCenter.z) >= meshExtents.z - margin;

//        if (offEdgeZ)
//        {
//            return true;
//        }
//        return false;
//    }


//    private Vector3 HandleWallMovement()
//    {
//        Vector3 resultingVelocity = Vector3.zero;

//        //Calculating wall follow point 
//        worldFollowPoint = shipTransform.position + followOffset;
//        Vector3 vectorToFollowPoint = worldFollowPoint - wallHitPoint;
//        float distToFollowPoint = Vector3.Dot(vectorToFollowPoint, wallNormal);
//        Vector3 wallUpVector = Vector3.ProjectOnPlane(Vector3.up, wallNormal).normalized;
//        wallFollowPoint = worldFollowPoint - (wallNormal * distToFollowPoint);

//        //Varience 
//        wallFollowPoint += wallUpVector * targetPositionVarience;
//        Vector3 followPointVector = wallFollowPoint - transform.position;

//        float distance = followPointVector.magnitude;
//        float currentMoveSpeed = 0f;

//        //trigger attack 
//        if (distance < triggerAttackDistance)
//            canAttack = true;

//        Debug.Log($"DISTANCE: {distance} Trigger: {triggerAttackDistance}");

//        if (canAttack)
//            currentMoveSpeed = cruiseMoveSpeed;
//        else
//            currentMoveSpeed = fastMoveSpeed;

//        resultingVelocity = followPointVector.normalized * currentMoveSpeed;

//        return resultingVelocity;
//    }

//    private Vector3 HandleLeapAttack()
//    {
//        //Debug.Log("LEAPING");
//        Vector3 resultingVector = Vector3.zero;
//        Vector3 shipVelocity = shipRef.GetCurrentVelocity();

//        //maybe at some point, I can make this relative to the height of the insect
//        float randomZAxisVarience = Random.Range(-zAxisShipTargetVarienceRange, zAxisShipTargetVarienceRange);
//        Vector3 zAxisVarienceVector = endTarget.transform.forward * randomZAxisVarience;
//        Vector3 targetOffset = targettingOffset + zAxisVarienceVector;
//        Vector3 targetPosition = endTarget.transform.position + targetOffset;

//        resultingVector = CalculateForce(targetPosition, shipVelocity);
//        hasAttacked = true;
//        return resultingVector;
//    }


//    public Vector3 CalculateForce(Vector3 targetPos, Vector3 targetVelocity)
//    {
//        Vector3 predictedPos = targetPos + (targetVelocity * attackLeapFlightTime);

//        Vector3 directionToTarget = (predictedPos - transform.position);
//        float horizontalDistance = new Vector3(directionToTarget.x, 0, directionToTarget.z).magnitude;

//        float horizontalSpeed = horizontalDistance / attackLeapFlightTime;

//        float deltaY = predictedPos.y - transform.position.y;
//        float gravity = Mathf.Abs(leapGravity);

//        // Standard projectile motion formula for initial vertical velocity
//        float verticalSpeed = (deltaY + 0.5f * gravity * attackLeapFlightTime * attackLeapFlightTime) / attackLeapFlightTime;

//        Vector3 normalizeHorizontal = new Vector3(directionToTarget.x, 0, directionToTarget.z).normalized;

//        return new Vector3(
//            normalizeHorizontal.x * horizontalSpeed,
//            verticalSpeed,
//            normalizeHorizontal.z * horizontalSpeed
//        );
//    }



//    private void OnTriggerEnter(Collider other)
//    {
//        if (other.gameObject.CompareTag("Ship"))
//        {
//            Ship shipRef = other.gameObject.GetComponentInParent<Ship>();
//            if (shipRef != null)
//            {
//                shipRef.DealDamage(enemyData.damage);
//                Destroy(gameObject);
//            }
//        }

//    }


//    public bool IsAttacking()
//    {
//        return hasAttacked;
//    }

//    public Vector3 GetCurrentVelocity()
//    {
//        return currentVelocity;
//    }

//    private void OnDrawGizmos()
//    {
//        Gizmos.color = Color.yellow;

//        // Draw the starting sphere
//        //Gizmos.DrawWireSphere(transform.position, boidDetectionRadius);

//        // Draw the cast path (optional: change '10f' to your desired visual distance)
//        Vector3 endPoint = transform.position + (transform.up * 1f);
//        Gizmos.DrawLine(transform.position, endPoint);

//        //// Draw the end of the visual range
//        //Gizmos.DrawWireSphere(endPoint, boidDetectionRadius);


//        if (targetSurface == null) return;

//        Collider surfaceColldier = targetSurface.GetComponent<Collider>();
//        //Vector3 projectedPoint = surfaceColldier.ClosestPoint(transform.position);
//        Vector3 halfSize = surfaceColldier.bounds.extents;
//        Vector3 rightEdgeLocal = new Vector3(0, 0, halfSize.z);
//        Vector3 rightEdgeWorld = targetSurface.TransformPoint(rightEdgeLocal);

//        Gizmos.color = Color.green;
//        //Gizmos.DrawSphere(rightEdgeWorld, 0.2f);
//    }


//    //void FixedUpdate()
//    //{
//    //    if (!isActive)
//    //        return;

//    //    if (!isAlive && gameObject != null)
//    //    {
//    //        isActive = false;
//    //        Destroy(gameObject);
//    //        return;
//    //    }

//    //    //run down timer when in range
//    //    if (canAttack && !shouldAttack)
//    //    {
//    //        attackWaitTime -= Time.deltaTime;
//    //    }
//    //    if (attackWaitTime < 0)
//    //        shouldAttack = true;

//    //    //normal normal movement 
//    //    if (shouldAttack)
//    //    {
//    //        if (!hasAttacked)
//    //            currentVelocity = HandleLeapAttack();
//    //        currentVelocity.y += leapGravity * Time.deltaTime;

//    //        transform.rotation = Quaternion.LookRotation(currentVelocity.normalized);

//    //        if (animator != null)
//    //            animator.enabled = false;
//    //    }
//    //    else
//    //    {
//    //        RaycastHit[] hitTargets = Physics.SphereCastAll(transform.position, boidDetectionRadius, transform.up);
//    //        List<GameObject> otherBoids = new List<GameObject>();
//    //        foreach (RaycastHit target in hitTargets)
//    //        {
//    //            GameObject targetObject = target.collider.gameObject;
//    //            //Include all bugs that arent in the middle of attacking 
//    //            if (targetObject.TryGetComponent<InsectWallEnemy>(out InsectWallEnemy enemy))
//    //            {
//    //                if (!enemy.IsAttacking())
//    //                    otherBoids.Add(targetObject);
//    //            }
//    //        }

//    //        Vector3 seperationVector = BoidSeperation(otherBoids) * seperationFactor;
//    //        //Vector3 alignmentVector = BoidAlignment(otherBoids); 
//    //        //currentVelocity = HandleWallMovement() + seperationVector + alignmentVector

//    //        currentVelocity = HandleWallMovement() + seperationVector;
//    //        //Debug.Log("alignment: " + alignmentVector);
//    //    }

//    //    transform.position += currentVelocity * Time.deltaTime;

//    //    if (hasReachedTheEdge())
//    //        isAlive = false;

//    //    Debug.DrawLine(transform.position, wallFollowPoint, Color.red);
//    //    Debug.DrawLine(transform.position, worldFollowPoint, Color.yellow);

//    //    //Debug.DrawLine(transform.position, transform.position + transform.right * raycastDistance, Color.red);
//    //    //Debug.DrawLine(transform.position, transform.position + -transform.right * raycastDistance, Color.red);
//    //}


//}
