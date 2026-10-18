using GLTFast.Schema;
using UnityEngine;

public class ContactWeapon : Holdable
{
    [SerializeField] private Collider hitbox;
    [SerializeField] private int damage = 10;
    private bool canDealDamage;
    private bool oneFrameAttack;
    //animation
    private Animator playerAnimator;

    private new void Awake()
    {
        base.Awake();
        playerAnimator = PlayerManager.Instance.Animator;
    }

    public override void Use()
    {
        playerAnimator.SetTrigger("SwingArmAttack");
    }

    public void CanDealDamage() { canDealDamage = true; }
    public void CanDealDamage(bool oneFrameAttack) { canDealDamage = true; if (oneFrameAttack) { this.oneFrameAttack = true; } }
    public void CantDealDamage() { canDealDamage = false; }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out IDamageable target))
        {
            if (canDealDamage) { target.TakeDamage(damage); canDealDamage = false; }
        }
        if (oneFrameAttack) { canDealDamage = false; oneFrameAttack = false; }
    }
}