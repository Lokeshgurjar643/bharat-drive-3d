using System;
using System.Collections.Generic;
using System.IO;
using BharatDrive.Core;
using UnityEngine;

namespace BharatDrive.Save
{
    [Serializable]
    public class GameSaveData
    {
        public int version = 1;
        public int money = 22000;
        public int xp = 0;
        public int level = 1;
        public string selectedVehicleId = "suv";
        public string locale = "en";
        public int graphicsQuality = 2; // High
        public float masterVolume = 0.7f;
        public float engineVolume = 0.6f;
        public float ambienceVolume = 0.45f;
        public bool fuelEnabled = true;
        public bool manualTransmission = false;
        public List<string> ownedVehicles = new() { "suv", "hatchback", "scooter", "motorcycle", "auto" };
        public List<string> completedMissions = new();
        public List<VehicleCustomizationData> customizations = new();
        public Vector3 lastPlayerPosition = new(4.5f, 0.85f, -120f);
        public float lastPlayerYaw = 180f;
        public bool hasSavedPosition = false;
    }

    /// <summary>
    /// Atomic JSON save system with backup fallback so corrupted or missing saves
    /// never crash the game or wipe valid player progress.
    /// </summary>
    public static class SaveSystem
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "bharat_drive_save.json");
        private static string BackupPath => Path.Combine(Application.persistentDataPath, "bharat_drive_save.bak");

        public static GameSaveData Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    var data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(SavePath));
                    if (data != null && data.version >= 1) return Sanitize(data);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Primary save unreadable, trying backup: {ex.Message}");
            }

            try
            {
                if (File.Exists(BackupPath))
                {
                    var backup = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(BackupPath));
                    if (backup != null && backup.version >= 1) return Sanitize(backup);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Backup save unreadable, using defaults: {ex.Message}");
            }

            return new GameSaveData();
        }

        public static void Save(GameSaveData data)
        {
            if (data == null) return;
            try
            {
                string dir = Path.GetDirectoryName(SavePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                string tempPath = SavePath + ".tmp";
                File.WriteAllText(tempPath, JsonUtility.ToJson(data, true));
                if (File.Exists(SavePath))
                {
                    File.Copy(SavePath, BackupPath, true);
                    File.Delete(SavePath);
                }
                File.Move(tempPath, SavePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveSystem] Failed to write save: {ex.Message}");
            }
        }

        private static GameSaveData Sanitize(GameSaveData d)
        {
            d.money = Mathf.Max(0, d.money);
            d.xp = Mathf.Max(0, d.xp);
            d.level = Mathf.Max(1, d.level);
            d.ownedVehicles ??= new List<string>();
            foreach (var starter in VehicleCatalog.StarterVehicles)
            {
                if (!d.ownedVehicles.Contains(starter)) d.ownedVehicles.Add(starter);
            }
            d.completedMissions ??= new List<string>();
            d.customizations ??= new List<VehicleCustomizationData>();
            d.masterVolume = Mathf.Clamp01(d.masterVolume);
            d.engineVolume = Mathf.Clamp01(d.engineVolume);
            d.ambienceVolume = Mathf.Clamp01(d.ambienceVolume);
            d.graphicsQuality = Mathf.Clamp(d.graphicsQuality, 0, 3);
            return d;
        }
    }
}
