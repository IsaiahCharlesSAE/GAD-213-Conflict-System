using UnityEngine;
using UnityEngine.EventSystems;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject keyboardBindingsPanel;
    [SerializeField] private GameObject controllerBindingsPanel;

    [Header("First Selected Buttons")]
    [SerializeField] private GameObject pauseFirstButton;
    [SerializeField] private GameObject settingsFirstButton;
    [SerializeField] private GameObject keyboardBindingsFirstButton;
    [SerializeField] private GameObject controllerBindingsFirstButton;

    // Open settings and hide the pause menu.
    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
        keyboardBindingsPanel.SetActive(false);
        controllerBindingsPanel.SetActive(false);

        SelectButton(settingsFirstButton);
    }

    // Return from settings to the pause menu.
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);

        SelectButton(pauseFirstButton);
    }

    // Open keyboard bindings.
    public void OpenKeyboardBindings()
    {
        settingsPanel.SetActive(false);
        keyboardBindingsPanel.SetActive(true);

        SelectButton(keyboardBindingsFirstButton);
    }

    // Open controller bindings.
    public void OpenControllerBindings()
    {
        settingsPanel.SetActive(false);
        controllerBindingsPanel.SetActive(true);

        SelectButton(controllerBindingsFirstButton);
    }

    // Return from either bindings panel to settings.
    public void BackToSettings()
    {
        keyboardBindingsPanel.SetActive(false);
        controllerBindingsPanel.SetActive(false);
        settingsPanel.SetActive(true);

        SelectButton(settingsFirstButton);
    }

    public void CloseAllSettingsPanels()
    {
        settingsPanel.SetActive(false);
        keyboardBindingsPanel.SetActive(false);
        controllerBindingsPanel.SetActive(false);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    // Select the first button of the newly opened panel.
    private void SelectButton(GameObject button)
    {
        if (EventSystem.current == null || button == null)
        {
            Debug.LogWarning("SettingsMenu: EventSystem or selected button is missing.");
            return;
        }

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }
}
