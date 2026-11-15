using TMPro;
using UnityEngine;

public class ScoreScript : MonoBehaviour
{
    public int scoreText;
    public TMP_Text scoreTextField;
    void Start()
    {
        scoreText = LevelGenerator.curr_score;
    }

    void Update()
    {
        if (scoreTextField == null ) return;
        scoreText = LevelGenerator.curr_score;
        scoreTextField.text = $"Score: {scoreText}";
    }
}
