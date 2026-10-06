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
        heldItem.OnEquip(handAttachPoint);
    }

    public void DropItem()
    {
        if (heldItem == null) { return; }
        heldItem.OnDrop();
        heldItem = null;
    }

    public void UseItem()
    {
        if (heldItem == null) { return; }
        heldItem.Use();
    }
}