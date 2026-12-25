using BharatDrive.Core;
using BharatDrive.World;
using UnityEngine;

namespace BharatDrive.Gameplay
{
    /// <summary>
    /// Career mission tracker with glowing 3D waypoint beacons, timers, and rupee/XP payouts.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }
        public MissionData ActiveMission { get; private set; }
        public int CurrentStepIndex { get; private set; }
        public float ElapsedSeconds { get; private set; }

        private GameObject _beacon;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void StartMission(string missionId)
        {
            foreach (var m in VehicleCatalog.Missions)
            {
                if (m.id == missionId)
                {
                    ActiveMission = m;
                    CurrentStepIndex = 0;
                    ElapsedSeconds = 0f;
                    UpdateBeacon();
                    GameManager.Instance?.ShowToast($"Mission Started: {m.title}");
                    return;
                }
            }
        }

        public void CancelMission()
        {
            ActiveMission = null;
            if (_beacon != null) _beacon.SetActive(false);
        }

        private void UpdateBeacon()
        {
            if (ActiveMission == null || CurrentStepIndex >= ActiveMission.steps.Count)
            {
                if (_beacon != null) _beacon.SetActive(false);
                return;
            }
            if (_beacon == null)
            {
                var mat = JaipurWorldBuilder.MakeUrpMat(new Color(0.98f, 0.78f, 0.14f), 0.5f);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", new Color(0.98f, 0.72f, 0.10f) * 2.2f);
                _beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                _beacon.name = "MissionBeacon";
                _beacon.transform.localScale = new Vector3(4.5f, 12f, 4.5f);
                _beacon.GetComponent<Renderer>().material = mat;
                DestroyImmediate(_beacon.GetComponent<Collider>());
            }
            var step = ActiveMission.steps[CurrentStepIndex];
            _beacon.transform.position = step.position + Vector3.up * 6f;
            _beacon.SetActive(true);
        }

        private void Update()
        {
            if (ActiveMission == null || GameManager.Instance == null || GameManager.Instance.FlowState != GameFlowState.Playing)
                return;

            ElapsedSeconds += Time.deltaTime;
            if (ActiveMission.timeLimitSec > 0 && ElapsedSeconds > ActiveMission.timeLimitSec)
            {
                GameManager.Instance.ShowToast($"Time Expired: {ActiveMission.title}");
                CancelMission();
                return;
            }

            var v = GameManager.Instance.ActiveVehicle;
            if (v == null) return;
            var step = ActiveMission.steps[CurrentStepIndex];
            float dist = Vector3.Distance(new Vector3(v.transform.position.x, 0, v.transform.position.z), new Vector3(step.position.x, 0, step.position.z));
            bool okSpeed = !step.requireStop || v.SpeedKmh < 18f;

            if (dist <= step.radius && okSpeed)
            {
                CurrentStepIndex++;
                if (CurrentStepIndex >= ActiveMission.steps.Count)
                {
                    if (!GameManager.Instance.SaveData.completedMissions.Contains(ActiveMission.id))
                        GameManager.Instance.SaveData.completedMissions.Add(ActiveMission.id);
                    GameManager.Instance.AddReward(ActiveMission.rewardRupees, ActiveMission.rewardXp);
                    GameManager.Instance.ShowToast($"Completed {ActiveMission.title}! +Rs. {ActiveMission.rewardRupees:N0}");
                    CancelMission();
                }
                else
                {
                    GameManager.Instance.ShowToast($"Next: {ActiveMission.steps[CurrentStepIndex].label}");
                    UpdateBeacon();
                }
            }
        }
    }
}
