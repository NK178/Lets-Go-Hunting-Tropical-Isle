using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{

    [SerializeField] private int maxHealth; 

    private NetworkVariable<int> health = new NetworkVariable<int>(100);

    public static int startingHealth; 
    public static Action<bool, int> OnHealthChanged;

    public override void OnNetworkSpawn()
    {
        startingHealth = maxHealth; 
        health.OnValueChanged += HandleHealthChanged;
    }

    public override void OnNetworkDespawn()
    {
        health.OnValueChanged -= HandleHealthChanged;
    }

    public int GetHealth()
    {
       return health.Value; 
    }

    public void SetHealth(int hp)
    {
        Debug.Log("IS HEALTH UPDATED");

        if (!IsServer)
            return;

        health.Value = hp;
    }

    //due ot network callback, this guy will call to all healths 
    public void HandleHealthChanged(int prevValue, int newValue)
    {
        OnHealthChanged?.Invoke(IsOwner, health.Value);

    }


    

}
