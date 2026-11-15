using UnityEngine;

public class HeldItemManager : MonoBehaviour
{
    [SerializeField] private Transform handAttachPoint;
    [SerializeField] private float throwForce = 5f;
    [HideInInspector] public Holdable heldItem;
    [HideInInspector] public bool HasItem => heldItem != null;
    private Camera playerCamera;
    private bool throwing = false;

    private void Start()
    {
        playerCamera = Camera.main;
    }

    public void EquipItem(Holdable item)
    {
        if (item == null) { return; }
        if (heldItem != null) { DropItem(); }
        heldItem = item;
        heldItem.rb.isKinematic = true;
        heldItem.transform.SetParent(handAttachPoint);
        heldItem.transform.localPosition = Vector3.zero;
        heldItem.transform.localRotation = Quaternion.identity;
        Debug.Log(-heldItem.attachPoint.localPosition);
        heldItem.transform.localRotation = Quaternion.Inverse(heldItem.attachPoint.localRotation);
        heldItem.transform.localPosition = -(heldItem.transform.localRotation * heldItem.attachPoint.localPosition);
    }

    public void DropItem()
    {
        if (heldItem == null || throwing == true) { return; }
        heldItem.transform.SetParent(null);
        heldItem.rb.isKinematic = false;
        heldItem = null;
    }

    public void ChargeThrow()
    {
        // Show bar until it throws
    }

    public void StartThrowingItem()
    {
        if (heldItem == null || throwing == true) { return; }
        throwing = true;
        PlayerManager.Instance.Animator.SetTrigger("Throw");
    }

    public void ThrowItem()
    {
        if (heldItem == null) { return; }
        heldItem.transform.SetParent(null);
        heldItem.rb.isKinematic = false;
        Vector3 targetPoint = playerCamera.transform.position + playerCamera.transform.forward * 5f;
        Vector3 arc = Vector3.up * 0.4f;
        Vector3 throwDirection = ((targetPoint - heldItem.transform.position) + arc).normalized;
        heldItem.rb.linearVelocity += throwDirection * throwForce;
        heldItem.GetComponentInChildren<ContactWeapon>()?.EnableColliderDamage();
        heldItem = null;
        throwing = false;
    }

    public void UseItem()
    {
        if (heldItem == null) { return; }
        heldItem.Use();
    }
}