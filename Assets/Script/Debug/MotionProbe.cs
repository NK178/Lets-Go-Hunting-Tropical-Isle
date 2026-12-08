using UnityEngine;


[DefaultExecutionOrder(10000)]   // run after Cinemachine
public class MotionProbe : MonoBehaviour
{
    private Transform car;
    public Transform cam;
    private Transform trackTarget = null;   // the combat position object the camera follows
    Vector3 lastCar, lastCam, lastTrack;

    public bool shouldPrint = false; 

    private void OnEnable()
    {
        TempNetworkSpawner.onVehicleSpawned += GetCarReference;
        CarCombatManager.OnCombatPositionSet += OnCombatPositionSet;

    }

    private void OnDisable()
    {
        TempNetworkSpawner.onVehicleSpawned -= GetCarReference;
        CarCombatManager.OnCombatPositionSet -= OnCombatPositionSet;

    }

    void LateUpdate()
    {
        if (!shouldPrint)
            return; 

        if (car == null || trackTarget == null)
            return;

        float dt = Time.deltaTime;
        Debug.Log($"dt={dt * 1000:F1}ms car={(car.position - lastCar).magnitude / dt:F1} " +
                  $"track={(trackTarget.position - lastTrack).magnitude / dt:F1} " +
                  $"cam={(cam.position - lastCam).magnitude / dt:F1}");
        lastCar = car.position; lastCam = cam.position; lastTrack = trackTarget.position;
    }

    private void OnCombatPositionSet(GameObject pos)
    {
        trackTarget = pos.transform;
    }

    private void GetCarReference(GameObject carObject)
    {
        car = carObject.transform;
    }
}



//public class MotionProbe : MonoBehaviour
//{
//    public Transform car;
//    public Transform cam;
//    public Transform trackTarget;   // the combat position object the camera follows
//    Vector3 lastCar, lastCam, lastTrack;

//    void LateUpdate()
//    {
//        float dt = Time.deltaTime;
//        Debug.Log($"dt={dt * 1000:F1}ms car={(car.position - lastCar).magnitude / dt:F1} " +
//                  $"track={(trackTarget.position - lastTrack).magnitude / dt:F1} " +
//                  $"cam={(cam.position - lastCam).magnitude / dt:F1}");
//        lastCar = car.position; lastCam = cam.position; lastTrack = trackTarget.position;
//    }
//}



//using UnityEngine;


//public class MotionProbe : MonoBehaviour
//{
//    private Transform car;
//    public Transform cam;
//    Vector3 lastCar, lastCam;


//    private void OnEnable()
//    {
//        TempNetworkSpawner.onVehicleSpawned += GetCarReference; 
//    }

//    private void OnDisable()
//    {
//        TempNetworkSpawner.onVehicleSpawned -= GetCarReference;
//    }

//    void LateUpdate()
//    {
//        if (car == null)
//            return; 

//        float dt = Time.deltaTime;
//        float carSpeed = (car.position - lastCar).magnitude / dt;
//        float camSpeed = (cam.position - lastCam).magnitude / dt;
//        Debug.Log($"dt={dt * 1000:F1}ms car={carSpeed:F1} cam={camSpeed:F1}");
//        lastCar = car.position;
//        lastCam = cam.position;
//    }


//    private void GetCarReference(GameObject carObject)
//    {
//        Debug.Log("ARE U CALLING");
//        car = carObject.transform;
//    }
//}
