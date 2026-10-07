using UnityEngine;

public class HeldItemManager : MonoBehaviour
{
    [SerializeField] private Transform handAttachPoint;
    private Holdable heldItem;
    public bool HasItem => heldItem != null;

    public void EquipItem(Holdable item)
    {
        if (heldItem != null) { DropItem(); }
        heldItem = item;
        heldItem.rb.isKinematic = true;
        heldItem.transform.SetParent(handAttachPoint);
        heldItem.transform.localPosition = Vector3.zero;
        heldItem.transform.localRotation = Quaternion.identity;
    }

    public void DropItem()
    {
        if (heldItem == null) { return; }
        heldItem.transform.SetParent(null);
        heldItem.rb.isKinematic = false;
        heldItem = null;
    }

    public void UseItem()
    {
        if (heldItem == null) { return; }
        heldItem.Use();
    }
}