using System.Collections.Generic;
using UnityEngine;


public enum IKLeg
{
    L1,
    L2,
    L3,
    L4,
    R1,
    R2,
    R3,
    R4
}

[System.Serializable]
public class IKContainer
{
    //public IKLeg leg;
    public IKSolver solver;
    [HideInInspector] public bool shouldMoveLimb = false;
    [HideInInspector] public Vector3 refPos;
    [HideInInspector] public Vector3 prevRefPos;
    [HideInInspector] public float moveTime = -1;
    [HideInInspector] public float hitpointHeight = 0;
    [HideInInspector] public Vector3 homeLocal;
    [HideInInspector] public Vector3 stepStart;
}

/// <summary>
/// 
/// Currently on testing
/// </summary>
public class IKManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bodySpite; 
    [SerializeField] private List<IKContainer> IKList;

    [Header("Body Setting")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float bodyDefaultHeightOffset = 2f;
    [SerializeField] private float legYOffsetFromBodyCenter = 0.5f;

    [Header("Leg Settings")]
    [SerializeField] private float legRaycastDist;
    [SerializeField] private float maxLimbThreshold = 3f;
    [SerializeField] private float limbMoveDuration = 0.25f;
    [SerializeField] private float minLimbThreshold = 0.01f;
    [SerializeField] private float maxLimbHeight = 1f;
    [SerializeField] private float maxBodyRotationThreshold = 15f;
    [SerializeField] private float rotateTime = 5f;
    [SerializeField] private float rippleDelay = 0.05f;

    private float currentRotation = 0f;

    private float avgHeightOfLegs = 0f;

    private float prevYaw;
    private float yawDelta;

    private Vector3 cachedVelocity = Vector3.zero;
    private Vector3 prevPos = Vector3.zero;

    private bool shouldRotateLegs = false;

    private int lastGroup = 1;

    private void OnEnable()
    {
        InputManager.onMove += OnMove;
    }

    private void OnDisable()
    {
        InputManager.onMove -= OnMove;
    }

    private void Start()
    {
        foreach (var leg in IKList)
        {
            Vector3 pivot = leg.solver.GetPivot().position;

            float side = Mathf.Sign(transform.InverseTransformPoint(pivot).x);
            Vector3 home = pivot + transform.right * side * legRaycastDist;
            leg.homeLocal = transform.InverseTransformPoint(home);
        }

        currentRotation = transform.rotation.eulerAngles.y;
        prevPos = transform.position;
        prevYaw = transform.eulerAngles.y;

    }

    private void FixedUpdate()
    {
        cachedVelocity = transform.position - prevPos;
        prevPos = transform.position;
        yawDelta = Mathf.DeltaAngle(prevYaw, transform.eulerAngles.y);
        prevYaw = transform.eulerAngles.y;

        StartStep();
        for (int i = 0; i < IKList.Count; i++)
        {
            UpdateLeg(i);
        }
    }


    // assumes list order L1-L4, R1-R4. Gives L1,R2,L3,R4 vs R1,L2,R3,L4
    private int Group(int i) {
        return (i % 4 + i / 4) % 2;
    }

    
    private void StartStep()
    {

        bool hasEveryLegLanded = true; 
        for (int i = 0; i < IKList.Count; i++)
        {
            if (IKList[i].shouldMoveLimb)
            {
                hasEveryLegLanded = false;
                break;
            }
        }

        if (!hasEveryLegLanded)
            return;

        int group = 1 - lastGroup;
        if (!ShouldGroupMove(group))
            group = lastGroup;

        if (ShouldGroupMove(group))
        {
            lastGroup = group;                   
            int n = 0;
            for (int i = 0; i < IKList.Count; i++)
                if (Group(i) == group)
                    StartStep(i, n++ * rippleDelay);  
        }

    }

    private bool ShouldGroupMove(int group)
    {
        for (int i = 0; i < IKList.Count; i++)
        {
            if (group != Group(i))
                continue;

            if (IsMaxStretch(i))    
                return true; 
        }

        return false; 
    }

    private void StartStep(int i, float delay)
    {
        IKList[i].shouldMoveLimb = true;
        IKList[i].stepStart = IKList[i].solver.Target;
        IKList[i].moveTime = Time.time + delay;
    }

    private bool IsMaxStretch(int index)
    {
        Vector3 offset = IKList[index].solver.Target - transform.TransformPoint(IKList[index].homeLocal);
        offset.y = 0;

        bool moving = cachedVelocity.sqrMagnitude > 0.000001f || Mathf.Abs(yawDelta) > 0.01f;
        return offset.magnitude > (moving ? 0.2f : 0.5f);
    }

    //private bool IsMaxStretch(int index)
    //{
    //    IKContainer IKCon = IKList[index];

    //    Vector3 home = transform.TransformPoint(IKCon.homeLocal);
    //    Vector3 offset = IKCon.solver.Target - home;
    //    offset.y = 0;

    //    if (offset.magnitude <= maxLimbThreshold)
    //        return false;
    //    else
    //        return true;


    //}

    //private void UpdateLeg(int i)
    //{
    //    IKContainer IKCon = IKList[i];

    //    Vector3 home = transform.TransformPoint(IKCon.homeLocal);

    //    float turnDir = Mathf.Abs(yawDelta) > 0.01f ? Mathf.Sign(yawDelta) : 0f;

    //    Vector3 turnedHome = transform.position + Quaternion.Euler(0, turnDir * maxBodyRotationThreshold, 0) * (home - transform.position);

    //    Vector3 lead = (turnedHome - home) + cachedVelocity.normalized * maxLimbThreshold * 0.8f;

    //    lead = Vector3.ClampMagnitude(lead, maxLimbThreshold * 0.8f);

    //    armPosGizmo = new Vector3(home.x, 0, home.z);

    //    if (!IKCon.shouldMoveLimb) return;

    //    Vector3 dest = home + lead;
    //    dest.y = IKCon.stepStart.y; // fallback if the ray misses
    //    if (Physics.Raycast(home + lead + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f, LayerMask.GetMask("Ground")))
    //        dest = hit.point;

    //    float t = Mathf.Clamp01((Time.time - IKCon.moveTime) / limbMoveDuration);
    //    float s = t * t * (3f - 2f * t); // ease in and out

    //    Vector3 pos = Vector3.Lerp(IKCon.stepStart, dest, s);
    //    pos.y += Mathf.Sin(s * Mathf.PI) * maxLimbHeight;
    //    IKCon.solver.Target = pos;

    //    if (t >= 1f) IKCon.shouldMoveLimb = false;

    //}



    private void UpdateLeg(int i)
    {
        IKContainer IKCon = IKList[i];
        Vector3 home = transform.TransformPoint(IKCon.homeLocal);
        armPosGizmo = new Vector3(home.x, 0, home.z);

        if (!IKCon.shouldMoveLimb) return;

        float t = Mathf.Clamp01((Time.time - IKCon.moveTime) / limbMoveDuration);
        float s = t * t * (3f - 2f * t);

        // time left in this step, plus half of the time the foot will stay planted
        float ahead = Mathf.Max(0f, IKCon.moveTime - Time.time)
                    + (1f - t) * limbMoveDuration
                    + (limbMoveDuration + 6f * rippleDelay) * 0.5f;

        Vector3 velocity = cachedVelocity / Time.fixedDeltaTime;
        float yawRate = yawDelta / Time.fixedDeltaTime;

        // where home will be by then, including turning
        Vector3 center = transform.position;
        Vector3 dest = center + velocity * ahead
                     + Quaternion.Euler(0, yawRate * ahead, 0) * (home - center);

        if (Physics.Raycast(dest + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f, LayerMask.GetMask("Ground")))
            dest = hit.point;
        else
            dest.y = IKCon.stepStart.y;

        Vector3 pos = Vector3.Lerp(IKCon.stepStart, dest, s);
        pos.y += Mathf.Sin(s * Mathf.PI) * maxLimbHeight;
        IKCon.solver.Target = pos;

        if (t >= 1f) IKCon.shouldMoveLimb = false;
    }






    private void OnMove(Vector2 position)
    {
        Vector3 forwardVelocity = transform.forward * (position.y * moveSpeed);


        currentRotation += position.x * rotationSpeed * Time.deltaTime;

        transform.position += forwardVelocity * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, currentRotation, 0);

    }


    private Vector3 armPosGizmo;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(armPosGizmo, 0.1f);

    }


}







//using System.Collections.Generic;
//using UnityEngine;


//public enum IKLeg
//{
//    L1,
//    L2,
//    L3,
//    L4,
//    R1,
//    R2,
//    R3,
//    R4
//}

//[System.Serializable]
//public class IKContainer
//{
//    //public IKLeg leg;
//    public IKSolver solver;
//    [HideInInspector] public bool shouldMoveLimb = false;
//    [HideInInspector] public Vector3 refPos;
//    [HideInInspector] public Vector3 prevRefPos;
//    [HideInInspector] public float moveTime = -1;
//    [HideInInspector] public float hitpointHeight = 0;
//    [HideInInspector] public Vector3 homeLocal;
//    [HideInInspector] public Vector3 stepStart; 
//}

///// <summary>
///// 
///// Currently on testing
///// </summary>
//public class IKManager : MonoBehaviour
//{
//    [Header("References")]
//    [SerializeField] private List<IKContainer> IKList;

//    [Header("Move Setting")]
//    [SerializeField] private float moveSpeed;
//    [SerializeField] private float rotationSpeed;

//    [Header("Leg Settings")]
//    [SerializeField] private float legRaycastDist;
//    [SerializeField] private float maxLimbThreshold = 3f;
//    [SerializeField] private float limbMoveDuration = 0.25f;
//    [SerializeField] private float minLimbThreshold = 0.01f;
//    [SerializeField] private float maxLimbHeight = 1f;
//    [SerializeField] private float maxBodyRotationThreshold = 15f;
//    [SerializeField] private float rotateTime = 5f;

//    private float currentRotation = 0f;
//    private float cachedRotation = 0f;

//    private float prevYaw;
//    private float yawDelta;

//    private Vector3 cachedVelocity = Vector3.zero;
//    private Vector3 prevPos = Vector3.zero;

//    private bool shouldRotateLegs = false;

//    private void OnEnable()
//    {
//        InputManager.onMove += OnMove;
//    }

//    private void OnDisable()
//    {
//        InputManager.onMove -= OnMove;
//    }

//    private void Start()
//    {
//        // if you already have a Start(), add this AFTER your legs are set up
//        foreach (var leg in IKList)
//        {
//            Vector3 pivot = leg.solver.GetPivot().position;
//            // +1 for right legs, -1 for left legs
//            float side = Mathf.Sign(transform.InverseTransformPoint(pivot).x);
//            Vector3 home = pivot + transform.right * side * legRaycastDist;
//            leg.homeLocal = transform.InverseTransformPoint(home);
//        }

//        currentRotation = transform.rotation.eulerAngles.y;
//        prevPos = transform.position;
//        prevYaw = transform.eulerAngles.y;

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }

//    private void FixedUpdate()
//    {

//        //IKContainer IKCon = IKList[0];
//        cachedVelocity = transform.position - prevPos;
//        prevPos = transform.position;
//        yawDelta = Mathf.DeltaAngle(prevYaw, transform.eulerAngles.y);
//        prevYaw = transform.eulerAngles.y;

//        for (int i = 0; i < IKList.Count; i++)
//        {
//            UpdateLeg(i);
//        }

//        //if (cachedVelocity.magnitude == 0)
//        //{

//        //    return;
//        //}


//        ////Vector3 armPos = transform.TransformPoint(IKCon.solver.GetPivot().position);

//        //Vector3 pivotPoint = IKCon.solver.GetPivot().position;
//        ////armPosGizmo = pivotPoint;
//        //var raycastOrigin = pivotPoint + transform.right * legRaycastDist;
//        //Physics.Raycast(raycastOrigin, Vector3.down, out RaycastHit hitInfo,
//        //maxDistance: 4, LayerMask.GetMask("Ground"));
//        //Debug.DrawLine(raycastOrigin, raycastOrigin + Vector3.down * 4,
//        //Color.blue);
//        //if (hitInfo.collider != null)
//        //    IKCon.refPos = hitInfo.point;

//        //if (!IKCon.shouldMoveLimb)
//        //{
//        //    IKCon.moveTime = -1f;

//        //    IKCon.hitpointHeight = 0;
//        //    IKCon.prevRefPos = IKCon.solver.Target;
//        //    IKCon.shouldMoveLimb = Vector3.Distance(IKCon.refPos, IKCon.solver.Target) > maxLimbThreshold;
//        //}
//        //if (IKCon.shouldMoveLimb)
//        //{
//        //    Debug.Log("SHLD MOVE:");
//        //    if (IKCon.moveTime == -1f)
//        //        IKCon.moveTime = Time.time;
//        //    var durationPassed = Time.time - IKCon.moveTime;
//        //    var t = durationPassed / limbMoveDuration;

//        //    var destinationRaycastOrigin = raycastOrigin + cachedVelocity.normalized * maxLimbThreshold;
//        //    Physics.Raycast(destinationRaycastOrigin, Vector3.down, out RaycastHit destHitInfo, 4, LayerMask.GetMask("Ground"));

//        //    if (destHitInfo.collider != null)
//        //    {
//        //        Vector3 horizontalPos = Vector3.Lerp(IKCon.prevRefPos, destHitInfo.point, t);

//        //        IKCon.hitpointHeight = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) * maxLimbHeight;

//        //        Vector3 offsetVector = Vector3.up * IKCon.hitpointHeight;
//        //        Vector3 finalOutput = horizontalPos + offsetVector;
//        //        IKCon.solver.Target = finalOutput;

//        //        if (Vector3.Distance(destHitInfo.point, IKCon.solver.Target) > minLimbThreshold)
//        //        {
//        //            IKCon.shouldMoveLimb = true;
//        //        }
//        //        else
//        //        {
//        //            IKCon.shouldMoveLimb = false;
//        //            IKCon.solver.Target = destHitInfo.point;
//        //        }
//        //    }

//        //    Debug.DrawLine(destinationRaycastOrigin, destinationRaycastOrigin + Vector3.down * 4, Color.green);

//        //}

//    }



//    private void UpdateLeg(int i)
//    {
//        IKContainer IKCon = IKList[i];

//        Vector3 home = transform.TransformPoint(IKCon.homeLocal);

//        float turnDir = Mathf.Abs(yawDelta) > 0.01f ? Mathf.Sign(yawDelta) : 0f;

//        Vector3 turnedHome = transform.position + Quaternion.Euler(0, turnDir * maxBodyRotationThreshold, 0) * (home - transform.position);

//        Vector3 lead = (turnedHome - home) + cachedVelocity.normalized * maxLimbThreshold * 0.8f;

//        lead = Vector3.ClampMagnitude(lead, maxLimbThreshold * 0.8f);

//        if (!Physics.Raycast(home + lead + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f, LayerMask.GetMask("Ground")))
//            return;

//        armPosGizmo = new Vector3(home.x, 0, home.z);

//        if (!IKCon.shouldMoveLimb)
//        {
//            Vector3 offset = IKCon.solver.Target - home;
//            offset.y = 0;


//            if (offset.magnitude <= maxLimbThreshold || OtherGroupMoving(i))
//                return;

//            IKCon.shouldMoveLimb = true;
//            IKCon.stepStart = IKCon.solver.Target;
//            IKCon.moveTime = Time.time;
//        }
//        else
//        {
//            float t = Mathf.Clamp01((Time.time - IKCon.moveTime) / limbMoveDuration);

//            Vector3 center = transform.position;
//            Vector3 pos = center + Vector3.Slerp(IKCon.stepStart - center, hit.point - center, t);

//            pos += Vector3.up * Mathf.Sin(t * Mathf.PI) * maxLimbHeight;

//            IKCon.solver.Target = pos;

//            if (t >= 1f)
//                IKCon.shouldMoveLimb = false;
//        }

//    }


//    private bool OtherGroupMoving(int i)
//    {
//        for (int j = 0; j < IKList.Count; j++)
//            if (j % 2 != i % 2 && IKList[j].shouldMoveLimb)
//                return true;
//        return false;
//    }


//    private void OnMove(Vector2 position)
//    {
//        Vector3 forwardVelocity = transform.forward * (position.y * moveSpeed);


//        currentRotation += position.x * rotationSpeed * Time.deltaTime;

//        transform.position += forwardVelocity * Time.deltaTime;
//        transform.rotation = Quaternion.Euler(0, currentRotation, 0);

//    }


//    private Vector3 armPosGizmo;

//    private void OnDrawGizmos()
//    {
//        Gizmos.color = Color.red;
//        Gizmos.DrawSphere(armPosGizmo, 0.1f);

//    }


//}
