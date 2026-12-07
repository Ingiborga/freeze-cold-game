using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ButtonState : MonoBehaviour
{
    static public TextMeshProUGUI ChooseBut;
    static public TextMeshProUGUI UnlockBut;
    static public List<string> unlockedSkins = SkinPrefs.LoadPurchasedSkins();
    void Start()
    {
        ChooseBut.text = "CHOOSE";
        UnlockBut.text = "UNLOCKED";
    }

    void Update()
    {

    }
    public void isUserNeedMore(string currSkin)
    {

    }
}