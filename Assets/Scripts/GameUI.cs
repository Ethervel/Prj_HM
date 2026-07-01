using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance { get; private set; }

    [SerializeField] private Text scoreText;
    [SerializeField] private Text wasteLabelText;
    [SerializeField] private Text timerText;


void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (scoreText == null)     scoreText     = transform.Find("ScoreText")?.GetComponent<Text>();
        if (wasteLabelText == null) wasteLabelText = transform.Find("WasteLabel")?.GetComponent<Text>();
        if (timerText == null)     timerText     = transform.Find("TimerText")?.GetComponent<Text>();
        if (timerText == null)     timerText     = CreateTimerText();
    }

void Start()
    {
        if (ScoreManager.Instance  != null) ScoreManager.Instance.OnStatsChanged  += UpdateScore;
        if (SessionManager.Instance != null) SessionManager.Instance.OnTimerUpdate += UpdateTimer;
        UpdateScore(0, 0);
        HideWasteLabel();
    }

void OnDestroy()
    {
        if (ScoreManager.Instance  != null) ScoreManager.Instance.OnStatsChanged  -= UpdateScore;
        if (SessionManager.Instance != null) SessionManager.Instance.OnTimerUpdate -= UpdateTimer;
    }

    void UpdateScore(int score, int errors)
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}   Erreurs: {errors}";
    }

void UpdateTimer(float t)
    {
        if (timerText == null) return;
        int sec = Mathf.CeilToInt(t);
        timerText.color = sec <= 10 ? Color.red : Color.white;
        timerText.text  = $"{sec / 60:00}:{sec % 60:00}";
    }

    Text CreateTimerText()
    {
        var go = new GameObject("TimerText");
        go.transform.SetParent(transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f); rt.anchorMax = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-110f, -30f); rt.sizeDelta = new Vector2(200f, 40f);
        var t = go.AddComponent<Text>();
        t.fontSize  = 20; t.color = Color.white;
        t.alignment = TextAnchor.MiddleRight; t.fontStyle = FontStyle.Bold;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")
              ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
        go.AddComponent<Outline>().effectColor = Color.black;
        return t;
    }


    public void ShowWasteLabel(string wasteName)
    {
        if (wasteLabelText == null) return;
        wasteLabelText.text = wasteName;
        wasteLabelText.gameObject.SetActive(true);
    }

    public void HideWasteLabel()
    {
        if (wasteLabelText != null)
            wasteLabelText.gameObject.SetActive(false);
    }
}
