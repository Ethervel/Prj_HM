using UnityEngine;
using System;
using System.Collections.Generic;


public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public int Score { get; private set; }
    public int Errors { get; private set; }

    public event Action<int, int> OnStatsChanged;
    public event Action<WasteType, int> OnTypeStatChanged;
    private Dictionary<WasteType, int> correctByType = new Dictionary<WasteType, int>();


void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        foreach (WasteType t in Enum.GetValues(typeof(WasteType)))
            correctByType[t] = 0;
    }

public void AddCorrect(WasteType type)
    {
        Score++;
        correctByType[type]++;
        OnStatsChanged?.Invoke(Score, Errors);
        OnTypeStatChanged?.Invoke(type, correctByType[type]);
    }

    public void AddError()
    {
        Score--;
        Errors++;
        OnStatsChanged?.Invoke(Score, Errors);
    }

public int GetCorrectForType(WasteType type) =>
        correctByType.TryGetValue(type, out int c) ? c : 0;


public void Reset()
    {
        Score = 0; Errors = 0;
        foreach (WasteType t in Enum.GetValues(typeof(WasteType))) correctByType[t] = 0;
        OnStatsChanged?.Invoke(Score, Errors);
    }
}
