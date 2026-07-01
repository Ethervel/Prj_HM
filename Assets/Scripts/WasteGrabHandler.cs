using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Gère les événements XRI pour chaque déchet.
// Quand le joueur lâche l'objet, vérifie s'il est dans une poubelle.
[RequireComponent(typeof(WasteItem))]
[RequireComponent(typeof(XRGrabInteractable))]
public class WasteGrabHandler : MonoBehaviour
{
    private WasteItem wasteItem;
    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        wasteItem = GetComponent<WasteItem>();
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
        grabInteractable.selectExited.RemoveListener(OnReleased);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        GameUI.Instance?.ShowWasteLabel(wasteItem.displayName);
    }

    void OnReleased(SelectExitEventArgs args)
    {
        GameUI.Instance?.HideWasteLabel();

        // Cherche une poubelle dans un rayon autour de la position de lâcher
        Collider[] hits = Physics.OverlapSphere(transform.position, 0.6f, ~0, QueryTriggerInteraction.Collide);
        BinController bin = null;
        foreach (var col in hits)
        {
            if (!col.isTrigger) continue;
            bin = col.GetComponent<BinController>();
            if (bin != null) break;
        }

        if (bin != null)
            bin.ProcessWaste(wasteItem);
        else
            wasteItem.ResetPosition();
    }
}
