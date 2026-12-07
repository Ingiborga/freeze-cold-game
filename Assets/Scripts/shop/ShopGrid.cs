using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ShopGrid : MonoBehaviour
{
    public GameObject itemPrefab;
    public List<GameObject> allSkins = new List<GameObject>();
    public List<int> prices = new List<int>();
    public int rows = 3;
    public int columns = 3;

    void Start()
    {
        GridLayoutGroup grid = GetComponent<GridLayoutGroup>();
        for (int i = 0; i < allSkins.Count; i++)
        {
            GameObject newItem = Instantiate(itemPrefab, transform);
            ItemButt btnScript = newItem.GetComponentInChildren<ItemButt>();
            if (btnScript != null)
            {
                // Передаем данные в кнопку: имя для текста и сам объект скина для превью
                int price = i < prices.Count ? prices[i] : 0;
                btnScript.Setup(allSkins[i].name, allSkins[i], price);
            }
            TextMeshProUGUI textComponent = newItem.GetComponentInChildren<TextMeshProUGUI>();
            if (textComponent != null)
            {
                string skinName = allSkins[i].name;
                textComponent.text = skinName;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}