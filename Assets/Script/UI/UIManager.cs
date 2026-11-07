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

    private void OnPlayerHealthChanged(bool isOwner, int playerHp)
    {
        UIEventBus.onHealthChanged(isOwner, playerHp); 
    }


}
