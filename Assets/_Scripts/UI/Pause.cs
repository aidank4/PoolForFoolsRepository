using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [SerializeField] private Button _resumeButton;
    [SerializeField] private GameObject _mainMenuRef;
    private Main_Menu _mainMenu;
    private string previousState = "Gameplay";
    private bool pause = false;


    //Event
    public event Action Paused;
    public event Action UnPaused;

    private void Awake()
    {
        _mainMenu = _mainMenuRef.GetComponentInParent<Main_Menu>();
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

    public void TogglePauseUI()
    {
        if (this.gameObject.activeSelf) //pause off
        {
            UnPaused?.Invoke();
            Time.timeScale = 1f;
            AudioListener.pause = false;

            this.gameObject.SetActive(false); //Show Game
            InputManager.Instance.SwitchCurrentActionMap(previousState); //Input Map
        }
        else //pause on
        {
            pause = true;
            AudioListener.pause = true;

            //Show UI
            this.gameObject.SetActive(true);
            Paused?.Invoke();

            //Input Map
            previousState = InputManager.Instance.currentActionMap.name;
            InputManager.Instance.SwitchCurrentActionMap("UI");
            EventSystem.current.SetSelectedGameObject(_resumeButton.gameObject);
        }
    }

    public void OpenMainMenu()
    {
        _mainMenu.OpenMainMenu();
    }

}
