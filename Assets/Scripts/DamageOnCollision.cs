using UnityEngine;

public class DamageOnCollision : MonoBehaviour
{
    public int damageAmount = 50;
    public bool damageOnCollisionEnter = true;

    private void OnCollisionEnter(Collision collision)
    {
        if (!damageOnCollisionEnter) return;
        var health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damageAmount);
        }
    }
}
