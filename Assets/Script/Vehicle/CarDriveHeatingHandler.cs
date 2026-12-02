using UnityEngine;

public class CarDriveHeatingHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject arrow;

    [Header("Settings")]
    [SerializeField] private float minRotation; 
    [SerializeField] private float maxRotation; 

    private DriveSectionConfig config;
    Vector3 originalArrowRotation = Vector3.zero;
    private float currentTime = 0f;
    private float sectionTime = 0f;
    private float currentAngle = 0f; 

    private bool isHeatingActive = false; 

    private void OnEnable()
    {
        DriveSectionManager.OnDriveConfigUpdated += OnDriveConfigUpdated;

    }

    private void OnDisable()
    {
        DriveSectionManager.OnDriveConfigUpdated -= OnDriveConfigUpdated;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalArrowRotation = arrow.transform.localRotation.eulerAngles;
        UpdateArrowAngle(minRotation);

    }

    // Update is called once per frame
    void Update()
    {
        
        if (isHeatingActive && currentTime < sectionTime)
        {
            currentTime += Time.deltaTime;

            currentAngle = Mathf.Lerp(minRotation, maxRotation, currentTime / sectionTime);
            UpdateArrowAngle(currentAngle);
                
        }
    }


    private void OnDriveConfigUpdated(DriveSectionConfig cfg)
    {
        config = cfg;
        if (cfg == null)
        {
            isHeatingActive = false; 
        }
        else
        {
            isHeatingActive = true; 
        }

        sectionTime = config.sectionTime;
        ResetMeter();
    }

    private void ResetMeter()
    {

        UpdateArrowAngle(minRotation);
        currentTime = 0f;
        currentAngle = minRotation;
    }

    private void UpdateArrowAngle(float angle)
    {
        Vector3 newArrowRotation = originalArrowRotation + new Vector3(0f, 0f, angle);
        arrow.transform.localRotation = Quaternion.Euler(newArrowRotation);
    }
}
