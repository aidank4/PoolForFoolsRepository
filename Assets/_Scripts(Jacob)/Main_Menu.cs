using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Main_Menu : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private GameObject _pauseRef;
    [SerializeField] private GameObject _mainMenu;
    private Pause _pause;
    private bool _gamePaused;

    private void Start()
    {
        _pause = _pauseRef.GetComponent<Pause>();
        OpenMainMenu();
    }

    private void OnEnable()
    {
        if (_pause != null)
        {
            _pause.Paused += HandlePause;
            _pause.UnPaused += HandleUnPause;
        }
    }

    private void OnDisable()
    {
        if (_pause != null)
        {
            _pause.Paused -= HandlePause;
            _pause.UnPaused -= HandleUnPause;
        }
    }


    /// <summary>
    /// Activate UI and highlight start button, also change input mode to UI
    /// </summary>
    public void OpenMainMenu()
    {
        _mainMenu.gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_startButton.gameObject);
        InputManager.Instance.SwitchCurrentActionMap("UI");
        //Play music
    }


    /// <summary>
    /// Close menu UI
    /// </summary>
    public void CloseMainMenu()
    {
        _mainMenu.gameObject.SetActive(false);
        //turn off music
        if (!_gamePaused)
        {
            InputManager.Instance.SwitchCurrentActionMap("Gameplay");
        }
        else //back to pause screen
        {
            //stay in UI Input mode
            _pause.TogglePauseUI();
        }
    }

    public void onQuit()
    {
        Application.Quit();
    }

    public void onStart()
    {
        CloseMainMenu();
    }

    public void onSettings()
    {
        SceneManager.LoadScene("SettingsMenu");
    }

    private void HandlePause()
    {
        _gamePaused = true;
    }

    private void HandleUnPause()
    {
        _gamePaused = false;
    }
}
