using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private GameObject interactIcon;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        if (Physics.Raycast(ray, out RaycastHit objectHit, interactDistance))
        {
            if (objectHit.transform.TryGetComponent(out Interactable interactable)) // skip if is held item, or connect hand and item to screen
            {
                if (!interactIcon.activeSelf) { interactIcon.SetActive(true); }
                if (Keyboard.current.eKey.wasPressedThisFrame) { interactable.Interact(); } // Maybe move to input system
                return;
            }
        }
        if (interactIcon.activeSelf) { interactIcon.SetActive(false); }
    }
}