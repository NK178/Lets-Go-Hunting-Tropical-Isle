using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSignalContainer", menuName = "Signal/GameSignalContainer")]
public class GameSignalGroup : ScriptableObject
{
    public List<GameSignal> signals = new List<GameSignal>();  
}
