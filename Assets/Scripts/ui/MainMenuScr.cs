using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainMenuScr : MonoBehaviour
{
    static public int Player_score;
    public TMP_Text scoreTextField;
    public TMP_Text starsTextField;

    void Start()
    {
        Time.timeScale = 0f;
        if (PlayerPrefs.HasKey("PlayerScore"))
        {
            Player_score = PlayerPrefs.GetInt("PlayerScore");
            scoreTextField.text = $"{Player_score}";
        }
        else scoreTextField.text = $"0";
        if (PlayerPrefs.HasKey("PlayerStars"))
        {
            int PlayerStars = PlayerPrefs.GetInt("PlayerStars");
            starsTextField.text = $"{PlayerStars}";
        }
        else starsTextField.text = $"0";
    }
    void Update()
    {
    }
    public void First_lev()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("1_lev");
    }
    public void Second_lev()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("2_lev");
    }
    public void Third_lev()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("3_lev");
    }
    public void Shop()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Shop");
    }
}
