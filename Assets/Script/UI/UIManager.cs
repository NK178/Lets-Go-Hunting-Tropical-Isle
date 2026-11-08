using Unity.VisualScripting;
using UnityEngine;

/// <summary>
///  13/10 TODO 
/// </summary>
public class UIManager : MonoBehaviour
{


    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += OnPlayerHealthChanged; 
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= OnPlayerHealthChanged;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnPlayerHealthChanged(CLIENT_TYPE clientType, int playerHp)
    {
        UIEventBus.onHealthChanged(clientType, playerHp);
    }


    //private void OnPlayerHealthChanged(ulong playerId, int playerHp)
    //{
    //    UIEventBus.onHealthChanged(playerId, playerHp);
    //}


    //private void OnPlayerHealthChanged(bool isOwner, int playerHp)
    //{
    //    UIEventBus.onHealthChanged(isOwner, playerHp); 
    //}


}
