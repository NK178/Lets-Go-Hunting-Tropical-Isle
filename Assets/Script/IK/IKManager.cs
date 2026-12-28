using System.Collections.Generic;
using TMPro.EditorUtilities;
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
    [SerializeField] private List<IKContainer> IKList;

    [Header("Move Setting")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotationSpeed;

    [Header("Leg Settings")]
    [SerializeField] private float legRaycastDist;
    [SerializeField] private float maxLimbThreshold = 3f;
    [SerializeField] private float limbMoveDuration = 0.25f;
    [SerializeField] private float minLimbThreshold = 0.01f;
    [SerializeField] private float maxLimbHeight = 1f;
    [SerializeField] private float maxBodyRotationThreshold = 15f;
    [SerializeField] private float rotateTime = 5f;



    private float currentRotation = 0f;
    private float cachedRotation = 0f;

    private Vector3 cachedVelocity = Vector3.zero;
    private Vector3 prevPos = Vector3.zero;

    private bool shouldRotateLegs = false;

    private void OnEnable()
    {
        InputManager.onMove += OnMove;
    }

    private void OnDisable()
    {
        InputManager.onMove -= OnMove;
    }


    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    currentRotation = transform.rotation.eulerAngles.y;
    //    prevPos = transform.position;
    //}

    
    private void Start()
    {
        // if you already have a Start(), add this AFTER your legs are set up
        foreach (var leg in IKList)
        {
            Vector3 pivot = leg.solver.GetPivot().position;
            // +1 for right legs, -1 for left legs
            float side = Mathf.Sign(transform.InverseTransformPoint(pivot).x);
            Vector3 home = pivot + transform.right * side * legRaycastDist;
            leg.homeLocal = transform.InverseTransformPoint(home);
        }
        
        currentRotation = transform.rotation.eulerAngles.y;
        prevPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {

        //IKContainer IKCon = IKList[0];
        cachedVelocity = transform.position - prevPos;
        prevPos = transform.position;

        for (int i = 0; i < IKList.Count; i++)
        {
            UpdateLeg(i);
        }

        //if (cachedVelocity.magnitude == 0)
        //{

        //    return;
        //}


        ////Vector3 armPos = transform.TransformPoint(IKCon.solver.GetPivot().position);

        //Vector3 pivotPoint = IKCon.solver.GetPivot().position;
        ////armPosGizmo = pivotPoint;
        //var raycastOrigin = pivotPoint + transform.right * legRaycastDist;
        //Physics.Raycast(raycastOrigin, Vector3.down, out RaycastHit hitInfo,
        //maxDistance: 4, LayerMask.GetMask("Ground"));
        //Debug.DrawLine(raycastOrigin, raycastOrigin + Vector3.down * 4,
        //Color.blue);
        //if (hitInfo.collider != null)
        //    IKCon.refPos = hitInfo.point;

        //if (!IKCon.shouldMoveLimb)
        //{
        //    IKCon.moveTime = -1f;

        //    IKCon.hitpointHeight = 0;
        //    IKCon.prevRefPos = IKCon.solver.Target;
        //    IKCon.shouldMoveLimb = Vector3.Distance(IKCon.refPos, IKCon.solver.Target) > maxLimbThreshold;
        //}
        //if (IKCon.shouldMoveLimb)
        //{
        //    Debug.Log("SHLD MOVE:");
        //    if (IKCon.moveTime == -1f)
        //        IKCon.moveTime = Time.time;
        //    var durationPassed = Time.time - IKCon.moveTime;
        //    var t = durationPassed / limbMoveDuration;

        //    var destinationRaycastOrigin = raycastOrigin + cachedVelocity.normalized * maxLimbThreshold;
        //    Physics.Raycast(destinationRaycastOrigin, Vector3.down, out RaycastHit destHitInfo, 4, LayerMask.GetMask("Ground"));

        //    if (destHitInfo.collider != null)
        //    {
        //        Vector3 horizontalPos = Vector3.Lerp(IKCon.prevRefPos, destHitInfo.point, t);

        //        IKCon.hitpointHeight = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) * maxLimbHeight;

        //        Vector3 offsetVector = Vector3.up * IKCon.hitpointHeight;
        //        Vector3 finalOutput = horizontalPos + offsetVector;
        //        IKCon.solver.Target = finalOutput;

        //        if (Vector3.Distance(destHitInfo.point, IKCon.solver.Target) > minLimbThreshold)
        //        {
        //            IKCon.shouldMoveLimb = true;
        //        }
        //        else
        //        {
        //            IKCon.shouldMoveLimb = false;
        //            IKCon.solver.Target = destHitInfo.point;
        //        }
        //    }

        //    Debug.DrawLine(destinationRaycastOrigin, destinationRaycastOrigin + Vector3.down * 4, Color.green);

        //}

    }


    private void UpdateLeg(int i)
    {
        IKContainer IKCon = IKList[i];

        //The future pos of the leg
        Vector3 home = transform.TransformPoint(IKCon.homeLocal);

        Vector3 lead = cachedVelocity.normalized * maxLimbThreshold * 0.8f;
        
        if (!Physics.Raycast(home + lead + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f, LayerMask.GetMask("Ground")))
            return;


        armPosGizmo = new Vector3(home.x, 0, home.z);


        if (!IKCon.shouldMoveLimb)
        {
            Vector3 offset = IKCon.solver.Target - home;
            offset.y = 0;


            if (offset.magnitude <= maxLimbThreshold || OtherGroupMoving(i))
                return;

            IKCon.shouldMoveLimb = true;
            IKCon.stepStart = IKCon.solver.Target;
            IKCon.moveTime = Time.time;

            //if (offset.sqrMagnitude > maxLimbThreshold * maxLimbThreshold)
            //{
            //    IKCon.shouldMoveLimb = true;
            //    IKCon.stepStart = IKCon.solver.Target;
            //    IKCon.moveTime = Time.time;
            //}
        }
        else
        {
            float t = Mathf.Clamp01((Time.time - IKCon.moveTime) / limbMoveDuration);

            Vector3 center = transform.position;
            Vector3 pos = center + Vector3.Slerp(IKCon.stepStart - center, hit.point - center, t);

            // Lift: up and then down
            pos += Vector3.up * Mathf.Sin(t * Mathf.PI) * maxLimbHeight;

            IKCon.solver.Target = pos;

            if (t >= 1f)
                IKCon.shouldMoveLimb = false;
        }

    }

    private bool OtherGroupMoving(int i)
    {
        for (int j = 0; j < IKList.Count; j++)
            if (j % 2 != i % 2 && IKList[j].shouldMoveLimb)
                return true;
        return false;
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
//using Unity.VisualScripting;
//using UnityEngine;




//public enum IKLeg
//{
//    LEFT1,
//    LEFT2,
//    LEFT3,
//    LEFT4,
//    RIGHT1,
//    RIGHT2,
//    RIGHT3,
//    RIGHT4 
//}

//[System.Serializable]
//public class IKContainer
//{
//    public IKLeg leg;
//    public IKSolver solver;
//    public bool shouldMoveLimb = false;
//    public Vector3 refPos;
//    public Vector3 prevRefPos;
//    public float moveTime = -1;
//    public float hitpointHeight = 0;

//    public Vector3 targetRotatedPoint = Vector3.zero;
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


//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        currentRotation = transform.rotation.eulerAngles.y;
//        prevPos = transform.position; 
//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }

//    private void FixedUpdate()
//    {

//        IKContainer IKCon = IKList[0];


//        if (shouldRotateLegs)
//        {
//            //Debug.Log("ROLATED ");

//            //Vector3 pivot = IKCon.solver.GetPivot().position;
//            //Vector3 point = IKCon.solver.Target;
//            //Vector3 direction = point - pivot;
//            //float angleDelta = Mathf.DeltaAngle(cachedRotation, transform.rotation.eulerAngles.y);
//            //Quaternion rot = Quaternion.Euler(0f, angleDelta, 0f);
//            //Vector3 rotatedPoint = pivot + (rot * (point - pivot));

//            Vector3 newPos = Vector3.Lerp(IKCon.solver.Target, IKCon.targetRotatedPoint, Time.deltaTime * rotateTime);
//            IKCon.solver.Target = newPos;
//            armPosGizmo = newPos;
//            Debug.Log("NewPos: " + newPos + "TARGET: " + IKCon.solver.Target);

//            if (Vector3.Distance(IKCon.solver.Target, IKCon.targetRotatedPoint) <= minLimbThreshold)
//            {
//                shouldRotateLegs = false;
//                cachedRotation = 0f;
//            }

//        }

//        cachedVelocity = transform.position - prevPos;
//        prevPos = transform.position;

//        if (cachedVelocity.magnitude == 0)
//        {

//            return;
//        }


//        //Vector3 armPos = transform.TransformPoint(IKCon.solver.GetPivot().position);

//        Vector3 pivotPoint = IKCon.solver.GetPivot().position;
//        //armPosGizmo = pivotPoint;
//        var raycastOrigin = pivotPoint + transform.right * legRaycastDist;
//        Physics.Raycast(raycastOrigin, Vector3.down, out RaycastHit hitInfo,
//        maxDistance: 4, LayerMask.GetMask("Ground"));
//        Debug.DrawLine(raycastOrigin, raycastOrigin + Vector3.down * 4,
//        Color.blue);
//        if (hitInfo.collider != null)
//            IKCon.refPos = hitInfo.point;

//        if (!IKCon.shouldMoveLimb)
//        {
//            IKCon.moveTime = -1f;

//            IKCon.hitpointHeight = 0;
//            IKCon.prevRefPos = IKCon.solver.Target;
//            IKCon.shouldMoveLimb = Vector3.Distance(IKCon.refPos, IKCon.solver.Target) > maxLimbThreshold;
//        }
//        if (IKCon.shouldMoveLimb)
//        {
//            Debug.Log("SHLD MOVE:");
//            if (IKCon.moveTime == -1f)
//                IKCon.moveTime = Time.time;
//            var durationPassed = Time.time - IKCon.moveTime;
//            var t = durationPassed / limbMoveDuration;

//            var destinationRaycastOrigin = raycastOrigin + cachedVelocity.normalized * maxLimbThreshold;
//            Physics.Raycast(destinationRaycastOrigin, Vector3.down, out RaycastHit destHitInfo, 4, LayerMask.GetMask("Ground"));

//            if (destHitInfo.collider != null)
//            {
//                Vector3 horizontalPos = Vector3.Lerp(IKCon.prevRefPos, destHitInfo.point, t);

//                IKCon.hitpointHeight = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) * maxLimbHeight;

//                Vector3 offsetVector = Vector3.up * IKCon.hitpointHeight;
//                Vector3 finalOutput = horizontalPos + offsetVector;
//                IKCon.solver.Target = finalOutput;

//                if (Vector3.Distance(destHitInfo.point, IKCon.solver.Target) > minLimbThreshold)
//                {
//                    IKCon.shouldMoveLimb = true;
//                }
//                else
//                {
//                    IKCon.shouldMoveLimb = false;
//                    IKCon.solver.Target = destHitInfo.point;
//                }
//            }

//            Debug.DrawLine(destinationRaycastOrigin, destinationRaycastOrigin + Vector3.down * 4, Color.green);

//        }

//    }






//    //private void FixedUpdate()
//    //{

//    //    cachedVelocity = transform.position - prevPos;
//    //    prevPos = transform.position;

//    //    if (cachedVelocity.magnitude == 0)
//    //        return; 

//    //    IKContainer IKCon = IKList[0];

//    //    //Vector3 armPos = transform.TransformPoint(IKCon.solver.GetPivot().position);

//    //    Vector3 pivotPoint = IKCon.solver.GetPivot().position;
//    //    armPosGizmo = pivotPoint;
//    //    var raycastOrigin = pivotPoint + transform.right * legRaycastDist;
//    //    Physics.Raycast(raycastOrigin, Vector3.down, out RaycastHit hitInfo,
//    //    maxDistance: 4, LayerMask.GetMask("Ground"));
//    //    Debug.DrawLine(raycastOrigin, raycastOrigin + Vector3.down * 4,
//    //    Color.blue);
//    //    if (hitInfo.collider != null)
//    //        IKCon.refPos = hitInfo.point; 

//    //    if (!IKCon.shouldMoveLimb)
//    //    {
//    //        IKCon.moveTime = -1f;

//    //        IKCon.hitpointHeight = 0;
//    //        IKCon.prevRefPos = IKCon.solver.Target;
//    //        IKCon.shouldMoveLimb = Vector3.Distance(IKCon.refPos, IKCon.solver.Target) > maxLimbThreshold;
//    //    }
//    //    if (IKCon.shouldMoveLimb)
//    //    {
//    //        Debug.Log("SHLD MOVE:");
//    //        if (IKCon.moveTime == -1f)
//    //            IKCon.moveTime = Time.time; 
//    //        var durationPassed = Time.time - IKCon.moveTime;
//    //        var t = durationPassed / limbMoveDuration;

//    //        var destinationRaycastOrigin = raycastOrigin + cachedVelocity.normalized * maxLimbThreshold;
//    //        Physics.Raycast(destinationRaycastOrigin, Vector3.down, out RaycastHit destHitInfo, 4, LayerMask.GetMask("Ground"));

//    //        if (destHitInfo.collider != null)
//    //        {

//    //            //Vector3 horizontalPos = Vector3.Lerp(IKCon.prevRefPos, destHitInfo.point, t);
//    //            //Vector3 targetVerticalPos = destHitInfo.transform.up * maxLimbHeight;
//    //            //Vector3 verticalOffset = Vector3.Lerp(IKCon.prevRefPos, targetVerticalPos, t);

//    //            //IKCon.solver.Target = horizontalPos + verticalOffset
//    //            //IKCon.hitpointHeight

//    //            Vector3 horizontalPos = Vector3.Lerp(IKCon.prevRefPos, destHitInfo.point, t);

//    //            //Need to hit half height
//    //            //float targetHeight = maxLimbHeight 
//    //            //IKCon.hitpointHeight = Mathf.Lerp(0, maxLimbHeight / 2f, t);
//    //            //float frequency = 1f; 


//    //            //float sinValue = Mathf.Sin(t) + 1f;
//    //            //IKCon.hitpointHeight = sinValue * maxLimbHeight; 

//    //            //float targetHeight = maxLimbHeight;
//    //            //if ( t )

//    //            //float setHeight = Mathf.Lerp(IKCon.hitpointHeight, )



//    //            //float offsetHeight = (Vector3.Cross(destHitInfo.point.normalized, Vector3.up) * IKCon.hitpointHeight).y;

//    //            IKCon.hitpointHeight = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) * maxLimbHeight;


//    //            Vector3 offsetVector = Vector3.up * IKCon.hitpointHeight;
//    //            Vector3 finalOutput = horizontalPos + offsetVector;
//    //            IKCon.solver.Target = finalOutput;
//    //            //IKCon.solver.Target = horizontalPos;

//    //            if (Vector3.Distance(destHitInfo.point, IKCon.solver.Target) > minLimbThreshold)
//    //            {
//    //                IKCon.shouldMoveLimb = true;

//    //            }
//    //            else
//    //            {
//    //                IKCon.shouldMoveLimb = false;
//    //                //IKCon.solver.Target = destHitInfo.point;
//    //            }
//    //        }
//    //        Debug.Log($"CALC: {IKCon.hitpointHeight} T: {t}");
//    //        //IKCon.solver.Target = Vector3.Lerp(IKCon.prevRefPos, IKCon.refPos, t);
//    //        //IKCon.shouldMoveLimb = Vector3.Distance(IKCon.refPos, IKCon.solver.Target) > minLimbThreshold;

//    //        Debug.DrawLine(destinationRaycastOrigin, destinationRaycastOrigin + Vector3.down * 4, Color.green);

//    //    }

//    //}


//    private void OnMove(Vector2 position)
//    {
//        Vector3 forwardVelocity = transform.forward * (position.y * moveSpeed);


//        currentRotation += position.x * rotationSpeed * Time.deltaTime; 

//        transform.position += forwardVelocity * Time.deltaTime;
//        transform.rotation = Quaternion.Euler(0, currentRotation, 0);


//        if (cachedRotation == 0)
//        {
//            cachedRotation = transform.rotation.eulerAngles.y;
//        }
//        float currentY = transform.rotation.eulerAngles.y;
//        float angleDelta = Mathf.DeltaAngle(cachedRotation, currentY);


//        if (Mathf.Abs(angleDelta) > maxBodyRotationThreshold && !shouldRotateLegs)
//        {
//            Debug.Log("DELTA: " + angleDelta);
//            shouldRotateLegs = true;

//            //Loop this thorugh all limbs 
//            IKContainer IKCon = IKList[0];

//            //Vector3 pivot = IKCon.solver.GetPivot().position;
//            Vector3 pivot = transform.position;
//            Vector3 point = IKCon.solver.Target;
//            Vector3 direction = point - pivot;
//            //float angleDelta = Mathf.DeltaAngle(cachedRotation, transform.rotation.eulerAngles.y);
//            Quaternion rot = Quaternion.Euler(0f, Mathf.Sign(angleDelta) * 30f, 0f);
//            IKCon.targetRotatedPoint = pivot + (rot * (direction));
//        }



//        //if (position.x != 0 && cachedRotation == 0)
//        //{
//        //    cachedRotation = transform.rotation.eulerAngles.y; 
//        //}
//        //else if (position.x == 0 && !shouldRotateLegs)
//        //{
//        //    float currentY = transform.rotation.eulerAngles.y;
//        //    float angleDelta = Mathf.DeltaAngle(cachedRotation, currentY);

//        //    Debug.Log("DELTA: " + angleDelta);
//        //    if (Mathf.Abs(angleDelta) > maxBodyRotationThreshold)
//        //    {
//        //        shouldRotateLegs = true;

//        //        //Loop this thorugh all limbs 
//        //        IKContainer IKCon = IKList[0];

//        //        Vector3 pivot = IKCon.solver.GetPivot().position;
//        //        Vector3 point = IKCon.solver.Target;
//        //        Vector3 direction = point - pivot;
//        //        //float angleDelta = Mathf.DeltaAngle(cachedRotation, transform.rotation.eulerAngles.y);
//        //        Quaternion rot = Quaternion.Euler(0f, angleDelta, 0f);
//        //        IKCon.targetRotatedPoint = pivot + (rot * (direction));

//        //    }

//        //    //cachedRotation = 0;
//        //}

//    }


//    private Vector3 armPosGizmo; 

//    private void OnDrawGizmos()
//    {
//        Gizmos.color = Color.red;
//        Gizmos.DrawSphere(armPosGizmo, 0.1f);

//    }


//}
