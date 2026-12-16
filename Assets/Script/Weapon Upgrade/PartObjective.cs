using UnityEngine;

[CreateAssetMenu(fileName = "PartObjective", menuName = "Weapon Upgrades/PartObjective")]
public class PartObjective : ScriptableObject
{

    public ObjectiveMetric metric;
    public PartType partType; 

    public float lowThreshold, highThreshold;   
    public int lowAmount, highAmount;

    public float GetValue(SectionStats stats)
    {
        switch (metric)
        {
            case ObjectiveMetric.Accuracy:
                return stats.Accuracy;
            case ObjectiveMetric.PeakCombo:
                return stats.peakCombo;
            case ObjectiveMetric.HeadshotRatio:
                return stats.HeadshotRatio;
        }
        return 0f; 
    }

    public int Evaluate(SectionStats stats)
    {
        float value = GetValue(stats);

        int amountOfParts = 0;
        if (value >= highThreshold)
            amountOfParts = highAmount;
        else if (value >= lowThreshold)
            amountOfParts = lowAmount;

        return amountOfParts; 
    }

    public float GetProgress(SectionStats s)
    {
        float v = GetValue(s);
        return (v - lowThreshold) / (highThreshold - lowThreshold);
    }

}

//FOR NOW I PUT THIS GUY HERE
public struct ObjectiveResult
{
    public PartObjective objective;
    public float progress;
    public int amount;
}

public enum ObjectiveMetric
{
    Accuracy,
    PeakCombo, 
    HeadshotRatio
}

public enum PartType
{
    OverclockedCore,
    CarbonFiberBarrel,
    GripTape,
    Scrap,
    LeadJacket
}
