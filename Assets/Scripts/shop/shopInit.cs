using System.Collections.Generic;
using TMPro;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;
using UnityEngine.UI;

public class shopInit : MonoBehaviour

{
    public List<GameObject> allSkins = new List<GameObject>();

    public Transform spawnPoint;
    private GameObject currentSkinInstance;
    private GameObject FindCurrSkinModel(string skinName)
    {
        return allSkins.Find(obj => obj != null && obj.name == skinName);
    }
    string currSkinName = "BlueBall";
    void Start()
    {
        currSkinName = "BlueBall";
        LoadAndShowSkin();
    }
    public static void UpdateCurrSkin(GameObject newSkinModel)
    {
        shopInit instance = FindObjectOfType<shopInit>();
        if (instance != null && newSkinModel != null)
        {
            instance.ShowSkin(newSkinModel);
        }
    }
    void Update()
    {
        if (currentSkinInstance != null)
        {
            currentSkinInstance.transform.Rotate(Vector3.up, 150f * Time.deltaTime);
        }
        else
        {
            Debug.LogWarning("currentSkinInstance = null! Модель не создана.");
        }
    }
    public void LoadAndShowSkin()
    {
        if (PlayerPrefs.HasKey("CurrSkin"))
        {
            currSkinName = PlayerPrefs.GetString("CurrSkin");
        }
        GameObject modelToSpawn = FindCurrSkinModel(currSkinName);
        if (modelToSpawn != null)
        {
            ShowSkin(modelToSpawn);
        }
    }
    private void SetLayerRecursive(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursive(child.gameObject, layer);
    }
    private void ShowSkin(GameObject skinPrefab)
    {
        if (currentSkinInstance != null)
        {
            Destroy(currentSkinInstance);
        }
        int layer = LayerMask.NameToLayer("PRe");
        if (spawnPoint != null)
        {
            currentSkinInstance = Instantiate(skinPrefab, spawnPoint.position, Quaternion.identity, spawnPoint);
        }
        else
        {
            currentSkinInstance = Instantiate(skinPrefab, new Vector3(-0.062f, 1.042f, 0.053f), Quaternion.identity);
        }
        currentSkinInstance.transform.localScale = Vector3.one;
        Rigidbody2D rb = currentSkinInstance.GetComponent<Rigidbody2D>();
        rb.simulated = false;
        SetLayerRecursive(currentSkinInstance, layer);
    }
}