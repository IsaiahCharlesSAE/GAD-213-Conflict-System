using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float lifetime = 3f;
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
        if (other.CompareTag("Enemy"))
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                bool canDamagePlayer = playerHealth.CanTakeDamage();

                if (canDamagePlayer)
                {
                    playerHealth.TakeDamage(damage, transform.position);
                    SpawnImpact(transform.position);
                }
            }

            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            SpawnImpact(transform.position);
            Destroy(gameObject);
        }
    }
}