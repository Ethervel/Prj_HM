using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Questionnaire post-session en WorldSpace. Appelé par EndScreenManager.
public class QuestionnaireManager : MonoBehaviour
{
    public static QuestionnaireManager Instance { get; private set; }

    private static readonly string[] Questions =
    {
        "Facilite d'utilisation",
        "Utilite des aides visuelles",
        "Clarte de l'interface",
        "Experience globale",
    };

    private GameObject root;
    private CanvasGroup cg;
    private int[]      answers     = { 3, 3, 3, 3 };
    private Button[][] ratingBtns;
    private Color[][]  ratingColors;
    private GameObject thankPanel;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start() { Build(); root.SetActive(false); }

    public void Show()
    {
        PlaceInFrontOfCamera();
        StartCoroutine(FadeIn());
    }

    void PlaceInFrontOfCamera()
    {
        var cam = Camera.main;
        if (cam == null) return;
        var fwd = cam.transform.forward; fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
        fwd.Normalize();
        root.transform.position = cam.transform.position + fwd * 2f + Vector3.up * 0.1f;
        root.transform.rotation = Quaternion.LookRotation(fwd);
    }

    IEnumerator FadeIn()
    {
        root.SetActive(true); cg.alpha = 0f;
        thankPanel.SetActive(false);
        float t = 0f;
        while (t < 1f) { t += Time.deltaTime / 0.5f; cg.alpha = Mathf.SmoothStep(0, 1, t); yield return null; }
    }

    // Appelé quand l'utilisateur clique sur une note
    void OnRate(int question, int value)
    {
        answers[question] = value;
        RefreshRow(question);
    }

void RefreshRow(int q)
    {
        for (int v = 0; v < 5; v++)
        {
            bool selected = (v + 1) == answers[q];
            Color c = selected
                ? new Color(0.95f, 0.75f, 0f)
                : new Color(0.25f, 0.25f, 0.25f);
            ratingColors[q][v] = c;
            // Met à jour la couleur de base dans UIHoverEffect pour que
            // le hover ne réinitialise pas à la couleur non-sélectionnée
            ratingBtns[q][v].GetComponent<UIHoverEffect>()?.SetBaseColor(c);
        }
    }

    public void OnSubmit()
    {
        var ans = new QuestionnaireAnswers
        {
            facilite   = answers[0],
            aides      = answers[1],
            clarte     = answers[2],
            experience = answers[3],
        };
        SessionLogger.Instance?.SaveQuestionnaire(ans);
        string path = SessionLogger.Instance?.SaveToDisk();

        thankPanel.SetActive(true);
        // Afficher le chemin de sauvegarde dans le panel de remerciement
        var pathTxt = thankPanel.transform.Find("PathText")?.GetComponent<Text>();
        if (pathTxt != null) pathTxt.text = path ?? "Erreur de sauvegarde";
    }

    public void OnReplay()
    {
        root.SetActive(false);
        SessionLogger.Instance?.BeginSession(SessionLogger.Instance.CurrentSession?.configuration ?? "A");
        SessionManager.Instance?.StartSession();
    }

    // ── Builder ───────────────────────────────────────────────────────────────

    void Build()
    {
        root = new GameObject("QuestionnaireCanvas");
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 620f);
        root.transform.localScale = Vector3.one * 0.002f;
        root.AddComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>();
        cg = root.AddComponent<CanvasGroup>();

        var bg = MkR(root.transform, "BG"); Fill(bg);
        bg.gameObject.AddComponent<Image>().color = new Color(0.07f, 0.07f, 0.07f, 0.97f);

        MkT(root.transform, "Questionnaire", 34, FontStyle.Bold, new Vector2(0, 270), new Vector2(720f, 48f));
        Sep(root.transform, new Vector2(0, 238), new Vector2(700f, 2));

        ratingBtns   = new Button[Questions.Length][];
        ratingColors = new Color[Questions.Length][];

        for (int q = 0; q < Questions.Length; q++)
        {
            float yRow = 170f - q * 95f;
            MkT(root.transform, Questions[q], 20, FontStyle.Normal, new Vector2(-10f, yRow + 28f), new Vector2(680f, 28f));
            ratingBtns[q]   = new Button[5];
            ratingColors[q] = new Color[5];
            for (int v = 0; v < 5; v++)
            {
                float xBtn = -190f + v * 96f;
                int qi = q, rv = v + 1;
                ratingBtns[q][v] = MkRatingBtn(root.transform, rv.ToString(), new Vector2(xBtn, yRow - 18f), qi, rv);
                ratingColors[q][v] = new Color(0.25f, 0.25f, 0.25f);
            }
            RefreshRow(q);
        }

        Sep(root.transform, new Vector2(0, -215), new Vector2(700f, 2));
        MkActionBtn(root.transform, "Soumettre", new Color(0.17f, 0.52f, 0.17f),
            new Vector2(0, -262), new Vector2(220f, 52f), OnSubmit);

        // Panneau de remerciement (caché jusqu'au submit)
        thankPanel = BuildThankPanel();
    }

    GameObject BuildThankPanel()
    {
        var go = new GameObject("ThankPanel");
        go.transform.SetParent(root.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.AddComponent<Image>().color = new Color(0.07f, 0.07f, 0.07f, 0.97f);

        MkT(go.transform, "Merci pour votre participation !", 30, FontStyle.Bold, new Vector2(0, 80), new Vector2(680f, 44f));

        var pathRt = MkR(go.transform, "PathText"); pathRt.anchoredPosition = new Vector2(0, 10); pathRt.sizeDelta = new Vector2(680f, 36f);
        var pathT = pathRt.gameObject.AddComponent<Text>();
        pathT.fontSize = 14; pathT.color = new Color(0.7f, 0.7f, 0.7f);
        pathT.alignment = TextAnchor.MiddleCenter; pathT.font = GetFont();

        MkT(go.transform, "Resultat sauvegarde.", 18, FontStyle.Italic, new Vector2(0, -30), new Vector2(680f, 30f));

        MkActionBtn(go.transform, "Rejouer", new Color(0.15f, 0.35f, 0.65f),
            new Vector2(0, -110), new Vector2(200f, 52f), OnReplay);

        return go;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    Font GetFont() =>
        Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ??
        Resources.GetBuiltinResource<Font>("Arial.ttf");

    RectTransform MkR(Transform p, string n) { var g = new GameObject(n); g.transform.SetParent(p, false); return g.AddComponent<RectTransform>(); }
    void Fill(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }

    Text MkT(Transform p, string text, int size, FontStyle style, Vector2 pos, Vector2 dim)
    {
        var rt = MkR(p, text.Length > 6 ? text.Substring(0, 6) : text);
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var t = rt.gameObject.AddComponent<Text>();
        t.text = text; t.fontSize = size; t.fontStyle = style;
        t.color = Color.white; t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
        return t;
    }

    void Sep(Transform p, Vector2 pos, Vector2 dim)
    {
        var rt = MkR(p, "Sep"); rt.anchoredPosition = pos; rt.sizeDelta = dim;
        rt.gameObject.AddComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.4f);
    }

    Button MkRatingBtn(Transform p, string label, Vector2 pos, int qi, int rv)
    {
        var rt = MkR(p, "R" + rv); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(82f, 44f);
        var img = rt.gameObject.AddComponent<Image>(); img.color = new Color(0.25f, 0.25f, 0.25f);
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img; btn.transition = Selectable.Transition.None;
        int cqi = qi, crv = rv;
        btn.onClick.AddListener(() => OnRate(cqi, crv));
        rt.gameObject.AddComponent<UIHoverEffect>();
        var lrt = MkR(rt, "L"); lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        var t = lrt.gameObject.AddComponent<Text>(); t.text = label; t.fontSize = 20; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
        return btn;
    }

    void MkActionBtn(Transform p, string label, Color color, Vector2 pos, Vector2 dim, UnityEngine.Events.UnityAction onClick)
    {
        var rt = MkR(p, "Btn" + label); rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var img = rt.gameObject.AddComponent<Image>(); img.color = color;
        var btn = rt.gameObject.AddComponent<Button>(); btn.targetGraphic = img; btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(onClick);
        rt.gameObject.AddComponent<UIHoverEffect>();
        var lrt = MkR(rt, "L"); lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        var t = lrt.gameObject.AddComponent<Text>(); t.text = label; t.fontSize = 18; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
    }
}
