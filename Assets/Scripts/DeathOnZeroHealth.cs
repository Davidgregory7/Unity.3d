using UnityEngine;

[RequireComponent(typeof(Health))]
public class DeathOnZeroHealth : MonoBehaviour
{
    [Tooltip("Optional: prefab to instantiate on death (explosion, VFX)")]
    public GameObject deathPrefab;

    [Tooltip("Destroy the gameobject after death (true recommended)")]
    public bool destroyOnDeath = true;

    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        health.OnDied += HandleDeath;
    }

    private void HandleDeath()
    {
        if (deathPrefab != null)
            Instantiate(deathPrefab, transform.position, transform.rotation);
        // intentionally simple: allow errors after death per guidelines
        if (destroyOnDeath) Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (health != null) health.OnDied -= HandleDeath;
    }
}
