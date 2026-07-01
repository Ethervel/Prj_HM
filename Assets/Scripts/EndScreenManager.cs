using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.UI;


// Construit et gère l'écran de fin de session au runtime.
public class EndScreenManager : MonoBehaviour
{
    private GameObject endRoot;
    private CanvasGroup canvasGroup;
    private Text titleText, scoreText, errorsText, timeText;

    void Start()
    {
        BuildEndScreen();
        endRoot.SetActive(false);
        if (SessionManager.Instance != null)
            SessionManager.Instance.OnSessionEnd += OnSessionEnd;
    }

    void OnDestroy()
    {
        if (SessionManager.Instance != null)
            SessionManager.Instance.OnSessionEnd -= OnSessionEnd;
    }

    void OnSessionEnd(int score, int errors, float elapsed)
    {
        int min = (int)(elapsed / 60f);
        int sec = (int)(elapsed % 60f);

        if (titleText)  titleText.text  = (score > 0 && errors == 0) ? "Parfait !" : (score > errors ? "Bien joue !" : "Session terminee");
        if (scoreText)  scoreText.text  = $"Score    :  {score}";
        if (errorsText) errorsText.text = $"Erreurs  :  {errors}";
        if (timeText)   timeText.text   = $"Temps    :  {min:00}:{sec:00}";

        StartCoroutine(FadeIn(0.6f));
    }

public void OnRestartClicked()
    {
        StartCoroutine(ContinueToQuestionnaire());
    }

    IEnumerator ContinueToQuestionnaire()
    {
        yield return FadeOut(0.4f);
        QuestionnaireManager.Instance?.Show();
    }

IEnumerator FadeIn(float duration)
    {
        // Positionner le canvas 2m devant le regard du joueur
        var cam = Camera.main;
        if (cam != null)
        {
            Vector3 forward = cam.transform.forward;
            forward.y = 0f; // garder le panneau vertical
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            forward.Normalize();

            endRoot.transform.position = cam.transform.position + forward * 2f + Vector3.up * 0.1f;
            endRoot.transform.rotation = Quaternion.LookRotation(forward);
        }

        endRoot.SetActive(true);
        canvasGroup.alpha = 0f;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    IEnumerator FadeOut(float duration)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            canvasGroup.alpha = Mathf.SmoothStep(1f, 0f, t);
            yield return null;
        }
        endRoot.SetActive(false);
    }

    IEnumerator RestartSequence()
    {
        yield return FadeOut(0.4f);
        SessionManager.Instance?.StartSession();
    }

    // ── Builder ────────────────────────────────────────────────────────────────

void BuildEndScreen()
    {
        endRoot = new GameObject("EndScreenCanvas");
        var canvas = endRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        // Taille canvas : 800x600 unites, echelle 0.002 = 1.6m x 1.2m en world space
        var rt = endRoot.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(800f, 600f);
        endRoot.transform.localScale = Vector3.one * 0.002f;

        // Raycaster XRI pour interaction manettes
        endRoot.AddComponent<TrackedDeviceGraphicRaycaster>();
        canvasGroup = endRoot.AddComponent<CanvasGroup>();

        // Fond sombre
        var overlay = Rect(endRoot.transform, "Overlay");
        Fill(overlay); overlay.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.90f);

        // Panneau central
        var panel = Rect(endRoot.transform, "Panel");
        panel.anchorMin = new Vector2(0.5f, 0.5f); panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.sizeDelta = new Vector2(680f, 460f); panel.anchoredPosition = Vector2.zero;
        panel.gameObject.AddComponent<Image>().color = new Color(0.07f, 0.07f, 0.07f, 0.97f);

        titleText  = Txt(panel, "Titre",  "Session terminee", 42, FontStyle.Bold,   new Vector2(0,  165), new Vector2(620, 60));
        Sep(panel, new Vector2(0, 125), new Vector2(600f, 3));
        scoreText  = Txt(panel, "Score",  "Score    : 0",     30, FontStyle.Normal,  new Vector2(0,  65),  new Vector2(580, 50));
        errorsText = Txt(panel, "Errors", "Erreurs  : 0",     30, FontStyle.Normal,  new Vector2(0,   5),  new Vector2(580, 50));
        timeText   = Txt(panel, "Time",   "Temps    : 00:00", 30, FontStyle.Normal,  new Vector2(0, -55),  new Vector2(580, 50));
        Sep(panel, new Vector2(0, -105), new Vector2(600f, 3));
        Btn(panel, "Continuer ->", new Vector2(0, -165), new Vector2(280f, 70));
    }

    Font GetFont() =>
        Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ??
        Resources.GetBuiltinResource<Font>("Arial.ttf");

    RectTransform Rect(Transform parent, string n)
    {
        var go = new GameObject(n);
        go.transform.SetParent(parent, false);
        return go.AddComponent<RectTransform>();
    }

    void Fill(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    Text Txt(RectTransform parent, string n, string content, int size, FontStyle style, Vector2 pos, Vector2 dim)
    {
        var rt = Rect(parent, n);
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var t = rt.gameObject.AddComponent<Text>();
        t.text = content; t.fontSize = size; t.fontStyle = style;
        t.color = Color.white; t.alignment = TextAnchor.MiddleCenter;
        t.font = GetFont();
        return t;
    }

    void Sep(RectTransform parent, Vector2 pos, Vector2 dim)
    {
        var rt = Rect(parent, "Sep");
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        rt.gameObject.AddComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.45f);
    }

    void Btn(RectTransform parent, string label, Vector2 pos, Vector2 dim)
    {
        var rt = Rect(parent, "BtnRestart");
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0.17f, 0.52f, 0.17f);
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition    = Selectable.Transition.None;
        btn.onClick.AddListener(OnRestartClicked);
        rt.gameObject.AddComponent<UIHoverEffect>();

        var lrt = Rect(rt, "Label");
        lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
        lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        var t = lrt.gameObject.AddComponent<Text>();
        t.text = label; t.fontSize = 20; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
    }
}
