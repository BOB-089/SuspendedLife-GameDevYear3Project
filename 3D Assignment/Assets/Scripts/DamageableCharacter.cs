using System.Collections;
using UnityEngine;

public abstract class DamageableCharacter : MonoBehaviour, IDamageable
{
    [SerializeField] protected int health = 100;
    [SerializeField] protected GameObject damagedParticles;
    [SerializeField] protected float slowPercentPerDamage = 0.05f;
    [SerializeField] protected float damageSlowDuration = 3f;

    protected float currentSpeedReduction;

    public void TakeDamage(int damage)
    {
        health -= damage;
        ApplySlow(damage);
        OnDamaged(damage);
        if (health <= 0) { Die(); }
    }

    protected virtual void Die() { gameObject.SetActive(false); }

    protected virtual void ApplySlow(int damage)
    {
        float speedReduction = damage * slowPercentPerDamage;
        currentSpeedReduction += speedReduction;
        UpdateMovementSpeed();
        StartCoroutine(RemoveSlowAfterDuration(speedReduction));
    }
    private IEnumerator RemoveSlowAfterDuration(float speedReduction)
    {
        yield return new WaitForSeconds(damageSlowDuration);
        currentSpeedReduction -= speedReduction;
        currentSpeedReduction = Mathf.Max(0f, currentSpeedReduction);
        UpdateMovementSpeed();
    }

    protected virtual void OnDamaged(int damage)
    {
        if (damagedParticles) { Instantiate(damagedParticles, transform.position, Quaternion.identity); }
    }

    protected abstract void UpdateMovementSpeed();
}