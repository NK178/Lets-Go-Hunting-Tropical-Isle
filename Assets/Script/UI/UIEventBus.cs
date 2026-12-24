using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;


//7/12 TODO SHOULD ADD A RESET FEATURE HERE TO RESET ALL THE ACTION EVENTS 




/// <summary>
/// platform to transmit events between UI classes
/// </summary>
public static class UIEventBus
{

    public static Action<bool> onMouseLockStatus;

    public static Action<CLIENT_TYPE, int> onHealthChanged;

    //public static Action<bool> onUserToggleUpgradeUI;
    //public static Action onFatigueTriggerUpgradeUI; 

    public static Action<bool> onToggleUpgradeUI;


    public static Action<float, bool> onFatigueBarChanged;

    public static Action<int, int> onIndividualScoreChanged; 
    //public static Action<bool> onToggleScoreUI;

    public static Action<int> onPlayerAmmoUpdated;
    public static Action<bool> onToggleShootUI;


    public static Action<List<PartType?>> onRefreshTable;

    //public static Action<UpgradeType> onValidCraftLayout;

    public static Action<UpgradeType?, UpgradeTier> onSetCraftOutput;

    //public static Action<ulong, int> onPlayerAmmoUpdated; 


    //OnIndividualScoreChanged?.Invoke(playerId, individualScores[playerId]);

}
