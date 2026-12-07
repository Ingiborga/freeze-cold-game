using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class UserSkin
{
    public string skinName { get; set; }
    public bool isUserHave { get; set; }
    public int scoreNeeds { get; set; }
    public static void packJSON(UserSkin data)

    {
        string key = data.skinName + ".json";
        string path = Path.Combine(Application.persistentDataPath, key);
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        using (StreamWriter writer = new(path))
        {
            writer.Write(json);
        }
        Debug.Log($"Скин {data.skinName} сохранен по пути: {path}");
    }

    public static void unpackJSON(string skinName)
    {
        string key = skinName + ".json";
        string path = Path.Combine(Application.persistentDataPath, key);
        if (!File.Exists(path))
        {
            Debug.LogError($"Файл скина {skinName} не найден!");
            return;
        }
        using (StreamReader reader = new StreamReader(path))
        {
            string json = reader.ReadToEnd();
            UserSkin skinInfo = JsonConvert.DeserializeObject<UserSkin>(json);
            Debug.Log(skinInfo.skinName);
            Debug.Log(skinInfo.isUserHave);
            Debug.Log(skinInfo.scoreNeeds);
        }
    }
    public static void unlockSkin(string skinName)
    {
        string key = skinName + ".json";
        string path = Path.Combine(Application.persistentDataPath, key);
        if (!File.Exists(path))
        {
            Debug.LogError($"Файл {skinName} не найден!");
            return;
        }
        string json = File.ReadAllText(path);
        JObject obj = JObject.Parse(json);
        obj["isUserHave"] = true;
        File.WriteAllText(path, obj.ToString(Formatting.Indented));
        Debug.Log($"Скин {skinName} успешно разблокирован!");
    }
}


public class SkinPrefs : MonoBehaviour

{
    private const string SkinKey = "MySkins";
    public static void SavePurchasedSkins(List<string> purchasedIds)
    {
        string json = JsonConvert.SerializeObject(purchasedIds);
        PlayerPrefs.SetString(SkinKey, json);
        PlayerPrefs.Save();
    }
    public static List<string> LoadPurchasedSkins()
    {
        string json = PlayerPrefs.GetString(SkinKey, "[]");
        return JsonConvert.DeserializeObject<List<string>>(json) ?? new List<string>();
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
    /*public static bool isSkinEnAnlock(string skinName)
    {
        List<string> purchased
    }*/
}