using System;
using System.Collections;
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
    CAR,
    NUM_TYPE
}

[System.Serializable]
public class CameraCatagory {
    public CAMERATYPE type;
    public CinemachineCamera camera; 

    public CameraCatagory(CAMERATYPE type, CinemachineCamera camera) {
        this.type = type;
        this.camera = camera;   
    }
}


public class CameraController : MonoBehaviour
{
    //Will local reference this 
    [Header("Car Camera")]
    [SerializeField] private CinemachineCamera carCam;

    private List<CameraCatagory> cameraList;

    private CameraCatagory activeCameraCat; 
    public static Action<Vector3, Vector3> onFirstPersonCameraRotate;
    public static Action<Transform> onCameraTransformChanged;
    public static Action<Vector2> onMouseMoved;

    private bool cameraLockRotate = false;

    private Transform shipShootPointTransform;

    //Need this for player network object to call 
    public static CameraController Instance { get; private set; }


    private IEnumerator initialFPCameraSetup; 

    void Awake()
    {
        if (Instance == null) 
            Instance = this;
        else 
            Destroy(gameObject);

        cameraList = new List<CameraCatagory>();

        cameraList.Add(new CameraCatagory(CAMERATYPE.CAR, carCam));

        //ChangeCamera(CAMERATYPE.FIRST_PERSON);


        //initialFPCameraSetup = InitialFPCameraSetup();
        //StartCoroutine(initialFPCameraSetup);
    }

    private void Start()
    {



        //Add the car camera to this later
        //cameraList.Add(new CameraCatagory())
    }

    private void OnEnable()
    {
        CarManager.onCarModeChanged += OnCarModeChanged;
        CarCombatManager.OnCombatPositionSet += OnCombatPositionSet; 
    }

    private void OnDisable()
    {
        CarManager.onCarModeChanged -= OnCarModeChanged;
        CarCombatManager.OnCombatPositionSet -= OnCombatPositionSet;

    }

    private void OnCarModeChanged(CARMODE carMode)
    {

        if (carMode == CARMODE.AUTO_DRIVE)
        {
            //LockCursor(false);

            ChangeCamera(CAMERATYPE.CAR);

        }
        else if (carMode == CARMODE.PLAYER_DRIVE)
        {
            //LockCursor(true);
            ChangeCamera(CAMERATYPE.FIRST_PERSON);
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

    //void ChangeCamera(CAMERATYPE type)
    //{
    //    //foreach (CameraCatagory camCategory in cameraList)
    //    //{
    //    //    if (camCategory.type == type)
    //    //    {
    //    //        activeCameraCat = camCategory;
    //    //        activeCameraCat.camera.gameObject.SetActive(true);
    //    //        HandleChangedCameraProperties(camCategory);
    //    //    }
    //    //    else
    //    //        camCategory.camera.gameObject.SetActive(false);
    //    //}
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
        //Insurance check against other cameras from other players, set local to high priority 

        if (camType == CAMERATYPE.FIRST_PERSON)
        {
            camCatagory.camera.Priority = 20; 
        }
        else if (camType == CAMERATYPE.CAR)
        {
            //camCatagory.camera;
        }
    }


    private void OnCombatPositionSet(GameObject pos)
    {
        StartCoroutine(SetCarCameraToPosition(pos)); 
    }

    private IEnumerator SetCarCameraToPosition(GameObject pos)
    {
        if (activeCameraCat == null)
            yield break; 

        while (activeCameraCat.type != CAMERATYPE.CAR)
        {
            yield return null; 
        }

        activeCameraCat.camera.Target.TrackingTarget = pos.transform; 

        //activeCameraCat.camera.Follow = pos.transform; 

    }


    public void RegisterPlayerFPCamera(CinemachineCamera FPCam)
    {
        if (FPCam == null)
            Debug.Log("WTF??");
        if (cameraList == null)
            Debug.Log(">>>");
        cameraList.Add(new CameraCatagory(CAMERATYPE.FIRST_PERSON, FPCam));
       
    }


    //private IEnumerator InitialFPCameraSetup()
    //{
    //    bool isReady = false; 

    //    while (!isReady)
    //    {
    //        if (cameraList != null && cameraList.Count > 0)
    //            isReady = true;
    //        else 
    //            yield return null; 
    //    }
    //    Debug.Log("CHANING CAMERAS");
    //    ChangeCamera(CAMERATYPE.FIRST_PERSON);
    //}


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
