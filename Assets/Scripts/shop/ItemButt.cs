using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ItemButt : MonoBehaviour
{
    private Button myButton;
    private string skinName;
    private GameObject skinModel;
    private int price;

    public void Setup(string name, GameObject model, int price = 0)
    {
        this.skinName = name;
        this.skinModel = model;
        this.price = price;
        myButton = GetComponent<Button>();
        if (myButton != null)
        {
            myButton.onClick.RemoveAllListeners();
            myButton.onClick.AddListener(OnButtonClicked);
            Debug.Log($"ItemButt: Настроена кнопка для скина '{skinName}'. Interactable: {myButton.interactable}");
        }
        Debug.Log($"ФФФФФФФФФФФФ");
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnButtonClicked()
    {
        Debug.Log($"<color=green>КЛИК!</color> Выбран скин: {skinName}");

        if (skinModel == null)
        {
            Debug.LogError("Ошибка: Модель скина пуста (null)!");
            return;
        }

        shopInit.UpdateCurrSkin(skinModel);
        ButtonState.Select(skinName, skinModel, price);
    }
}