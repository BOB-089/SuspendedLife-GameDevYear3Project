using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.5f;
    public float maxSize = 2.0f;
    public float minSpeed = 50f;
    public float maxSpeed = 150f;
    public float maxSpinSpeed = 10f;
    [SerializeField] private GameObject impactEffect;

    private Rigidbody2D rb;

    void Start()
    {
        float randomSize = Random.Range(minSize, maxSize);
        float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize;
        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        Vector2 randomDirection = Random.insideUnitCircle;
        transform.localScale = new Vector3(randomSize, randomSize, 1);
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(randomDirection * randomSpeed);
        rb.AddTorque(randomTorque);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 contactPoint = collision.GetContact(0).point;
        if (collision.collider.CompareTag("Obstacle")) 
        { 
            Rigidbody2D otherRb = collision.collider.attachedRigidbody; 
            if (rb.linearVelocity.sqrMagnitude < otherRb.linearVelocity.sqrMagnitude) { return; }
        }
        GameObject bounceEffect = Instantiate(impactEffect, contactPoint, Quaternion.identity);
        bounceEffect.transform.localScale = bounceEffect.transform.localScale * (1f + rb.linearVelocity.magnitude / 50);

        // Destroy the effect after 1 second
        Destroy(bounceEffect, 1f);
    }
}