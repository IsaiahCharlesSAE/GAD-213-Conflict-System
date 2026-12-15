using UnityEngine;

public class VoidDeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();

        if (player == null)
        {
            return;
        }

        PlayerDeath death = player.GetComponent<PlayerDeath>();

        if (death != null)
        {
            death.Die();
        }
        else
        {
            Debug.LogWarning("VoidDeathZone: PlayerDeath component not found.");
        }
    }
}