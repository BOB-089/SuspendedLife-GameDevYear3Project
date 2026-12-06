using UnityEngine;

public class PlayerAnimationEventRelay : MonoBehaviour
{
    private void OnFootstep(AnimationEvent animationEvent)
    {
        PlayerManager.Instance.PlayerController.OnFootstep(animationEvent);
    }

    private void OnLand(AnimationEvent animationEvent)
    {
        PlayerManager.Instance.PlayerController.OnLand(animationEvent);
    }

    private void OnThrow(AnimationEvent animationEvent)
    {
        PlayerManager.Instance.HeldItemManager.ThrowItem();
    }

    private void DealWeaponDamage()
    {
        if (PlayerManager.Instance.HeldItemManager.heldItem is ContactWeapon weapon)
        {
            weapon.DealRayDamage();
        }
    }
}
