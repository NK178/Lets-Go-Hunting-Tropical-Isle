using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// For categorising game signals only 
/// 
/// </summary>
/// 

// Sequence: Game -> Section -> Area 

[System.Serializable]
public class AreaSignal
{
    public int sectionIndex;
    public GameSignal startSignal;
    public List<GameSignal> midSignals = new();   
    public GameSignal endSignal;


    public int GetSignalsTotalCount()
    {
        int count = 0;

        if (startSignal != null)
            count++;
        if (endSignal != null)
            count++;

        if (midSignals != null)
        {
            foreach (GameSignal signal in midSignals)
            {
                count++;
            }
        }

        return count;
    }

    public bool IsSignalIndexOutOfRange(int index)
    {

        if (index >= GetSignalsTotalCount())
            return true;
        else
            return false;
    }

    public GameSignal GetEndSignal() 
    {
        return endSignal; 
    }

}


[CreateAssetMenu(fileName = "GameSignalContainer", menuName = "Signal/GameSignalContainer")]
public class GameSignalGroup : ScriptableObject
{

    public List<AreaSignal> areas = new();

    //public GameSignal GetStartSignal(int index)
    //{
    //    foreach (var s in sections)
    //    {
    //        if (s.sectionIndex == index)
    //            return s.startSignal;
    //    }
    //    return null;
    //}




}
