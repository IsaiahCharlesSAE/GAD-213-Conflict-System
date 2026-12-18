using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class PlayerCombat : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 14f;
    [SerializeField] private float fireCooldown = 0.25f;

    [Header("Aiming Line")]
    [SerializeField] private float lineWidth = 0.035f;
    [SerializeField] private float aimLineLength = 2f;

    private PlayerMovement _playerMovement;
    private LineRenderer _aimLine;
    private Camera _mainCamera;

    private Vector2 _aimDirection = Vector2.right;
    private float _nextFireTime;
    private bool _isPaused;

    private void Awake()
    {
        _playerMovement = GetComponent<PlayerMovement>();
        _aimLine = GetComponent<LineRenderer>();
        _mainCamera = Camera.main;

        _aimLine.positionCount = 2;
        _aimLine.useWorldSpace = true;
        _aimLine.startWidth = lineWidth;
        _aimLine.endWidth = lineWidth;
        _aimLine.enabled = true;

        if (_mainCamera == null)
        {
            Debug.LogError("PlayerCombat: No MainCamera found in scene.");
        }
    }

    private void Update()
    {
        if (_isPaused || Time.timeScale <= 0f || _mainCamera == null)
        {
            return;
        }
        
        if (_mainCamera == null)
        {
            return;
        }

        UpdateAimLine();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Time.time >= _nextFireTime)
        {
            FireProjectile();
        }
    }

    private void UpdateAimLine()
    {
        Vector2 origin = firePoint != null ? (Vector2)firePoint.position : (Vector2)transform.position;

        Vector2 pointerPosition = _playerMovement != null && _playerMovement.Controls != null
            ? _playerMovement.Controls.Gameplay.PointerPosition.ReadValue<Vector2>()
            : (Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero);

        Vector3 screenPoint = new Vector3(
            pointerPosition.x,
            pointerPosition.y,
            Mathf.Abs(_mainCamera.transform.position.z - transform.position.z)
        );

        Vector3 worldPoint = _mainCamera.ScreenToWorldPoint(screenPoint);
        Vector2 direction = (Vector2)worldPoint - origin;

        if (direction.sqrMagnitude > 0.001f)
        {
            _aimDirection = direction.normalized;
        }
        else if (_playerMovement != null)
        {
            _aimDirection = new Vector2(_playerMovement.GetFacingDirection(), 0f);
        }

        _aimLine.SetPosition(0, origin);
        _aimLine.SetPosition(1, origin + _aimDirection * aimLineLength);
    }

    private void FireProjectile()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("PlayerCombat: Projectile Prefab is not assigned.");
            return;
        }

        _nextFireTime = Time.time + fireCooldown;

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        float angle = Mathf.Atan2(_aimDirection.y, _aimDirection.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        GameObject spawned = Instantiate(projectilePrefab, spawnPosition, rotation);
        
        Collider2D playerCol = GetComponent<Collider2D>();
        Collider2D projCol = spawned.GetComponent<Collider2D>();
        if (playerCol != null && projCol != null)
        {
            Physics2D.IgnoreCollision(playerCol, projCol);
        }

        Rigidbody2D projRb = spawned.GetComponent<Rigidbody2D>();
        if (projRb != null)
        {
            projRb.linearVelocity = _aimDirection * projectileSpeed;
        }
    }

    public void CancelAim()
    {
        if (_aimLine != null)
        {
            _aimLine.enabled = false;
        }
    }

    public void SetPaused(bool paused)
    {
        _isPaused = paused;
        if (_aimLine != null)
        {
            _aimLine.enabled = !paused;
        }
    }
}