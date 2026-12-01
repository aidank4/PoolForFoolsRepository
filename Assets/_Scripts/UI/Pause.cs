using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [SerializeField] private Button _resumeButton;
    private string previousState = "Gameplay";
    private bool pause = false;

    private void Awake()
    {
        this.gameObject.SetActive(false);
    }

    public void TogglePauseUI()
    {
        if (this.gameObject.activeSelf) //pause off
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            this.gameObject.SetActive(false); //Show UI
            InputManager.Instance.SwitchCurrentActionMap(previousState); //Input Map
        }
        else //pause on
        {
            pause = true;
            AudioListener.pause = true;

            //Show UI
            this.gameObject.SetActive(true);

            //Input Map
            previousState = InputManager.Instance.currentActionMap.name;
            InputManager.Instance.SwitchCurrentActionMap("UI");
            EventSystem.current.SetSelectedGameObject(_resumeButton.gameObject);
        }
    }

    private void LateUpdate()
    {
        if (pause) //pause at the end of frame to not glitch anything out
        {
            Time.timeScale = 0f;
            pause = false;
        }
    }
}
