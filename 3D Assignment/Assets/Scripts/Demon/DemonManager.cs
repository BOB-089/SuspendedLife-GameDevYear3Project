using UnityEngine;

public class DemonManager : MonoBehaviour, IDamageable
{
    [SerializeField] private int health = 100;
    [HideInInspector] public DemonMovement Movement { get; private set; }

    private void Awake()
    {
        Movement = GetComponent<DemonMovement>();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Movement.ApplySlow(damage);
        if (health <= 0) { Die(); }
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }
}