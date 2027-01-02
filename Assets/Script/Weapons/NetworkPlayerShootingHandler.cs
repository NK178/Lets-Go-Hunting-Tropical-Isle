using System;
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

    //public static Action<ulong, int> OnBulletCountUpdated; 

    public static Action<int> OnBulletCountUpdated;

    public static Action onWeaponFired; 
    public static Action onEnemyHit; 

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


    private void OnFireWeapon()
    {

        if (!IsOwner)
            return;

        //make this more readable pls, can combine current ammo and weapon fire rate into 1 bool sure 
        if (isWeaponFiring || gunContainer == null || currentGunAmmo == 0 || !isGunActive)
            return;

        fireWeaponCoroutine = FireWeaponCoroutine();
        StartCoroutine(fireWeaponCoroutine);

        OnBulletCountUpdated?.Invoke(currentGunAmmo);

        if (currentGunAmmo == 0 && reloadWeaponCoroutine == null)
        {
            reloadWeaponCoroutine = ReloadWeaponCoroutine();
            StartCoroutine(reloadWeaponCoroutine);

        }


        //HandleRaycastCheckRpc(InputManager.currentMousePosition);

        Ray ray = Camera.main.ScreenPointToRay(InputManager.currentMousePosition);
        //HandleRaycastCheckRpc(ray.origin, ray.direction, currentGunType);
        Physics.SyncTransforms();   // colliders are moved in LateUpdate, so sync before aiming

        if (Physics.Raycast(ray, out RaycastHit hit, shootRaycastDistance, shootableLayerMask))
        {

            ////Ugly way to call back but ig it will do for now , need figureout damage as well
            //if (hitbox != null)
            //{
            //    if (hitbox.hitzone == EnemyHitzone.Head)
            //    {

            //    }
            //}

            EnemyHitbox hitbox = hit.collider.GetComponent<EnemyHitbox>();
            byte hitAreaByte = (byte)EnemyHitzone.Body;
            //Ugly way to call back but ig it will do for now , need figureout damage as well
            if (hitbox != null)
            {
                hitAreaByte = (byte)hitbox.hitzone;
            }


            EnemyVisual ev = hit.collider.GetComponentInParent<EnemyVisual>();
            if (ev != null && NetworkEnemyHandler.Instance.TryGetId(ev, out ushort id))
            {
                onEnemyHit?.Invoke(); 
                ReportHitRpc(true, id, hitAreaByte, hit.point - ev.transform.position, hit.point, currentGunType);
            }
            else
                ReportHitRpc(false, 0, hitAreaByte, Vector3.zero, hit.point, currentGunType);
        }
        HandleVisualEffectsRpc();

        HandleRecoilRpc();

        //Called only by owner
        onWeaponFired?.Invoke(); 
    }

    [Rpc(SendTo.Server)]
    private void ReportHitRpc(bool onEnemy, ushort enemyId, byte hitzone, Vector3 offset, Vector3 worldPoint, GUNTYPE gunType, RpcParams rpcParams = default)
    {
        if (onEnemy && gunType != GUNTYPE.NUM_TYPE)
        {
            ulong playerId = rpcParams.Receive.SenderClientId;
            int dmg = weaponContainer.GetGunContainer(gunType).gunData.damage;
            if (NetworkEnemyHandler.Instance.TryGetVisual(enemyId, out EnemyVisual v))
                NetworkEnemyHandler.Instance.HandleEnemyTakeDamage(v, playerId, hitzone, dmg);

        }
        HandleHitFXRpc(onEnemy, enemyId, offset, worldPoint);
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

    private void HandleBulletTrail(Transform targetFirePoint)
    {
        TrailRenderer trail = Instantiate(trailRenderer, targetFirePoint.transform);
        trail.transform.parent = objectDump.transform;
        StartCoroutine(BulletTrailCoroutine(trail, targetFirePoint.transform.forward));
    }


    public Transform GetCurrentFirePoint()
    {
        if (currentFirePoint != null)
            return currentFirePoint.transform;
        else
            return null;
    }


    private void OnToggleGunStatus(bool shouldEnableGun)
    {
        if (!IsOwner || gunContainer == null)
            return; 

        isGunActive = shouldEnableGun;

        gunContainer.gunObject.gameObject.SetActive(isGunActive);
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
        currentGunAmmo--;
        isWeaponFiring = true;


        //Techically shldnt do it, but since its a single gun ill do it dis way 
        //yield return new WaitForSeconds(gunContainer.gunData.fireRate);

        yield return new WaitForSeconds(UpgradeManager.Stats.FireRate);
        isWeaponFiring = false;
        fireWeaponCoroutine = null;
    }

    private IEnumerator ReloadWeaponCoroutine()
    {
        //Techically shldnt do it, but since its a single gun ill do it dis way 
        //yield return new WaitForSeconds(autoReloadTime);

        yield return new WaitForSeconds(UpgradeManager.Stats.ReloadTime);


        //Techically shldnt do it, but since its a single gun ill do it dis way 
        //currentGunAmmo = gunContainer.gunData.magazineAmmo;
        currentGunAmmo = UpgradeManager.Stats.MagazineSize; 

        reloadWeaponCoroutine = null;
        OnBulletCountUpdated?.Invoke(currentGunAmmo);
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

}






