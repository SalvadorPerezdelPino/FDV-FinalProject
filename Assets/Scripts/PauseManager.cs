using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField]
    private InputActionReference _pauseAction;

    [SerializeField]
    private GameObject _pauseMenu;

    [SerializeField]
    private GameObject _settingsMenu;

    private bool _isPaused = false;
    private bool _areSettingsOpen = false;

    private void Update()
    {
        if (_pauseAction.action.WasPressedThisFrame())
        {
            if (_areSettingsOpen)
            {
                _areSettingsOpen = false;
                CloseSettingsMenu();
            }
            else
            {
                _isPaused = !_isPaused;
                Time.timeScale = _isPaused ? 0f : 1f;
                _pauseMenu.SetActive(_isPaused);
            }
        }
    }

    public void ContinueGame()
    {
        _isPaused = false;
        _pauseMenu.SetActive(_isPaused);
        Time.timeScale = 1f;
    }

    public void OpenSettingsMenu()
    {
        _pauseMenu.SetActive(false);
        _settingsMenu.SetActive(true);
        _areSettingsOpen = true;
    }

    public void CloseSettingsMenu()
    {
        _pauseMenu.SetActive(true);
        _settingsMenu.SetActive(false);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
        #else
            Application.Quit();
        #endif
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("InGameScene", LoadSceneMode.Single);
    }
}
