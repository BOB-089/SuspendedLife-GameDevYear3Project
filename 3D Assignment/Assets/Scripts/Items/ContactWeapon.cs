using GLTFast.Schema;
using UnityEngine;

public class ContactWeapon : Holdable
{
    [SerializeField] private int damage = 10;
    private bool canDealColliderDamage;

    public override void Use()
    {
        PlayerManager.Instance.Animator.SetTrigger("SwingArmAttack");
    }

    public void DealRayDamage()
    {
        // SphereCast from camera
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