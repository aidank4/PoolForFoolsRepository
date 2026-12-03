using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    public static bool reset = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        this.gameObject.SetActive(false);
    }

    public void RematchButton()
    {
        reset = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
