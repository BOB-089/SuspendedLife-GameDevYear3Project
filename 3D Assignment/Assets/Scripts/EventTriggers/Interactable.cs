using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] private UnityEvent onInteracted;

    public void Interact()
    {
        if (TryGetComponent<Holdable>(out Holdable holdable))
        {
            PlayerManager.Instance.HeldItemManager.EquipItem(holdable);
        }
        onInteracted.Invoke();
    }
}