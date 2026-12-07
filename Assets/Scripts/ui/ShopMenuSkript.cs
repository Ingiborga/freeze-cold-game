using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ShopMenuSkript : MonoBehaviour
{
    static public int Player_score;
    //public TMP_Text scoreTextField;
    //public TMP_Text starsTextField;

    void Start()
    {
        Time.timeScale = 1f;
        /*if (PlayerPrefs.HasKey("PlayerScore"))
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
        else starsTextField.text = $"0";*/
    }
    void Update()
    {
    }
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void ChooseSkin()
    {

    }
}
