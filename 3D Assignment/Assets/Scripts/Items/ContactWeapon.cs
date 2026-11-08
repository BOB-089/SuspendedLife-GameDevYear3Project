using UnityEngine;

public class ContactWeapon : Holdable
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackDistance = 2f;
    private GameObject attackIcon;
    private HeldItemManager heldItemManager;
    private Camera mainCamera;
    private IDamageable damageable;
    private bool canDealColliderDamage;

    protected override void Awake()
    {
        base.Awake();
        attackIcon = PlayerManager.Instance.AttackIcon;
        heldItemManager = PlayerManager.Instance.HeldItemManager;
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (heldItemManager.heldItem == null) { attackIcon.SetActive(false); }
        if (heldItemManager.heldItem != this) { return; }
        damageable = null;
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        if (Physics.Raycast(ray, out RaycastHit objectHit, attackDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (objectHit.transform.TryGetComponent<IDamageable>(out damageable))
            {
                attackIcon.SetActive(true);
                return;
            }
        }
        attackIcon.SetActive(false);
    }

    public override void Use()
    {
        PlayerManager.Instance.Animator.SetTrigger("SwingArmAttack");
    }

    public void DealRayDamage()
    {
        if (damageable == null) return;
        damageable.TakeDamage(damage);
    }

    public void EnableColliderDamage()
    {
        canDealColliderDamage = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDealColliderDamage) return;
        if (other.TryGetComponent(out IDamageable target)) { target.TakeDamage(damage); }
        canDealColliderDamage = false;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!canDealColliderDamage) return;
        if (other.collider.TryGetComponent(out IDamageable target)) { target.TakeDamage(damage); }
        canDealColliderDamage = false;
    }
}