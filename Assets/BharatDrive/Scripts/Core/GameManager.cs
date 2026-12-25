using System;
using BharatDrive.Save;
using BharatDrive.Vehicle;
using UnityEngine;

namespace BharatDrive.Core
{
    /// <summary>
    /// Root game state orchestrator coordinating flow state, economy, save/load,
    /// graphics presets, and vehicle swapping.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameFlowState FlowState { get; private set; } = GameFlowState.Playing;
        public GameModeType Mode { get; private set; } = GameModeType.FreeRoam;
        public GameSaveData SaveData { get; private set; }
        public PlayerVehicleController ActiveVehicle { get; set; }

        public event Action<GameFlowState> OnFlowChanged;
        public event Action<string> OnToast;
        public event Action OnEconomyChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            SaveData = SaveSystem.Load();
            ApplyGraphicsQuality(SaveData.graphicsQuality);
            AudioListener.volume = SaveData.masterVolume;
        }

        public void SetFlowState(GameFlowState state)
        {
            FlowState = state;
            Time.timeScale = state == GameFlowState.Paused ? 0f : 1f;
            OnFlowChanged?.Invoke(state);
        }

        public void SetMode(GameModeType mode)
        {
            Mode = mode;
            SetFlowState(GameFlowState.Playing);
        }

        public void ShowToast(string message) => OnToast?.Invoke(message);

        public void AddReward(int rupees, int xp)
        {
            SaveData.money = Mathf.Max(0, SaveData.money + rupees);
            SaveData.xp = Mathf.Max(0, SaveData.xp + xp);
            int lvl = 1;
            int rem = SaveData.xp;
            while (rem >= lvl * 500)
            {
                rem -= lvl * 500;
                lvl++;
            }
            SaveData.level = lvl;
            SaveSystem.Save(SaveData);
            OnEconomyChanged?.Invoke();
        }

        public bool SpendRupees(int amount)
        {
            if (amount <= 0 || SaveData.money < amount) return false;
            SaveData.money -= amount;
            SaveSystem.Save(SaveData);
            OnEconomyChanged?.Invoke();
            return true;
        }

        public void ApplyGraphicsQuality(int level)
        {
            int clamped = Mathf.Clamp(level, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            QualitySettings.SetQualityLevel(clamped, true);
            SaveData.graphicsQuality = level;
            SaveSystem.Save(SaveData);
        }

        public VehicleCustomizationData GetCustomization(string vehicleId)
        {
            foreach (var c in SaveData.customizations)
            {
                if (c.vehicleId == vehicleId) return c;
            }
            var spec = VehicleCatalog.GetVehicle(vehicleId);
            var created = new VehicleCustomizationData
            {
                vehicleId = vehicleId,
                hexColor = "#" + ColorUtility.ToHtmlStringRGB(spec.bodyColor)
            };
            SaveData.customizations.Add(created);
            return created;
        }

        public void SaveCurrentProgress()
        {
            if (ActiveVehicle != null)
            {
                SaveData.lastPlayerPosition = ActiveVehicle.transform.position;
                SaveData.lastPlayerYaw = ActiveVehicle.transform.eulerAngles.y;
                SaveData.hasSavedPosition = true;
            }
            SaveSystem.Save(SaveData);
        }

        private void OnApplicationQuit() => SaveCurrentProgress();
    }
}
