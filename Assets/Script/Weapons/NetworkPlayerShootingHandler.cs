using System.Collections;
using Unity.Netcode;
using UnityEngine;


/// <summary>
/// 
/// 
/// Gonna turn into a playerbased network gun shooting
/// </summary>
public class NetworkPlayerShootingHandler : NetworkBehaviour
{

    //// 1/12 PUT THIS HERE FOR NOW 


    //ig for now i will put this trail thingy here but see how ig 
    [Header("References")]
    [SerializeField] private NetworkWeaponContainer weaponContainer; 
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private GameObject muzzleFlash;

    //For now temp till i do object pooling 
    [SerializeField] private GameObject objectDump;

    [Header("Gun Settings")]
    [SerializeField] private float shootRaycastDistance = 80f;
    [SerializeField] private float autoReloadTime = 0.3f;
    [SerializeField] private float trailSpeed = 15;
    [SerializeField] private float gunRecoilStrength = 0.2f;
    [SerializeField] private float recoilRecoverySpeed = 20f; 

    [Header("Other Settings")]
    [SerializeField] private LayerMask shootableLayerMask;
    [SerializeField] private string firepointTag;
    [SerializeField] private string pivotPointTag;

    [Header("FX")]
    [SerializeField] private VFXPoolConfig muzzleFlashConfig;
    [SerializeField] private VFXPoolConfig hitFlashConfig;
    [SerializeField] private ImpulseProfile hitBasicEnemyImpProfile;



    private GunReferenceContainer gunContainer;
    private bool isWeaponFiring = false;
    private GameObject currentFirePoint;
    private GameObject currentGunPivotPoint;

    private IEnumerator fireWeaponCoroutine = null;
    private IEnumerator reloadWeaponCoroutine = null;

    private int currentGunAmmo = 0;
    private bool isGunActive = true;
    private Vector2 smoothedAim;
    private Vector2 lastSent;

    private GUNTYPE currentGunType = GUNTYPE.NUM_TYPE;

    private Camera cameraReference;

    /// <summary>
    /// CONSIDER MOVING THIS GUN SMOOTHING THING ELSEWHERE
    /// </summary>
    private float remoteSmoothing = 15f;
    private float sendThreshold = 0.25f;   // degrees
    //To sync the aim with the 
    private NetworkVariable<Vector2> networkAim = new(
        Vector2.zero,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);


    private void OnEnable()
    {
        InputManager.onLeftMouseHold += OnFireWeapon;
        GunManager.onChangedGun += OnWeaponChanged;
        GunManager.onEnableGun += OnToggleGunStatus;

    }

    private void OnDisable()
    {
        InputManager.onLeftMouseHold -= OnFireWeapon;
        GunManager.onChangedGun -= OnWeaponChanged;
        GunManager.onEnableGun -= OnToggleGunStatus;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PoolRegistry.CreateNewPool(muzzleFlash, muzzleFlashConfig.settings.prewarm, muzzleFlashConfig.settings.maxSize);

        cameraReference = Camera.main; 
    }

    void Update()
    {

        if (gunContainer == null || gunContainer.gunObject == null)
            return;

        if (IsOwner)
        {
            Vector3 newRotation = Vector3.zero;
            Vector3 cameraForward = cameraReference.transform.forward;
            Vector3 camPosition = cameraReference.transform.position;
            Vector3 planePos = camPosition + cameraForward * 20;

            Plane plane = new Plane(cameraForward, planePos);
            Ray ray = cameraReference.ScreenPointToRay(InputManager.currentMousePosition);
            if (plane.Raycast(ray, out float distance))
            {
                Vector3 worldMousePos = ray.GetPoint(distance);
                newRotation = (worldMousePos - gunContainer.gunObject.transform.position).normalized;
            }

            currentGunPivotPoint.transform.rotation = Quaternion.LookRotation(newRotation);

            Vector2 localPivotAngle = currentGunPivotPoint.transform.localEulerAngles;
            Vector2 aim = new Vector2 (
                Mathf.DeltaAngle(0,localPivotAngle.y),
                Mathf.DeltaAngle(0,localPivotAngle.x));
            if ((aim - lastSent).sqrMagnitude > sendThreshold * sendThreshold)
            {
                networkAim.Value = aim;
                lastSent = aim;
            }
        }
        else
        {
            float t = 1f - Mathf.Exp(-remoteSmoothing * Time.deltaTime);
            smoothedAim.x = Mathf.LerpAngle(smoothedAim.x, networkAim.Value.x, t);
            smoothedAim.y = Mathf.LerpAngle(smoothedAim.y, networkAim.Value.y, t);
            currentGunPivotPoint.transform.localRotation = Quaternion.Euler(smoothedAim.y, smoothedAim.x, 0f);
        }

        currentGunPivotPoint.transform.localPosition = Vector3.Lerp(currentGunPivotPoint.transform.localPosition, Vector3.zero, Time.deltaTime * recoilRecoverySpeed);

        //to make nicer 


        //gunContainer.gunObject.transform.rotation = Quaternion.LookRotation(newRotation);

    }




    //// Update is called once per frame
    //void Update()
    //{


    //    if (gunContainer == null || gunContainer.gunObject == null || !IsOwner)
    //        return;

    //    //to make nicer 

    //    Vector3 newRotation = Vector3.zero;

    //    Vector3 cameraForward = Camera.main.transform.forward;
    //    Vector3 camPosition = Camera.main.transform.position;
    //    Vector3 planePos = camPosition + cameraForward * 20;

    //    Plane plane = new Plane(cameraForward, planePos);
    //    Ray ray = Camera.main.ScreenPointToRay(InputManager.currentMousePosition);
    //    if (plane.Raycast(ray, out float distance))
    //    {
    //        Vector3 worldMousePos = ray.GetPoint(distance);
    //        newRotation = (worldMousePos - gunContainer.gunObject.transform.position).normalized;
    //    }

    //    currentGunPivotPoint.transform.rotation = Quaternion.LookRotation(newRotation);


    //    currentGunPivotPoint.transform.localPosition = Vector3.Lerp(currentGunPivotPoint.transform.localPosition, Vector3.zero, Time.deltaTime * recoilRecoverySpeed);

    //    //gunContainer.gunObject.transform.rotation = Quaternion.LookRotation(newRotation);

    //}


    private void OnFireWeapon()
    {

        if (!IsOwner)
            return; 

        //make this more readable pls, can combine current ammo and weapon fire rate into 1 bool sure 
        if (isWeaponFiring || gunContainer == null || currentGunAmmo == 0 || !isGunActive)
            return;

        fireWeaponCoroutine = FireWeaponCoroutine();
        StartCoroutine(fireWeaponCoroutine);


        if (currentGunAmmo == 0 && reloadWeaponCoroutine == null)
        {
            reloadWeaponCoroutine = ReloadWeaponCoroutine();
            StartCoroutine(reloadWeaponCoroutine);
        }


        //HandleRaycastCheckRpc(InputManager.currentMousePosition);

        Ray ray = Camera.main.ScreenPointToRay(InputManager.currentMousePosition);
        HandleRaycastCheckRpc(ray.origin, ray.direction, currentGunType); 
        HandleVisualEffectsRpc();

        HandleRecoilRpc();
        //HandleMuzzleFlashRpc();
        //HandleBulletTrailRpc();


        //HandleMouseRaycastShoot();



        //HandleMuzzleFlashRpc(currentFirePoint.transform.position, currentGunPivotPoint.transform.rotation);
        //HandleRecoil();
    }

    [Rpc(SendTo.Everyone)]
    private void HandleVisualEffectsRpc(RpcParams rpcParams = default)
    {
        ulong senderId = rpcParams.Receive.SenderClientId;

        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out NetworkClient client))
        {
            NetworkObject playerObject = client.PlayerObject;

            if (playerObject != null)
            {
                if (playerObject.TryGetComponent<NetworkPlayerShootingHandler>(out var shootHandler))
                {
                    Transform targetFirePoint = shootHandler.GetCurrentFirePoint();

                    HandleMuzzleFlash(targetFirePoint);
                    HandleBulletTrail(targetFirePoint);
                }
            }
        }
    }

    [Rpc(SendTo.Server)]
    private void HandleRaycastCheckRpc(Vector3 origin, Vector3 direction, GUNTYPE gunType)
    {
        if (!Physics.Raycast(origin, direction.normalized, out RaycastHit hit,
                             shootRaycastDistance, shootableLayerMask))
            return;

        int gunDamage = 0;
        if (gunType != GUNTYPE.NUM_TYPE)
            gunDamage = weaponContainer.GetGunContainer(gunType).gunData.damage;

        EnemyVisual ev = hit.collider.GetComponentInParent<EnemyVisual>();
        if (ev != null && NetworkEnemyHandler.Instance.TryGetId(ev, out ushort id))
        {
            NetworkEnemyHandler.Instance.HandleEnemyTakeDamage(ev, gunDamage);
            Vector3 offset = hit.point - ev.transform.position;   // relative to the enemy
            HandleHitFXRpc(true, id, offset, hit.point);
        }
        else
        {
            HandleHitFXRpc(false, 0, Vector3.zero, hit.point);    // hit something that isn't an enemy
        }
    }


    [Rpc(SendTo.Everyone)]
    private void HandleHitFXRpc(bool onEnemy, ushort enemyId, Vector3 offset, Vector3 worldPoint)
    {
        Vector3 pos = worldPoint;
        if (onEnemy && NetworkEnemyHandler.Instance.TryGetVisual(enemyId, out EnemyVisual v))
            pos = v.transform.position + offset;     // this machine's own copy of the enemy

        GameObject instance = VFXHandler.Instance.PlayEffect(hitFlashConfig);
        instance.transform.position = pos;

        ImpulseHandler.Play(hitBasicEnemyImpProfile, Vector3.zero, 1f);
    }


    [Rpc(SendTo.ClientsAndHost)]
    private void HandleRecoilRpc()
    {

        Vector3 localBackwards = -currentGunPivotPoint.transform.forward;
        Vector3 parentLocalBackward = gunContainer.gunObject.transform.InverseTransformDirection(localBackwards);
        Vector3 kickbackPosition = currentGunPivotPoint.transform.localPosition + parentLocalBackward * gunRecoilStrength;
        currentGunPivotPoint.transform.localPosition = kickbackPosition;
    }




    //ig in the futurue ill object pool this 
    private void HandleMuzzleFlash(Transform targetFirePoint)
    {
        //GameObject instance = PoolRegistry.Get(muzzleFlash);
        //instance.transform.position = targetFirePoint.transform.position; 
        //instance.transform.rotation = targetFirePoint.transform.rotation;
        //instance.transform.parent = targetFirePoint.transform;

        if (VFXHandler.Instance == null)
            return;

        GameObject instance = VFXHandler.Instance.PlayEffect(muzzleFlashConfig);

        instance.transform.position = targetFirePoint.transform.position;
        instance.transform.rotation = targetFirePoint.transform.rotation;
        instance.transform.parent = targetFirePoint.transform;
    }

    ////ig in the futurue ill object pool this 
    //private void HandleMuzzleFlash(Transform targetFirePoint)
    //{
    //    GameObject instance = Instantiate(muzzleFlash, targetFirePoint);
    //    instance.transform.parent = targetFirePoint.transform;
    //}

    private void HandleBulletTrail(Transform targetFirePoint)
    {
        TrailRenderer trail = Instantiate(trailRenderer, targetFirePoint.transform);
        trail.transform.parent = objectDump.transform;
        StartCoroutine(BulletTrailCoroutine(trail, targetFirePoint.transform.forward));
    }


    //[Rpc(SendTo.Server)]
    //private void HandleRaycastCheckRpc(Vector3 origin, Vector3 direction, GUNTYPE gunType)
    //{
    //    RaycastHit hit;

    //    if (Physics.Raycast(origin, direction.normalized, out hit, shootRaycastDistance, shootableLayerMask))
    //    {
    //        int gunDamage = 0;
    //        if (currentGunType != GUNTYPE.NUM_TYPE)
    //            gunDamage = weaponContainer.GetGunContainer(gunType).gunData.damage;

    //        NetworkEnemyHandler.Instance.HandleEnemyTakeDamage(hit.collider.gameObject.GetComponent<EnemyVisual>(), gunDamage);
    //        HandleHitFXRpc(hit.point, hit.normal);
    //    }
    //}

    [Rpc(SendTo.Everyone)]
    private void HandleHitFXRpc(Vector3 hitPoint, Vector3 normal)
    {
        GameObject instance = VFXHandler.Instance.PlayEffect(hitFlashConfig);
        instance.transform.position = hitPoint;

        ImpulseHandler.Play(hitBasicEnemyImpProfile, Vector3.zero, 1f);
    }


    public Transform GetCurrentFirePoint()
    {
        if (currentFirePoint != null)
            return currentFirePoint.transform;
        else
            return null;
    }




    ////ig in the futurue ill object pool this 
    //[Rpc(SendTo.Everyone)]
    //private void HandleMuzzleFlashRpc(RpcParams rpcParams = default)
    //{
    //    ulong senderId = rpcParams.Receive.SenderClientId;

    //    if (NetworkManager.Singleton.ConnectedClients.TryGetValue(senderId, out NetworkClient client))
    //    {
    //        NetworkObject playerObject = client.PlayerObject;

    //        if (playerObject != null)
    //        {
    //            if (playerObject.TryGetComponent<NetworkPlayerShootingHandler>(out var shootHandler))
    //            {
    //                Transform targetFirePoint = shootHandler.GetCurrentFirePoint();
    //                GameObject instance = Instantiate(muzzleFlash, targetFirePoint);
    //                instance.transform.parent = targetFirePoint.transform;  
    //            }
    //        }
    //    }
    //}


    //[Rpc(SendTo.Everyone)]
    //private void HandleBulletTrailRpc(RpcParams rpcParams = default)
    //{
    //    //TrailRenderer trail = Instantiate(trailRenderer, currentFirePoint.transform);
    //    //trail.transform.parent = objectDump.transform;
    //    //StartCoroutine(BulletTrailCoroutine(trail, currentFirePoint.transform.forward));
    //}




    ////ig in the futurue ill object pool this 
    //[Rpc(SendTo.Everyone)]
    //private void HandleMuzzleFlashRpc(Vector3 pos, Quaternion rot)
    //{
    //    GameObject instance = Instantiate(muzzleFlash, pos, rot);

    //}








    //[Rpc(SendTo.Server)]
    //private void HandleRaycastCheckRpc(Vector2 mousePosition)
    //{
    //    Ray ray = Camera.main.ScreenPointToRay(mousePosition);
    //    RaycastHit hit;

    //    if (Physics.Raycast(ray, out hit, shootRaycastDistance, shootableLayerMask))
    //    {
    //        Debug.Log("Hit: " + hit.collider.name);


    //        //TODO: DAMAGE CALCS HERE 

    //        NetworkEnemyHandler.Instance.HandleEnemyTakeDamage(hit.collider.gameObject.GetComponent<EnemyVisual>(), 10); 



    //        //Enemy enemyRef = hit.collider.gameObject.GetComponent<Enemy>();
    //        //if (enemyRef != null)
    //        //{
    //        //    enemyRef.TakeDamage(currentGunContainer.gunData.damage);
    //        //    impluseSource.GenerateImpulse();
    //        //}
    //    }
    //}




    //private void HandleMouseRaycastShoot()
    //{
    //    Vector2 mousePosition = InputManager.currentMousePosition;
    //    Ray ray = Camera.main.ScreenPointToRay(mousePosition);
    //    RaycastHit hit;

    //    if (Physics.Raycast(ray, out hit, shootRaycastDistance, shootableLayerMask))
    //    {
    //        Debug.Log("Hit: " + hit.collider.name);

    //        //Enemy enemyRef = hit.collider.gameObject.GetComponent<Enemy>();
    //        //if (enemyRef != null)
    //        //{
    //        //    enemyRef.TakeDamage(currentGunContainer.gunData.damage);
    //        //    impluseSource.GenerateImpulse();
    //        //}
    //    }
    //}



    //private void OnFireWeapon()
    //{

    //    //make this more readable pls, can combine current ammo and weapon fire rate into 1 bool sure 
    //    if (isWeaponFiring || gunContainer == null || currentGunAmmo == 0 || !isGunActive)
    //        return;

    //    fireWeaponCoroutine = FireWeaponCoroutine();
    //    StartCoroutine(fireWeaponCoroutine);
    //    currentGunAmmo--;
    //    isWeaponFiring = true;
    //    Debug.Log($"SHOOT CURR AMMO: {currentGunAmmo}");

    //    if (currentGunAmmo == 0 && reloadWeaponCoroutine == null)
    //    {
    //        reloadWeaponCoroutine = ReloadWeaponCoroutine();
    //        StartCoroutine(reloadWeaponCoroutine);
    //    }

    //    HandleMouseRaycastShoot();
    //    HandleMuzzleFlash();
    //    HandleBulletTrail();

    //    HandleRecoil();
    //}



    //private void HandleMouseRaycastShoot()
    //{
    //    Vector2 mousePosition = Mouse.current.position.ReadValue();
    //    Ray ray = Camera.main.ScreenPointToRay(mousePosition);
    //    RaycastHit hit;

    //    if (Physics.Raycast(ray, out hit, shootRaycastDistance, enemyLayerMask))
    //    {
    //        //Debug.Log("Hit: " + hit.collider.name);

    //        Enemy enemyRef = hit.collider.gameObject.GetComponent<Enemy>();
    //        if (enemyRef != null)
    //        {
    //            enemyRef.TakeDamage(currentGunContainer.gunData.damage);
    //            impluseSource.GenerateImpulse();
    //        }
    //    }
    //}


    private void OnToggleGunStatus(bool shouldEnableGun)
    {
        if (!IsOwner || gunContainer == null)
            return; 

        isGunActive = shouldEnableGun;

        gunContainer.gunObject.gameObject.SetActive(isGunActive);
    }

    ////ig in the futurue ill object pool this 
    //private void HandleMuzzleFlash()
    //{
    //    GameObject instance = Instantiate(muzzleFlash, currentFirePoint.transform);
    //}

    //private void HandleBulletTrail()
    //{
    //    TrailRenderer trail = Instantiate(trailRenderer, currentFirePoint.transform);
    //    trail.transform.parent = objectDump.transform;
    //    StartCoroutine(BulletTrailCoroutine(trail, currentFirePoint.transform.forward));
    //}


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
        currentGunAmmo--;
        isWeaponFiring = true;
        Debug.Log($"SHOOT CURR AMMO: {currentGunAmmo}");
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


    private void OnWeaponChanged(GUNTYPE gunType)
    {
        if (IsServer)
            HandleWeaponChange(gunType);
        else
            OnWeaponChangedClientRpc(gunType);

    }

    [Rpc(SendTo.ClientsAndHost)]
    private void OnWeaponChangedClientRpc(GUNTYPE gunType)
    {
        if (IsServer)
            return;

        Debug.Log("CLIENT RECIEVED TS");
        HandleWeaponChange(gunType);
    }

    private void HandleWeaponChange(GUNTYPE gunType)
    {

        currentGunType = gunType;
        gunContainer = weaponContainer.GetGunContainer(gunType);
        currentGunAmmo = gunContainer.gunData.magazineAmmo;

        foreach (Transform child in gunContainer.gunObject.transform)
        {
            if (child.tag == pivotPointTag)
            {
                currentGunPivotPoint = child.gameObject;
                break;
            }
        }

        if (currentGunPivotPoint != null)
        {
            foreach (Transform child in currentGunPivotPoint.transform)
            {
                if (child.tag == firepointTag)
                {
                    currentFirePoint = child.gameObject;
                }
            }
        }
    }




    //private void OnWeaponChanged(GunReferenceContainer newContainer)
    //{
    //    if (IsServer)
    //        HandleWeaponChange(newContainer);
    //    else 
    //        OnWeaponChangedClientRpc(newContainer);
    //}

    //[Rpc(SendTo.ClientsAndHost)]
    //private void OnWeaponChangedClientRpc(GunReferenceContainer newContainer)
    //{
    //    if (!IsServer)
    //        return;

    //    HandleWeaponChange(newContainer); 
    //}

    //private void HandleWeaponChange(GunReferenceContainer newContainer)
    //{
    //    gunContainer = newContainer;
    //    currentGunAmmo = gunContainer.gunData.magazineAmmo;

    //    foreach (Transform child in gunContainer.gunObject.transform)
    //    {
    //        if (child.tag == pivotPointTag)
    //        {
    //            currentGunPivotPoint = child.gameObject;
    //            break;
    //        }
    //    }

    //    if (currentGunPivotPoint != null)
    //    {
    //        foreach (Transform child in currentGunPivotPoint.transform)
    //        {
    //            if (child.tag == firepointTag)
    //            {
    //                currentFirePoint = child.gameObject;
    //            }
    //        }
    //    }
    //}


    //private void OnWeaponChanged(GunReferenceContainer newContainer)
    //{

    //    if (!IsOwner)
    //        return; 

    //    gunContainer = newContainer;
    //    currentGunAmmo = gunContainer.gunData.magazineAmmo;

    //    foreach (Transform child in gunContainer.gunObject.transform)
    //    {
    //        if (child.tag == pivotPointTag)
    //        {
    //            currentGunPivotPoint = child.gameObject;
    //            break;
    //        }
    //    }

    //    if (currentGunPivotPoint != null)
    //    {
    //        foreach (Transform child in currentGunPivotPoint.transform)
    //        {
    //            if (child.tag == firepointTag)
    //            {
    //                currentFirePoint = child.gameObject;
    //            }
    //        }
    //    }
    //}


    //private void OnWeaponChanged(GunReferenceContainer newContainer)
    //{
    //    gunContainer = newContainer;
    //    currentGunAmmo = gunContainer.gunData.magazineAmmo; 

    //    foreach(Transform child in gunContainer.gunObject.transform)
    //    {
    //        if (child.tag == firepointTag)
    //        {
    //            currentFirePoint = child.gameObject; 
    //        }
    //        else if (child.tag == pivotPointTag)
    //        {
    //            currentGunPivotPoint = child.gameObject;
    //        }
    //    }
    //}

}













//using System.Collections;
//using UnityEngine;

//public class GunShootingManager : MonoBehaviour
//{

//    //ig for now i will put this trail thingy here but see how ig 
//    [Header("References")]
//    [SerializeField] private TrailRenderer trailRenderer;
//    [SerializeField] private GameObject muzzleFlash;

//    //For now temp till i do object pooling 
//    [SerializeField] private GameObject objectDump; 



//    [Header("Gun Settings")]
//    [SerializeField] private float shootRaycastDistance = 80f;
//    [SerializeField] private float autoReloadTime = 0.3f;
//    [SerializeField] private float trailSpeed = 15;

//    [Header("Other Settings")]
//    [SerializeField] private LayerMask shootableLayerMask;
//    [SerializeField] private string firepointTag;
//    [SerializeField] private string pivotPointTag;

//    //TEMP 
//    private float gunRecoilStrength = 0.6f;
//    private float recoilRecoverySpeed = 20f;

//    private GunReferenceContainer gunContainer; 
//    private bool isWeaponFiring = false;
//    private GameObject currentFirePoint; 
//    private GameObject currentGunPivotPoint; 

//    private IEnumerator fireWeaponCoroutine = null;
//    private IEnumerator reloadWeaponCoroutine = null;

//    private int currentGunAmmo = 0;
//    private bool isGunActive = true; 


//    private void OnEnable()
//    {
//        InputManager.onLeftMouseHold += OnFireWeapon;
//        GunManager.onChangedGun += OnWeaponChanged;
//        GunManager.onEnableGun += OnToggleGunStatus; 
//    }

//    private void OnDisable()
//    {
//        InputManager.onLeftMouseHold -= OnFireWeapon;
//        GunManager.onChangedGun -= OnWeaponChanged;
//        GunManager.onEnableGun -= OnToggleGunStatus;

//    }

//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {


//        if (gunContainer == null || gunContainer.gunObject == null)
//            return; 

//        //to make nicer 

//        Vector3 newRotation = Vector3.zero;

//        Vector3 cameraForward = Camera.main.transform.forward;
//        Vector3 camPosition = Camera.main.transform.position;
//        Vector3 planePos = camPosition + cameraForward * 20;

//        Plane plane = new Plane(cameraForward, planePos);
//        Ray ray = Camera.main.ScreenPointToRay(InputManager.currentMousePosition);
//        if (plane.Raycast(ray, out float distance))
//        {
//            Vector3 worldMousePos = ray.GetPoint(distance);
//            newRotation = (worldMousePos - gunContainer.gunObject.transform.position).normalized;
//        }

//        currentGunPivotPoint.transform.rotation = Quaternion.LookRotation(newRotation);


//        currentGunPivotPoint.transform.localPosition = Vector3.Lerp(currentGunPivotPoint.transform.localPosition, Vector3.zero, Time.deltaTime * recoilRecoverySpeed);

//        //gunContainer.gunObject.transform.rotation = Quaternion.LookRotation(newRotation);

//    }

//    private void OnFireWeapon() {

//        //make this more readable pls, can combine current ammo and weapon fire rate into 1 bool sure 
//        if (isWeaponFiring || gunContainer == null || currentGunAmmo == 0 || !isGunActive)
//            return;

//        fireWeaponCoroutine = FireWeaponCoroutine(); 
//        StartCoroutine(fireWeaponCoroutine);
//        currentGunAmmo--;
//        isWeaponFiring = true;
//        Debug.Log($"SHOOT CURR AMMO: {currentGunAmmo}");

//        if (currentGunAmmo == 0 && reloadWeaponCoroutine == null)
//        {
//            reloadWeaponCoroutine = ReloadWeaponCoroutine();
//            StartCoroutine(reloadWeaponCoroutine);
//        }

//        HandleMouseRaycastShoot();
//        HandleMuzzleFlash(); 
//        HandleBulletTrail();

//        HandleRecoil();
//    }




//    private void HandleRecoil()
//    {

//        Vector3 localBackwards = -currentGunPivotPoint.transform.forward;
//        Vector3 parentLocalBackward = gunContainer.gunObject.transform.InverseTransformDirection(localBackwards);
//        Vector3 kickbackPosition = currentGunPivotPoint.transform.localPosition + parentLocalBackward * gunRecoilStrength;
//        currentGunPivotPoint.transform.localPosition = kickbackPosition;
//    }

//    private void HandleMouseRaycastShoot()
//    {
//        Vector2 mousePosition = InputManager.currentMousePosition; 
//        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
//        RaycastHit hit;

//        if (Physics.Raycast(ray, out hit, shootRaycastDistance, shootableLayerMask))
//        {
//            Debug.Log("Hit: " + hit.collider.name);

//            //Enemy enemyRef = hit.collider.gameObject.GetComponent<Enemy>();
//            //if (enemyRef != null)
//            //{
//            //    enemyRef.TakeDamage(currentGunContainer.gunData.damage);
//            //    impluseSource.GenerateImpulse();
//            //}
//        }
//    }

//    //private void HandleMouseRaycastShoot()
//    //{
//    //    Vector2 mousePosition = Mouse.current.position.ReadValue();
//    //    Ray ray = Camera.main.ScreenPointToRay(mousePosition);
//    //    RaycastHit hit;

//    //    if (Physics.Raycast(ray, out hit, shootRaycastDistance, enemyLayerMask))
//    //    {
//    //        //Debug.Log("Hit: " + hit.collider.name);

//    //        Enemy enemyRef = hit.collider.gameObject.GetComponent<Enemy>();
//    //        if (enemyRef != null)
//    //        {
//    //            enemyRef.TakeDamage(currentGunContainer.gunData.damage);
//    //            impluseSource.GenerateImpulse();
//    //        }
//    //    }
//    //}


//    private void OnToggleGunStatus(bool shouldEnableGun)
//    {
//        isGunActive = shouldEnableGun;

//        gunContainer.gunObject.gameObject.SetActive(isGunActive); 
//    }

//    //ig in the futurue ill object pool this 
//    private void HandleMuzzleFlash()
//    {
//        GameObject instance = Instantiate(muzzleFlash, currentFirePoint.transform);
//    }

//    private void HandleBulletTrail()
//    {
//        TrailRenderer trail = Instantiate(trailRenderer, currentFirePoint.transform);
//        trail.transform.parent = objectDump.transform; 
//        StartCoroutine(BulletTrailCoroutine(trail, currentFirePoint.transform.forward));
//    }


//    private IEnumerator BulletTrailCoroutine(TrailRenderer trail, Vector3 direction)
//    {
//        float timer = 0;
//        while (timer < 1)
//        {
//            trail.transform.position += direction * trailSpeed * timer;
//            timer += Time.deltaTime / trail.time;
//            yield return null;
//        }

//        Destroy(trail.gameObject, trail.time);
//    }


//    private IEnumerator FireWeaponCoroutine()
//    {

//        yield return new WaitForSeconds(gunContainer.gunData.fireRate);
//        isWeaponFiring = false;
//        fireWeaponCoroutine = null;
//    }

//    private IEnumerator ReloadWeaponCoroutine()
//    {
//        yield return new WaitForSeconds(autoReloadTime);
//        currentGunAmmo = gunContainer.gunData.magazineAmmo;
//        reloadWeaponCoroutine = null; 
//    }


//    private void OnWeaponChanged(GunReferenceContainer newContainer)
//    {
//        gunContainer = newContainer;
//        currentGunAmmo = gunContainer.gunData.magazineAmmo;

//        foreach (Transform child in gunContainer.gunObject.transform)
//        {
//            if (child.tag == pivotPointTag)
//            {
//                currentGunPivotPoint = child.gameObject;
//                break;  
//            }
//        }

//        if (currentGunPivotPoint != null)
//        {
//            foreach (Transform child in currentGunPivotPoint.transform)
//            {
//                if (child.tag == firepointTag)
//                {
//                    currentFirePoint = child.gameObject;
//                }
//            }
//        }


//    }


//    //private void OnWeaponChanged(GunReferenceContainer newContainer)
//    //{
//    //    gunContainer = newContainer;
//    //    currentGunAmmo = gunContainer.gunData.magazineAmmo; 

//    //    foreach(Transform child in gunContainer.gunObject.transform)
//    //    {
//    //        if (child.tag == firepointTag)
//    //        {
//    //            currentFirePoint = child.gameObject; 
//    //        }
//    //        else if (child.tag == pivotPointTag)
//    //        {
//    //            currentGunPivotPoint = child.gameObject;
//    //        }
//    //    }
//    //}

//}
