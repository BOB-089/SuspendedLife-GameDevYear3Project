using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private float interactRadius = 0.1f;
    [SerializeField] private GameObject interactIcon;
    private LayerMask interactableMask;
    private LayerMask interactionBlockerMask;
    private HeldItemManager heldItemManager;
    private Camera mainCamera;
    private Interactable interactable;

    private void Awake()
    {
        heldItemManager = PlayerManager.Instance.HeldItemManager;
        mainCamera = Camera.main;
        interactableMask = LayerMask.GetMask("Interactable");
        interactionBlockerMask = ~LayerMask.GetMask("Player");
    }

    private void Update()
    {
        interactable = null;
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        if (Physics.SphereCast(ray, interactRadius, out RaycastHit interactableHit, interactDistance, interactableMask, QueryTriggerInteraction.Ignore))
        {
            Vector3 direction = interactableHit.collider.bounds.center - mainCamera.transform.position;
            if (Physics.Raycast(mainCamera.transform.position, direction.normalized, out RaycastHit colliderHit, interactDistance, interactionBlockerMask, QueryTriggerInteraction.Ignore))
            {
                if (colliderHit.collider == interactableHit.collider)
                {
                    bool isHeldItem = heldItemManager.HasItem && interactableHit.transform == heldItemManager.heldItem.transform;
                    bool isHoldDisabled = interactableHit.transform.TryGetComponent(out Holdable holdable) && !holdable.isHoldable;
                    if (!isHeldItem && !isHoldDisabled && interactableHit.transform.TryGetComponent(out interactable))
                    {
                        interactIcon.SetActive(!PlayerManager.Instance.AttackIcon.activeSelf);
                        return;
                    }
                }
            }
        }
        interactIcon.SetActive(false);
    }

    public void TryInteract()
    {
        if (interactable == null) return;
        interactable.Interact();
    }
}
