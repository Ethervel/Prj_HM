using UnityEngine;

public enum WasteType { Emballage, Verre, Aliment }

public class WasteItem : MonoBehaviour
{
    public WasteType wasteType;
    public string displayName;
    public Vector3 initialPosition { get; private set; }
    public Quaternion initialRotation { get; private set; }

    void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    public void ResetPosition()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
