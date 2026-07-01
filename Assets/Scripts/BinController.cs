using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class BinController : MonoBehaviour
{
    public WasteType acceptedType;
    public string binDisplayName;

    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip errorClip;

    private Renderer[] childRenderers;
    private Color originalColor;
    private AudioSource audioSource;

    void Awake()
    {
        childRenderers = GetComponentsInChildren<Renderer>();
        if (childRenderers.Length > 0)
            originalColor = childRenderers[0].sharedMaterial.color;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        audioSource.playOnAwake = false;
    }

    void OnTriggerEnter(Collider other)
    {
        WasteItem waste = other.GetComponentInParent<WasteItem>();
        if (waste == null || !waste.gameObject.activeSelf) return;

        // Ignorer si l'objet est encore tenu par un interacteur XRI
        var grab = waste.GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return;

        ProcessWaste(waste);
    }

    public void ProcessWaste(WasteItem waste)
    {
        bool correct = acceptedType == waste.wasteType;
        SessionLogger.Instance?.LogWasteSort(waste.wasteType, correct);

        FlashColor(correct);

        if (correct)
        {
            ScoreManager.Instance?.AddCorrect(waste.wasteType);
            GameUI.Instance?.HideWasteLabel();
            waste.gameObject.SetActive(false);
        }
        else
        {
            ScoreManager.Instance?.AddError();
            waste.ResetPosition();
        }
    }

    public void FlashColor(bool correct)
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(correct ? Color.green : Color.red));
        if (correct && successClip != null) audioSource.PlayOneShot(successClip);
        else if (!correct && errorClip != null) audioSource.PlayOneShot(errorClip);
    }

    private IEnumerator FlashRoutine(Color flashColor)
    {
        foreach (var r in childRenderers)
            r.material.color = flashColor;
        yield return new WaitForSeconds(1f);
        foreach (var r in childRenderers)
            r.material.color = originalColor;
    }
}
