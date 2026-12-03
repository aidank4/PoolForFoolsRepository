using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.EventSystems;

public class Settings : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _settingsMenu;
    [SerializeField] private Slider _soundSlider;
    [SerializeField] private GameObject _pauseRef;
    private Pause _pause;
    [SerializeField] private GameObject _mainMenuRef;
    private Main_Menu _mainMenu;
    [SerializeField] Toggle _terrainToggle;
    [SerializeField] GameObject _terrain;

    [Header("SavedSettings")]
    private static bool _checked = true; //used to save the terrain check status


    //Misc
    private bool _gamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _pause = _pauseRef.GetComponent<Pause>();
        _mainMenu = _mainMenuRef.GetComponentInParent<Main_Menu>();
        _settingsMenu.SetActive(false);
        _terrainToggle.isOn = _checked;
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
    /// Activate settings UI and highlight sound
    /// </summary>
    public void OpenSettings()
    {
        _settingsMenu.SetActive(true);
        //music?
        EventSystem.current.SetSelectedGameObject(_soundSlider.gameObject);
    }


    /// <summary>
    /// Close settings UI and highlight correct button
    /// </summary>
    public void CloseSettings()
    {
        _settingsMenu.SetActive(false);
        if (!_gamePaused) //main menu
        {
            EventSystem.current.SetSelectedGameObject(_mainMenu.startButton.gameObject);
        }
        else //pause
        {
            if (_mainMenuRef.activeSelf) //main menu still active
            {
                _mainMenu.CloseMainMenu();
            }
            EventSystem.current.SetSelectedGameObject(_pause.resumeButton.gameObject);
        }
    }


    /// <summary>
    /// Check on or off the visual for terrain toggle
    /// </summary>
    public void CheckMark()
    {
        if (_terrainToggle.isOn)
        {
            _checked = false;
            _terrainToggle.isOn = _checked;
        }
        else
        {
            _checked = true;
            _terrainToggle.isOn = _checked;
        }
    }


    /// <summary>
    /// Show or hide terrain
    /// </summary>
    public void ToggleTerrain()
    {
        if (_terrain.activeSelf)
        {
            _terrain.SetActive(false);
        }
        else
        {
            _terrain.SetActive(true);
        }
    }


    public void Sound()
    {
        Debug.Log("Sound");
    }

    public void Music()
    {
        Debug.Log("Music");
    }

    public void SFX()
    {
        Debug.Log("SFH");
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
