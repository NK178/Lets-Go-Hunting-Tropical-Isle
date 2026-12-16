using System.Collections.Generic;
using UnityEngine;

public class RewardsEvaluator : MonoBehaviour
{
    [SerializeField] private GameSignalGroup signalGroup;
    [SerializeField] private SignalReciever signalReciever;
    [SerializeField] private List<PartObjective> partObjectives;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

       List<GameSignal> endSignals = new List<GameSignal>();

        foreach (AreaSignal area in signalGroup.areas)
        {
            if (area.endSignal == null)
                continue; 
            
            endSignals.Add(area.endSignal);
        }

        if (endSignals.Count > 0)
            signalReciever.RegisterSignalOverride(endSignals);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 16/12 TODO CHECK REWARDS, GIVE REWARDS, STORETOTAL SCORE AND RESET SECTION SCORING 
    public void OnSignalRecieved(SignalContainer signalContainer)
    {
        if (signalContainer.type == GAMESIGNALTYPE.END_SECTION)
        {

        }
    }


}
