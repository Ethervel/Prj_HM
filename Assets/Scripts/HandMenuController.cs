using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Menu flottant attaché au contrôleur gauche. Tab = toggle (PC). Y button = toggle (Quest).
public class HandMenuController : MonoBehaviour
{
    private GameObject menuRoot;
    private Text statEmballage, statVerre, statAliment;
    private WasteSpawner wasteSpawner;
    private bool menuOpen;
    private Text navButtonLabel;


    void Awake() => BuildMenu();

    void Start()
    {
        wasteSpawner = FindFirstObjectByType<WasteSpawner>();
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnTypeStatChanged += OnTypeStatChanged;
        menuRoot.SetActive(false);
        RefreshStats();
    }

    void OnDestroy()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnTypeStatChanged -= OnTypeStatChanged;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            ToggleMenu();
    }

    public void ToggleMenu() { menuOpen = !menuOpen; menuRoot?.SetActive(menuOpen); }

    public void OnSpawnClicked() { wasteSpawner?.SpawnRandom(); }

public void OnNavClicked()
    {
        NavigationAidManager.Instance?.Toggle();
        bool on = NavigationAidManager.Instance?.IsVisible ?? false;
        if (navButtonLabel != null)
            navButtonLabel.text = on ? "Aides nav : ON" : "Aides nav : OFF";
    }


    void OnTypeStatChanged(WasteType type, int count)
    {
        switch (type)
        {
            case WasteType.Emballage: SetStat(statEmballage, "Emballages", count); break;
            case WasteType.Verre:     SetStat(statVerre,     "Verres",     count);  break;
            case WasteType.Aliment:   SetStat(statAliment,   "Aliments",   count);  break;
        }
    }

    void SetStat(Text t, string label, int count) { if (t) t.text = $"{label}: {count}"; }

    void RefreshStats()
    {
        if (ScoreManager.Instance == null) return;
        SetStat(statEmballage, "Emballages", ScoreManager.Instance.GetCorrectForType(WasteType.Emballage));
        SetStat(statVerre,     "Verres",     ScoreManager.Instance.GetCorrectForType(WasteType.Verre));
        SetStat(statAliment,   "Aliments",   ScoreManager.Instance.GetCorrectForType(WasteType.Aliment));
    }

    // ── UI Builder ────────────────────────────────────────────────────────────

    void BuildMenu()
    {
        menuRoot = new GameObject("HandMenuCanvas");
        menuRoot.transform.SetParent(transform, false);
        // Position devant la paume, légèrement relevé
        menuRoot.transform.localPosition = new Vector3(0f, 0.05f, 0.18f);
        menuRoot.transform.localRotation = Quaternion.Euler(45f, 0f, 0f);
        menuRoot.transform.localScale    = Vector3.one * 0.001f;

        var canvas = menuRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        menuRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(300f, 295f);

        // Raycaster XRI (permet au ray de la main droite d'interagir avec les boutons)
        menuRoot.AddComponent<TrackedDeviceGraphicRaycaster>();

        // Fond sombre semi-transparent
        var bg = MakeRect(menuRoot.transform, "BG");
        bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one;
        bg.offsetMin = bg.offsetMax = Vector2.zero;
        bg.gameObject.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.08f, 0.88f);

        // Titre
        MakeText(menuRoot.transform, "=== MENU TRI ===", 18, FontStyle.Bold, new Vector2(0, 93), new Vector2(280, 28));

        // Séparateur
        MakeSep(menuRoot.transform, new Vector2(0, 70), new Vector2(260, 2));

        // Stats par type
        statEmballage = MakeText(menuRoot.transform, "Emballages: 0", 15, FontStyle.Normal, new Vector2(0, 44), new Vector2(270, 26));
        statVerre     = MakeText(menuRoot.transform, "Verres: 0",     15, FontStyle.Normal, new Vector2(0, 12), new Vector2(270, 26));
        statAliment   = MakeText(menuRoot.transform, "Aliments: 0",   15, FontStyle.Normal, new Vector2(0, -20), new Vector2(270, 26));

        // Séparateur
        MakeSep(menuRoot.transform, new Vector2(0, -48), new Vector2(260, 2));

        // Bouton spawn
        MakeButton(menuRoot.transform, "Nouveau dechet aleatoire",
            new Vector2(0, -85), new Vector2(250, 46), new Color(0.17f, 0.52f, 0.17f));

        // Bouton aides navigation
        navButtonLabel = MakeNavButton(menuRoot.transform, new Vector2(0, -138), new Vector2(250, 40));
    }

    Font GetFont()
    {
        var f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return f ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    RectTransform MakeRect(Transform parent, string goName)
    {
        var go = new GameObject(goName);
        go.transform.SetParent(parent, false);
        return go.AddComponent<RectTransform>();
    }

    Text MakeText(Transform parent, string content, int size, FontStyle style, Vector2 pos, Vector2 dim)
    {
        var rt = MakeRect(parent, content.Length > 20 ? content.Substring(0, 8) : content);
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var t = rt.gameObject.AddComponent<Text>();
        t.text = content; t.fontSize = size; t.fontStyle = style;
        t.color = Color.white; t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
        return t;
    }

    void MakeSep(Transform parent, Vector2 pos, Vector2 dim)
    {
        var rt = MakeRect(parent, "Sep");
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        rt.gameObject.AddComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    }

void MakeButton(Transform parent, string label, Vector2 pos, Vector2 dim, Color bg)
    {
        var rt = MakeRect(parent, "BtnSpawn");
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var img = rt.gameObject.AddComponent<Image>();
        img.color = bg;
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None; // UIHoverEffect gère les visuels
        btn.onClick.AddListener(OnSpawnClicked);
        rt.gameObject.AddComponent<UIHoverEffect>();

        var lrt = MakeRect(rt, "Label");
        lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
        lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        var t = lrt.gameObject.AddComponent<Text>();
        t.text = label; t.fontSize = 14; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
    }

Text MakeNavButton(Transform parent, Vector2 pos, Vector2 dim)
    {
        var rt = MakeRect(parent, "BtnNav");
        rt.anchoredPosition = pos; rt.sizeDelta = dim;
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0.15f, 0.35f, 0.65f);
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(OnNavClicked);
        rt.gameObject.AddComponent<UIHoverEffect>();

        var lrt = MakeRect(rt, "Label");
        lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
        lrt.offsetMin = lrt.offsetMax = Vector2.zero;
        var t = lrt.gameObject.AddComponent<Text>();
        t.text = "Aides nav : OFF"; t.fontSize = 14; t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter; t.font = GetFont();
        return t;
    }

}
