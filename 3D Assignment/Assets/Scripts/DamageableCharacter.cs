using System.Collections;
using UnityEngine;

public abstract class DamageableCharacter : MonoBehaviour, IDamageable
{
    [SerializeField] protected int health = 100;
    [SerializeField] protected GameObject damagedParticles;
    [SerializeField, Range(0f, 1f)] private float minSpeedMultiplier = 0.25f;
    [SerializeField] protected float slowPercentPerDamage = 0.025f;
    [SerializeField] protected float damageSlowDuration = 3f;

    private float currentSlowPercent;
    protected float speedMultiplier;

    public void TakeDamage(int damage)
    {
        health -= damage;
        ApplySlow(damage);
        OnDamaged(damage);
        if (health <= 0) { Die(); }
    }

    protected virtual void Die() { gameObject.SetActive(false); }

    protected void ApplySlow(int damage)
    {
        float slowPercentage = damage * slowPercentPerDamage;
        currentSlowPercent += slowPercentage;
        speedMultiplier = Mathf.Max(minSpeedMultiplier, 1f - currentSlowPercent);
        UpdateMovementSpeed();
        StartCoroutine(RemoveSlowAfterDuration(slowPercentage));
    }

    public void ApplySlow(float slowPercentage)
    {
        currentSlowPercent += slowPercentage;
        speedMultiplier = Mathf.Max(minSpeedMultiplier, 1f - currentSlowPercent);
        UpdateMovementSpeed();
        StartCoroutine(RemoveSlowAfterDuration(slowPercentage));
    }

    private IEnumerator RemoveSlowAfterDuration(float slowPercentage)
    {
        yield return new WaitForSeconds(damageSlowDuration);
        currentSlowPercent -= slowPercentage;
        currentSlowPercent = Mathf.Max(0f, currentSlowPercent);
        speedMultiplier = Mathf.Max(minSpeedMultiplier, 1f - currentSlowPercent);
        UpdateMovementSpeed();
    }

    protected virtual void OnDamaged(int damage)
    {
        if (damagedParticles) { Instantiate(damagedParticles, transform.position, Quaternion.identity); }
    }

    protected abstract void UpdateMovementSpeed();
}
