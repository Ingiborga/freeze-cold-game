using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuScr : MonoBehaviour
{
    public bool isGamePaused;
    public GameObject pauseGameMenu;
    private IInputStrategy currentStrategy;
    [SerializeField] private Button ExitButton;
    [SerializeField] private Button PauseButton;
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame || IsButtonHeld(PauseButton))
        {
            if (isGamePaused)Resume();
           
            else Pause();
  
           }

    }
    public void Resume()
    {
        pauseGameMenu.SetActive(false);
        Time.timeScale = 1f;
        isGamePaused = false;
    }
    public void Pause()
    {
        pauseGameMenu.SetActive(true);
        Time.timeScale = 0f;
        isGamePaused = true;
    }
    public void ToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    private bool IsButtonHeld(Button btn)
    {
        return btn != null && btn.GetComponent<ButtonHeldDetector>()?.IsHeld == true;
    }
}
