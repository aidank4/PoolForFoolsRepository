using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Main_Menu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _settingsMenuRef;
    private Settings _settingsMenu;
    [SerializeField] private GameObject _pauseRef;
    private Pause _pause;

    //Misc
    public Button startButton;
    private bool _gamePaused;

    private void Start()
    {
        OpenMainMenu();
    }

    private void OnEnable()
    {
        _pause = _pauseRef.GetComponent<Pause>();
        _settingsMenu = _settingsMenuRef.GetComponentInParent<Settings>();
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
        EventSystem.current.SetSelectedGameObject(startButton.gameObject);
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
            EventSystem.current.SetSelectedGameObject(_pause.resumeButton.gameObject);
            //_pause.TogglePauseUI();
        }
    }

    public void onQuit()
    {
        Application.Quit();
    }

    public void onStart() //play game
    {
        CloseMainMenu();
    }

    public void onSettings()
    {
        _settingsMenu.OpenSettings();
    }


    /// <summary>
    /// Set game paused bool true when game is paused
    /// </summary>
    private void HandlePause()
    {
        _gamePaused = true;
    }

    /// <summary>
    /// Set game paused bool false when game is unpaused
    /// </summary>
    private void HandleUnPause()
    {
        _gamePaused = false;
    }
}
