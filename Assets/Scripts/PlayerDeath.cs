using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [Header("Death Settings")]
    [SerializeField] private float restartDelay = 1.45f;

    private bool _playerHasDied;

    private PlayerMovement player;
    private GlideController glide;
    private WallJumpController wallJump;
    private DashAimController dashAim;
    private Rigidbody2D rb;
    private PlayerAnimationController animationController;

    public void Die()
    {
        if (_playerHasDied)
        {
            return;
        }

        _playerHasDied = true;

        player = GetComponent<PlayerMovement>();

        if (player != null)
        {
            player.CancelDash();
            
            // Stop player controls.
            player.enabled = false;

            glide = GetComponent<GlideController>();

            if (glide != null)
            {
                glide.enabled = false;
            }

            wallJump = GetComponent<WallJumpController>();

            if (wallJump != null)
            {
                wallJump.enabled = false;
            }

            dashAim = GetComponent<DashAimController>();

            if (dashAim != null)
            {
                dashAim.CancelAim();
                dashAim.enabled = false;
            }

            // Stop the player from moving or falling.
            rb = GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = 0f;
            }

            // Play the death animation.
            animationController = GetComponent<PlayerAnimationController>();

            if (animationController != null)
            {
                animationController.PlayDeath();
            }
            else
            {
                Debug.LogWarning("PlayerDeath: PlayerAnimationController not found.");
            }
        }
        else
        {
            Debug.LogWarning("PlayerDeath: PlayerMovement not found.");
        }

        // Restart the current scene after the delay.
        StartCoroutine(Restart());
    }

    private void Respawn()
    {
        _playerHasDied = false;

        animationController.ResetDeath();

        if (player != null)
        {
            //Make sure no dash state remains active
            player.CancelDash();
            
            //Restore All Dash Charges
            player.RefillDashes();
            
            // Reset player controls.
            player.enabled = true;

            if (glide != null)
            {
                glide.enabled = true;
            }

            if (wallJump != null)
            {
                wallJump.enabled = true;
            }

            if (dashAim != null)
            {
                dashAim.enabled = true;
            }
        }

        CheckpointManager.Instance.RespawnPlayer(player.transform);

        BatteryPickup[] batteries = FindObjectsByType<BatteryPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (BatteryPickup battery in batteries)
        {
            battery.ResetPickups();
        }

        FallingPlatforms[] fallingPlatforms = FindObjectsByType<FallingPlatforms>(FindObjectsSortMode.None);

        foreach (FallingPlatforms fallingPlatform in fallingPlatforms)
        {
            fallingPlatform.ResetPlatform();
        }
    }
    private IEnumerator Restart()
    {
        yield return new WaitForSeconds(restartDelay);

        //if player has more than 0 hearts then

        Respawn();

        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}