using UnityEngine;

public class EmbedOnCollision : MonoBehaviour
{
    private Rigidbody parentRB;
    private Transform anchor;
    private bool stuck = false;
    private Transform lastStuckParent;

    private void Awake()
    {
        parentRB = GetComponentInParent<Rigidbody>();
        anchor = new GameObject("KnifeAnchor").transform;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) { return; }
        if (parentRB.isKinematic) { return; }
        if (parentRB.linearVelocity.magnitude < 1f) { return; }

        parentRB.linearVelocity = Vector3.zero;
        parentRB.angularVelocity = Vector3.zero;
        parentRB.isKinematic = true;

        anchor.SetParent(null);
        anchor.position = parentRB.transform.position;
        anchor.rotation = parentRB.transform.rotation;
        anchor.SetParent(other.transform, true);

        stuck = true;
        lastStuckParent = other.transform;
    }

    private void LateUpdate()
    {
        if (!stuck) { return; }
        if (PlayerManager.Instance.HeldItemManager.HasItem && parentRB == PlayerManager.Instance.HeldItemManager.heldItem.rb) { stuck = false; return; }
        parentRB.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
    }
}
