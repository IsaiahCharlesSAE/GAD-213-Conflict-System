using System.Collections;
using UnityEngine;

public class TurretHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] public int currentHealth;

    [Header("Damage Feedback")]
    [SerializeField] private float flashDuration = 0.15f;
    [SerializeField] private float flashInterval = 0.05f;
    [SerializeField] private Color damageColour = Color.white;

    [Header("Destruction Effect")]
    [SerializeField] private GameObject destructionEffect;

    private bool _isDestroyed;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColour;
    private Coroutine _flashCoroutine;

    private void Awake()
    {
        currentHealth = maxHealth;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (_spriteRenderer != null)
        {
            _originalColour = _spriteRenderer.color;
        }
    }

    public void TakeDamage(int amount)
    {
        if (_isDestroyed || amount <= 0)
        {
            return;
        }

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Turret took damage: " + gameObject.name + " | HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            DestroyTurret();
            return;
        }

        // Restart the flash if the turret is hit again.
        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
        }

        _flashCoroutine = StartCoroutine(DamageFlash());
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
            _spriteRenderer.color = damageColour;
            yield return new WaitForSeconds(flashInterval);

            _spriteRenderer.color = _originalColour;
            yield return new WaitForSeconds(flashInterval);

            timer += flashInterval * 2f;
        }

        _spriteRenderer.color = _originalColour;
        _flashCoroutine = null;
    }

    private void DestroyTurret()
    {
        _isDestroyed = true;

        if (destructionEffect != null)
        {
            Instantiate(destructionEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
