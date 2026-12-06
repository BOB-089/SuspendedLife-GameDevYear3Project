using UnityEngine;

public class DemonInteractionHandler : MonoBehaviour
{
    [SerializeField] private int damage = 25;
    [SerializeField] private GameObject fireEffect;
    [SerializeField] private float throwForce = 10f;
    [SerializeField] private float throwCooldown = 3f;
    [SerializeField, Range(0f, 1f)] private float throwChance = 0.5f;
    [SerializeField] private float holdableLevitateSpeed = 1f;
    [SerializeField] private float holdableLevitateHeight = 2f;
    private float nextThrowTime;

    private DemonManager demonManager;
    private Holdable holdable;
    private HoldableState holdableState = HoldableState.None;
    private enum HoldableState { None, Levitating, Throwing }

    private void Start()
    {
        demonManager = GetComponentInParent<DemonManager>();
    }

    private void Update()
    {
        switch (holdableState)
        {
            case HoldableState.Levitating: LevitateHoldable(); break;
            case HoldableState.Throwing: ThrowHoldable(); break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) { HandlePlayerInteraction(PlayerManager.Instance); return; }

        DynamicObstacle obstacle = other.GetComponent<DynamicObstacle>();
        if (obstacle != null) { HandleDynamicObstacleInteraction(obstacle); return; }

        Holdable holdable = other.GetComponent<Holdable>();
        if (holdable != null) { HandleHoldableInteraction(holdable); return; }
    }

    private void HandlePlayerInteraction(PlayerManager player)
    {
        //playerCollisions - start event / burn / scare / hit
        player.TakeDamage(damage);
        demonManager.ApplySlow(0.5f);
    }

    private void HandleDynamicObstacleInteraction(DynamicObstacle obstacle)
    {
        //DynamicObstacles - destroy / reset - onfire?
    }

    private void HandleHoldableInteraction(Holdable holdable)
    {
        if (holdableState != HoldableState.None || Time.time < nextThrowTime) return;
        if (PlayerManager.Instance.HeldItemManager.heldItem == holdable) { return; }
        if (holdable.GetComponentInChildren<Hazard>() != null) { return; }
        nextThrowTime = Time.time + throwCooldown;
        if (Random.value > throwChance) return;

        this.holdable = holdable;
        holdable.isHoldable = false;
        holdable.rb.isKinematic = true;
        holdableState = HoldableState.Levitating;
    }

    private void LevitateHoldable()
    {
        if (holdable == null) { holdableState = HoldableState.None; return; }
        Vector3 targetPosition = new Vector3(holdable.transform.position.x, holdableLevitateHeight, holdable.transform.position.z);
        holdable.transform.position = Vector3.MoveTowards(holdable.transform.position, targetPosition, holdableLevitateSpeed * Time.deltaTime);
        if (Vector3.Distance(holdable.transform.position, targetPosition) < 0.05f) { holdableState = HoldableState.Throwing; }
    }

    private void ThrowHoldable()
    {
        holdable.rb.isKinematic = false;
        holdable.rb.linearVelocity = Vector3.zero;
        holdable.rb.angularVelocity = Vector3.zero;
        GameObject fire = Instantiate(fireEffect, holdable.transform.position, Quaternion.identity);
        fire.transform.SetParent(holdable.transform);
        if (holdable.TryGetComponent<ContactWeapon>(out ContactWeapon weapon)) { weapon.EnableColliderDamage(); } // TODO Replace with fire collision damage
        Vector3 playerCenter = PlayerManager.Instance.CharacterController.bounds.center;
        Vector3 direction = (playerCenter - holdable.transform.position).normalized;
        holdable.rb.AddForce(direction * throwForce, ForceMode.Impulse);
        holdableState = HoldableState.None;
        holdable = null;
    }

    private void DestroyHoldable(Holdable holdable)
    {
        // TODO decide if certain holdables should have a chance of being destroyed
    }
}
