using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    public float speed = 60f;
    public int damage = 25;
    public float lifetime = 5f;
    public GameObject hitPrefab;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        if (hitPrefab != null)
            Instantiate(hitPrefab, collision.contacts[0].point, Quaternion.identity);

        Destroy(gameObject);
    }
}
