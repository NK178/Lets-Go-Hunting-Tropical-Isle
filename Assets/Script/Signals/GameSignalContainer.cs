using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSignalContainer", menuName = "Signal/GameSignalContainer")]
public class GameSignalContainer : ScriptableObject
{
    public List<GameSignal> signals = new List<GameSignal>();  
}
