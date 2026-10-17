using UnityEngine;

public class MouseUIHandler : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private RectTransform mouseUI; 

    private void OnEnable()
    {
        UIEventBus.onMouseLockStatus += OnMouseLockStatus; 
    }

    private void OnDisable()
    {
        UIEventBus.onMouseLockStatus -= OnMouseLockStatus;

    }
    // Start is called once before the first execution of Update the MonoBehaviour is created
    void Start()
    {
        mouseUI.gameObject.SetActive(false); 
    }

    // Update is called once per frame
    void Update()
    {
        mouseUI.position = InputManager.currentMousePosition;
    }

    private void OnMouseLockStatus(bool shouldLock)
    {
        if (shouldLock)
            Cursor.lockState = CursorLockMode.Locked;
        else
        {
            Cursor.visible = false; 
            Cursor.lockState = CursorLockMode.None;
        }


        mouseUI.gameObject.SetActive(!shouldLock);
 
    }
}
