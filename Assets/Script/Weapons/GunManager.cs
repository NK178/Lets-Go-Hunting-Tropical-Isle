using System;
using System.Collections.Generic;
using UnityEngine;



public enum GUNTYPE
{
    AK47,
    NUM_TYPE
}


[System.Serializable]
public class GunReferenceContainer
{
    public GunData gunData;
    public GameObject gunObject;
}

public class GunManager : MonoBehaviour
{



    [Header("References")]
    [SerializeField] private TrailRenderer bulletTrailPrefab;


    [Header("Gun Settings")]
    [SerializeField] private GUNTYPE startingType;
    [SerializeField] private float shootRaycastDistance = 80f;
    [SerializeField] private float autoReloadTime = 0.3f;


    [Header("Guns")]
    [SerializeField] private List<GunReferenceContainer> containerList;


    public static Action<GunReferenceContainer> onChangedGun; 

    private Dictionary<GUNTYPE, GunReferenceContainer> gunMap;


    //[Header("Gun Model Settings")]
    //[SerializeField] private float gunPositionLerpFactor;
    //[SerializeField] private float gunRotationLerpFactor;
    //[SerializeField] private float gunRecoilStrength;


    //private Transform gunShot;

    private int currentGunAmmo;

    private Transform currentFirePoint;
    private Transform currentGunModel;
    private GUNTYPE currentType;







    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        gunMap = new Dictionary<GUNTYPE, GunReferenceContainer>();
        foreach (GunReferenceContainer container in containerList)
        {
            container.gunObject.SetActive(false); 
            gunMap.Add(container.gunData.type, container);  
        }
        currentType = GUNTYPE.NUM_TYPE;
        ChangeGun(startingType);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void ChangeGun(GUNTYPE gunType)
    {
        bool isValidGun = gunMap.TryGetValue(gunType, out GunReferenceContainer newGunContainer);
        GUNTYPE previousType = currentType; 
        if (isValidGun)
        {
            if (gunMap.TryGetValue(previousType, out GunReferenceContainer oldGunContainer))
                oldGunContainer.gunObject.SetActive(false);

            currentType = gunType;
            currentGunAmmo = newGunContainer.gunData.magazineAmmo;
            newGunContainer.gunObject.gameObject.SetActive(true); 
            //currentGunModel = newGunContainer.container.transform.Find("Model");
            //currentFirePoint = currentGunModel.Find("FirePoint");


            onChangedGun?.Invoke(newGunContainer);
        }
    }

}
