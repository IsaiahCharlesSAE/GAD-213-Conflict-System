using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [Header("Combatants")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TurretHealth[] enemies;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerCombat playerCombat;

    [Header("Outcome Panels (Under Main Canvas)")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    private bool _victoryTriggered;
    private bool _defeatTriggered;

    private void Start()
    {
        if (enemies == null || enemies.Length == 0)
        {
            enemies = FindObjectsByType<TurretHealth>();
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        if (defeatPanel != null)
        {
            defeatPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (!_victoryTriggered && AreAllEnemiesDefeated())
        {
            _victoryTriggered = true;

            if (playerMovement != null)
            {
                playerMovement.enabled = false;
            }

            if (playerCombat != null)
            {
                playerCombat.CancelAim();
                playerCombat.enabled = false;
            }

            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }
        }

        if (!_defeatTriggered && playerHealth != null && playerHealth.currentHealth <= 0)
        {
            _defeatTriggered = true;

            if (playerCombat != null)
            {
                playerCombat.CancelAim();
                playerCombat.enabled = false;
            }

            if (defeatPanel != null)
            {
                defeatPanel.SetActive(true);
            }
        }
    }

    private bool AreAllEnemiesDefeated()
    {
        if (enemies == null || enemies.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < enemies.Length; i++)
        {
            TurretHealth turret = enemies[i];
            if (turret != null && turret.currentHealth > 0)
            {
                return false;
            }
        }

        return true;
    }
}