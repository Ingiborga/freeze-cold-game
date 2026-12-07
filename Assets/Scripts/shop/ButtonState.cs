using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonState : MonoBehaviour
{
    public static ButtonState Instance;

    public Button chooseButton;
    public Button unlockButton;
    public TextMeshProUGUI chooseText;
    public TextMeshProUGUI unlockText; 
    public TextMeshProUGUI messageText;

    private string currName;
    private int currPrice;

    void Awake() { Instance = this; }

    void Start()
    {
        chooseButton.onClick.AddListener(OnActionClick);
        unlockButton.onClick.AddListener(OnActionClick);
        RefreshScore();
    }

    public static void Select(string name, GameObject model, int price)
    {
        if (Instance == null) return;
        Instance.currName = name;
        Instance.currPrice = price;
        Instance.Refresh();
    }

    void Refresh()
    {
        if (messageText) messageText.text = "";
        chooseText.text = SkinPrefs.isSkinEnAnlock(currName, currPrice)
            ? "CHOOSE"
            : $"UNLOCK ({currPrice})";
        messageText.text = $"NEEDED SCORE: {currPrice}";

    }

    void RefreshScore()
    {
        if (unlockText) unlockText.text = $"YOUR SCORE: {SkinPrefs.GetScore()}";
        messageText.text = $"NEEDED SCORE: {currPrice}";
    }

    void OnActionClick()
    {
        if (string.IsNullOrEmpty(currName)) return;

        if (!SkinPrefs.isSkinEnAnlock(currName, currPrice))
        {
            if (!SkinPrefs.TryUnlock(currName, currPrice))
            {
                if (messageText)
                    messageText.text = $"NOT ENOUGH: {currPrice - SkinPrefs.GetScore()}";
                return;
            }
            RefreshScore();
        }
        else
        {
            PlayerPrefs.SetString("CurrSkin", currName); 
            PlayerPrefs.Save();
        }
        Refresh();
    }
}