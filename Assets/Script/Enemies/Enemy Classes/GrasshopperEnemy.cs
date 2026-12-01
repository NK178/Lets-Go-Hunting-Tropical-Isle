using UnityEngine;

/// <summary>
/// prev sprite size : s1.85
/// </summary>
public class GrasshopperEnemy : ServerEnemy
{


    public override bool ShouldUseBoids => true;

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


    //TODO: 30/11 
    //Make dynamic deviation or smth 
    private static float targetXDevitation = 2f;

    //Attackin
    private static float sphereCastRadius = 1.5f;

    private static float movingDirectionOffset = 5f;


    private static float boidStrength = 1f;
    private static float maxBoidNudge = 10f;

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

    private Vector3 movingDirection = Vector3.zero; 
    private Vector3 finalTargetLocalOffset = Vector3.zero;

    private CLIENT_TYPE attackingClientType = CLIENT_TYPE.HOST;
    private GameObject targetPlayerRef = null;

    private Vector3 finalTargetOffset = new Vector3(0, 0.5f, 1f);

    //Very important guy
    private Vector3 targetOffset = Vector3.zero;
    private Vector3 targetPosRef = Vector3.zero;

    public override void Init(Transform target, Vector3 enemyTargetOffset)
    {
        mainTargetBody = target;
        carCombatRef = target.gameObject.GetComponent<CarCombatManager>();
        carAutoDriveRef = target.gameObject.GetComponent<CarAutoDriveManager>();
        endTarget = carCombatRef.GetCurrentCombatPosition().transform;
        targetPosRef = endTarget.position; 
        numOfHops = Random.Range(numOfHopsMin, numOfHopsMax + 1);
        currentNumHops = 0;

        targetOffset = enemyTargetOffset; 
        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;
    }

    //TODO: ATTACK PLAYER DIRECTLY WHEN OUT OF HOPS 
    public override void Tick(float dt)
    {
        if (!isAlive)
            return;

        Vector3 currentPosition = enemyPacketData.position;
        Vector3 eularRotation = enemyPacketData.eulerAngles;
        Quaternion currentRotation = Quaternion.Euler(eularRotation.x, eularRotation.y, eularRotation.z);

        Vector3 targetDirection = Vector3.zero;

        if (isFinalHop)
        {
            //// live position of the combat point, it already rotates with the car
            //Vector3 liveTarget = endTarget.position;

            //// lead it by the car's velocity over the time left
            //Vector3 carVel = carAutoDriveRef.GetMeasuredVelocity();
            //Vector3 futureTarget = liveTarget + carVel * hopTimeRemaining;
            //futureTarget.y -= finalTargetYOffset;

            //Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
            //currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

            //HandleAttackPlayer();
            float finalTargetYOffset = 1.2f;

            Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Vector3 futureTarget = liveTarget + carAutoDriveRef.GetMeasuredVelocity() * hopTimeRemaining;
            futureTarget.y -= finalTargetYOffset;
            futureTarget.z -= 0.5f;

            Vector3 desired = CalculateJumpVelocity(currentPosition, futureTarget, hopTimeRemaining);
            currentVelocity = Vector3.Lerp(currentVelocity, desired, 1f - Mathf.Exp(-15f * dt));

            Vector3 adjustedTargetPos = futureTarget + futureTarget.normalized * movingDirectionOffset;
            movingDirection = adjustedTargetPos - currentPosition;
            movingDirection.y = 0;

        }
        else
        {
            Vector3 adjustedTargetPos = targetPosRef + targetPosRef.normalized * movingDirectionOffset;
            movingDirection = adjustedTargetPos - enemyPacketData.position;
            movingDirection.y = 0;

        }

        followPoint = mainTargetBody.position;
        followPoint.y += followPointYOffset;

        hopTimeRemaining -= dt;

        currentPosition += currentVelocity * dt + 0.5f * new Vector3(0f, gravityY, 0f) * dt * dt;
        currentVelocity.y += gravityY * dt;

        Quaternion targetRotation = Quaternion.LookRotation(movingDirection, Vector3.up);

        enemyPacketData.position = currentPosition;
        enemyPacketData.velocity = currentVelocity; 
        enemyPacketData.eulerAngles = targetRotation.eulerAngles;
        enemyPacketData.animState = (byte)EnemyAnimState.MOVE;

        if (isFinalHop)
            HandleAttackPlayer();

        if (hopTimeRemaining / desiredFlightTime < 0.9f)
            isHopping = false;

        CheckCollisionWithGround();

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
            //float finalTargetYOffset = 1.5f;
            //targetPos.y -= finalTargetYOffset;
            isFinalHop = true;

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
            Debug.Log("BOID NUGDE: " + boidNudge);

            debugRawTarget = targetPos; 
            targetPos += boidNudge;

            targetPos.y = followPoint.y;
            targetPos.x += xDeviation; 

            targetPosRef = targetPos;
        }

        // Vector3 desired = (followPointVector.normalized + wallBoid * boidStrength).normalized;
        //Vector3 jumpVelocity = CalculateJumpVelocity(currentPosition, targetPos, desiredFlightTime);
        //currentVelocity = jumpVelocity + (jumpVelocity.normalized + boidSteer * boidStrength);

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

        //Vector3 refPosition = endTarget.localPosition;
        Vector3 refPosition = mainTargetBody.InverseTransformPoint(endTarget.position);

        GameObject playerRef = GameManager.Instance.GetPlayer(attackingClientType);

        if (playerRef != null)
        {
            //targetPlayerRef = playerRef;
            //finalTargetOffset
            //refPosition.x = mainTargetBody.InverseTransformPoint(playerRef.transform.position).x;


            targetPlayerRef = playerRef;

            Vector3 fowardOffset = playerRef.transform.forward * finalTargetOffset.z;
            Vector3 upwardsOffset = playerRef.transform.up * finalTargetOffset.y;

            Vector3 localPosition = playerRef.transform.position + fowardOffset + upwardsOffset;
            refPosition = mainTargetBody.InverseTransformPoint(localPosition);

            //Vector3 playerPosLocalToParent = endTarget.InverseTransformPoint(playerRef.transform.position);
            //refPosition = new Vector3(
            //    playerPosLocalToParent.x,
            //    endTarget.localPosition.y,
            //    endTarget.localPosition.z
            //);
            finalTargetLocalOffset = refPosition;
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


    private Vector3 debugRawTarget = Vector3.zero;

    public override void DrawDebug()
    {
        Vector3 currentPosition = enemyPacketData.position;

        //Gizmos.color = Color.red;
        //Gizmos.DrawWireSphere(predictedLandingPos, 0.5f);
        //Gizmos.DrawLine(currentPosition, predictedLandingPos);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(debugRawTarget, 0.5f);

        // the nudge itself
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(debugRawTarget, predictedLandingPos);

        if (isFinalHop)
        {
            Vector3 liveTarget = mainTargetBody.TransformPoint(finalTargetLocalOffset);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(liveTarget, 0.15f);
        }

    }

}








