using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGenerator : MonoBehaviour
{
    public Transform spawnPoint;
    public List<GameObject> activeSegments = new List<GameObject>();
    public List<GameObject> allSkins = new List<GameObject>();
    public GameObject[] segmentPrefabs;
    public GameObject starPrefab;
    public Transform player;
    public Transform bar;
    public string currSkin;
    static public int curr_score;

    public float spawnDistance = 10f;//на каком расстоянии от игрока спавнится
    private float nextSpawn = 10f;//расстояние до следуюшего спавна
    float segmentHeight = 10f;
    private int[] indexes = new int[5] { -1,-1,-2,-1,-1};
    public List<GameObject> GetChildren(GameObject root, string objectNameToFind)
    {
        List<GameObject> childrenList = new List<GameObject>();
        Transform[] allTransforms = root.GetComponentsInChildren<Transform>(true);
        Transform targetContainer = null;

        foreach (Transform t in allTransforms)
        {
            if (t.name == objectNameToFind)
            {
                targetContainer = t;
                break;
            }
        }
        if (targetContainer == null)
        {
            Debug.LogWarning($"Объект с именем '{objectNameToFind}' не найден в сегменте!");
            return childrenList;
        }
        for (int i = 0; i < targetContainer.childCount; i++)
        {
            childrenList.Add(targetContainer.GetChild(i).gameObject);
        }
        Debug.LogWarning($"Объект с именем '{objectNameToFind}' найден в сегменте!");

        return childrenList;
    }
    private void spawnStars(GameObject segment)
    {
        List<GameObject> starPlaces = GetChildren(segment, "StarPlaces");
        if (starPlaces.Count == 0) { return; }
        int chosenOne = Random.Range(0, starPlaces.Count+5);
        if (chosenOne < starPlaces.Count)
        {
            GameObject NewStar = Instantiate(starPrefab, starPlaces[chosenOne].transform.position, Quaternion.identity, segment.transform);
        }

    }
    private GameObject FindCurrSkinModel(string skinName)
    {
        return allSkins.Find(obj => obj != null && obj.name == skinName);
    }
    void Start()

    { 
        curr_score = 0;
        currSkin = PlayerPrefs.GetString("CurrSkin", "BlueBall");
        GameObject modelToSpawn = FindCurrSkinModel(currSkin);
        GameObject PlayerModel = Instantiate(modelToSpawn, spawnPoint.position, Quaternion.identity, spawnPoint);
        PlayerModel.transform.localScale = new Vector3(6f, 6f, 6f);
        PlayerModel.tag = "Player";
        player = PlayerModel.transform;
        for (int i = 0; i < 3; i++)
        { 
            SpawnNextSegment();
        }
    }

    void Update()
    {
        if (player == null || bar == null) return;
        if (player.position.y < bar.position.y - 10f) { 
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
        spawnStars(newSegment);
        activeSegments.Add(newSegment);
        nextSpawn += segmentHeight;
        
    }
}
