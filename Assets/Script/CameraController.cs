using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;




/// <summary>
/// 
/// Due to how i made this setup , compared to the other project this camera manager will be more specific to only camera stuff 
/// 
/// 
/// </summary>


public enum CAMERATYPE { 
    FIRST_PERSON, 
    NUM_TYPE
}

[System.Serializable]
public class CameraCatagory {
    public CAMERATYPE type;
    public CinemachineCamera camera; 
}


public class CameraController : MonoBehaviour
{

    //[SerializeField] private Transform shipCameraTarget; 
    [SerializeField] private List<CameraCatagory> cameraList;

    private CameraCatagory activeCameraCat; 
    public static Action<Vector3, Vector3> onFirstPersonCameraRotate;
    public static Action<Transform> onCameraTransformChanged;
    public static Action<Vector2> onMouseMoved;

   
    

    private bool cameraLockRotate = false;

    private Transform shipShootPointTransform;


  
    void Awake()
    {

        ChangeCamera(CAMERATYPE.FIRST_PERSON);

    }


    private void OnEnable()
    {
        CarManager.onCarModeChanged += OnCarModeChanged; 
    }

    private void OnDisable()
    {
        CarManager.onCarModeChanged -= OnCarModeChanged;
    }

    private void OnCarModeChanged(CARMODE carMode)
    {
        if (carMode == CARMODE.AUTO_DRIVE)
        {
            //LockCursor(false);
        }
        else if (carMode == CARMODE.PLAYER_DRIVE)
        {
            //LockCursor(true);
        }
    }


    //private void HandleCameraShipMode(SHIPMODE shipMode)
    //{
    //    switch (shipMode)
    //    {

    //        case SHIPMODE.IDLE:
    //            ToggleFreezeRotation(false);
    //            ChangeCamera(CAMERATYPE.FIRST_PERSON);
    //            break;
    //        case SHIPMODE.MANUAL_DRIVE:
    //            ToggleFreezeRotation(false);
    //            ChangeCamera(CAMERATYPE.SHIP_CAMERA);
    //            break;
    //        case SHIPMODE.COMBAT:
    //            ChangeCamera(CAMERATYPE.FIRST_PERSON);
    //            ToggleFreezeRotation(true);
    //            break;
    //    }
    //}

    // Update is called once per frame
    void Update()
    {
        //if (activeCameraCat == null)
        //    return;

        //HandleMouse();

        //if (activeCameraCat.type == CAMERATYPE.FIRST_PERSON)
        //    HandleFirstPersonCamera();

        ////bad method but will do for now 
        //if (cameraLockRotate)
        //{
        //    activeCameraCat.camera.gameObject.transform.rotation = shipShootPointTransform.rotation;
        //}

        //onCameraTransformChanged.Invoke(activeCameraCat.camera.transform);
    }


    //void ToggleFreezeRotation(bool condition)
    //{
    //    if (activeCameraCat.type != CAMERATYPE.FIRST_PERSON)
    //        return; 

    //    cameraLockRotate = condition;

    //    //let cursor free when rotate is locked 
    //    LockCursor(!cameraLockRotate);
    //}

    void ChangeCamera(CAMERATYPE type)
    {
        foreach (CameraCatagory camCategory in cameraList)
        {
            if (camCategory.type == type)
            {
                activeCameraCat = camCategory;
                activeCameraCat.camera.gameObject.SetActive(true);
                HandleChangedCameraProperties(camCategory);
            }
            else
                camCategory.camera.gameObject.SetActive(false);
        }
    }

    void HandleChangedCameraProperties(CameraCatagory camCatagory)
    {
        CAMERATYPE camType = camCatagory.type; 

    }

    //void LockCursor(bool condition)
    //{
    //    if (condition)
    //    {
    //        Cursor.lockState = CursorLockMode.Locked;
    //        Cursor.visible = false;
    //    }
    //    else
    //    {
    //        Cursor.lockState = CursorLockMode.None;
    //        Cursor.visible = false;
    //    }   

    //}

}
