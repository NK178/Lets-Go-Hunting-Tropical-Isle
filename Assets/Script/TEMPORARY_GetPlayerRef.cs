using System.Collections;
using Unity.Netcode;
using UnityEngine;




/// <summary>
/// 17/10
/// I will do this for now before to get player ref,
/// as i will actually depend on the network game manager to handle this stuff 
/// so until then this will have to do 
/// </summary>
/// 

public class TEMPORARY_GetPlayerRef : NetworkBehaviour
{

    public static TEMPORARY_GetPlayerRef Instance {  get; private set; }

    public const int TotalClientsRequired = 2; 

    private IEnumerator searchForPlayerCoroutine;
    public GameObject playerReference; 

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance);

        searchForPlayerCoroutine = SearchForPlayerCoroutine();
        StartCoroutine(searchForPlayerCoroutine);


    }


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

        searchForPlayerCoroutine = null; 
    }

}
