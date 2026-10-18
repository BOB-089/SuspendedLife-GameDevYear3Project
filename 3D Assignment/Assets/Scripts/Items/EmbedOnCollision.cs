using UnityEngine;

public class EmbedOnCollision : MonoBehaviour
{
    private Rigidbody parentRB;
    private Transform anchor;
    private bool stuck = false;
    private Transform lastStuckParent;
    private HeldItemManager heldItemManager;

    private void Awake()
    {
        parentRB = GetComponentInParent<Rigidbody>();
        anchor = new GameObject("KnifeAnchor").transform;
        heldItemManager = PlayerManager.Instance.HeldItemManager;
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
        parentRB.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
        // use object on other - eg to deal its damage
        stuck = true;
        lastStuckParent = other.transform;
    }

    private void LateUpdate()
    {
        if (!stuck) { return; }
        if (heldItemManager.HasItem && parentRB == heldItemManager.heldItem.rb) { stuck = false; return; }
        parentRB.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
    }
}
