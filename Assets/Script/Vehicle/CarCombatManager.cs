using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;



[System.Serializable]
public class CombatPosition
{
    public COMBATPOS type;
    public GameObject position; 
}


public class CarCombatManager : MonoBehaviour
{

    [Header("Reference")]
    [SerializeField] private CombatPositionReference positionReference;

    [SerializeField] private List<CombatPosition> combatPositionsList;


    private GameObject playerReference; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerReference = GameObject.FindGameObjectWithTag("Player");

        positionReference.Initialize(); 

        if (playerReference == null)
            Debug.LogError("PLAYER NOT FOUND"); 
    }

    // Update is called once per frame
    void Update()
    {


    }

    public void OnSignalRecieved(SignalContainer signalContainer)
    {
        if (signalContainer.type == GAMESIGNALTYPE.START_SECTION)
        {
            if (positionReference.dictionary.TryGetValue(signalContainer.id, out COMBATPOS value)){
                SetPlayerLocation(value); 
            }

        }
        else if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        {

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

        if (targetPosition != null)
        {
            playerReference.transform.parent = transform;
            playerReference.transform.position = targetPosition.transform.position;


            //works for now 
            playerReference.GetComponent<PlayerManager>().RotateEntireBody(targetPosition.transform.eulerAngles);
            //playerReference.transform.rotation = Quaternion.Euler(targetPosition.transform.eulerAngles);

        }
    }
}
