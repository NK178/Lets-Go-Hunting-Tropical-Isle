using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{

    [SerializeField] private PlayerInput playerInput;
    public static Action<Vector2> onMove;
    public static Action onSpacebar;
    public static Action onInteract;
    public static Action onLeftMouseClick;
    public static Action onLeftMouseHold;

    public static Vector2 currentMousePosition; 
    public static Vector2 currentMouseDelta; 


    private InputAction moveAction;
    private InputAction spaceBarAction;
    private InputAction leftClickAction;
    private InputAction interactAction;

    void Awake()
    {
        moveAction = playerInput.actions["Move"];
        spaceBarAction = playerInput.actions["Jump"];
        interactAction = playerInput.actions["Interact"];
        leftClickAction = playerInput.actions["Attack"];

        if (moveAction != null)
            moveAction.Enable();
        if (spaceBarAction != null)
            spaceBarAction.Enable();
        if (interactAction != null)
            interactAction.Enable();
        if (leftClickAction != null)
            leftClickAction.Enable();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    void Update()
    {
        HandleWalkInput();

        HandleSpaceInput();

        HandleInteractInput();

        HandleLeftMouseInput();


        HandleMouse();
    }

    private void HandleMouse()
    {
        if (Mouse.current != null)
        {
            currentMousePosition = Mouse.current.position.ReadValue();      

            currentMouseDelta = Mouse.current.delta.ReadValue();    
        }
    }

    private void HandleWalkInput()
    {
        Vector2 inputDirection = moveAction.ReadValue<Vector2>();

        onMove?.Invoke(inputDirection);
    }

    private void HandleSpaceInput()
    {
        if (spaceBarAction.WasPressedThisFrame())
        {
            onSpacebar?.Invoke();
        }
    }

    private void HandleInteractInput()
    {
        if (interactAction.WasPressedThisFrame())
        {
            onInteract?.Invoke();
        }
    }


    private void HandleLeftMouseInput()
    {
        if (leftClickAction.WasPressedThisFrame())
        {
            onLeftMouseClick?.Invoke();
        }

        if (leftClickAction.IsPressed())
        {
            onLeftMouseHold?.Invoke();
        }
    }

}
