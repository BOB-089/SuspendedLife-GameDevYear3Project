using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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

    [SerializeField] private Image bloodOverlay;
    [SerializeField] private float bloodAlphaPerDamage = 0.02f;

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
        PlayerController.ApplySpeedMultiplier(speedMultiplier);
    }

    protected override void OnDamaged(int damage)
    {
        Color color = bloodOverlay.color;
        color.a = Mathf.Clamp01(color.a + damage * bloodAlphaPerDamage);
        bloodOverlay.color = color;
    }

    private void Update()
    {
        Color color = bloodOverlay.color;
        color.a = Mathf.MoveTowards(color.a, 0f, Time.deltaTime * 0.2f);
        bloodOverlay.color = color;
    }

    protected override void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
