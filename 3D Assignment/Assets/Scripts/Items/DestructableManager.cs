using UnityEngine;

public class DestructableManager : MonoBehaviour, IDamageable
{
    [SerializeField] private int health = 10;
    [SerializeField] private GameObject debris;

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0)
        {
            Destroy();
        }
    }

    private void Destroy()
    {
        debris.SetActive(true);
        debris.transform.SetParent(null);
        Destroy(gameObject);
    }
}
