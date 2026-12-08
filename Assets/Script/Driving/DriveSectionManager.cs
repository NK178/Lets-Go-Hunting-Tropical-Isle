using System;
using UnityEngine;



public class DriveSectionManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private DriveSectionConfig config;

    public static Action<DriveSectionConfig> OnDriveConfigUpdated; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void OnSignalRecieved(SignalContainer signalContainer)
    {
        if (signalContainer.type == GAMESIGNALTYPE.START_SECTION)
        {
            OnDriveConfigUpdated?.Invoke(null);
        }
        else if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        {
            OnDriveConfigUpdated?.Invoke(config);
        }

    }

}
