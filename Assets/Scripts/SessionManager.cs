using UnityEngine;
using System;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance { get; private set; }

    public float sessionDuration = 90f;

    public float TimeRemaining { get; private set; }
    public bool  IsActive      { get; private set; }

    public event Action<float>       OnTimerUpdate; // secondes restantes
    public event Action<int,int,float> OnSessionEnd; // score, erreurs, temps écoulé

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start() => StartSession();

    void Update()
    {
        if (!IsActive) return;
        TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
        OnTimerUpdate?.Invoke(TimeRemaining);
        if (TimeRemaining <= 0f) EndSession();
    }

    public void StartSession()
    {
        TimeRemaining = sessionDuration;
        IsActive      = true;
        ScoreManager.Instance?.Reset();
        foreach (var w in FindObjectsByType<WasteItem>(FindObjectsSortMode.None))
        { w.gameObject.SetActive(true); w.ResetPosition(); }
        OnTimerUpdate?.Invoke(TimeRemaining);
    }

    public void EndSession()
    {
        if (!IsActive) return;
        IsActive = false;
        float elapsed = sessionDuration - TimeRemaining;
        OnSessionEnd?.Invoke(
            ScoreManager.Instance?.Score  ?? 0,
            ScoreManager.Instance?.Errors ?? 0,
            elapsed);
    }
}
