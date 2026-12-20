using System;
using UnityEngine;

// Unity-side persistence and province JSON loader.

public static class SaveStore
{
    public const string SaveKey = "rapal_save_v1";

    public static SaveData Load()
    {
        string raw = PlayerPrefs.GetString(SaveKey, "");
        if (string.IsNullOrEmpty(raw)) return new SaveData();
        try
        {
            var data = JsonUtility.FromJson<SaveData>(raw);
            if (data == null) return new SaveData();
            data.EnsureInitialized();
            return data;
        }
        catch (Exception)
        {
            return new SaveData();
        }
    }

    public static void Save(SaveData data)
    {
        if (data == null) data = new SaveData();
        data.EnsureInitialized();
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public static ProvinsiData LoadProvinsi(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        var asset = Resources.Load<TextAsset>($"provinsi/{id}");
        if (asset == null || string.IsNullOrEmpty(asset.text)) return null;
        return JsonUtility.FromJson<ProvinsiData>(asset.text);
    }
}
