using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private float interactRadius = 0.1f;
    [SerializeField] private GameObject interactIcon;
    [SerializeField] private LayerMask interactableMask;
    private HeldItemManager heldItemManager;
    private Camera mainCamera;
    private Interactable interactable;

    private void Awake()
    {
        heldItemManager = PlayerManager.Instance.HeldItemManager;
        mainCamera = Camera.main;
        interactableMask = LayerMask.GetMask("Interactable");
    }

    private void Update()
    {
        interactable = null;
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        if (Physics.SphereCast(ray, interactRadius, out RaycastHit objectHit, interactDistance, interactableMask, QueryTriggerInteraction.Ignore))
        {
            bool isHeldItem = heldItemManager.HasItem && objectHit.transform == heldItemManager.heldItem.transform;
            if (!isHeldItem && objectHit.transform.TryGetComponent(out interactable))
            {
                interactIcon.SetActive(true);
                return;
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