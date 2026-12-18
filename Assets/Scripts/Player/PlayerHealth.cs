using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] public int currentHealth;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI healthText;

    private bool _isAlive = true;
    private PlayerDeath _playerDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
        _isAlive = true;
        _playerDeath = GetComponent<PlayerDeath>();
        UpdateHealthUI();
    }

    public void TakeDamage(int amount)
    {
        if (!_isAlive || amount <= 0)
        {
            return;
        }

        currentHealth -= amount;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthUI();
        Debug.Log("Player took damage: " + gameObject.name + " | HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            _isAlive = false;

            if (_playerDeath != null)
            {
                _playerDeath.Die();
            }
        }
    }

    public void Heal(int amount)
    {
        if (!_isAlive || amount <= 0)
        {
            return;
        }

        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth + " / " + maxHealth;
        }
    }
}