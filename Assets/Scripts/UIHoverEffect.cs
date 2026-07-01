using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

// Animation hover/press sur les boutons du menu VR.
// Fonctionne via EventSystem (souris ET ray XRI via XRUIInputModule).
[RequireComponent(typeof(Selectable))]
public class UIHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private float hoverScale   = 1.07f;
    [SerializeField] private float animDuration = 0.12f;

    private Vector3 baseScale;
    private Image   targetImage;
    private Color   baseColor;
    private Coroutine scaleAnim;
    private Coroutine colorAnim;

    void Awake()
    {
        baseScale   = transform.localScale;
        targetImage = GetComponent<Image>();
        if (targetImage != null) baseColor = targetImage.color;
    }

public void SetBaseColor(Color c)
    {
        baseColor = c;
        if (targetImage != null) targetImage.color = c;
    }


    public void OnPointerEnter(PointerEventData _)
    {
        AnimScale(baseScale * hoverScale);
        AnimColor(baseColor * 1.35f);
    }

    public void OnPointerExit(PointerEventData _)
    {
        AnimScale(baseScale);
        AnimColor(baseColor);
    }

    public void OnPointerClick(PointerEventData _)
    {
        StopAll();
        StartCoroutine(ClickPulse());
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    void AnimScale(Vector3 target)
    {
        if (scaleAnim != null) StopCoroutine(scaleAnim);
        scaleAnim = StartCoroutine(LerpScale(target));
    }

    void AnimColor(Color target)
    {
        if (targetImage == null) return;
        if (colorAnim != null) StopCoroutine(colorAnim);
        colorAnim = StartCoroutine(LerpColor(target));
    }

    void StopAll()
    {
        if (scaleAnim != null) StopCoroutine(scaleAnim);
        if (colorAnim != null) StopCoroutine(colorAnim);
    }

    IEnumerator LerpScale(Vector3 target)
    {
        float t = 0f;
        Vector3 from = transform.localScale;
        while (t < 1f)
        {
            t += Time.deltaTime / animDuration;
            transform.localScale = Vector3.Lerp(from, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.localScale = target;
    }

    IEnumerator LerpColor(Color target)
    {
        float t = 0f;
        Color from = targetImage.color;
        while (t < 1f)
        {
            t += Time.deltaTime / animDuration;
            targetImage.color = Color.Lerp(from, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        targetImage.color = target;
    }

    IEnumerator ClickPulse()
    {
        // Rétrécit puis revient à la taille normale
        float t = 0f;
        Vector3 squish = baseScale * 0.91f;
        while (t < 1f) { t += Time.deltaTime / 0.07f; transform.localScale = Vector3.Lerp(baseScale, squish, Mathf.SmoothStep(0f, 1f, t)); yield return null; }
        t = 0f;
        while (t < 1f) { t += Time.deltaTime / 0.09f; transform.localScale = Vector3.Lerp(squish, baseScale, Mathf.SmoothStep(0f, 1f, t)); yield return null; }
        transform.localScale = baseScale;
    }
}
