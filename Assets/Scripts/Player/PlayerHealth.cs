using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] public int currentHealth;

    [Header("Damage Feedback")]
    [SerializeField] private float invulnerabilityDuration = 1f;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float flashDuration = 0.6f;
    [SerializeField] private float flashInterval = 0.08f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI healthText;

    private bool _isAlive = true;
    private bool _isInvulnerable;

    private PlayerDeath _playerDeath;
    private PlayerMovement _playerMovement;
    private SpriteRenderer _spriteRenderer;

    private Color _originalColour;

    private void Awake()
    {
        currentHealth = maxHealth;
        _isAlive = true;

        _playerDeath = GetComponent<PlayerDeath>();
        _playerMovement = GetComponent<PlayerMovement>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_spriteRenderer != null)
        {
            _originalColour = _spriteRenderer.color;
        }

        UpdateHealthUI();
    }

    // Required by IDamageable.
    public void TakeDamage(int amount)
    {
        // Fallback for damage sources that don't provide a position.
        TakeDamage(amount, transform.position - transform.right);
    }

    // Called by enemy projectiles with their position.
    public void TakeDamage(int amount, Vector2 damageSource)
    {
        if (!_isAlive || _isInvulnerable || amount <= 0)
        {
            return;
        }

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHealthUI();

        Debug.Log("Player took damage: " + gameObject.name + " | HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            _isAlive = false;

            if (_playerDeath != null)
            {
                _playerDeath.Die();
            }

            return;
        }

        _isInvulnerable = true;

        ApplyDamageKnockback(damageSource);

        StartCoroutine(DamageFlash());
        StartCoroutine(InvulnerabilityTimer());
    }

    private void ApplyDamageKnockback(Vector2 damageSource)
    {
        if (_playerMovement == null)
        {
            return;
        }

        // Push the player away from the projectile.
        Vector2 knockbackDirection = ((Vector2)transform.position - damageSource).normalized;

        // Add a little upward force.
        knockbackDirection.y += 0.5f;
        knockbackDirection.Normalize();

        _playerMovement.ApplyKnockback(knockbackDirection, knockbackForce);
    }

    private IEnumerator DamageFlash()
    {
        if (_spriteRenderer == null)
        {
            yield break;
        }

        float timer = 0f;

        while (timer < flashDuration)
        {
            _spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(flashInterval);

            _spriteRenderer.color = _originalColour;
            yield return new WaitForSeconds(flashInterval);

            timer += flashInterval * 2f;
        }

        _spriteRenderer.color = _originalColour;
    }

    private IEnumerator InvulnerabilityTimer()
    {
        yield return new WaitForSeconds(invulnerabilityDuration);

        _isInvulnerable = false;

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _originalColour;
        }
    }

    public void Heal(int amount)
    {
        if (!_isAlive || amount <= 0)
        {
            return;
        }

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + currentHealth + " / " + maxHealth;
        }
    }
    
    public bool CanTakeDamage()
    {
        return _isAlive && !_isInvulnerable;
    }
}
