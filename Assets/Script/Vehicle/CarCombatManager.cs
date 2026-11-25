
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


    [Header("Position Setting")]
    [SerializeField] private float playerSideBySideOffset; 


    [Header("Position List")]
    [SerializeField] private List<CombatPosition> combatPositionsList;

    public static Action<GameObject> OnCombatPositionSet;

    private GameObject playerReference;
    private IEnumerator searchForPlayerCoroutine;

    private GameObject currentCombatPosition = null;


    private void Start()
    {
        positionReference.Initialize();

        searchForPlayerCoroutine = SearchForPlayerCoroutine();
        StartCoroutine(searchForPlayerCoroutine);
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
            if (positionReference.dictionary.TryGetValue(signalContainer.id, out COMBATPOS value))
            {
                //Cos of owner network transform need to do urself
                if (IsServer)
                    SetPlayerLocation(value);
                else
                    SetPlayerLocation(value);

                //SetClientLocationRpc(value.ToString()); 
            }
        }
        else if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        {

        }
    }

    // 25/11 NO LONDGER NEED CHANGE IT BRUH 
    private IEnumerator SearchForPlayerCoroutine()
    {

        bool isPlayerFound = false;

        while (!isPlayerFound)
        {
            if (playerReference == null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                if (NetworkManager.Singleton.LocalClient != null && NetworkManager.Singleton.LocalClient.PlayerObject != null)
                {
                    playerReference = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
                    Debug.Log("Found local player: " + playerReference.name);
                    isPlayerFound = true;
                }
            }
            yield return null;
        }
    }


    public void SetPlayerLocation(COMBATPOS combatType)
    {

        GameObject targetPosition = null;

        foreach (CombatPosition comb in combatPositionsList)
        {
            if (comb.type == combatType)
            {
                targetPosition = comb.position;
                break;
            }
        }

        //Gonna always put the host left and client right 
        //Since i checked transform local in the network transform, needa use the local stuff 
        if (targetPosition != null && playerReference.TryGetComponent<NetworkTransform>(out NetworkTransform netTransform))
        {
            Vector3 finalPosition = targetPosition.transform.localPosition;

            Debug.Log("TOTAL COOUT:  " + GameManager.Instance.TotalPlayerCount);

            if (GameManager.Instance.TotalPlayerCount == 2)
            {
                finalPosition = targetPosition.transform.localPosition + targetPosition.transform.right * playerSideBySideOffset;

                if (IsServer)
                    finalPosition = targetPosition.transform.localPosition + targetPosition.transform.right * -playerSideBySideOffset;
            }

            netTransform.Teleport(finalPosition, targetPosition.transform.localRotation, playerReference.transform.localScale);

            currentCombatPosition = targetPosition; 
            //set locally for camera 
            OnCombatPositionSet?.Invoke(targetPosition);
        }

    }


    public GameObject GetCurrentCombatPosition()
    {
        return currentCombatPosition; 
    }

}


