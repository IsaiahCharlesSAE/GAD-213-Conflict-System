using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float lifetime = 2.5f;
    [SerializeField] private int damage = 1;

    [Header("Impact Effect")]
    [SerializeField] private GameObject impactEffect;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void SpawnImpact(Vector2 position)
    {
        if (impactEffect != null)
        {
            Instantiate(impactEffect, position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            return;
        }

        if (other.CompareTag("Enemy"))
        {
            IDamageable damageable = other.GetComponentInParent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }

            SpawnImpact(transform.position);
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            SpawnImpact(transform.position);
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            IDamageable damageable = collision.gameObject.GetComponentInParent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }
        }

        SpawnImpact(transform.position);
        Destroy(gameObject);
    }

    public int GetDamage()
    {
        return damage;
    }
}