using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private PlayerControls _controls;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float groundDeceleration = 60f;
    [SerializeField] private float airDeceleration = 30f;

    
    [Header("Jump")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float fallAcceleration = 15f;
    [SerializeField] private float maxFallSpeed = 15f;
    [SerializeField] private float jumpCutGravityMultiplier = 2f;
    [SerializeField] private float groundingForce = 2f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;
    

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float ceilingControlLockTime = 0.3f;
    [SerializeField, Min(1)] private int maxDashCharges = 3;

    public int _dashChargesRemaining;
    
    [Header("Crouch")]
    [SerializeField] private float crouchSpeed = 4f;
    [SerializeField] private float crouchHeight = 0.6f;
    
    public PlayerControls Controls => _controls;
    
    private SpriteRenderer _renderer;
    private BoxCollider2D _collider;
    private Vector2 _standingColliderSize;
    private Vector2 _standingColliderOffset;
    private bool _isCrouching;
    
    
    private float _facingDirection = 1f;
    private Vector2 _dashDirection;
    private bool _infiniteDashes;
    
    private float _moveInput;
    private bool _jumpHeld;
    

    private Vector2 _velocity;
    
    private bool _grounded;
    private bool _isDashing;
    private bool _cancelDashInput;
    private bool _cancelDashAnimation;


    private float _dashTimer;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private float _ceilingControlLockTimer;
    private float _wallJumpControlLockTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _renderer = GetComponent<SpriteRenderer>();
        
        //Dash Checks
        maxDashCharges = Mathf.Max(1, maxDashCharges);
        _dashChargesRemaining = maxDashCharges;
        
        //New Input Manager Controls
        _controls = new PlayerControls();

        // Remember the original collider dimensions.
        _standingColliderSize = _collider.size;
        _standingColliderOffset = _collider.offset;
    }
    
    // Enabling New Controls
    private void OnEnable()
    {
        _controls.Gameplay.Enable();
    }
    
    // Disabling New Controls
    private void OnDisable()
    {
        _controls.Gameplay.Disable();
    }

    private void Update()
    {
        GetInput();
        
        // Space cancels the dash when pressed.
        if (_controls.Gameplay.Jump.WasPressedThisFrame() && _isDashing)
        {
            _cancelDashInput = true;
            _cancelDashAnimation = true;
        }
        
        
        // Left Control = Crouch
        if (_controls.Gameplay.Crouch.IsPressed())
        {
            _isCrouching = true;
        }
        else if (_isCrouching && CanStandUp())
        {
            // Only stand up if there is enough space.
            _isCrouching = false;
        }

        if (_isCrouching)
        {
            // Reduce the collider height while crouching.
            _collider.size = new Vector2(_standingColliderSize.x, crouchHeight);

            // Keep the bottom of the collider in the same position.
            _collider.offset = new Vector2(_standingColliderOffset.x, _standingColliderOffset.y - (_standingColliderSize.y - crouchHeight) / 2f);
        }
        else
        {
            // Restore the original collider.
            _collider.size = _standingColliderSize;
            _collider.offset = _standingColliderOffset;
        }


        if (_jumpBufferTimer > 0f)
        {
            _jumpBufferTimer -= Time.deltaTime;
        }

        if (_coyoteTimer > 0f)
        {
            _coyoteTimer -= Time.deltaTime;
        }
    }
    
    //NEW INPUT SYSTEM GET INPUT
    private void GetInput()
    {
        // Read horizontal movement from the Move action.
        Vector2 moveInput = _controls.Gameplay.Move.ReadValue<Vector2>();

        _moveInput = moveInput.x;

        if (!_isDashing)
        {
            if (_moveInput < 0f)
            {
                _facingDirection = -1f;
            }
            else if (_moveInput > 0f)
            {
                _facingDirection = 1f;
            }

            _renderer.flipX = _facingDirection < 0f;
        }

        // Read whether Jump is currently held.
        _jumpHeld = _controls.Gameplay.Jump.IsPressed();

        // Start the jump buffer when Jump is pressed.
        if (_controls.Gameplay.Jump.WasPressedThisFrame())
        {
            _jumpBufferTimer = jumpBufferTime;
        }
    }
    
    
    private void FixedUpdate()
    {
        // Stop the dash if Space was pressed.
        if (_cancelDashInput)
        {
            _cancelDashInput = false;

            EndDash();

            _velocity = Vector2.zero;
            _rb.linearVelocity = Vector2.zero;

            return;
        }
        
        if (_grounded)
        {
            _coyoteTimer = coyoteTime;
        }

        if (_ceilingControlLockTimer > 0f)
        {
            // Prevent A/D movement while recovering from the ceiling.
            _ceilingControlLockTimer -= Time.fixedDeltaTime;

            _velocity.x = 0f;

            // Continue falling.
            HandleGravity();
        }
        else if (_isDashing)
        {
            HandleDash();
        }
        else if (_wallJumpControlLockTimer > 0f)
        {
            _wallJumpControlLockTimer -= Time.fixedDeltaTime;
            
            _jumpBufferTimer = 0f;
            
            HandleGravity();
        }
        else
        {
          HandleMovement();
          HandleJump();
          HandleGravity();
        }

        ApplyMovement();
        
        if (GetComponent<GlideController>() != null && GetComponent<GlideController>().IsGliding())
        {
            _velocity.y = -2f;
            _rb.linearVelocity = _velocity;
        }
    }
    
    // COLLISION
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Keep the existing behaviour for objects tagged Ceiling.
        if (collision.gameObject.CompareTag("Ceiling"))
        {
            EndDash();

            _grounded = false;
            _ceilingControlLockTimer = ceilingControlLockTime;

            _velocity.x = 0f;
            _velocity.y = -Mathf.Max(groundingForce, 5f);

            _rb.linearVelocity = _velocity;

            return;
        }
        
        // Fix for hitting one-way effector platforms to skip the underside check
        if (collision.gameObject.GetComponent<PlatformEffector2D>() !=null || collision.gameObject.GetComponentInParent<PlatformEffector2D>() != null)
        {
            return;
        }

        // Check whether the player hit the underside of a platform.
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f && _velocity.y > 0f)
            {
                // Stop the dash so it cannot keep pushing upward.
                EndDash();

                // The player is not standing on the platform.
                _grounded = false;

                // Force the player to move down away from the underside.
                _velocity.y = -Mathf.Max(groundingForce, 5f);

                _rb.linearVelocity = _velocity;

                break;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
        {
            return;
        }

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                if (_wallJumpControlLockTimer > 0f && _velocity.y > 0f)
                {
                    continue;
                }
                
                if (! _grounded)
                {
                    _grounded = true;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _grounded = false;
        }
    }
    
    // MOVEMENT
    private void HandleMovement()
    {
        float currentMoveSpeed = _isCrouching ? crouchSpeed : moveSpeed;

        if (_moveInput == 0f)
        {
            float deceleration = _grounded ? groundDeceleration : airDeceleration;

            _velocity.x = Mathf.MoveTowards(_velocity.x, 0f, deceleration * Time.fixedDeltaTime);
        }
        else
        {
            _velocity.x = Mathf.MoveTowards(_velocity.x, _moveInput * currentMoveSpeed, acceleration * Time.fixedDeltaTime);
        }
    }
    
    // CROUCH
    private bool CanStandUp()
    {
        // Check only the extra space needed to stand up.
        float extraHeight = _standingColliderSize.y - crouchHeight;

        if (extraHeight <= 0f)
        {
            return true;
        }

        // Position the check above the crouched collider.
        Vector2 checkCenter = transform.TransformPoint(new Vector2(_standingColliderOffset.x, _standingColliderOffset.y + crouchHeight / 2f + 0.01f));

        // Make the check slightly smaller to avoid touching
        // the player's own collider or nearby surfaces.
        Vector2 checkSize = new Vector2(_standingColliderSize.x - 0.02f, extraHeight - 0.02f);

        checkSize = Vector2.Scale(checkSize, new Vector2(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y)));

        Collider2D[] hits = Physics2D.OverlapBoxAll(checkCenter, checkSize, transform.eulerAngles.z);

        foreach (Collider2D hit in hits)
        {
            // Ignore the player's own colliders.
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                continue;
            }

            // Triggers should not block standing up.
            if (hit.isTrigger)
            {
                continue;
            }

            // A solid collider is blocking the extra space.
            return false;
        }

        return true;
    }
    
    
    // JUMP
    private void HandleJump()
    {
        if (_jumpBufferTimer <= 0f || _isCrouching)
        {
            return;
        }

        if (_grounded || _coyoteTimer > 0f)
        {
            _velocity.y = jumpForce;

            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
        }

        // Releasing Space early shortens the jump.
        // Remove later after speaking with luna about it
        if (!_jumpHeld && _velocity.y > 0f)
        {
            _velocity.y -= fallAcceleration * (jumpCutGravityMultiplier - 1f) * Time.fixedDeltaTime;
        }
    }
    
    // GRAVITY
    private void HandleGravity()
    {
        if (_grounded && _velocity.y <= 0f)
        {
            _velocity.y = -groundingForce;
        }
        else
        {
            _velocity.y = Mathf.MoveTowards(_velocity.y, -maxFallSpeed, fallAcceleration * Time.fixedDeltaTime);
        }
    }
    
    //NEW DASH WITH MOUSE
    public bool StartAimedDash(Vector2 direction)
    {
        if (!CanDash() || _isDashing || !CanStandUp() || _ceilingControlLockTimer > 0f)
        {
            return false;
        }

        if (direction.sqrMagnitude < 0.001f)
        {
            return false;
        }

        _dashDirection = direction.normalized;

        // Face the horizontal direction of the dash.
        if (_dashDirection.x < -0.01f)
        {
            _facingDirection = -1f;
            _renderer.flipX = true;
        }
        else if (_dashDirection.x > 0.01f)
        {
            _facingDirection = 1f;
            _renderer.flipX = false;
        }

        _isDashing = true;
        
        if (!_infiniteDashes)
        {
            _dashChargesRemaining--;   
        }
        
        _dashTimer = dashDuration;

        _velocity = _dashDirection * dashSpeed;

        _rb.linearVelocity = _velocity;

        return true;
    }

    private void HandleDash()
    {
        _velocity = _dashDirection * dashSpeed;

        _dashTimer -= Time.fixedDeltaTime;

        if (_dashTimer <= 0f)
        {
            EndDash();

            // Keep the dash's final velocity.
            _rb.linearVelocity = _velocity;
        }
    }
    
    private void EndDash()
    {
        _isDashing = false;
    }
    
    public void CancelDash()
    {
        // End the current dash.
        _isDashing = false;

        // Reset dash timer and direction.
        _dashTimer = 0f;
        _dashDirection = Vector2.zero;

        // Clear any pending dash cancellation.
        _cancelDashInput = false;
        _cancelDashAnimation = false;

        // Stop any remaining dash velocity.
        _velocity = Vector2.zero;

        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
        }
    }

    
    // APPLYING MOVEMENT
    private void ApplyMovement()
    {
        _rb.linearVelocity = _velocity;
    }
    
    public void InjectExternalVerticalForce(float verticalForce)
    {
        _velocity.y = verticalForce;
        _rb.linearVelocity = _velocity;
    }
    
    public void ApplyWallJump(Vector2 jumpVelocity, float controlLockTime)
    {
        _velocity = jumpVelocity;
        _rb.linearVelocity = _velocity;

        _grounded = false;
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;

        _wallJumpControlLockTimer = controlLockTime;
    }

    public void SetGameplayInputEnabled(bool enabled)
    {
        if (enabled)
        {
            _controls.Gameplay.Enable();
        }
        else
        {
            GetComponent<DashAimController>()?.CancelAim();
            _controls.Gameplay.Disable();
        }
    }
    
    public void ApplyBindingOverridesFromJson(string json)
    {
        _controls.asset.RemoveAllBindingOverrides();

        if (!string.IsNullOrEmpty(json))
        {
            _controls.asset.LoadBindingOverridesFromJson(json);
        }
    }
    
    public void ResetBindingOverrides()
    {
        _controls.asset.RemoveAllBindingOverrides();
    }

    public bool IsGrounded()
    {
    return _grounded;
    }

    public bool IsDashing()
    {
    return _isDashing;
    }
    
    public bool IsCrouching()
    {
        return _isCrouching;
    }

    public bool CanDash()
    {
    return _infiniteDashes || _dashChargesRemaining > 0;
    }
    
    public bool IsInfiniteDashesEnabled()
    {
        return _infiniteDashes;
    }

    public void SetInfiniteDashes(bool enabled)
    {
        _infiniteDashes = enabled;

        if (!enabled)
        {
            RefillDashes();
        }
    }
    
    // Refills all dash charges. Use for dash refill power up
    public void RefillDashes()
    {
        _dashChargesRemaining = maxDashCharges;
    }
    
    // Returns the number of dash charges currently available
    public int GetDashChargesRemaining()
    {
        return _dashChargesRemaining;
    }
    
    // Returns the maximum number of dash charges
    public int GetMaxDashCharges()
    {
        return maxDashCharges;
    }
    
    public bool HasDashClearance()
    {
        return CanStandUp();
    }
    
    public bool ConsumeDashCancelled()
    {
        if (!_cancelDashAnimation)
        {
            return false;
        }

        _cancelDashAnimation = false;
        return true;
    }
    
    public float GetMaxFallSpeed()
    {
        return maxFallSpeed;
    }
    
    public float GetFacingDirection()
    {
        return _facingDirection;
    }
}