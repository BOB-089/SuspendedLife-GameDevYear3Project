using UnityEngine;

public class Destructible : MonoBehaviour, IDamageable
{
    [SerializeField] private int health = 10;
    [SerializeField] private GameObject debris;

    [SerializeField] public bool breakOnCollision = false;
    [SerializeField] private float minBreakVelocity = 3.5f;

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) { Destroy(); }
    }

    public void Destroy()
    {
        if (debris)
        {
            debris.SetActive(true);
            debris.transform.SetParent(null);
        }
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (breakOnCollision && collision.relativeVelocity.magnitude >= minBreakVelocity) { Destroy(); }
    }
}
