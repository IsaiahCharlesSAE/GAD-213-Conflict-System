using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [Header("Death Settings")]
    [SerializeField] private float restartDelay = 1f;

    private bool _playerHasDied;

    private PlayerMovement _player;
    private Rigidbody2D _rb;

    public void Die()
    {
        if (_playerHasDied)
        {
            return;
        }

        _playerHasDied = true;

        _player = GetComponent<PlayerMovement>();
        if (_player != null)
        {
            _player.enabled = false;
        }
        else
        {
            Debug.LogWarning("PlayerDeath: PlayerMovement not found.");
        }

        _rb = GetComponent<Rigidbody2D>();
        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.simulated = false;
        }

        StartCoroutine(Restart());
    }

    private IEnumerator Restart()
    {
        yield return new WaitForSeconds(restartDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}