using UnityEngine;

public class EmbedOnCollision : MonoBehaviour
{
    private Rigidbody parentRB;

    private void Awake()
    {
        parentRB = GetComponentInParent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;
        if (parentRB.isKinematic) return;
        if (parentRB.linearVelocity.magnitude < 1f) return;

        parentRB.linearVelocity = Vector3.zero;
        parentRB.angularVelocity = Vector3.zero;
        parentRB.isKinematic = true;

        // Preserve current world scale
        Vector3 worldScale = parentRB.transform.lossyScale;

        parentRB.transform.SetParent(other.transform, true); // not working

        parentRB.transform.localScale = new Vector3(
            1f / other.transform.lossyScale.x,
            1f / other.transform.lossyScale.y,
            1f / other.transform.lossyScale.z
        );
    }
}