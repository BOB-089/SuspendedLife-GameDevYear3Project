using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float damageInterval = 1f;
    private float nextDamageTime;

    private Holdable parentHoldable;

    private void Start()
    {
        parentHoldable = GetComponentInParent<Holdable>();
        if (parentHoldable != null) { parentHoldable.isHoldable = false; }
    }

    private void OnDestroy()
    {
        if (parentHoldable != null) { parentHoldable.isHoldable = true; }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out Holdable holdable)) { holdable.isHoldable = false; }

        if (Time.time < nextDamageTime) { return; }

        if (other.CompareTag("Player"))
        {
            PlayerManager.Instance.TakeDamage(damage);
            nextDamageTime = Time.time + damageInterval;
        }
    }
}
