using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (_animator == null || _rb == null)
        {
            return;
        }

        _animator.SetFloat("Speed", Mathf.Abs(_rb.linearVelocity.x));
    }
}