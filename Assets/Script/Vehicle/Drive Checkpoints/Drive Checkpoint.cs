using System;
using UnityEngine;

public class DriveCheckpoint : MonoBehaviour
{

    [Header("Checkpoint Settings")]
    [SerializeField] private string vehicleTagName;  




    [SerializeField] private int orderIndex;
    [SerializeField] private float detectDistance;


    public Action<DriveCheckpoint> onVehicleReachedCheckpoint;

    private bool hasVehicleReachedCheckpoint = false; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if ((other.gameObject.tag == vehicleTagName) && !hasVehicleReachedCheckpoint)
        {
            hasVehicleReachedCheckpoint = true;
            onVehicleReachedCheckpoint?.Invoke(this); 
        }
    }

    //private bool IsPlayerInRange()
    //{
    //    float distance = Vector3.Distance(transform.position, shipReference.transform.position);

    //    if (distance < detectDistance)
    //    {
    //        return true;
    //    }
    //    else
    //        return false; 
    //}

    //public bool IsDetected()
    //{
    //    return isShipDetected; 
    //}

    public int GetOrderIndex()
    {
        return orderIndex; 
    }
}
