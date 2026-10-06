using UnityEngine;

public class Holdable : MonoBehaviour
{
    [SerializeField] private Transform attachPoint;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnEquip(Transform handAttachPoint)
    {
        if (rb != null) { rb.isKinematic = true; }
        transform.SetParent(handAttachPoint);
        transform.localPosition = -attachPoint.localPosition;
        transform.localRotation = Quaternion.Inverse(attachPoint.localRotation);
    }

    public void OnDrop()
    {
        transform.SetParent(null);
        if (rb != null) { rb.isKinematic = false; }
    }

    public virtual void Use()
    {
        Debug.Log($"{name} used");
    }
}