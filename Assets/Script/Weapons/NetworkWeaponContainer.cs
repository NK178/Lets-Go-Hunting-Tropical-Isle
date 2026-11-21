using System.Collections.Generic;
using UnityEngine;

public class NetworkWeaponContainer : MonoBehaviour
{

    [Header("Guns")]
    [SerializeField] private List<GunReferenceContainer> containerList;

    ////LOCAL ACTION FOR NOW (SINCE I NOT DOING WEAPON SWITCHNIG EITHER WAY) 
    //public static Action<GunData> onGunChanged;

    private Dictionary<GUNTYPE, GunReferenceContainer> gunMap;
    private GUNTYPE currentType = GUNTYPE.NUM_TYPE;

    private void Awake()
    {
        gunMap = new Dictionary<GUNTYPE, GunReferenceContainer>();
        foreach (GunReferenceContainer container in containerList)
        {
            container.gunObject.SetActive(false);
            gunMap.Add(container.gunData.type, container);
        }
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void ToggleGunVisibility(GUNTYPE gunType)
    {
        bool isValidGun = gunMap.TryGetValue(gunType, out GunReferenceContainer newGunContainer);
        GUNTYPE previousType = currentType;
        if (isValidGun)
        {
            if (gunMap.TryGetValue(previousType, out GunReferenceContainer oldGunContainer))
                oldGunContainer.gunObject.SetActive(false);
            newGunContainer.gunObject.gameObject.SetActive(true);


            //currentType = gunType;
            //currentGunAmmo = newGunContainer.gunData.magazineAmmo;
            //newGunContainer.gunObject.gameObject.SetActive(true);
            ////currentGunModel = newGunContainer.container.transform.Find("Model");
            ////currentFirePoint = currentGunModel.Find("FirePoint");
            //onChangedGun?.Invoke(newGunContainer);
        }
    }

    public GunReferenceContainer GetGunContainer(GUNTYPE gunType)
    {
        if (gunMap.TryGetValue(gunType, out GunReferenceContainer gunContainer))
        {
            return gunContainer;
        }
        else
            return null; 
    }

}
