using UnityEngine;
using UnityEngine.UI;

// Écran de sélection de configuration au démarrage.
// Bloque SessionManager jusqu'au choix du participant.
public class ExperimentConfig : MonoBehaviour
{
    private GameObject root;

    void Awake()
    {
        // Empêche SessionManager de démarrer automatiquement
        if (SessionManager.Instance != null) SessionManager.Instance.enabled = false;
    }

    void Start() => BuildScreen();

    public void SelectConfig(string config)
    {
        // Active NavigationAidManager selon la config
        bool navOn = config == "A";
        // NavigationAidManager est géré par son propre toggle — on force l'état initial
        var nav = FindFirstObjectByType<NavigationAidManager>();
        if (nav != null && navOn != nav.IsVisible) nav.Toggle();

        SessionLogger.Instance?.BeginSession(config);

        if (SessionManager.Instance != null)
        {
            SessionManager.Instance.enabled = true;
            SessionManager.Instance.StartSession();
        }

        root.SetActive(false);
    }

    void BuildScreen()
    {
        root = new GameObject("ConfigCanvas");
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(700f, 420f);
        root.transform.localScale = Vector3.one * 0.002f;
        // Positionné 2m devant le spawn (origine → +Z)
        root.transform.position = new Vector3(0f, 1.5f, 2f);

        root.AddComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>();

        // Fond
        var bg = R(root.transform, "BG"); Fill(bg);
        bg.gameObject.AddComponent<Image>().color = new Color(0.07f, 0.07f, 0.07f, 0.95f);

        // Titre
        T(root.transform, "Choisissez une configuration", 34, FontStyle.Bold,
          new Vector2(0, 155), new Vector2(660f, 52f));
        Sep(root.transform, new Vector2(0, 118), new Vector2(620f, 2));

        // Description
        T(root.transform, "Chaque configuration propose une experience differente.", 20, FontStyle.Normal,
          new Vector2(0, 78), new Vector2(640f, 36f));

        // Bouton Config A
        BtnConfig(root.transform, "Config A  —  Avec aides visuelles",
            new Color(0.17f, 0.52f, 0.17f), new Vector2(-170f, -20f), new Vector2(290f, 110f), "A");

        // Bouton Config B
        BtnConfig(root.transform, "Config B  —  Sans aides visuelles",
            new Color(0.15f, 0.35f, 0.65f), new Vector2( 170f, -20f), new Vector2(290f, 110f), "B");

        // Note bas
        T(root.transform, "Le participant doit choisir une configuration avant de commencer.", 16, FontStyle.Italic,
          new Vector2(0, -170), new Vector2(640f, 30f));
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    Font GetFont() =>
        Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ??
        Resources.GetBuiltinResource<Font>("Arial.ttf");

    RectTransform R(Transform parent, string n)
    {
        var go = new GameObject(n); go.transform.SetParent(parent, false);
        return go.AddComponent<RectTransform>();
    }

    void Fill(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }

    Text T(Transform parent, string text, int size, FontStyle style, Vector2 pos, Vector2 dim)
    {
        var rt = R(parent, text.Substring(0, Mathf.Min(8, text.Length)));
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var t = rt.gameObject.AddComponent<Text>();
        t.text = text; t.fontSize = size; t.fontStyle = style;
        t.color = Color.white; t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
        return t;
    }

    void Sep(Transform parent, Vector2 pos, Vector2 dim)
    {
        var rt = R(parent, "Sep"); rt.anchoredPosition = pos; rt.sizeDelta = dim;
        rt.gameObject.AddComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.4f);
    }

    void BtnConfig(Transform parent, string label, Color color, Vector2 pos, Vector2 dim, string config)
    {
        var rt = R(parent, "Btn" + config); rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var img = rt.gameObject.AddComponent<Image>(); img.color = color;
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img; btn.transition = Selectable.Transition.None;
        string cfg = config;
        btn.onClick.AddListener(() => SelectConfig(cfg));
        rt.gameObject.AddComponent<UIHoverEffect>();

        var lrt = R(rt, "Label"); lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        var t = lrt.gameObject.AddComponent<Text>();
        t.text = label; t.fontSize = 18; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
    }
}
