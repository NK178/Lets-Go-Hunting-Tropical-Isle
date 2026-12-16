using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


/// <summary>
/// 
/// KEEP TRACK OF STATS FOR THE  WHOE DURATION OF THE GAME, CONSIDERD THE CORRECT SOURCE FOR TOTAL SCORES AND STUFF 
/// 
/// </summary>
public class SessionStats 
{
    public SectionStats Totals { get; } = new SectionStats();
    public int sectionsCompleted;
    public float timePlayed;
    public Dictionary<PartType, int> partsEarned = new();

    public void RecordSection(SectionStats section, List<ObjectiveResult> rewards)
    {
        Totals.Add(section);
        sectionsCompleted++;

        //foreach (var r in rewards)
        //{
        //    partsEarned.TryGetValue(r.objective.rewardPart, out int n);
        //    partsEarned[r.objective.rewardPart] = n + r.amount;
        //}
    }
}
