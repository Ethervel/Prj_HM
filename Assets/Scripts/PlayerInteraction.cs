using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Fallback souris pour tester en éditeur sans casque.
// Sur Quest, les déchets sont gérés par XRGrabInteractable + WasteGrabHandler.
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float holdDistance = 3f;
    [SerializeField] private float pickupRange = 15f;

    private WasteItem heldItem;
    private Rigidbody heldRb;
    private Camera cam;

    void Start() => cam = Camera.main;

    void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (heldItem == null) TryPickup();
            else TryDrop();
        }

        if (heldItem != null) DragItem();
    }

    void TryPickup()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        if (!Physics.Raycast(ray, out RaycastHit hit, pickupRange)) return;

        WasteItem waste = hit.collider.GetComponentInParent<WasteItem>();
        if (waste == null) return;

        // Ne pas interférer si XRI tient déjà l'objet
        var grab = waste.GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return;

        heldItem = waste;
        heldRb = waste.GetComponent<Rigidbody>();
        if (heldRb != null) { heldRb.isKinematic = true; heldRb.useGravity = false; }
        GameUI.Instance?.ShowWasteLabel(waste.displayName);
    }

    void DragItem()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 screenPos = new Vector3(mousePos.x, mousePos.y, holdDistance);
        Vector3 target = cam.ScreenToWorldPoint(screenPos);
        heldItem.transform.position = Vector3.Lerp(heldItem.transform.position, target, Time.deltaTime * 20f);
    }

    void TryDrop()
    {
        if (heldRb != null) { heldRb.isKinematic = false; heldRb.useGravity = true; }
        GameUI.Instance?.HideWasteLabel();

        Collider[] hits = Physics.OverlapSphere(heldItem.transform.position, 0.6f, ~0, QueryTriggerInteraction.Collide);
        BinController bin = null;
        foreach (var col in hits)
        {
            if (!col.isTrigger) continue;
            bin = col.GetComponent<BinController>();
            if (bin != null) break;
        }

        if (bin != null)
            bin.ProcessWaste(heldItem);
        else
            heldItem.ResetPosition();

        heldItem = null;
        heldRb = null;
    }
}
