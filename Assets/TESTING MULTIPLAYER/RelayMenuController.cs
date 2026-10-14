using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using TMPro; // Make sure you are using TextMeshPro

public class RelayMenuController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text joinCodeText;       // Shows code to the Host
    [SerializeField] private TMP_InputField joinInputField; // Where Client types the code
    [SerializeField] private GameObject menuPanel;        // Main menu canvas panel

    private async void Start()
    {
        // 1. Initialize Unity Services when the game boots up
        await UnityServices.InitializeAsync();

        // 2. Authenticate the player anonymously (required for Relay)
        if (!Unity.Services.Authentication.AuthenticationService.Instance.IsSignedIn)
        {
            await Unity.Services.Authentication.AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    // Call this when the "Host" button is clicked
    public async void StartRelayHost()
    {
        try
        {
            // Request an allocation from Unity cloud for max 2 players
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(2);

            // Get the unique 6-digit join code for this match
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            // Display the code on the screen so the host can share it
            joinCodeText.text = $"Join Code: {joinCode}";
            Debug.Log($"Host started with code: {joinCode}");

            // Configure the NetworkManager to route through this Relay allocation
            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            var relayServerData = allocation.ToRelayServerData("dtls"); 
            transport.SetRelayServerData(relayServerData);

            // Turn off the menu and boot the host
            menuPanel.SetActive(false);
            NetworkManager.Singleton.StartHost();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Relay Host Error: {e.Message}");
        }
    }

    // Call this when the "Join" button is clicked
    public async void StartRelayClient()
    {
        string inputCode = joinInputField.text.Trim();
        if (string.IsNullOrEmpty(inputCode)) return;

        try
        {
            Debug.Log($"Attempting to join match with code: {inputCode}");

            // Look up the allocation details using the code typed by the client
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(inputCode);

            // Configure the client's NetworkManager to connect to that target host allocation
            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            var relayServerData = joinAllocation.ToRelayServerData("dtls"); 
            transport.SetRelayServerData(relayServerData);

            // Turn off the menu and boot the client
            menuPanel.SetActive(false);
            NetworkManager.Singleton.StartClient();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Relay Client Error: {e.Message}");
        }
    }
}
