using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class NavigationAidManager : MonoBehaviour
{
    public static NavigationAidManager Instance { get; private set; }

    private bool visible = false;

    private List<GameObject> arrows = new List<GameObject>();

    private struct LabelEntry { public GameObject go; public WasteItem waste; }
    private List<LabelEntry> labels = new List<LabelEntry>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        BuildArrows();
        BuildLabels();
        SetVisible(false);
    }

    void Update()
    {
        if (!visible) return;
        var cam = Camera.main;
        float bob = Mathf.Sin(Time.time * 2.2f) * 0.06f;
        foreach (var entry in labels)
        {
            if (entry.go == null || entry.waste == null) continue;
            bool active = entry.waste.gameObject.activeSelf;
            entry.go.SetActive(active);
            if (active)
            {
                entry.go.transform.position = entry.waste.transform.position + Vector3.up * (0.55f + bob);
                if (cam != null)
                    entry.go.transform.rotation = Quaternion.LookRotation(
                        entry.go.transform.position - cam.transform.position);
            }
        }
    }

    public bool IsVisible => visible;
    public void Toggle() => SetVisible(!visible);

    void SetVisible(bool v)
    {
        visible = v;
        foreach (var a in arrows) if (a) a.SetActive(v);
        foreach (var l in labels)
            if (l.go != null)
                l.go.SetActive(v && l.waste != null && l.waste.gameObject.activeSelf);
    }

    // ── Arrows ────────────────────────────────────────────────────────────────

    void BuildArrows()
    {
        foreach (var bin in FindObjectsByType<BinController>(FindObjectsSortMode.None))
        {
            var arrow = MakeArrow(bin.transform.position, GetTypeColor(bin.acceptedType));
            if (arrow != null) arrows.Add(arrow);
        }
    }

    GameObject MakeArrow(Vector3 binPos, Color color)
    {
        Vector3 flat = new Vector3(binPos.x, 0f, binPos.z);
        Vector3 dir  = flat.magnitude > 0.01f ? flat.normalized : Vector3.forward;
        float   dist = flat.magnitude;

        var root = new GameObject("NavArrow");
        root.transform.position = dir * Mathf.Clamp(dist * 0.45f, 0.6f, 3f);
        root.transform.position = new Vector3(root.transform.position.x, 0.02f, root.transform.position.z);
        root.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);

        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        // Shaft
        AddPart(root.transform, Vector3.zero,                   new Vector3(0.10f, 0.015f, 0.55f), Vector3.zero,           color, sh);
        // Wings
        AddPart(root.transform, new Vector3(-0.09f, 0f,  0.25f), new Vector3(0.10f, 0.015f, 0.24f), new Vector3(0, 45f, 0), color, sh);
        AddPart(root.transform, new Vector3( 0.09f, 0f,  0.25f), new Vector3(0.10f, 0.015f, 0.24f), new Vector3(0,-45f, 0), color, sh);

        return root;
    }

    void AddPart(Transform parent, Vector3 lPos, Vector3 lScale, Vector3 lEuler, Color color, Shader sh)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(parent, false);
        go.transform.localPosition    = lPos;
        go.transform.localScale       = lScale;
        go.transform.localEulerAngles = lEuler;
        Destroy(go.GetComponent<BoxCollider>());
        var mat = new Material(sh ?? Shader.Find("Standard"));
        mat.color = color;
        go.GetComponent<Renderer>().material = mat;
    }

    // ── Floating labels ───────────────────────────────────────────────────────

    void BuildLabels()
    {
        foreach (var waste in FindObjectsByType<WasteItem>(FindObjectsSortMode.None))
            labels.Add(MakeLabel(waste));
    }

    LabelEntry MakeLabel(WasteItem waste)
    {
        var go = new GameObject("NavLabel");
        go.transform.position   = waste.transform.position + Vector3.up * 0.55f;
        go.transform.localScale = Vector3.one * 0.003f;

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(150f, 44f);

        // Fond semi-transparent
        var bg = new GameObject("BG");
        bg.transform.SetParent(go.transform, false);
        var bgRt = bg.AddComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = bgRt.offsetMax = Vector2.zero;
        bg.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.70f);

        // Texte coloré
        var tGo = new GameObject("T");
        tGo.transform.SetParent(go.transform, false);
        var tRt = tGo.AddComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one;
        tRt.offsetMin = tRt.offsetMax = Vector2.zero;
        var t = tGo.AddComponent<Text>();
        t.text      = waste.displayName;
        t.fontSize  = 22;
        t.color     = GetTypeColor(waste.wasteType);
        t.alignment = TextAnchor.MiddleCenter;
        t.fontStyle = FontStyle.Bold;
        t.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")
                   ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

        return new LabelEntry { go = go, waste = waste };
    }

    // ── Utils ─────────────────────────────────────────────────────────────────

    Color GetTypeColor(WasteType type)
    {
        switch (type)
        {
            case WasteType.Emballage: return new Color(1f,    0.82f, 0f);
            case WasteType.Verre:     return new Color(0.15f, 0.80f, 0.15f);
            case WasteType.Aliment:   return new Color(0.65f, 0.38f, 0.10f);
            default:                  return Color.white;
        }
    }
}
