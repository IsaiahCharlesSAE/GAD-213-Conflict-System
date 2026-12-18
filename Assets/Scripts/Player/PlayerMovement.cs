
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private SpriteRenderer _renderer;
    private Animator _anim;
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

    [Header("Knockback")]
    [SerializeField] private float knockbackDuration = 0.15f;

    public PlayerControls Controls => _controls;

    private float _facingDirection = 1f;
    private float _moveInput;
    private bool _jumpHeld;

    private Vector2 _velocity;
    private bool _grounded;
    private float _coyoteTimer;
    private float _jumpBufferTimer;

    private bool _isKnockedBack;
    private float _knockbackTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<SpriteRenderer>();
        _anim = GetComponent<Animator>();
        _controls = new PlayerControls();
    }

    private void OnEnable()
    {
        _controls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        _controls.Gameplay.Disable();
    }

    private void Update()
    {
        GetInput();

        if (_anim != null)
        {
            _anim.SetFloat("Speed", Mathf.Abs(_moveInput));
        }

        if (_jumpBufferTimer > 0f)
        {
            _jumpBufferTimer -= Time.deltaTime;
        }

        if (_coyoteTimer > 0f)
        {
            _coyoteTimer -= Time.deltaTime;
        }

        if (_isKnockedBack)
        {
            _knockbackTimer -= Time.deltaTime;

            if (_knockbackTimer <= 0f)
            {
                _isKnockedBack = false;
            }
        }
    }

    private void GetInput()
    {
        Vector2 moveInput = _controls.Gameplay.Move.ReadValue<Vector2>();
        _moveInput = moveInput.x;

        if (_moveInput < 0f)
        {
            _facingDirection = -1f;
            _renderer.flipX = true;
        }
        else if (_moveInput > 0f)
        {
            _facingDirection = 1f;
            _renderer.flipX = false;
        }

        _jumpHeld = _controls.Gameplay.Jump.IsPressed();

        if (_controls.Gameplay.Jump.WasPressedThisFrame())
        {
            _jumpBufferTimer = jumpBufferTime;
        }
    }

    private void FixedUpdate()
    {
        if (_grounded)
        {
            _coyoteTimer = coyoteTime;
        }

        if (_isKnockedBack)
        {
            _rb.linearVelocity = _velocity;
            return;
        }

        HandleMovement();
        HandleJump();
        HandleGravity();

        _rb.linearVelocity = _velocity;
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
                _grounded = true;
                break;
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

    private void HandleMovement()
    {
        if (Mathf.Approximately(_moveInput, 0f))
        {
            float deceleration = _grounded ? groundDeceleration : airDeceleration;
            _velocity.x = Mathf.MoveTowards(_velocity.x, 0f, deceleration * Time.fixedDeltaTime);
        }
        else
        {
            _velocity.x = Mathf.MoveTowards(_velocity.x, _moveInput * moveSpeed, acceleration * Time.fixedDeltaTime);
        }
    }

    private void HandleJump()
    {
        if (_jumpBufferTimer > 0f && (_grounded || _coyoteTimer > 0f))
        {
            _velocity.y = jumpForce;
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
        }

        if (!_jumpHeld && _velocity.y > 0f)
        {
            _velocity.y -= fallAcceleration * (jumpCutGravityMultiplier - 1f) * Time.fixedDeltaTime;
        }
    }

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

    public void ApplyKnockback(Vector2 direction, float force)
    {
        _isKnockedBack = true;
        _knockbackTimer = knockbackDuration;

        _velocity = direction.normalized * force;
        _rb.linearVelocity = _velocity;

        _jumpBufferTimer = 0f;
    }

    public float GetFacingDirection()
    {
        return _facingDirection;
    }

    public bool IsGrounded()
    {
        return _grounded;
    }
}
