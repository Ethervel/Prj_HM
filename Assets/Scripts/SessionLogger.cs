using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;

[Serializable] public class WasteEvent
{
    public float  timeStamp;
    public string wasteType;
    public bool   correct;
}

[Serializable] public class QuestionnaireAnswers
{
    public int facilite;    // 1-5
    public int aides;       // 1-5
    public int clarte;      // 1-5
    public int experience;  // 1-5
}

[Serializable] public class SessionData
{
    public string sessionId;
    public string configuration;
    public string dateTime;
    public float  durationSeconds;
    public int    score;
    public int    errors;
    public List<WasteEvent>      wasteEvents   = new List<WasteEvent>();
    public QuestionnaireAnswers  questionnaire = new QuestionnaireAnswers();
}

public class SessionLogger : MonoBehaviour
{
    public static SessionLogger Instance { get; private set; }

    public SessionData CurrentSession { get; private set; }
    private float sessionStart;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (SessionManager.Instance != null)
            SessionManager.Instance.OnSessionEnd += OnSessionEnd;
    }

    void OnDestroy()
    {
        if (SessionManager.Instance != null)
            SessionManager.Instance.OnSessionEnd -= OnSessionEnd;
    }

    public void BeginSession(string config)
    {
        sessionStart  = Time.time;
        CurrentSession = new SessionData
        {
            sessionId     = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"),
            configuration = config,
            dateTime      = DateTime.Now.ToString("o"),
        };
        Debug.Log($"[Logger] Session démarrée — Config {config}");
    }

    public void LogWasteSort(WasteType type, bool correct)
    {
        if (CurrentSession == null) return;
        CurrentSession.wasteEvents.Add(new WasteEvent
        {
            timeStamp = Time.time - sessionStart,
            wasteType = type.ToString(),
            correct   = correct,
        });
    }

    void OnSessionEnd(int score, int errors, float elapsed)
    {
        if (CurrentSession == null) return;
        CurrentSession.score           = score;
        CurrentSession.errors          = errors;
        CurrentSession.durationSeconds = elapsed;
    }

    public void SaveQuestionnaire(QuestionnaireAnswers answers)
    {
        if (CurrentSession != null) CurrentSession.questionnaire = answers;
    }

    public string SaveToDisk()
    {
        if (CurrentSession == null) return null;
        string dir  = Path.Combine(Application.persistentDataPath, "SessionLogs");
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, $"session_{CurrentSession.sessionId}.json");
        File.WriteAllText(path, JsonUtility.ToJson(CurrentSession, prettyPrint: true));
        Debug.Log($"[Logger] Sauvegardé → {path}");
        return path;
    }
}
