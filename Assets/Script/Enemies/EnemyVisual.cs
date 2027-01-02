using System;
using System.Collections;
using UnityEngine;


/// <summary>
/// 
/// So basically instead of spawning tons of network objects and kabooming the whole system,
/// I gonna spawn this class in instead and send it data to handle the enemy states
/// 
/// 
/// </summary>
/// 


//Considered having like a name based reference but ig i dont need it for now 
public enum EnemyAnimState
{
    IDLE = 0,
    MOVE = 1,
    ATTACK = 2,
    SPECIAL = 3,
    DEATH = 4
}



//22/12 Needa figure this bs out soon with regards to meshRenderer and animations and all that 
public class EnemyVisual : MonoBehaviour, IPoolable
{
    [Header("References")]
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem attackWarningParticle; 

    [Header("Network Lerp")]
    [SerializeField] private float maxExtrapolate = 0.12f;
    [SerializeField] private float smoothK = 12f;


    [Header("Debug")]
    [SerializeField] private bool ballistic;


    [SerializeField] private float renderDelay = 0.02f;

    //[Header("Networking")]
    //[SerializeField] private float teleportDistance;
    //[SerializeField] private float lerpSpeed = 100f;

    private Vector3 targetPos = Vector3.zero;
    private Vector3 targetEulerAngle = Vector3.zero;

    private bool hasTarget = false;
    private int currentAnimIndex = -1;
    private bool isDeathAnimActive = false;
    private Vector3 targetVel;
    private float lastRecvTime;
    private bool isMovementBalilistics = false;

    public Action OnDeathAnimComplete;

    private void Awake()
    {
        attackWarningParticle.Stop();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    [SerializeField] private float errorDecayK = 10f;
    private Vector3 errorOffset = Vector3.zero;



    private bool carRel;
    private Transform car;
    private Vector3 lastModePos;

    private Vector3 ToMode(Vector3 world) => carRel ? car.InverseTransformPoint(world) : world;
    private Vector3 FromMode(Vector3 v) => carRel ? car.TransformPoint(v) : v;

    //private static Transform FindCar()
    //{

    //    //// confirm carReference is populated on clients; otherwise fall back
    //    //if (GameManager.Instance != null && GameManager.Instance.carReference != null)
    //    //    return GameManager.Instance.carReference.transform;

    //    //// confirm carReference is populated on clients; otherwise fall back
    //    //if (GameManager.Instance != null && GameManager.Instance.carReference != null)
    //    //    return GameManager.Instance.carReference.transform;
    //    //var c = FindFirstObjectByType<CarAutoDriveManager>();
    //    //return c != null ? c.transform : null;
    //}

    void LateUpdate()
    {
        if (!hasTarget) return;

        if (isDeathAnimActive)
        {
            // keep riding the car during the death animation
            if (carRel && car != null) transform.position = car.TransformPoint(lastModePos);
            return;
        }

        float delay = carRel ? 0f : renderDelay;
        float age = Mathf.Clamp(Time.time - snapTime - delay, -0.05f, maxExtrapolate);
        Vector3 predicted = targetPos + targetVel * age;
        if (isMovementBalilistics)
            predicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);

        errorOffset = Vector3.Lerp(errorOffset, Vector3.zero, 1f - Mathf.Exp(-errorDecayK * Time.deltaTime));
        lastModePos = predicted + errorOffset;
        transform.position = FromMode(lastModePos);

        float t = 1f - Mathf.Exp(-smoothK * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(targetEulerAngle), t);
    }


    //void Update()
    //{
    //    if (!hasTarget || isDeathAnimActive)
    //        return;

    //    //float age = Mathf.Min(Time.time - lastRecvTime, maxExtrapolate);

    //    //float age = Mathf.Clamp(Time.time - snapTime, 0f, maxExtrapolate);

    //    float age = Mathf.Clamp(Time.time - snapTime - renderDelay, -0.05f, maxExtrapolate);

    //    Vector3 predicted = targetPos + targetVel * age;
    //    //if (ballistic)
    //    //    predicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);

    //    if (isMovementBalilistics)
    //    {
    //        //Debug.Log("<color=cyan> CALLING </color>");
    //        predicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);

    //    }
    //    //else
    //    //{
    //    //    if (.animState == (byte)EnemyAnimState.ATTACK)
    //    //}

    //    //private bool isBallisticNow;

    //    //    // in RecieveData:
    //    //    isBallisticNow = ballistic || data.animState == (byte) EnemyAnimState.ATTACK;

    //    //// in Update and in RecieveData's newPredicted, replace `if (ballistic)` with:
    //    //if (isBallisticNow)

    //    // fade the correction out, the prediction keeps the motion
    //    errorOffset = Vector3.Lerp(errorOffset, Vector3.zero, 1f - Mathf.Exp(-errorDecayK * Time.deltaTime));
    //    transform.position = predicted + errorOffset;

    //    float t = 1f - Mathf.Exp(-smoothK * Time.deltaTime);
    //    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(targetEulerAngle), t);

    //    // in EnemyVisual.Update, temporary, final-hop enemies only
    //    //if (isMovementBalilistics && Camera.main != null)
    //    //    Debug.Log($"camDist={(transform.position - Camera.main.transform.position).magnitude:F2}");

    //}

    private float snapTime;

    //public void RecieveData(EnemyPacketData data, float snapTime)
    //{
    //    if (isDeathAnimActive)
    //        return;
    //    this.snapTime = snapTime;
    //    if (hasTarget)
    //    {
    //        // where we are now minus where the new packet says we should be (age 0)
    //        errorOffset = transform.position - data.position;

    //        // real teleport (respawn, big desync): don't smooth it
    //        if (errorOffset.sqrMagnitude > 25f)
    //            errorOffset = Vector3.zero;
    //    }

    //    targetVel = data.velocity;
    //    targetPos = data.position;
    //    lastRecvTime = Time.time;
    //    targetEulerAngle = data.eulerAngles;

    //    if (!hasTarget)
    //    {
    //        transform.position = targetPos;
    //        transform.rotation = Quaternion.Euler(targetEulerAngle);
    //        errorOffset = Vector3.zero;
    //        hasTarget = true;
    //    }

    //    if (ballistic)
    //        isMovementBalilistics = true;
    //    else if (data.animState == (byte)EnemyAnimState.ATTACK){
    //        isMovementBalilistics = true; 
    //    }

    //    HandleAnimation(data.animState);
    //}


    //public void RecieveData(EnemyPacketData data, float snapTime)
    //{
    //    if (isDeathAnimActive) return;

    //    isMovementBalilistics = ballistic || data.animState == (byte)EnemyAnimState.ATTACK;

    //    float age = Mathf.Clamp(Time.time - snapTime, 0f, maxExtrapolate);
    //    Vector3 newPredicted = data.position + data.velocity * age;
    //    if (isMovementBalilistics)
    //        newPredicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);

    //    //if (hasTarget)
    //    //{
    //    //    errorOffset = transform.position - newPredicted;
    //    //    if (errorOffset.sqrMagnitude > 25f) errorOffset = Vector3.zero;
    //    //}

    //    if (hasTarget)
    //    {
    //        float dtS = EnemyManager.Instance.TickRate;   // needs: public float TickRate => tickRate;
    //        Vector3 g = isMovementBalilistics ? Vector3.down * 9.8f : Vector3.zero;
    //        Vector3 expPos = targetPos + targetVel * dtS + 0.5f * g * dtS * dtS;
    //        Vector3 expVel = targetVel + g * dtS;
    //        float pe = (data.position - expPos).magnitude;
    //        float ve = (data.velocity - expVel).magnitude;
    //        if (pe > 0.03f || ve > 0.3f)
    //            Debug.Log($"{name} posErr={pe:F3} velErr={ve:F2} speed={data.velocity.magnitude:F1}");

    //        errorOffset = transform.position - newPredicted;
    //        if (errorOffset.sqrMagnitude > 25f) errorOffset = Vector3.zero;
    //    }



    //    this.snapTime = snapTime;
    //    targetVel = data.velocity;
    //    targetPos = data.position;
    //    targetEulerAngle = data.eulerAngles;

    //    if (!hasTarget)
    //    {
    //        transform.position = targetPos;
    //        transform.rotation = Quaternion.Euler(targetEulerAngle);
    //        errorOffset = Vector3.zero;
    //        hasTarget = true;
    //    }

    //    HandleAnimation(data.animState);
    //}


    public void RecieveData(EnemyPacketData data, float snapTime)
    {
        if (isDeathAnimActive) return;

        bool wantCarRel = (data.animState & EnemyPacketFlags.CarRelative) != 0;
        byte anim = (byte)(data.animState & EnemyPacketFlags.AnimMask);

        if (wantCarRel && car == null) 
            car = GameManager.Instance.carReference.transform;
        carRel = wantCarRel && car != null;

        isMovementBalilistics = ballistic || carRel || anim == (byte)EnemyAnimState.ATTACK;

        float delay = carRel ? 0f : renderDelay;
        float age = Mathf.Clamp(Time.time - snapTime - delay, -0.05f, maxExtrapolate);
        Vector3 newPredicted = data.position + data.velocity * age;
        if (isMovementBalilistics)
            newPredicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);

        if (hasTarget)
        {
            // converts the CURRENT drawn world position into the new space,
            // so the world -> car-relative switch has no pop
            errorOffset = ToMode(transform.position) - newPredicted;
            if (errorOffset.sqrMagnitude > 25f) errorOffset = Vector3.zero;
        }

        this.snapTime = snapTime;
        targetVel = data.velocity;
        targetPos = data.position;
        targetEulerAngle = data.eulerAngles;

        if (!hasTarget)
        {
            transform.position = FromMode(targetPos);
            transform.rotation = Quaternion.Euler(targetEulerAngle);
            errorOffset = Vector3.zero;
            hasTarget = true;
        }

        HandleAnimation(anim);   // masked, or the flag breaks the anim lookup

        if (anim == (byte)EnemyAnimState.ATTACK)
            Debug.Log($"{name} flag={(data.animState & EnemyPacketFlags.CarRelative) != 0} carRel={carRel} car={(car != null)}");
    }


    private void HandleAnimation(byte animId)
    {
        if ((animator == null) || (currentAnimIndex == animId))
            return;

        currentAnimIndex = animId;

        string animationName = AnimationIdToName(animId);

        animator.Play(animationName);
    }

    private string AnimationIdToName(byte animId)
    {
        EnemyAnimState state = (EnemyAnimState)animId;

        switch (state)
        {
            case EnemyAnimState.IDLE:
                return "IDLE";
            case EnemyAnimState.MOVE:
                return "MOVE";
            case EnemyAnimState.ATTACK:
                return "ATTACK";
            case EnemyAnimState.SPECIAL:
                return "SPECIAL";
            case EnemyAnimState.DEATH:
                return "DEATH";
        }

        return string.Empty;
    }

    private IEnumerator DeathCleanUpCoroutine()
    {
        //pause for animation to update 
        yield return null;

        float pauseTime = 0.2f;
        float tick = 0f;
        while (tick < 10f)
        {
            tick += Time.deltaTime;
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);

            if (info.normalizedTime >= 1.0f)
            {
                yield return new WaitForSeconds(pauseTime);
                OnDeathAnimComplete?.Invoke();
                yield break;
            }
            yield return null;
        }
        OnDeathAnimComplete?.Invoke();

    }

    public void TriggerAttackWarning()
    {
        attackWarningParticle.Play(); 
    }



    public void PlayDeathAnimation()
    {
        string animString = AnimationIdToName((byte)EnemyAnimState.DEATH);
        isDeathAnimActive = true;
        animator.Play(animString);
        StartCoroutine(DeathCleanUpCoroutine());

        //Debug.Log($"visual miss {(transform.position - aimWorldPos).magnitude:F2}");
    }


    public void OnSpawn()
    {
        hasTarget = false;
        currentAnimIndex = -1;
        isDeathAnimActive = false;
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        lastRecvTime = Time.time;
        animator.Rebind();

        targetVel = Vector3.zero;
        errorOffset = Vector3.zero;
        isMovementBalilistics = false;
        carRel = false; car = null;
    }

    public void OnDespawn()
    {
        StopAllCoroutines();
        OnDeathAnimComplete = null;
    }
}
















//using System;
//using System.Collections;
//using UnityEngine;


///// <summary>
///// 
///// So basically instead of spawning tons of network objects and kabooming the whole system,
///// I gonna spawn this class in instead and send it data to handle the enemy states
///// 
///// 
///// </summary>
///// 


////Considered having like a name based reference but ig i dont need it for now 
//public enum EnemyAnimState
//{
//    IDLE = 0,
//    MOVE = 1,
//    ATTACK = 2,
//    SPECIAL = 3,
//    DEATH = 4
//}



////22/12 Needa figure this bs out soon with regards to meshRenderer and animations and all that 
//public class EnemyVisual : MonoBehaviour, IPoolable
//{
//    [Header("References")]
//    [SerializeField] private MeshRenderer meshRenderer;
//    [SerializeField] private Animator animator;


//    [Header("Network Lerp")]
//    [SerializeField] private float maxExtrapolate = 0.12f;
//    [SerializeField] private float smoothK = 12f;


//    [Header("Debug")]
//    [SerializeField] private bool ballistic;

//    //[Header("Networking")]
//    //[SerializeField] private float teleportDistance;
//    //[SerializeField] private float lerpSpeed = 100f;

//    private Vector3 targetPos = Vector3.zero;
//    private Vector3 targetEulerAngle = Vector3.zero;

//    private bool hasTarget = false;
//    private int currentAnimIndex = -1;
//    private bool isDeathAnimActive = false;
//    private Vector3 targetVel;
//    private float lastRecvTime;
//    private bool isMovementBalilistics = false; 

//    public Action OnDeathAnimComplete;

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }


//    [SerializeField] private float errorDecayK = 10f;
//    private Vector3 errorOffset = Vector3.zero;


//    void Update()
//    {
//        if (!hasTarget || isDeathAnimActive)
//            return;

//        float age = Mathf.Min(Time.time - lastRecvTime, maxExtrapolate);
//        Vector3 predicted = targetPos + targetVel * age;
//        if (ballistic)
//            predicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);

//        // fade the correction out, the prediction keeps the motion
//        errorOffset = Vector3.Lerp(errorOffset, Vector3.zero, 1f - Mathf.Exp(-errorDecayK * Time.deltaTime));
//        transform.position = predicted + errorOffset;

//        float t = 1f - Mathf.Exp(-smoothK * Time.deltaTime);
//        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(targetEulerAngle), t);
//    }

//    public void RecieveData(EnemyPacketData data)
//    {
//        if (isDeathAnimActive)
//            return;

//        if (hasTarget)
//        {
//            // where we are now minus where the new packet says we should be (age 0)
//            errorOffset = transform.position - data.position;

//            // real teleport (respawn, big desync): don't smooth it
//            if (errorOffset.sqrMagnitude > 25f)
//                errorOffset = Vector3.zero;
//        }

//        targetVel = data.velocity;
//        targetPos = data.position;
//        lastRecvTime = Time.time;
//        targetEulerAngle = data.eulerAngles;

//        if (!hasTarget)
//        {
//            transform.position = targetPos;
//            errorOffset = Vector3.zero;
//            hasTarget = true;
//        }

//        HandleAnimation(data.animState);
//    }




//    //// Update is called once per frame
//    //void Update()
//    //{

//    //    if (!hasTarget)
//    //        return;

//    //    if (isDeathAnimActive)
//    //        return;

//    //    ////if ((transform.position - targetPos).sqrMagnitude > teleportDistance * teleportDistance)
//    //    ////{
//    //    ////    Debug.Log("TP COS OF LAG");
//    //    ////}


//    //    //transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * lerpSpeed);
//    //    //Quaternion target = Quaternion.Euler(targetEulerAngle);
//    //    //transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * lerpSpeed);
//    //    ////transform.rotation = target;
//    //    ////Debug.Log("transform: " + transform.eulerAngles);


//    //    //WITH PREDICT VEL INSIDE 
//    //    //float age = Mathf.Min(Time.time - lastRecvTime, maxExtrapolate);
//    //    //Vector3 predicted = targetPos + targetVel * age;

//    //    float age = Mathf.Min(Time.time - lastRecvTime, maxExtrapolate);
//    //    Vector3 predicted = targetPos + targetVel * age;

//    //    if (ballistic)
//    //        predicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);


//    //    //if (isMovementBalilistics)
//    //    //    predicted += new Vector3(0f, -9.8f, 0f) * (0.5f * age * age);


//    //    float t = 1f - Mathf.Exp(-smoothK * Time.deltaTime);

//    //    //transform.position = predicted;

//    //    transform.position = Vector3.Lerp(transform.position, predicted, t);
//    //    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(targetEulerAngle), t);

//    //    //WITHOUT PREDICT VEL 

//    //    //transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * lerpSpeed);
//    //    //Quaternion target = Quaternion.Euler(targetEulerAngle);
//    //    //transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * lerpSpeed);


//    //    //if ((transform.position - targetPos).sqrMagnitude > teleportDistance * teleportDistance)
//    //    //{
//    //    //    Debug.Log("TP COS OF LAG");
//    //    //}


//    //    //transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * lerpSpeed);
//    //    //Quaternion target = Quaternion.Euler(targetEulerAngle);
//    //    //transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * lerpSpeed);
//    //    //transform.rotation = target;
//    //    //Debug.Log("transform: " + transform.eulerAngles);
//    //}


//    private void HandleAnimation(byte animId)
//    {
//        if ((animator == null) || (currentAnimIndex == animId))
//            return;

//        currentAnimIndex = animId;

//        string animationName = AnimationIdToName(animId);

//        animator.Play(animationName);
//    }

//    private string AnimationIdToName(byte animId)
//    {
//        EnemyAnimState state = (EnemyAnimState)animId;

//        switch (state)
//        {
//            case EnemyAnimState.IDLE:
//                return "IDLE";
//            case EnemyAnimState.MOVE:
//                return "MOVE";
//            case EnemyAnimState.ATTACK:
//                return "ATTACK";
//            case EnemyAnimState.SPECIAL:
//                return "SPECIAL";
//            case EnemyAnimState.DEATH:
//                return "DEATH";
//        }

//        return string.Empty;
//    }




//    //public void RecieveData(EnemyPacketData data)
//    //{
//    //    if (isDeathAnimActive)
//    //        return;

//    //    float dtRecv = Time.time - lastRecvTime;
//    //    targetVel = data.velocity; 
//    //    //if (hasTarget && dtRecv > 0.001f)
//    //    //    targetVel = (data.position - targetPos) / dtRecv;

//    //    targetPos = data.position;
//    //    lastRecvTime = Time.time;
//    //    targetEulerAngle = data.eulerAngles;

//    //    if (!hasTarget)
//    //    {
//    //        transform.position = targetPos;
//    //        hasTarget = true;
//    //        }

//    //    HandleAnimation(data.animState);

//    //    //Debug.Log($"{name} dtRecv {dtRecv:F3}  estVel {targetVel}  speed {targetVel.magnitude:F1}");
//    //}



//    ////to set data like next target position
//    //public void RecieveData(EnemyPacketData data)
//    //{

//    //    if (isDeathAnimActive)
//    //        return;

//    //    targetPos = data.position;
//    //    targetEulerAngle = data.eulerAngles;

//    //    if (!hasTarget)
//    //    {
//    //        transform.position = targetPos;
//    //        hasTarget = true;
//    //    }


//    //    HandleAnimation(data.animState);
//    //}


//    private IEnumerator DeathCleanUpCoroutine()
//    {
//        //pause for animation to update 
//        yield return null;

//        float pauseTime = 2f;
//        float tick = 0f;
//        while (tick < 10f)
//        {
//            tick += Time.deltaTime;
//            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);

//            if (info.normalizedTime >= 1.0f)
//            {
//                yield return new WaitForSeconds(pauseTime);
//                OnDeathAnimComplete?.Invoke();
//                yield break;
//            }
//            yield return null;
//        }
//        OnDeathAnimComplete?.Invoke();

//    }



//    public void PlayDeathAnimation()
//    {
//        string animString = AnimationIdToName((byte)EnemyAnimState.DEATH);
//        isDeathAnimActive = true;
//        animator.Play(animString);
//        StartCoroutine(DeathCleanUpCoroutine());

//        //Debug.Log($"visual miss {(transform.position - aimWorldPos).magnitude:F2}");
//    }

//    public void OnSpawn()
//    {
//        hasTarget = false;
//        currentAnimIndex = -1;
//        isDeathAnimActive = false;
//        transform.position = Vector3.zero; 
//        transform.rotation = Quaternion.identity;
//        lastRecvTime = Time.time;
//        animator.Rebind();

//        targetVel = Vector3.zero;
//        errorOffset = Vector3.zero;
//    }

//    public void OnDespawn()
//    {
//        StopAllCoroutines();
//        OnDeathAnimComplete = null;
//    }
//}


















