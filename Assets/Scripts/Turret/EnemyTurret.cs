using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    [Header("Targeting & Firing")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject enemyProjectilePrefab;
    [SerializeField] private float projectileSpeed = 9f;
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private float detectionRange = 14f;

    [Header("Facing")]
    [SerializeField] private float rightFacingYRotation = 0f;
    [SerializeField] private float leftFacingYRotation = 180f;

    private float _fireTimer;
    private bool _isFacingLeft;

    private void Start()
    {
        if (playerTarget == null)
        {
            PlayerHealth foundPlayer = FindAnyObjectByType<PlayerHealth>();
            if (foundPlayer != null)
            {
                playerTarget = foundPlayer.transform;
            }
        }

        _fireTimer = fireInterval;
    }

    private void Update()
    {
        if (playerTarget == null || enemyProjectilePrefab == null)
        {
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        if (distanceToPlayer > detectionRange)
        {
            return;
        }

        UpdateFacing();

        _fireTimer -= Time.deltaTime;
        if (_fireTimer <= 0f)
        {
            FireAtPlayer();
            _fireTimer = fireInterval;
        }
    }

    private void UpdateFacing()
    {
        bool shouldFaceLeft = playerTarget.position.x < transform.position.x;
        if (shouldFaceLeft == _isFacingLeft)
        {
            return;
        }

        _isFacingLeft = shouldFaceLeft;
        float targetY = _isFacingLeft ? leftFacingYRotation : rightFacingYRotation;
        transform.rotation = Quaternion.Euler(0f, targetY, 0f);
    }

    private void FireAtPlayer()
    {
        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        Vector2 direction = ((Vector2)playerTarget.position - (Vector2)spawnPosition).normalized;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = _isFacingLeft ? Vector2.left : Vector2.right;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        GameObject spawned = Instantiate(enemyProjectilePrefab, spawnPosition, rotation);

        Collider2D turretCol = GetComponent<Collider2D>();
        Collider2D projCol = spawned.GetComponent<Collider2D>();
        if (turretCol != null && projCol != null)
        {
            Physics2D.IgnoreCollision(turretCol, projCol);
        }

        Rigidbody2D projRb = spawned.GetComponent<Rigidbody2D>();
        if (projRb != null)
        {
            projRb.linearVelocity = direction * projectileSpeed;
        }
    }
}