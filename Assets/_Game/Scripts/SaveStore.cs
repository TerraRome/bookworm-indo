using System;
using UnityEngine;

// Unity-side persistence and province JSON loader.

public static class SaveStore
{
    public const string SaveKey = "rapal_save_v1";
    public const string BackupKey = "rapal_save_v1_backup";

    public static SaveData Parse(string raw, out bool keepRawAsBackup)
    {
        keepRawAsBackup = false;
        if (string.IsNullOrEmpty(raw)) return new SaveData();
        try
        {
            var data = JsonUtility.FromJson<SaveData>(raw);
            if (data == null || data.v > SaveData.CurrentVersion)
            {
                keepRawAsBackup = true;
                return new SaveData();
            }
            if (data.v < SaveData.CurrentVersion)
            {
                // migrasi vN -> vN+1 di sini
                data.v = SaveData.CurrentVersion;
            }
            data.EnsureInitialized();
            return data;
        }
        catch (Exception)
        {
            keepRawAsBackup = true;
            return new SaveData();
        }
    }

    public static SaveData Load()
    {
        string raw = PlayerPrefs.GetString(SaveKey, "");
        var data = Parse(raw, out bool keepRawAsBackup);
        if (keepRawAsBackup)
        {
            PlayerPrefs.SetString(BackupKey, raw);
            PlayerPrefs.Save();
            Debug.LogWarning("Save rusak atau versi lebih baru; cadangan disimpan ke " + BackupKey);
        }
        return data;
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
