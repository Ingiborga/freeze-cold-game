using DG.Tweening;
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
            PauseButton.transform.DOScale(1.2f, 0.2f).SetLoops(2, LoopType.Yoyo);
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
        if (PlayerPrefs.HasKey("PlayerScore"))
        {
            int new_score = PlayerPrefs.GetInt("PlayerScore") + LevelGenerator.curr_score;
            PlayerPrefs.SetInt("PlayerScore", new_score);
        }
        else PlayerPrefs.SetInt("PlayerScore", LevelGenerator.curr_score);
        SceneManager.LoadScene("MainMenu");
    }
    private bool IsButtonHeld(Button btn)
    {

        return btn != null && btn.GetComponent<ButtonHeldDetector>()?.IsHeld == true;
    }
}
