using UnityEngine;

public class EmbedOnCollision : MonoBehaviour
{
    private Rigidbody parentRB;

    void Awake()
    {
        parentRB = GetComponentInParent<Rigidbody>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) { return; }
        if (parentRB.isKinematic) { return; }
        if (parentRB.linearVelocity.magnitude < 1f) { return; }
        parentRB.linearVelocity = Vector3.zero;
        parentRB.angularVelocity = Vector3.zero;
        parentRB.isKinematic = true;
        parentRB.transform.SetParent(other.transform);
    }
}