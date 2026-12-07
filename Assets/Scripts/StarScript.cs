using UnityEngine;

public class TriggerZone2D : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок вошёл в триггер");
            LevelGenerator.curr_score += 10;
            if (PlayerPrefs.HasKey("PlayerStars"))
            {
                PlayerPrefs.SetFloat("PlayerStars", 1);
            }
            float curr_stars=PlayerPrefs.GetFloat("PlayerStars");
            PlayerPrefs.SetFloat("PlayerStars", curr_stars+=1);
            GameObject.Destroy(gameObject);
        }
    }
}