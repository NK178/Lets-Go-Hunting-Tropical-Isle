
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;



[System.Serializable]
public class CombatPosition
{
    public COMBATPOS type;
    public GameObject position;
}


public class CarCombatManager : NetworkBehaviour
{

    [Header("Reference")]
    [SerializeField] private CombatPositionReference positionReference;
    [SerializeField] private GameObject cameraRefTransform; 

    [Header("Position Setting")]
    [SerializeField] private float playerSideBySideOffset; 


    [Header("Position List")]
    [SerializeField] private List<CombatPosition> combatPositionsList;

    public static Action<GameObject> OnCombatPositionSet;

    //public static Action<float> OnCombatCameraUpdateRotation; 

    private GameObject playerReference;
    private IEnumerator searchForPlayerCoroutine;

    private GameObject currentCombatPosition = null;


    private void OnEnable()
    {
        ReadyCoordinator.onEveryoneReady += OnPlayersSpawned;

    }

    private void OnDisable()
    {
        ReadyCoordinator.onEveryoneReady -= OnPlayersSpawned;
    }

    private void Start()
    {
        positionReference.Initialize();

        //searchForPlayerCoroutine = SearchForPlayerCoroutine();
        //StartCoroutine(searchForPlayerCoroutine);
    }

    // Update is called once per frame
    void Update()
    {


    }

    ///set position locally 
    public void OnSignalRecieved(SignalContainer signalContainer)
    {
        if (signalContainer.type == GAMESIGNALTYPE.START_SECTION || signalContainer.type == GAMESIGNALTYPE.MID_SECTION)
        {
            if (positionReference.dictionary.TryGetValue(signalContainer.id, out CombatPositionData combatData))
            {
                //float rotation = posData.yawRotation; 
                //Cos of owner network transform need to do urself
                if (IsServer)
                    SetPlayerLocation(combatData);
                else
                    SetPlayerLocation(combatData);

                //SetClientLocationRpc(value.ToString()); 
            }
        }
        else if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        {

        }
    }

    public void SetPlayerLocation(CombatPositionData combatData)
    {

        GameObject targetPosition = null;
        CombatPosition combatPos = null; 
        foreach (CombatPosition comb in combatPositionsList)
        {
            if (comb.type == combatData.combatPos)
            {
                targetPosition = comb.position;
                combatPos = comb; 
                break;
            }
        }

        //Gonna always put the host left and client right 
        //Since i checked transform local in the network transform, needa use the local stuff 
        if (targetPosition != null && playerReference.TryGetComponent<NetworkTransform>(out NetworkTransform netTransform))
        {
            Vector3 finalPosition = targetPosition.transform.localPosition;

            if (GameManager.Instance.IsGameSinglePlayer())
            {
                finalPosition = targetPosition.transform.localPosition + targetPosition.transform.right * playerSideBySideOffset;

                if (IsServer)
                    finalPosition = targetPosition.transform.localPosition + targetPosition.transform.right * -playerSideBySideOffset;
            }

            //Quaternion targetLocalRotation = targetPosition.transform.localRotation;

            //if (combatPos.yawRotation != 0f)
            //    targetLocalRotation = targetLocalRotation * Quaternion.Euler(0f, combatPos.yawRotation, 0f);

            //targetPosition.transform.localRotation = targetLocalRotation;

            //Quaternion worldYaw = Quaternion.Euler(0f, combatPos.yawRotation, 0f);
            //Transform parent = targetPosition.transform.parent;

            //Quaternion targetLocalRotation = Quaternion.Inverse(parent.rotation) * worldYaw;

            //= parent != null
            //? Quaternion.Inverse(parent.rotation) * worldYaw
            //: worldYaw;

            
            

            //Quaternion rotation = targetPosition.transform.localRotation;

            //if (combatData.yawRotation != 0f)
            //{
            //    rotation *= Quaternion.Euler(combatData.yawRotation, 0f, 0f);
            //}

            //Debug.Log("ROT: " + combatData.yawRotation);


            netTransform.Teleport(finalPosition, targetPosition.transform.localRotation, playerReference.transform.localScale);

            currentCombatPosition = targetPosition;

            cameraRefTransform.transform.position = targetPosition.transform.position; 
            cameraRefTransform.transform.rotation = targetPosition.transform.rotation * Quaternion.Euler(combatData.yawRotation,0,0); 


            //set locally for camera 
            OnCombatPositionSet?.Invoke(currentCombatPosition);

        }

    }





    //public void SetPlayerLocation(COMBATPOS combatType)
    //{

    //    GameObject targetPosition = null;

    //    foreach (CombatPosition comb in combatPositionsList)
    //    {
    //        if (comb.type == combatType)
    //        {
    //            targetPosition = comb.position;
    //            break;
    //        }
    //    }

    //    //Gonna always put the host left and client right 
    //    //Since i checked transform local in the network transform, needa use the local stuff 
    //    if (targetPosition != null && playerReference.TryGetComponent<NetworkTransform>(out NetworkTransform netTransform))
    //    {
    //        Vector3 finalPosition = targetPosition.transform.localPosition;

    //        Debug.Log("TOTAL COOUT:  " + GameManager.Instance.TotalPlayerCount);

    //        if (GameManager.Instance.TotalPlayerCount == 2)
    //        {
    //            finalPosition = targetPosition.transform.localPosition + targetPosition.transform.right * playerSideBySideOffset;

    //            if (IsServer)
    //                finalPosition = targetPosition.transform.localPosition + targetPosition.transform.right * -playerSideBySideOffset;
    //        }

    //        netTransform.Teleport(finalPosition, targetPosition.transform.localRotation, playerReference.transform.localScale);

    //        currentCombatPosition = targetPosition; 
    //        //set locally for camera 
    //        OnCombatPositionSet?.Invoke(targetPosition);
    //    }

    //}


    public GameObject GetCurrentCombatPosition()
    {
        return currentCombatPosition; 
    }


    private void OnPlayersSpawned()
    {
        if (GameManager.Instance == null)
            return;

        CLIENT_TYPE clientType = CLIENT_TYPE.HOST;
        if (NetworkManager.Singleton.IsServer)
            clientType = CLIENT_TYPE.HOST;
        else
            clientType = CLIENT_TYPE.CLIENT;
        playerReference = GameManager.Instance.GetPlayer(clientType);

    }


    //// 25/11 NO LONDGER NEED CHANGE IT BRUH 
    //private IEnumerator SearchForPlayerCoroutine()
    //{

    //    bool isPlayerFound = false;

    //    while (!isPlayerFound)
    //    {
    //        if (playerReference == null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
    //        {
    //            if (NetworkManager.Singleton.LocalClient != null && NetworkManager.Singleton.LocalClient.PlayerObject != null)
    //            {
    //                playerReference = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
    //                Debug.Log("Found local player: " + playerReference.name);
    //                isPlayerFound = true;
    //            }
    //        }
    //        yield return null;
    //    }
    //}


}


