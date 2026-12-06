using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGenerator : MonoBehaviour
{
    private List<GameObject> activeSegments = new List<GameObject>();
    public GameObject[] segmentPrefabs;
    public Transform player;
    public Transform bar;
    static public int curr_score;

    public float spawnDistance = 10f;//на каком расстоянии от игрока спавнится
    private float nextSpawn = 10f;//расстояние до следуюшего спавна
    float segmentHeight = 10f;
    private int[] indexes = new int[5] { -1,-1,-2,-1,-1};
    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            curr_score = 0;
            SpawnNextSegment();
        }
    }

    void Update()
    {
        if (player == null || bar == null) return;
        if (player.position.y < bar.position.y - 5f) { 
            if (PlayerPrefs.HasKey("PlayerScore"))
            {
                int new_score = PlayerPrefs.GetInt("PlayerScore") +curr_score;
                PlayerPrefs.SetInt("PlayerScore", new_score);
            }
            else PlayerPrefs.SetInt("PlayerScore", curr_score);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
        }
        if (player.position.y + spawnDistance > nextSpawn) {
                SpawnNextSegment();
            curr_score += 1;
        }
        for (int i = activeSegments.Count - 1; i >= 0; i--)
        {
            GameObject segment = activeSegments[i];

            if (player.position.y > segment.transform.position.y + spawnDistance)
            {
                
                activeSegments.RemoveAt(i);
                Destroy(segment);
            }
        }
    }
    void SpawnNextSegment()
    {
        for (int i = 0; i < 4; i++) indexes[i] = indexes[i + 1];
        int chosenOne = Random.Range(0,segmentPrefabs.Length);
        while (chosenOne == indexes[3]) chosenOne = Random.Range(0, segmentPrefabs.Length);
        indexes[4] = chosenOne;
        GameObject newSegment = Instantiate(segmentPrefabs[indexes[4]], new Vector3(0, nextSpawn, 0), Quaternion.identity, transform);
        activeSegments.Add(newSegment);
        nextSpawn += segmentHeight;
        
    }
}
