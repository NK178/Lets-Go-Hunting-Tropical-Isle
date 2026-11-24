//using System.Collections;
//using Unity.Netcode;
//using UnityEngine;


/// <summary>
/// 17/10
/// I will do this for now before to get player ref,
/// as i will actually depend on the network game manager to handle this stuff 
/// so until then this will have to do 
/// </summary>
/// 

//public class TEMPORARY_GetPlayerRef : MonoBehaviour
//{

//    public static TEMPORARY_GetPlayerRef Instance {  get; private set; }

//    public const int TotalClientsRequired = 2; 

//    private IEnumerator searchForPlayerCoroutine;           
//    public GameObject playerReference; 

//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;
//        else
//            Destroy(Instance);

//        searchForPlayerCoroutine = SearchForPlayersCoroutine(10f);
//        StartCoroutine(searchForPlayerCoroutine);

//    }


//    /////DUE TO NO MAIN MENU INFRASTRUCTURE, I GOTTA DO THIS FOR NOW 
//    //// THIS WILL BE ONLY ON DA SERVER, WILL PASS DATA TO THE CLIENT SIDE SOMEHOW 
//    private IEnumerator SearchForPlayersCoroutine(float waitTime)
//    {
//        yield break;

//        float timer = 0f;
//        while (timer < waitTime)
//        {
//            timer += Time.deltaTime;
//            if (NetworkManager.Singleton == null)
//                yield return null;

//            int currentTotalClientCount = NetworkManager.Singleton.ConnectedClients.Count; 
//            if (PersistentClientDataHandler.Instance != null)
//            {

//                foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
//                {
//                    //Check server
//                    if (!NetworkManager.Singleton.IsServer)
//                        yield break; 

//                    if (!PersistentClientDataHandler.Instance.playerSessionData.ContainsKey(client.ClientId))
//                    {
//                        Debug.Log("ADDING");
//                        PersistentClientDataHandler.Instance.playerSessionData.Add(client.ClientId, new PlayerLobbyData());
//                    }
//                }
//            }

//            if (TotalClientsRequired == currentTotalClientCount)
//                yield break;

//            yield return null; 
//        }
//    }



//    //#if UNITY_EDITOR
//    //    // Stops Play Mode in the Unity Editor
//    //    UnityEditor.EditorApplication.isPlaying = false;


//    //private IEnumerator SearchForPlayerCoroutine()
//    //{

//    //    bool isPlayerFound = false;

//    //    while (!isPlayerFound)
//    //    {
//    //        if (playerReference == null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
//    //        {
//    //            if (NetworkManager.Singleton.LocalClient != null && NetworkManager.Singleton.LocalClient.PlayerObject != null)
//    //            {
//    //                playerReference = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
//    //                Debug.Log("Found local player: " + playerReference.name);
//    //                isPlayerFound = true;
//    //            }
//    //        }
//    //        yield return null;
//    //    }

//    //    searchForPlayerCoroutine = null;
//    //}




//    //private IEnumerator SearchForPlayerCoroutine()
//    //{

//    //    bool isPlayerFound = false;

//    //    while (!isPlayerFound)
//    //    {
//    //        if (playerReference == null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
//    //        {
//    //            if (NetworkManager.Singleton.LocalClient != null && NetworkManager.Singleton.LocalClient.PlayerObject != null)
//    //            {
//    //                playerReference = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
//    //                Debug.Log("Found local player: " + playerReference.name);
//    //                isPlayerFound = true;
//    //            }
//    //        }
//    //        yield return null;
//    //    }

//    //    searchForPlayerCoroutine = null; 
//    //}

//}
