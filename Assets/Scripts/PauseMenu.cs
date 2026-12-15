using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;

    [Header("UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject continueButton;
    
    [SerializeField] private PlayerMovement playerMovement;
    
    [SerializeField] private SettingsMenu settingsMenu;
    
    [SerializeField] private GameObject hudPanel;

    private bool isPaused = false;
    
    private PlayerControls _controls;


    private void Awake()
    {
        _controls = new PlayerControls();

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void OnEnable()
    {
        _controls.Gameplay.Pause.Enable();
    }

    private void OnDisable()
    {
        _controls.Gameplay.Pause.Disable();
    }

    private void OnDestroy()
    {
        _controls?.Dispose();
    }


    private void Start()
    {
        pausePanel.SetActive(false);
    }


    private void Update()
    {
        if (_controls.Gameplay.Pause.WasPressedThisFrame())
        {
            if (isPaused)
            {
                ContinueGame();
            }
            else
            {
                PauseGame();
            }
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

    public void PauseGame()
    {
        isPaused = true;
        hudPanel.SetActive(false);
        pausePanel.SetActive(true);
        
        // Select the Continue button for controller navigation.
        if (EventSystem.current != null && continueButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(continueButton);
        }
        
        playerMovement.SetGameplayInputEnabled(false);
        Time.timeScale = 0f;
    }
    

    public void ContinueGame()
    {
        isPaused = false;

        pausePanel.SetActive(false);
        settingsMenu.CloseAllSettingsPanels();
        
        hudPanel.SetActive(true);

        Time.timeScale = 1f;
        playerMovement.SetGameplayInputEnabled(true);
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void ExitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();
    }
    
}