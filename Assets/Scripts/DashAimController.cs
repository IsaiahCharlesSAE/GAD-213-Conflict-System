using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class DashAimController : MonoBehaviour
{
    [Header("Aiming Line")]
    [SerializeField] private float lineWidth = 0.035f;
    [SerializeField] private float aimLineLength = 2f;

    private PlayerMovement _playerMovement;
    private LineRenderer _aimLine;
    private Camera _mainCamera;

    private bool _isAiming;
    private Vector2 _aimDirection;
    private bool _usingGamepad;

    private void Awake()
    {
        _playerMovement = GetComponent<PlayerMovement>();
        _aimLine = GetComponent<LineRenderer>();
        _mainCamera = Camera.main;

        _aimLine.positionCount = 2;
        _aimLine.useWorldSpace = true;
        _aimLine.startWidth = lineWidth;
        _aimLine.endWidth = lineWidth;
        _aimLine.enabled = false;

        if (_mainCamera == null)
        {
            Debug.LogError("DashAimController: No MainCamera found.");
        }
    }

    private void Update()
    {
        if (_isAiming && (!_playerMovement.CanDash() || _playerMovement.IsDashing() || !_playerMovement.HasDashClearance()))
        {
            _isAiming = false;
            _aimLine.enabled = false;
            return;
        }

        if (_mainCamera == null)
        {
            return;
        }

        // Hold the Dash action to begin aiming.
        if (_playerMovement.Controls.Gameplay.Dash.WasPressedThisFrame())
        {
            if (_playerMovement.CanDash() && !_playerMovement.IsDashing() && _playerMovement.HasDashClearance())
            {
                _isAiming = true;
                _aimLine.enabled = true;
                
                _usingGamepad = _playerMovement.Controls.Gameplay.Dash.activeControl?.device is Gamepad;

                if (_usingGamepad)
                {
                    _aimDirection = Vector2.right;
                }
            }
        }

        if (!_isAiming)
        {
            return;
        }

        // Update the aim direction while the mouse button is held.
        UpdateAimLine();

        // Release the Dash action to perform the dash.
        if (_playerMovement.Controls.Gameplay.Dash.WasReleasedThisFrame())
        {
            _isAiming = false;
            _aimLine.enabled = false;

            _playerMovement.StartAimedDash(_aimDirection);
        }
    }

    private void UpdateAimLine()
    {
        Vector2 playerPosition = transform.position;

        if (_usingGamepad)
        {
            // Get the direction from the controller's right stick.
            Vector2 stickInput = _playerMovement.Controls.Gameplay.DashAim.ReadValue<Vector2>();

            if (stickInput.sqrMagnitude > 0.01f)
            {
                _aimDirection = stickInput.normalized;
            }
        }
        else
        {
            // Get the pointer position from the mouse.
            Vector2 pointerPosition = _playerMovement.Controls.Gameplay.PointerPosition.ReadValue<Vector2>();

            Vector3 mousePosition = pointerPosition;

            mousePosition.z = Mathf.Abs(_mainCamera.transform.position.z - transform.position.z);

            Vector3 mouseWorldPosition = _mainCamera.ScreenToWorldPoint(mousePosition);

            // Calculate the direction from the player to the pointer.
            _aimDirection = (Vector2)mouseWorldPosition - playerPosition;

            if (_aimDirection.sqrMagnitude > 0.001f)
            {
                _aimDirection.Normalize();
            }
        }

        // Calculate the end position using the adjustable line length.
        Vector2 lineEndPosition = playerPosition + _aimDirection * aimLineLength;

        // Draw the line.
        _aimLine.SetPosition(0, playerPosition);
        _aimLine.SetPosition(1, lineEndPosition);
    }
    
    public void CancelAim()
    {
        _isAiming = false;
        _aimLine.enabled = false;
    }
}
