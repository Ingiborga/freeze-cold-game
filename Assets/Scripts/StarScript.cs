using UnityEngine;

public class TriggerZone2D : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок вошёл в триггер");
            LevelGenerator.curr_score += 10;
            GameObject.Destroy(gameObject);
        }
    }
}