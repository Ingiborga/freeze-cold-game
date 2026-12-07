using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
public class SkinPrefs : MonoBehaviour

{
    private const string SkinKey = "MySkins";
    private const string ScoreKey = "PlayerScore";
    public static void SavePurchasedSkins(List<string> ids)
    {
        PlayerPrefs.SetString(SkinKey, string.Join(",", ids));
        PlayerPrefs.Save();
    }
    public static List<string> LoadPurchasedSkins()
    {
        string s = PlayerPrefs.GetString(SkinKey, "");
        return s == "" ? new List<string>() : new List<string>(s.Split(','));
    }
    public static bool IsSkinPurchased(string skinName)
    {
        List<string> purchased = LoadPurchasedSkins();
        return purchased.Contains(skinName);
    }
    public static void MarkSkinAsPurchased(string skinName)
    {
        List<string> purchased = LoadPurchasedSkins();
        if (!purchased.Contains(skinName))
        {
            purchased.Add(skinName);
            SavePurchasedSkins(purchased);
        }
    }
    public static int GetScore() => PlayerPrefs.GetInt(ScoreKey, 0);
    public static void SetScore(int v) { PlayerPrefs.SetInt(ScoreKey, v); PlayerPrefs.Save(); }
    
    public static bool isSkinEnAnlock(string skinName, int price) => price <= 0 || IsSkinPurchased(skinName);
    public static bool TryUnlock(string skinName, int price)
    {
        if (isSkinEnAnlock(skinName, price)) return true;
        if (GetScore() < price) return false;
        SetScore(GetScore() - price);
        MarkSkinAsPurchased(skinName);
        return true;
    }
}