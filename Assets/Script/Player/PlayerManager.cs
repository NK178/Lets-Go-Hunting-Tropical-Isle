
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerManager : NetworkBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject playerHead;
    [SerializeField] private CharacterController charController;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private PlayerHealth playerHp;


    [Header("Player Movement Settings")]
    [SerializeField] private float movementSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float gravityForce;

    [Header("Player Control Settings")]
    [SerializeField] private Vector2 mouseSensitivity;

    private Vector2 currentMoveInput = Vector2.zero;
    private Vector3 currentVerticalVelocity = Vector3.zero;

    private float currentYRotation;
    private float currentXRotation;


    private bool freezePlayerMovement;
    private bool freezePlayerRotation;

    private void OnEnable()
    {
        InputManager.onMove += OnMove;
        InputManager.onSpacebar += OnJump;
        CarManager.onCarModeChanged += OnCarModeChanged;

        UIEventBus.onToggleUpgradeUI += OnToggleUpgradeUI; 
    }

    private void OnDisable()
    {
        InputManager.onMove -= OnMove;
        InputManager.onSpacebar -= OnJump;
        CarManager.onCarModeChanged -= OnCarModeChanged;

        UIEventBus.onToggleUpgradeUI -= OnToggleUpgradeUI;


    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterPlayer(OwnerClientId, gameObject);

        if (!IsOwner)
            return;

        if (CameraController.Instance != null)
        {
            CinemachineCamera cam = playerHead.GetComponentInChildren<CinemachineCamera>();
            CameraController.Instance.RegisterPlayerFPCamera(cam);
        }
    }



    //public override void OnNetworkSpawn()
    //{
    //    base.OnNetworkSpawn();

    //    //if (!IsOwner)
    //    //    return; 

    //    if (CameraController.Instance != null) {
    //        CinemachineCamera cam = playerHead.GetComponentInChildren<CinemachineCamera>();

    //        if (cam == null)
    //            Debug.Log("CAM NULL");
    //        CameraController.Instance.RegisterPlayerFPCamera(cam);
    //    }

    //    if (GameManager.Instance != null)
    //    {
    //        GameManager.Instance.RegisterPlayer(OwnerClientId, gameObject);
    //    }
    //}

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UnregisterPlayer(OwnerClientId, gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentYRotation = transform.rotation.eulerAngles.y;
        currentXRotation = playerHead.transform.rotation.eulerAngles.x;


        //Need to disable the features of character controller (if not owner) (actually this just for testign since I not even using thi) 
        //Good releaning on networking tho 
        if (!IsOwner)
            charController.enabled = false;

    }

    // Update is called once per frame
    void Update()
    {
    
        if (!IsOwner)
            return;

        if (freezePlayerRotation)
            return;


        Quaternion bodyRotation = CalculateYawRotation();
        Quaternion headRotation = CalculatePitchRotation();

        transform.rotation = bodyRotation;
        playerHead.transform.localRotation = headRotation;

    }


    private void OnToggleUpgradeUI(bool isUIToggled)
    {
        freezePlayerRotation = isUIToggled; 
    }


    private void FixedUpdate()
    {

        //Debug.Log("ARE U CALLING");
        if (!IsOwner)
            return;
        //Debug.Log("ARE U OWNER?");

        //if (!charController.isGrounded)
        //    currentVerticalVelocity.y -= gravityForce * Time.fixedDeltaTime;
        //if (currentVerticalVelocity.y < -15)
        //    currentVerticalVelocity.y = -15;

        //Vector3 horizontalVelocity = CalculateHorizontalVelocity();
        //Vector3 finalVerticalVelocity = currentVerticalVelocity;
        ////Vector3 finalVelocity = (horizontalVelocity + finalVerticalVelocity);
        //Vector3 finalVelocity = (horizontalVelocity + finalVerticalVelocity) * Time.fixedDeltaTime;


        //if (freezePlayerMovement)
        //{
        //    finalVelocity = Vector3.zero;
        //}

        ////Debug.Log("VELOCITY: "  + finalVelocity);
        //if (!freezePlayerMovement)
        //    charController.Move(finalVelocity);

    }
    private Vector3 CalculateHorizontalVelocity()
    {
        Vector3 output = Vector3.zero;
        Vector3 directionalVector = transform.right * currentMoveInput.x + transform.forward * currentMoveInput.y;
        output = directionalVector * movementSpeed;

        return output;
    }

    //private Vector3 CalculateHorizontalVelocity()
    //{
    //    Vector3 output = Vector3.zero;
    //    Vector3 directionalVector = transform.right * currentMoveInput.x + transform.forward * currentMoveInput.y;
    //    output = directionalVector * movementSpeed * Time.deltaTime;

    //    return output;
    //}


    private Quaternion CalculateYawRotation()
    {
        float mouseXDelta = InputManager.currentMouseDelta.x * mouseSensitivity.x;
        currentYRotation += mouseXDelta;
        Quaternion output = Quaternion.Euler(transform.rotation.eulerAngles.x, currentYRotation, transform.rotation.eulerAngles.z);
        return output;
    }

    private Quaternion CalculatePitchRotation()
    {
        float mouseYDelta = InputManager.currentMouseDelta.y * mouseSensitivity.y;
        currentXRotation += mouseYDelta;
        Quaternion output = Quaternion.Euler(-currentXRotation, 0, 0);
        return output;
    }

    private void OnMove(Vector2 moveInput)
    {
        currentMoveInput = moveInput;
    }

    private void OnJump()
    {
        if (!charController.isGrounded)
            return;

        currentVerticalVelocity = Vector3.zero;
        Vector3 jumpVelocity = Vector3.up * jumpForce;
        currentVerticalVelocity += jumpVelocity;
    }

    private void OnCarModeChanged(CARMODE carmode)
    {
        if (carmode == CARMODE.AUTO_DRIVE)
        {
            //need to toggle off to move position 
            //charController.enabled = false;
            //freezePlayerMovement = true;
            freezePlayerRotation = true;
        }
        else if (carmode == CARMODE.PLAYER_DRIVE)
        {

            //charController.enabled = false;
            //freezePlayerMovement = true;
            freezePlayerRotation = false;

        }

    }


    //I gotta create this method as now i need to manage head rotation as well, for now this head rotation will be reset to default 
    public void RotateEntireBody(Vector3 eulerAngles)
    {
        playerHead.transform.localRotation = Quaternion.identity;
        transform.rotation = Quaternion.Euler(eulerAngles);
    }

    public void DEBUG_TEST()
    {
        Debug.Log("PLAYER RESPONDED");
    }

}






//using UnityEngine;

//public class PlayerManager : MonoBehaviour
//{

//    [Header("References")]
//    [SerializeField] private GameObject playerHead; 
//    [SerializeField] private CharacterController charController; 
//    [SerializeField] private Rigidbody rb; 


//    [Header("Player Movement Settings")]
//    [SerializeField] private float movementSpeed; 
//    [SerializeField] private float jumpForce; 
//    [SerializeField] private float gravityForce;

//    [Header("Player Control Settings")]
//    [SerializeField] private Vector2 mouseSensitivity;


//    [Header("Debug")]
//    [SerializeField] private bool debugFreezePlayerMovement;



//    private Vector2 currentMoveInput = Vector2.zero;
//    private Vector3 currentVerticalVelocity = Vector3.zero;

//    private float currentYRotation;
//    private float currentXRotation;


//    private bool freezePlayerMovement;
//    private bool freezePlayerRotation; 

//    private void OnEnable()
//    {
//        InputManager.onMove += OnMove;
//        InputManager.onSpacebar += OnJump;
//        CarManager.onCarModeChanged += OnCarModeChanged; 
//    }

//    private void OnDisable()
//    {
//        InputManager.onMove -= OnMove;
//        InputManager.onSpacebar -= OnJump;
//        CarManager.onCarModeChanged -= OnCarModeChanged;

//    }


//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        currentYRotation = transform.rotation.eulerAngles.y;
//        currentXRotation = playerHead.transform.rotation.eulerAngles.x;


//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (freezePlayerRotation)
//            return;

//        Quaternion bodyRotation = CalculateYawRotation();
//        Quaternion headRotation = CalculatePitchRotation();

//        transform.rotation = bodyRotation;
//        playerHead.transform.localRotation = headRotation;

//    }


//    private void FixedUpdate()
//    {

//        if (!charController.isGrounded)
//            currentVerticalVelocity.y -= gravityForce * Time.deltaTime;
//        if (currentVerticalVelocity.y < -15)
//            currentVerticalVelocity.y = -15;

//        Vector3 horizontalVelocity = CalculateHorizontalVelocity();
//        Vector3 finalVerticalVelocity = currentVerticalVelocity * Time.deltaTime;
//        Vector3 finalVelocity = (horizontalVelocity + finalVerticalVelocity);


//        if (debugFreezePlayerMovement || freezePlayerMovement)
//        {
//            finalVelocity = Vector3.zero;
//        }


//        if (!freezePlayerMovement)
//            charController.Move(finalVelocity);

//    }


//    private Vector3 CalculateHorizontalVelocity()
//    {
//        Vector3 output = Vector3.zero;
//        Vector3 directionalVector = transform.right * currentMoveInput.x + transform.forward * currentMoveInput.y; 
//        output = directionalVector * movementSpeed * Time.deltaTime; 

//        return output; 
//    }


//    private Quaternion CalculateYawRotation()
//    {
//        float mouseXDelta = InputManager.currentMouseDelta.x * mouseSensitivity.x;
//        currentYRotation += mouseXDelta;
//        Quaternion output = Quaternion.Euler(transform.rotation.eulerAngles.x, currentYRotation, transform.rotation.eulerAngles.z);
//        return output;
//    }

//    private Quaternion CalculatePitchRotation()
//    {
//        float mouseYDelta = InputManager.currentMouseDelta.y * mouseSensitivity.y;
//        currentXRotation += mouseYDelta;
//        Quaternion output = Quaternion.Euler(-currentXRotation, 0,0);   
//        return output;
//    }

//    private void OnMove(Vector2 moveInput)
//    {
//        currentMoveInput = moveInput;
//    }

//    private void OnJump()
//    {
//        if (!charController.isGrounded)
//            return;

//        currentVerticalVelocity = Vector3.zero;
//        Vector3 jumpVelocity = Vector3.up * jumpForce;
//        currentVerticalVelocity += jumpVelocity;
//    }

//    private void OnCarModeChanged(CARMODE carmode)
//    {
//        if (carmode == CARMODE.AUTO_DRIVE)
//        {
//            //need to toggle off to move position 
//            charController.enabled = false; 
//            freezePlayerMovement = true;
//            freezePlayerRotation = true; 
//        }
//        else if (carmode == CARMODE.PLAYER_DRIVE)
//        {

//            charController.enabled = false;
//            freezePlayerMovement = true;

//        }

//    }


//    //I gotta create this method as now i need to manage head rotation as well, for now this head rotation will be reset to default 
//    public void RotateEntireBody(Vector3 eulerAngles)
//    {
//        playerHead.transform.localRotation = Quaternion.identity;
//        transform.rotation = Quaternion.Euler(eulerAngles); 
//    }

//    public void DEBUG_TEST()
//    {
//        Debug.Log("PLAYER RESPONDED");
//    }

//}
