using System;
using Unity.Netcode;
using UnityEngine; 

public class PlayerHealth : NetworkBehaviour
{

    [SerializeField] private ImpulseProfile hitImpulse; 
    [SerializeField] private int maxHealth; 

    private NetworkVariable<int> health = new NetworkVariable<int>(100);

    //public static int startingHealth;
    //public static Action<bool, int> OnHealthChanged;

    //public static Action<ulong, int> OnHealthChanged;

    public static Action<CLIENT_TYPE, int> OnHealthChanged;


    public override void OnNetworkSpawn()
    {
        //startingHealth = maxHealth; 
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
        if (!IsServer)
            return;

        health.Value = hp;
        //ImpulseHandler.Play(hitImpulse, Vector3.zero, 1.5f); 
    }

    //due ot network callback, this guy will call to all healths 
    public void HandleHealthChanged(int prevValue, int newValue)
    {
        OnHealthChanged?.Invoke(GetClientType(), health.Value);
    }

    private CLIENT_TYPE GetClientType()
    {
        if (OwnerClientId == NetworkManager.ServerClientId)
            return CLIENT_TYPE.HOST;
        else
            return CLIENT_TYPE.CLIENT;
    }




}
