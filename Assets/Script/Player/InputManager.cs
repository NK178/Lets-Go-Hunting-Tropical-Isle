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
    public static Action onReload;

    public static Vector2 currentMousePosition;
    public static Vector2 currentMouseDelta;


    private InputAction moveAction;
    private InputAction spaceBarAction;
    private InputAction leftClickAction;
    private InputAction interactAction;
    private InputAction reloadAction;

    private bool DEBUG_UnlockMouse = true;

    void Awake()
    {
        moveAction = playerInput.actions["Move"];
        spaceBarAction = playerInput.actions["Jump"];
        interactAction = playerInput.actions["Interact"];
        leftClickAction = playerInput.actions["Attack"];
        reloadAction = playerInput.actions["Reload"];

        if (moveAction != null)
            moveAction.Enable();
        if (spaceBarAction != null)
            spaceBarAction.Enable();
        if (interactAction != null)
            interactAction.Enable();
        if (leftClickAction != null)
            leftClickAction.Enable();
        if (reloadAction != null)
            reloadAction.Enable();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!DEBUG_UnlockMouse)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }

    void Update()
    {
        //Debug.Log($"InputManager Update, IsOwner: {IsOwner}");
        //if (!IsOwner)
        //    return;
        
        HandleWalkInput();

        HandleSpaceInput();

        HandleInteractInput();

        HandleLeftMouseInput();

        HandleReloadInput();

        HandleMouse();
    }

    private void HandleReloadInput()
    {
        if (reloadAction.WasPressedThisFrame())
        {
            onReload?.Invoke();
        }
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




//using System;
//using Unity.Cinemachine;
//using UnityEngine;
//using UnityEngine.InputSystem;

//public class InputManager : MonoBehaviour
//{

//    [SerializeField] private PlayerInput playerInput;
//    public static Action<Vector2> onMove;
//    public static Action onSpacebar;
//    public static Action onInteract;
//    public static Action onLeftMouseClick;
//    public static Action onLeftMouseHold;
//    public static Action onReload;

//    public static Vector2 currentMousePosition; 
//    public static Vector2 currentMouseDelta; 


//    private InputAction moveAction;
//    private InputAction spaceBarAction;
//    private InputAction leftClickAction;
//    private InputAction interactAction;
//    private InputAction reloadAction;

//    void Awake()
//    {
//        moveAction = playerInput.actions["Move"];
//        spaceBarAction = playerInput.actions["Jump"];
//        interactAction = playerInput.actions["Interact"];
//        leftClickAction = playerInput.actions["Attack"];
//        reloadAction = playerInput.actions["Reload"];

//        if (moveAction != null)
//            moveAction.Enable();
//        if (spaceBarAction != null)
//            spaceBarAction.Enable();
//        if (interactAction != null)
//            interactAction.Enable();
//        if (leftClickAction != null)
//            leftClickAction.Enable();
//        if (reloadAction != null)
//            reloadAction.Enable();

//    }

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        Cursor.lockState = CursorLockMode.Locked;
//        Cursor.visible = false;

//    }

//    void Update()
//    {

//        if ()
//        HandleWalkInput();

//        HandleSpaceInput();

//        HandleInteractInput();

//        HandleLeftMouseInput();

//        HandleReloadInput(); 

//        HandleMouse();
//    }

//    private void HandleReloadInput()
//    {
//        if (reloadAction.WasPressedThisFrame())
//        {
//            onReload?.Invoke();
//        }
//    }

//    private void HandleMouse()
//    {
//        if (Mouse.current != null)
//        {
//            currentMousePosition = Mouse.current.position.ReadValue();      

//            currentMouseDelta = Mouse.current.delta.ReadValue();    
//        }
//    }

//    private void HandleWalkInput()
//    {
//        Vector2 inputDirection = moveAction.ReadValue<Vector2>();

//        onMove?.Invoke(inputDirection);
//    }

//    private void HandleSpaceInput()
//    {
//        if (spaceBarAction.WasPressedThisFrame())
//        {
//            onSpacebar?.Invoke();
//        }
//    }

//    private void HandleInteractInput()
//    {
//        if (interactAction.WasPressedThisFrame())
//        {
//            onInteract?.Invoke();
//        }
//    }


//    private void HandleLeftMouseInput()
//    {
//        if (leftClickAction.WasPressedThisFrame())
//        {
//            onLeftMouseClick?.Invoke();
//        }

//        if (leftClickAction.IsPressed())
//        {
//            onLeftMouseHold?.Invoke();
//        }
//    }

//}
