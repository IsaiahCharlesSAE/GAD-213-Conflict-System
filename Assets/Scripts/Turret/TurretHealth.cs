using UnityEngine;

public class TurretHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] public int currentHealth;

    private bool _isDestroyed;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (_isDestroyed || amount <= 0)
        {
            return;
        }

        currentHealth -= amount;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        Debug.Log("Turret took damage: " + gameObject.name + " | HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            _isDestroyed = true;
            Destroy(gameObject);
        }
    }
}