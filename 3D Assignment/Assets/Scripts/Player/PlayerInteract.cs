using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private GameObject interactIcon;
    private HeldItemManager heldItemManager;
    private Camera mainCamera;
    private Interactable interactable;

    private void Awake()
    {
        heldItemManager = PlayerManager.Instance.HeldItemManager;
        mainCamera = Camera.main;
    }

    private void Update()
    {
        interactable = null;
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        if (Physics.Raycast(ray, out RaycastHit objectHit, interactDistance)) // make skip triggers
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