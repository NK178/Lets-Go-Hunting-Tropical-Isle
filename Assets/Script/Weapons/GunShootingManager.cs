using System.Collections;
using UnityEngine;

public class GunShootingManager : MonoBehaviour
{

    //ig for now i will put this trail thingy here but see how ig 
    [Header("References")]
    [SerializeField] private TrailRenderer trailRenderer;

    [Header("Gun Settings")]
    [SerializeField] private string firepointTag; 
    [SerializeField] private float shootRaycastDistance = 80f;
    [SerializeField] private float autoReloadTime = 0.3f;
    [SerializeField] private float trailSpeed = 15;


    private GunReferenceContainer gunContainer; 
    private bool isWeaponFiring = false;
    private GameObject currentFirePoint; 

    private IEnumerator fireWeaponCoroutine = null;
    private IEnumerator reloadWeaponCoroutine = null;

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

        if (isWeaponFiring || gunContainer == null || currentGunAmmo == 0)
            return;

        fireWeaponCoroutine = FireWeaponCoroutine(); 
        StartCoroutine(fireWeaponCoroutine);
        currentGunAmmo--;
        isWeaponFiring = true;
        Debug.Log($"SHOOT CURR AMMO: {currentGunAmmo}");

        if (currentGunAmmo == 0 && reloadWeaponCoroutine == null)
        {
            reloadWeaponCoroutine = ReloadWeaponCoroutine();
            StartCoroutine(reloadWeaponCoroutine);
        }

        HandleBulletTrail();    
    }


    private void HandleBulletTrail()
    {
        TrailRenderer trail = Instantiate(trailRenderer, currentFirePoint.transform);
        StartCoroutine(BulletTrailCoroutine(trail, currentFirePoint.transform.forward));
    }

    private IEnumerator BulletTrailCoroutine(TrailRenderer trail, Vector3 direction)
    {
        float timer = 0;
        while (timer < 1)
        {
            trail.transform.position += direction * trailSpeed * timer;
            timer += Time.deltaTime / trail.time;
            yield return null;
        }

        Destroy(trail.gameObject, trail.time);
    }


    private IEnumerator FireWeaponCoroutine()
    {

        yield return new WaitForSeconds(gunContainer.gunData.fireRate);
        isWeaponFiring = false;
        fireWeaponCoroutine = null;
    }

    private IEnumerator ReloadWeaponCoroutine()
    {
        yield return new WaitForSeconds(autoReloadTime);
        currentGunAmmo = gunContainer.gunData.magazineAmmo;
        reloadWeaponCoroutine = null; 
    }

    private void OnWeaponChanged(GunReferenceContainer newContainer)
    {
        gunContainer = newContainer;
        currentGunAmmo = gunContainer.gunData.magazineAmmo; 

        foreach(Transform child in gunContainer.gunObject.transform)
        {
            if (child.tag == firepointTag)
            {
                currentFirePoint = child.gameObject; 
            }
        }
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
