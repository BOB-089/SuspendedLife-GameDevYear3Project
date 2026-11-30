using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : DamageableCharacter
{
    public static PlayerManager Instance { get; private set; }
    [HideInInspector] public HeldItemManager HeldItemManager { get; private set; }
    [HideInInspector] public PlayerInteract PlayerInteract { get; private set; }
    [HideInInspector] public PlayerInput PlayerInput { get; private set; }
    [HideInInspector] public Animator Animator { get; private set; }
    [HideInInspector] public PlayerController PlayerController { get; private set; }
    [HideInInspector] public CharacterController CharacterController { get; private set; }
    [HideInInspector] public PlayerHiding PlayerHiding { get; private set; }
    [field: SerializeField] public GameObject AttackIcon { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HeldItemManager = GetComponent<HeldItemManager>();
        PlayerInteract = GetComponent<PlayerInteract>();
        PlayerInput = GetComponent<PlayerInput>();
        Animator = GetComponentInChildren<Animator>();
        CharacterController = GetComponent<CharacterController>();
        PlayerController = GetComponent<PlayerController>();
        PlayerHiding = GetComponent<PlayerHiding>();
    }

    public void DisablePlayerControls()
    {
        Animator.SetFloat("Speed", 0f);
        Animator.SetFloat("MotionSpeed", 0f);
        PlayerInput.enabled = false;
        CharacterController.enabled = false;
        PlayerController.enabled = false;
    }

    public void EnablePlayerControls()
    {
        PlayerInput.enabled = true;
        CharacterController.enabled = true;
        PlayerController.enabled = true;
    }

    protected override void UpdateMovementSpeed()
    {
        PlayerController.ApplySpeedReduction(currentSpeedReduction);
    }

    protected override void OnDamaged(int damage)
    {
        // TODO blood overlay
    }

    protected override void Die()
    {
        // TODO
    }
}