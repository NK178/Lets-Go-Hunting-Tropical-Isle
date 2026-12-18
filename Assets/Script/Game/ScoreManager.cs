using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 
///  16/12 TO LINK THIS GUY WITH THE STATS CLASSES 
/// 
/// </summary>
public static class ScoreManager
{
    private static int sharedScore;
    private static readonly Dictionary<int, int> individualScores = new Dictionary<int, int>();

    public static event Action<int> OnSharedScoreChanged;
    public static event Action<int, int> OnIndividualScoreChanged;
    public static event Action<int, int> OnTotalScoreChanged;         


    public static void AddShared(int amount)
    {
        sharedScore += amount;
        OnSharedScoreChanged?.Invoke(sharedScore);

        foreach (var playerId in individualScores.Keys)
            OnTotalScoreChanged?.Invoke(playerId, GetTotal(playerId));
    }

    public static void AddIndividual(int playerId, int amount)
    {
        EnsurePlayer(playerId);
        individualScores[playerId] += amount;

        OnIndividualScoreChanged?.Invoke(playerId, individualScores[playerId]);
        OnTotalScoreChanged?.Invoke(playerId, GetTotal(playerId));
    }

    public static int GetShared() => sharedScore;

    public static int GetIndividual(int playerId)
        => individualScores.TryGetValue(playerId, out int score) ? score : 0;

    public static int GetTotal(int playerId) => GetIndividual(playerId) + sharedScore;

    public static int GetTeamTotal()
    {
        int sum = sharedScore;
        foreach (var kv in individualScores) sum += kv.Value;
        return sum;
    }

    public static IReadOnlyDictionary<int, int> GetAllIndividual() => individualScores;

    public static void RegisterPlayer(int playerId) => EnsurePlayer(playerId);

    public static void RemovePlayer(int playerId) => individualScores.Remove(playerId);
    public static void SetSharedFromNetwork(int value)
    {
        sharedScore = value;
        OnSharedScoreChanged?.Invoke(sharedScore);
    }

    public static void SetIndividualFromNetwork(int playerId, int value)
    {
        EnsurePlayer(playerId);
        individualScores[playerId] = value;
        OnIndividualScoreChanged?.Invoke(playerId, value);
        OnTotalScoreChanged?.Invoke(playerId, GetTotal(playerId));
    }

    public static void ResetAll()
    {
        sharedScore = 0;
        individualScores.Clear();
    }

    private static void EnsurePlayer(int playerId)
    {
        if (!individualScores.ContainsKey(playerId))
            individualScores[playerId] = 0;
    }



    //Full editor reset since do no reload domain is enabled
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        ResetAll();
        OnSharedScoreChanged = null;
        OnIndividualScoreChanged = null;
        OnTotalScoreChanged = null;
    }
}
