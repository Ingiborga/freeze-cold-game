using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainMenuScr : MonoBehaviour
{

    void Start()
    {
        Time.timeScale = 0f;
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
}
