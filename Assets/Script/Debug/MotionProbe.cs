using UnityEngine;


public class MotionProbe : MonoBehaviour
{
    private Transform car;
    public Transform cam;
    Vector3 lastCar, lastCam;


    private void OnEnable()
    {
        TempNetworkSpawner.onVehicleSpawned += GetCarReference; 
    }

    private void OnDisable()
    {
        TempNetworkSpawner.onVehicleSpawned -= GetCarReference;
    }

    void LateUpdate()
    {
        if (car == null)
            return; 

        float dt = Time.deltaTime;
        float carSpeed = (car.position - lastCar).magnitude / dt;
        float camSpeed = (cam.position - lastCam).magnitude / dt;
        Debug.Log($"dt={dt * 1000:F1}ms car={carSpeed:F1} cam={camSpeed:F1}");
        lastCar = car.position;
        lastCam = cam.position;
    }


    private void GetCarReference(GameObject carObject)
    {
        Debug.Log("ARE U CALLING");
        car = carObject.transform;
    }
}