using UnityEngine;

public class SectionStats 
{
    public int shotsFired;
    public int shotsHit;
    public int kills;
    public int headshotKills;
    public int peakCombo;

    public float Accuracy => shotsFired == 0 ? 0f : (float)shotsHit / shotsFired;
    public float HeadshotRatio => kills == 0 ? 0f : (float)headshotKills / kills;

    public void Add(SectionStats other)
    {
        shotsFired += other.shotsFired;
        shotsHit += other.shotsHit;
        kills += other.kills;
        headshotKills += other.headshotKills;
        peakCombo = Mathf.Max(peakCombo, other.peakCombo);   // sum
    }

}
    