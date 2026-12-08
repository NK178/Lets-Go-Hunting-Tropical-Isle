using UnityEngine;

public class GunRecoil : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform gunPivotPoint;

    [Header("Settings")]
    [SerializeField] private float gunRecoilStrength = 0.2f;
    [SerializeField] private float recoilRecoverySpeed = 20f;

    private Vector3 restPosition;

    void Awake()
    {
        restPosition = gunPivotPoint.localPosition;
    }

    public void PlayRecoil()
    {
        // Backward direction expressed in the pivot's PARENT space,
        // because localPosition is relative to the parent

        Vector3 worldBack = -gunPivotPoint.forward;
        Vector3 localBack = gunPivotPoint.parent.InverseTransformDirection(worldBack);
        gunPivotPoint.localPosition += localBack * gunRecoilStrength;
    }

    void Update()
    {
        
        gunPivotPoint.localPosition = Vector3.Lerp(
            gunPivotPoint.localPosition, restPosition, recoilRecoverySpeed * Time.deltaTime);
    }
}