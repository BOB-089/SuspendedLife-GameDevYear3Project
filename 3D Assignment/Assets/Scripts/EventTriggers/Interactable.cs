using UnityEngine;
using UnityEngine.Events;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Interactable : MonoBehaviour
{
    [SerializeField] private UnityEvent onInteracted;

    private void Awake()
    {
        int interactableLayer = LayerMask.NameToLayer("Interactable");
        SetLayerRecursively(transform, interactableLayer);
    }

    private void SetLayerRecursively(Transform transform, int interactableLayer)
    {
        transform.gameObject.layer = interactableLayer;
        for (int i = 0; i < transform.childCount; i++)
        {
            SetLayerRecursively(transform.GetChild(i), interactableLayer);
        }
    }


    public void Interact()
    {
        if (TryGetComponent<Holdable>(out Holdable holdable))
        {
            PlayerManager.Instance.HeldItemManager.EquipItem(holdable);
        }
        onInteracted.Invoke();
    }
}
