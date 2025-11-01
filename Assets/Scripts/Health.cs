using UnityEngine;
using System;

[DisallowMultipleComponent]
public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth { get; private set; }

    public event Action OnDied;
    public event Action<int> OnTookDamage;

    private void Awake() => currentHealth = maxHealth;

    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        currentHealth -= amount;
        OnTookDamage?.Invoke(amount);
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDied?.Invoke();
        }
    }
}
