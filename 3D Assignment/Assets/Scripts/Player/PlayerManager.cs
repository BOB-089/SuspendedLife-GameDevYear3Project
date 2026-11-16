using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }
    [HideInInspector] public HeldItemManager HeldItemManager { get; private set; }
    [HideInInspector] public PlayerInteract PlayerInteract { get; private set; }
    [HideInInspector] public PlayerInput PlayerInput { get; private set; }
    [HideInInspector] public Animator Animator { get; private set; }
    [HideInInspector] public PlayerController PlayerController { get; private set; }
    [HideInInspector] public PlayerHiding PlayerHiding { get; private set; }
    [field: SerializeField] public GameObject AttackIcon { get; private set; }

    private CharacterController characterController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        HeldItemManager = GetComponent<HeldItemManager>();
        PlayerInteract = GetComponent<PlayerInteract>();
        PlayerInput = GetComponent<PlayerInput>();
        Animator = GetComponentInChildren<Animator>();
        characterController = GetComponent<CharacterController>();
        PlayerController = GetComponent<PlayerController>();
        PlayerHiding = GetComponent<PlayerHiding>();
    }

    public void DisablePlayerControls()
    {
        Animator.SetFloat("Speed", 0f);
        Animator.SetFloat("MotionSpeed", 0f);
        PlayerInput.enabled = false;
        characterController.enabled = false;
        PlayerController.enabled = false;
    }

    public void EnablePlayerControls()
    {
        PlayerInput.enabled = true;
        characterController.enabled = true;
        PlayerController.enabled = true;
    }
}