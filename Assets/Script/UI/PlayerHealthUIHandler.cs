using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUIHandler : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private RectTransform ownerBase;
    [SerializeField] private RectTransform otherBase;

    [SerializeField] private Image ownerHealth;
    [SerializeField] private Image otherHealth;

    [Header("Settings")]
    [SerializeField] private float healthBarOffsetLeft; 

    private int maxHealth;

    private Vector2 centerAnchoredPos;
    private Vector2 rightSideAnchoredPos; 

    private void OnEnable()
    {
        UIEventBus.onHealthChanged += OnHealthChanged;
        ReadyCoordinator.onEveryoneReady += OnPlayersSpawned;
        //GameManager.onAllPlayersSpawned += OnPlayersSpawned;
        //NetworkPlayerSpawner.onAllPlayersSpawned += OnPlayersSpawned;

    }

    private void OnDisable()
    {
        UIEventBus.onHealthChanged -= OnHealthChanged;
        ReadyCoordinator.onEveryoneReady -= OnPlayersSpawned;

        //GameManager.onAllPlayersSpawned -= OnPlayersSpawned;

        //NetworkPlayerSpawner.onAllPlayersSpawned -= OnPlayersSpawned;

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = 100;
        centerAnchoredPos = ownerBase.anchoredPosition; 
        rightSideAnchoredPos = otherBase.anchoredPosition;

        ownerBase.gameObject.SetActive(false);
        otherBase.gameObject.SetActive(false);


        //StartCoroutine(TemporarySyncClientsCoroutine(10f));

    }

    private void OnPlayersSpawned()
    {
        if (GameManager.Instance.TotalPlayerCount == 2)
        {
            otherBase.gameObject.SetActive(true);
            ownerBase.gameObject.SetActive(true);

            otherBase.anchoredPosition = rightSideAnchoredPos;
            ownerBase.anchoredPosition = new Vector2(rightSideAnchoredPos.x - healthBarOffsetLeft, rightSideAnchoredPos.y);
            //Client 
        }
        //Single 
        else
        {
            ownerBase.gameObject.SetActive(true);
            otherBase.gameObject.SetActive(false);

        }
    }

    //private IEnumerator TemporarySyncClientsCoroutine(float time)
    //{
    //    float timer = 0f;
    //    int neededPlayerCounts = TEMPORARY_GetPlayerRef.TotalClientsRequired;
    //    bool isPlayersConnected = false; 

    //    while (timer < time)
    //    {
    //        if (NetworkManager.Singleton != null)
    //        {
    //            if (NetworkManager.Singleton.ConnectedClients.Count == neededPlayerCounts)
    //            {
    //                isPlayersConnected = true; 
    //            }
    //        }


    //        if (isPlayersConnected)
    //        {
    //            //Multiplayer 
    //            if (neededPlayerCounts == 2)
    //            {
    //                otherBase.gameObject.SetActive(true);
    //                ownerBase.gameObject.SetActive(true);

    //                otherBase.anchoredPosition = rightSideAnchoredPos;
    //                ownerBase.anchoredPosition = new Vector2(rightSideAnchoredPos.x - healthBarOffsetLeft, rightSideAnchoredPos.y);
    //                //Client 
    //            }
    //            //Single 
    //            else
    //            {
    //                ownerBase.gameObject.SetActive(true);
    //                otherBase.gameObject.SetActive(false);

    //            }
    //        }
    //        yield return null; 
    //    }
    //}

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnHealthChanged(CLIENT_TYPE clientType, int health)
    {
        Debug.Log("CLIENT TYPE: " + clientType);
        if (clientType == CLIENT_TYPE.HOST)
            ownerHealth.fillAmount = (float)health / (float)maxHealth;
        else if (clientType == CLIENT_TYPE.CLIENT)
            otherHealth.fillAmount = (float)health / (float)maxHealth;

    }

    //private void OnHealthChanged(bool isOwner, int health)
    //{
    //    if (isOwner)
    //        ownerHealth.fillAmount = (float)health / (float)maxHealth;
    //    else
    //        otherHealth.fillAmount = (float)health / (float)maxHealth;

    //}

    //private void OnHealthChanged(bool isOwner, int health)
    //{
    //    if (isOwner)
    //        ownerHealth.fillAmount = (float)health / (float)maxHealth;
    //    else
    //        otherHealth.fillAmount = (float)health / (float)maxHealth;

    //}
}
