using System.Collections;
using TMPro;
using UnityEngine;

public class GunShootingManager : MonoBehaviour
{




    private GunReferenceContainer gunContainer; 
    private bool isWeaponFiring = false;


    private IEnumerator fireWeaponCoroutine = null;



    private int currentGunAmmo = 0; 

    private void OnEnable()
    {
        InputManager.onLeftMouseHold += OnFireWeapon;
        GunManager.onChangedGun += OnWeaponChanged; 
    }

    private void OnDisable()
    {
        InputManager.onLeftMouseHold -= OnFireWeapon;
        GunManager.onChangedGun -= OnWeaponChanged;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnFireWeapon() {

        if (isWeaponFiring || gunContainer == null)
            return;


        fireWeaponCoroutine = FireWeaponCoroutine(); 
        StartCoroutine(fireWeaponCoroutine);

    }



    private IEnumerator FireWeaponCoroutine()
    {
        isWeaponFiring = true;
        yield return new WaitForSeconds(gunContainer.gunData.fireRate);
        isWeaponFiring = false;
        fireWeaponCoroutine = null;
    }


    private void OnWeaponChanged(GunReferenceContainer newContainer)
    {
        gunContainer = newContainer; 
    }



    //private void ShootWeapon()
    //{
    //    //kinda a bad method should change 
    //    if (currentGunContainer == null || firedGun || isReloading || !isInShootingMode)
    //        return;

    //    fireRateTimer = 0f;
    //    firedGun = true;

    //    currentGunAmmo -= 1;
    //    onAmmoCountChanged?.Invoke(currentGunAmmo, currentGunContainer.gunData.magazineAmmo);

    //    //This is the way
    //    Vector3 worldBackward = -currentGunModel.forward;
    //    Vector3 parentLocalBackward = currentGunContainer.container.transform.InverseTransformDirection(worldBackward);
    //    Vector3 kickbackPosition = currentGunModel.localPosition + parentLocalBackward * gunRecoilStrength;
    //    currentGunModel.localPosition = kickbackPosition;

    //    if (currentGunAmmo <= 0)
    //        StartCoroutine(ReloadCoroutine());

    //    HandleBulletTrail();
    //    GameObject instance = Instantiate(DEBUG_GunMuzzleFlash, currentFirePoint.transform);
    //    HandleMouseRaycastShoot();
    //}


}
