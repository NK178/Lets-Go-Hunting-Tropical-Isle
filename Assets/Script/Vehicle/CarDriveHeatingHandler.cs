using System;
using Unity.Netcode;
using Unity.Services.Qos.V2.Models;
using Unity.Services.Vivox;
using UnityEngine;

public class CarDriveHeatingHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject hoodPivot; 
    [SerializeField] private GameObject arrow;


    [Header("Effect")]
    [SerializeField] private ParticleSystem risingSmokeParticle;

    [Header("Settings")]
    [SerializeField] private float minRotation; 
    [SerializeField] private float maxRotation; 

    private DriveSectionConfig config;
    Vector3 originalArrowRotation = Vector3.zero;
    private float currentTime = 0f;
    private float sectionTime = 0f;
    private float currentAngle = 0f;

    private Quaternion hoodOriginalRot = Quaternion.identity;   
    private float currentPercentage = 0f; 

    private bool isHeatingActive = false;

    public static Action<Vector3> OnCarHoodUpdateRotation;
    public static Action<bool> OnSmokeParticleStatusUpdated;

    private enum HEATPHASE
    {
        START,
        FIRST_BENT,
        SMOKE, 
        FINAL_BENT,
        END
    }

    private HEATPHASE currentPhase = HEATPHASE.START;


    private void OnEnable()
    {
        DriveSectionManager.OnDriveConfigUpdated += OnDriveConfigUpdated;
        CarManager.onCarModeChanged += OnCarModeChanged; 

    }

    private void OnDisable()
    {
        DriveSectionManager.OnDriveConfigUpdated -= OnDriveConfigUpdated;
        CarManager.onCarModeChanged -= OnCarModeChanged;

    }

    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    risingSmokeParticle.Stop();
    //    OnSmokeParticleStatusUpdated?.Invoke(false);

    //    originalArrowRotation = arrow.transform.localRotation.eulerAngles;
    //    UpdateArrowAngle(minRotation);

    //    hoodOriginalRot = hoodPivot.transform.rotation;
    //}


    private Quaternion hoodOriginalLocalRot;

    void Start()
    {
        risingSmokeParticle.Stop();
        OnSmokeParticleStatusUpdated?.Invoke(false);

        originalArrowRotation = arrow.transform.localRotation.eulerAngles;
        UpdateArrowAngle(minRotation);

        hoodOriginalLocalRot = hoodPivot.transform.localRotation; // local, not world
    }

    // Update is called once per frame
    void Update()
    {

        if (!isHeatingActive)
            return;

        if (currentTime < sectionTime)
        {
            currentTime += Time.deltaTime;

            currentAngle = Mathf.Lerp(minRotation, maxRotation, currentTime / sectionTime);

            currentPercentage = Mathf.InverseLerp(minRotation, maxRotation, currentAngle);
            UpdateArrowAngle(currentAngle);

        }

        HandleVisualUpdates();


    }


    private void HandleVisualUpdates()
    {
        switch (currentPhase)
        {
            case HEATPHASE.START:

                if (currentPercentage > 0.65f)
                {
                    //hoodPivot.transform.localRotation = Quaternion.Euler(-4.5f, 0f, 0f);
                    Vector3 rotationAngle = new Vector3(-4.5f, 0f, 0f);
                    UpdateHoodRotation(rotationAngle);
                    currentPhase = HEATPHASE.FIRST_BENT;
                    OnCarHoodUpdateRotation?.Invoke(new Vector3(-9.5f, 0f, 0f));
                }
                break;
            case HEATPHASE.FIRST_BENT:
                if (currentPercentage > 0.75f)
                {
                    //risingSmokeParticle.Play();
                    ToggleSmokeParticle(true); 
                    currentPhase = HEATPHASE.SMOKE;
                    OnSmokeParticleStatusUpdated?.Invoke(true); 
                }
                break;
            case HEATPHASE.SMOKE:
                if (currentPercentage > 0.85f)
                {
                    //hoodPivot.transform.localRotation = Quaternion.Euler(-9.5f, 0f, 0f);
                    Vector3 rotationAngle = new Vector3(-9.5f, 0f, 0f);
                    UpdateHoodRotation(rotationAngle);
                    currentPhase = HEATPHASE.FINAL_BENT;
                    OnCarHoodUpdateRotation?.Invoke(new Vector3(-9.5f, 0f, 0f));
                }
                break;
            case HEATPHASE.FINAL_BENT:
                currentPhase = HEATPHASE.END;

                break;
            case HEATPHASE.END:

                break;
        }


        //if (currentPercentage > 0.85f) 
        //{
        //    hoodPivot.transform.localRotation = Quaternion.Euler(-9.5f, 0f, 0f);
        //}
        //else if (currentPercentage > 0.75f)
        //{
        //    risingSmokeParticle.Play();
        //}
        //else if (currentPercentage > 0.65f)
        //{
        //    hoodPivot.transform.localRotation = Quaternion.Euler(-4.5f, 0f, 0f); 
        //}
    }

    


    private void OnDriveConfigUpdated(DriveSectionConfig cfg)
    {
        config = cfg;
        if (cfg == null)
        {
            isHeatingActive = false;
            //risingSmokeParticle.Stop();

            ToggleSmokeParticle(false);
            OnSmokeParticleStatusUpdated?.Invoke(false);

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

    public void ToggleSmokeParticle(bool shldSmoke)
    {
        if (shldSmoke)
        {
            risingSmokeParticle.Play();
        }
        else
            risingSmokeParticle.Stop();
    }

    public void UpdateHoodRotation(Vector3 localRotation)
    {
        hoodPivot.transform.localRotation = Quaternion.Euler(localRotation);

    }


    public void ResetHeating()
    {
        // Smoke
        risingSmokeParticle.Stop();
        risingSmokeParticle.Clear(); // removes particles already in the air
        OnSmokeParticleStatusUpdated?.Invoke(false);

        // Hood
        hoodPivot.transform.localRotation = hoodOriginalLocalRot;
        OnCarHoodUpdateRotation?.Invoke(hoodOriginalLocalRot.eulerAngles);

        // State
        currentPhase = HEATPHASE.START;
        currentPercentage = 0f;
        ResetMeter(); // arrow, time, angle
    }


    private void OnCarModeChanged(CARMODE carMode)
    {

        if (carMode == CARMODE.PLAYER_DRIVE)
        {
            ResetHeating();
        }
        else if (carMode == CARMODE.AUTO_DRIVE)
        {

        }
    }


}
