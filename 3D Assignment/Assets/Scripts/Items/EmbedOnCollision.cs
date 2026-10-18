using UnityEngine;

public class EmbedOnCollision : MonoBehaviour
{
    private Rigidbody parentRB;
    private Transform anchor;
    private bool stuck = false;
    private Transform lastStuckParent;
    private HeldItemManager heldItemManager;
    private ContactWeapon contactWeapon;

    private void Awake()
    {
        parentRB = GetComponentInParent<Rigidbody>();
        anchor = new GameObject("EmbeddedItemAnchor").transform;
        heldItemManager = PlayerManager.Instance.HeldItemManager;
        contactWeapon = GetComponentInParent<ContactWeapon>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) { return; }
        if (parentRB.isKinematic) { return; }
        if (parentRB.linearVelocity.magnitude < 1f) { return; }
        parentRB.linearVelocity = Vector3.zero;
        parentRB.angularVelocity = Vector3.zero;
        parentRB.isKinematic = true;
        if ( anchor == null ) { anchor = new GameObject("EmbeddedItemAnchor").transform; }
        anchor.SetParent(null);
        anchor.position = parentRB.transform.position;
        anchor.rotation = parentRB.transform.rotation;
        anchor.SetParent(other.transform, true);
        parentRB.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
        contactWeapon.CanDealDamage(oneFrameAttack: true);
        stuck = true;
        lastStuckParent = other.transform;
    }

    private void LateUpdate()
    {
        if (!stuck) { return; }
        if (lastStuckParent == null)
        {
            stuck = false;
            parentRB.isKinematic = false;
            parentRB.transform.SetParent(null);
            return;
        }
        if (heldItemManager.HasItem && parentRB == heldItemManager.heldItem.rb) { stuck = false; return; }
        parentRB.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
    }
}