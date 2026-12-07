using Unity.Netcode;
using UnityEngine;

public class DebugEndLevel : NetworkBehaviour
{

    [SerializeField] private GameObject mainPanel; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainPanel.gameObject.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSignalRecieved(SignalContainer signalContainer)
    {

        if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        {
            EndScreenRpc();
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void EndScreenRpc()
    {
        mainPanel.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
}
