using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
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


    [Header("Gun")]
    [SerializeField] private GUNTYPE startingType;



    [Header("Guns")]
    [SerializeField] private List<GunReferenceContainer> containerList;


    //public static Action<GunReferenceContainer> onChangedGun;

    public static Action<GUNTYPE> onChangedGun;
    public static Action<bool> onEnableGun;




    //[Header("Gun Model Settings")]
    //[SerializeField] private float gunPositionLerpFactor;
    //[SerializeField] private float gunRotationLerpFactor;
    //[SerializeField] private float gunRecoilStrength;


    //private Transform gunShot;

    private int currentGunAmmo;

    private Transform currentFirePoint;
    private Transform currentGunModel;
    private GUNTYPE currentType;





    private void OnEnable()
    {
        CarManager.onCarModeChanged += OnCarModeChanged;
        ReadyCoordinator.onEveryoneReady += OnPlayersSpawned;
        //GameManager.onAllPlayersSpawned += OnPlayersSpawned;
        //NetworkPlayerSpawner.onAllPlayersSpawned += OnPlayersSpawned;
    }

    private void OnDisable()
    {
        CarManager.onCarModeChanged -= OnCarModeChanged;
        ReadyCoordinator.onEveryoneReady -= OnPlayersSpawned;

        //GameManager.onAllPlayersSpawned -= OnPlayersSpawned;
        //NetworkPlayerSpawner.onAllPlayersSpawned -= OnPlayersSpawned;

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        //StartCoroutine(TemporaryWaitingForClients());

        //currentType = GUNTYPE.AK47;
        //ChangeGun(startingType);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnPlayersSpawned()
    {
        currentType = GUNTYPE.AK47;
        ChangeGun(startingType);
    }

    //Currently, this is set up for all players to have the same gun
    private void ChangeGun(GUNTYPE gunType)
    {

        if (NetworkManager.Singleton == null)
            return;

        GunReferenceContainer refContainer = null;

        foreach(GameObject player in GameManager.Instance.playersReference.Values)
        {
            if (player.TryGetComponent<NetworkWeaponContainer>(out NetworkWeaponContainer container))
            {

                if (container == null)
                    Debug.Log("IDK WHY NULL");
                container.ToggleGunVisibility(gunType);
            }

            if (refContainer == null)
                refContainer = container.GetGunContainer(gunType);
        }


        /// 21/11 LEGIT, I HAVE NO IDEA WHY TF THIS CONNECTEDCLIENTS DONT WORK IM GETTING ROBBED    
        //foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClients.Values)
        //{
        //    if (client.PlayerObject == null)
        //        Debug.Log("PLAYER NULL");

        //    if (client.PlayerObject.TryGetComponent<NetworkWeaponContainer>(out NetworkWeaponContainer container))
        //    {

        //        if (container == null)
        //            Debug.Log("IDK WHY NULL");
        //        container.ToggleGunVisibility(gunType);
        //    }

        //    if (refContainer == null)
        //        refContainer = container.GetGunContainer(gunType);
        //}

        onChangedGun?.Invoke(refContainer.gunData.type);


        //onChangedGun?.Invoke(refContainer);

    }


    ////Currently, this is set up for all players to have the same gun
    //private void ChangeGun(GUNTYPE gunType)
    //{

    //    if (NetworkManager.Singleton == null)
    //        return;

    //    GunReferenceContainer refContainer = null;
    //    foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClients.Values)
    //    {
    //        if (client.PlayerObject == null)    
    //            Debug.Log("PLAYER NULL");

    //        if (client.PlayerObject.TryGetComponent<NetworkWeaponContainer>(out NetworkWeaponContainer container))
    //        {

    //            if (container == null)
    //                Debug.Log("IDK WHY NULL");
    //            container.ToggleGunVisibility(gunType);
    //        }

    //        if (refContainer == null)
    //            refContainer = container.GetGunContainer(gunType);
    //    }

    //    onChangedGun?.Invoke(refContainer.gunData.type);


    //    //onChangedGun?.Invoke(refContainer);

    //}


    ////temp cos i got no menu manager yet so ye
    //private IEnumerator TemporaryWaitingForClients()
    //{
    //    float pollingCount = 10;
    //    float pollTimer = 0;
    //    int requiredClient = TEMPORARY_GetPlayerRef.TotalClientsRequired;


    //    while (pollTimer < pollingCount) 
    //    {
    //        if (NetworkManager.Singleton != null)
    //        {
    //            if (requiredClient == NetworkManager.Singleton.ConnectedClients.Count)
    //                break;
    //        }
    //        pollTimer += Time.deltaTime;
    //        yield return null;
    //    }

    //    currentType = GUNTYPE.AK47;
    //    ChangeGun(startingType);

    //}



    ////Currently, this is set up for all players to have the same gun
    //private void ChangeGun(GUNTYPE gunType)
    //{

    //    if (NetworkManager.Singleton == null)
    //        return;

    //    GunReferenceContainer refContainer = null;
    //    foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClients.Values)
    //    {
    //        if (client.PlayerObject == null)
    //            Debug.Log("PLAYER NULL");

    //        if (client.PlayerObject.TryGetComponent<NetworkWeaponContainer>(out NetworkWeaponContainer container)){

    //            if (container == null)
    //                Debug.Log("IDK WHY NULL");
    //            container.ToggleGunVisibility(gunType); 
    //        }

    //        if (refContainer == null)
    //            refContainer = container.GetGunContainer(gunType); 
    //    }

    //    onChangedGun?.Invoke(refContainer.gunData.type);


    //    //onChangedGun?.Invoke(refContainer);

    //}



    //private void ChangeGun(GUNTYPE gunType)
    //{
    //    bool isValidGun = gunMap.TryGetValue(gunType, out GunReferenceContainer newGunContainer);
    //    GUNTYPE previousType = currentType; 
    //    if (isValidGun)
    //    {
    //        if (gunMap.TryGetValue(previousType, out GunReferenceContainer oldGunContainer))
    //            oldGunContainer.gunObject.SetActive(false);

    //        currentType = gunType;
    //        currentGunAmmo = newGunContainer.gunData.magazineAmmo;
    //        newGunContainer.gunObject.gameObject.SetActive(true); 
    //        //currentGunModel = newGunContainer.container.transform.Find("Model");
    //        //currentFirePoint = currentGunModel.Find("FirePoint");


    //        onChangedGun?.Invoke(newGunContainer);
    //    }
    //}


    private void OnCarModeChanged(CARMODE carMode)
    {
        if (carMode == CARMODE.AUTO_DRIVE)
        {
            onEnableGun?.Invoke(true);
        }
        else if (carMode == CARMODE.PLAYER_DRIVE)
        {
            onEnableGun?.Invoke(false);
        }
    }






    
}
