using System;
using UnityEngine;


/// <summary>
/// platform to transmit events between UI classes
/// </summary>
public static class UIEventBus
{

    public static Action<bool> onMouseLockStatus;

    public static Action<CLIENT_TYPE, int> onHealthChanged;

    public static Action<bool> onUserToggleUpgradeUI;

    public static Action onFatigueTriggerUpgradeUI; 

    //public static Action<bool> onFatigueBarEnabled; 
    public static Action<float, bool> onFatigueBarChanged; 


}
