
using UnityEngine;

public class PlayerManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject playerHead; 
    [SerializeField] private CharacterController charController; 
    [SerializeField] private Rigidbody rb; 


    [Header("Player Movement Settings")]
    [SerializeField] private float movementSpeed; 
    [SerializeField] private float jumpForce; 
    [SerializeField] private float gravityForce;

    [Header("Player Control Settings")]
    [SerializeField] private Vector2 mouseSensitivity; 


    private Vector2 currentMoveInput = Vector2.zero;
    private Vector3 currentVerticalVelocity = Vector3.zero;

    //private Vector2 currentBodyRotation;
    private float currentYRotation;
    private float currentXRotation;

    private void OnEnable()
    {
        InputManager.onMove += OnMove;
        InputManager.onSpacebar += OnJump; 
    }

    private void OnDisable()
    {
        InputManager.onMove -= OnMove;
        InputManager.onSpacebar += OnJump;

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentYRotation = transform.rotation.eulerAngles.y;
        currentZRotation = playerHead.transform.rotation.eulerAngles.x;

        //currentBodyRotation = new Vector2(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y);
    }

    // Update is called once per frame
    void Update()
    {

        Quaternion bodyRotation = CalculateYawRotation();
        Quaternion headRotation = CalculatePitchRotation();


        transform.rotation = bodyRotation;
        playerHead.transform.localRotation = headRotation;

        //Quaternion finalRotation = CalculatePlayerRotation();
        //transform.rotation = finalRotation; 


        //Quaternion finalCombinedRotation = CalculateBodyRotation();
        //transform.rotation = finalCombinedRotation;
    }


    private void FixedUpdate()
    {

        if (!charController.isGrounded)
            currentVerticalVelocity.y -= gravityForce * Time.deltaTime;
        if (currentVerticalVelocity.y < -15)
            currentVerticalVelocity.y = -15;

        Vector3 horizontalVelocity = CalculateHorizontalVelocity();
        Vector3 finalVerticalVelocity = currentVerticalVelocity * Time.deltaTime;
        Vector3 finalVelocity = (horizontalVelocity + finalVerticalVelocity);


        charController.Move(finalVelocity);
    }


    private Vector3 CalculateHorizontalVelocity()
    {
        Vector3 output = Vector3.zero;
        Vector3 directionalVector = transform.right * currentMoveInput.x + transform.forward * currentMoveInput.y; 
        output = directionalVector * movementSpeed * Time.deltaTime; 

        return output; 
    }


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
        currentZRotation += mouseYDelta;
        Quaternion output = Quaternion.Euler(-currentZRotation, 0,0);   
        return output;
    }

    //private Quaternion CalculateBodyRotation()
    //{
    //    float mouseXDelta = InputManager.currentMouseDelta.x * mouseSensitivity.x;
    //    float mouseYDelta = InputManager.currentMouseDelta.y * mouseSensitivity.y;

    //    currentBodyRotation.x += mouseXDelta;
    //    currentBodyRotation.y += mouseYDelta;
    //    Quaternion output = Quaternion.Euler(transform.rotation.eulerAngles.x, currentBodyRotation.y, currentBodyRotation.x);
    //    return output;
    //}


    //private float CalculateHorizontalRotation()
    //{
    //    float mouseYDelta = InputManager.currentMouseDelta.x * mouseSensitivity.x;

    //    currentYRotation += mouseYDelta;

    //    return currentYRotation;
    //}

    //private float CalcualateVerticalRotation()
    //{
    //    float mouseXDelta = InputManager.currentMouseDelta.y * mouseSensitivity.y; 

    //    currentYRotation 

    //}

    //private Quaternion CalculateHorizontalRotation()
    //{
    //    float mouseYDelta = InputManager.currentMouseDelta.x * mouseSensitivity.x;

    //    currentYRotation += mouseYDelta;



    //    return currentYRotation;
    //    Quaternion output = Quaternion.Euler(transform.rotation.eulerAngles.x, currentYRotation, transform.rotation.eulerAngles.z);
    //    return output;
    //}

    //private Quaternion CalculatePlayerRotation()
    //{
    //    Vector3 rotationVector = new Vector3(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);

    //    float mouseY = InputManager.currentMousePosition.y * mouseSensitivity.y;
    //    float yRotation = (transform.rotation.eulerAngles.y + mouseY) * Time.deltaTime;
    //    rotationVector = new Vector3(transform.rotation.eulerAngles.x, yRotation, transform.rotation.eulerAngles.z);

    //    Quaternion output = Quaternion.Euler(rotationVector);
    //    return output; 
    //}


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

    
}
