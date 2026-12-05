using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _mainMenuRef;
    private Main_Menu _mainMenu;
    [SerializeField] private GameObject _settingsMenuRef;
    private Settings _settingsMenu;


    //Misc
    public Button resumeButton;
    private string previousState = "Gameplay"; 
    private bool pause = false; //breifly set true when pause menu opened so late update can pause


    //Event
    public event Action Paused;
    public event Action UnPaused;

    private void Awake()
    {
        _mainMenu = _mainMenuRef.GetComponentInParent<Main_Menu>();
        _settingsMenu = _settingsMenuRef.GetComponentInParent<Settings>();
        this.gameObject.SetActive(false);
    }
    private void LateUpdate()
    {
        if (pause) //pause at the end of frame to not glitch anything out
        {
            Time.timeScale = 0f;
            pause = false;
        }
    }


    /// <summary>
    /// Pause game or Unpause
    /// </summary>
    public void TogglePauseUI()
    {
        if (this.gameObject.activeSelf) //pause off
        {
            UnPaused?.Invoke();
            Time.timeScale = 1f;
            //AudioListener.pause = false;

            this.gameObject.SetActive(false); //Show Game
            InputManager.Instance.SwitchCurrentActionMap(previousState); //Input Map
        }
        else //pause on
        {
            pause = true;
            //AudioListener.pause = true;

            //Show UI
            this.gameObject.SetActive(true);
            Paused?.Invoke();

            //Input Map
            previousState = InputManager.Instance.currentActionMap.name;
            InputManager.Instance.SwitchCurrentActionMap("UI");
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }
    }

    public void OpenMainMenu()
    {
        _mainMenu.OpenMainMenu();
    }

    public void OpenSettings()
    {
        _settingsMenu.OpenSettings();
    }


    public void ResetGame()
    {
        Time.timeScale = 1f; //unpause
        AudioListener.pause = false;

        WinScreen.reset = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
