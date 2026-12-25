using System.Collections.Generic;
using BharatDrive.Core;
using UnityEngine;

namespace BharatDrive.World
{
    /// <summary>
    /// 4 km × 4 km streaming chunk controller (8 × 8 chunks of 500 m × 500 m).
    /// Keeps active detailed buildings, street furniture, and colliders loaded only
    /// around the player while culling far geometry to stay within WebGL memory/draw budgets.
    /// </summary>
    public class WorldChunkManager : MonoBehaviour
    {
        public const float ChunkSize = 500f;
        public float activeRadiusMeters = 850f;
        public float midRadiusMeters = 1500f;

        private readonly Dictionary<Vector2Int, List<GameObject>> _detailObjects = new();
        private Transform _player;
        private float _checkTimer;

        private void Awake()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
                activeRadiusMeters = 620f;
        }

        public void RegisterObject(GameObject go, Vector3 worldPos)
        {
            var key = new Vector2Int(
                Mathf.FloorToInt(worldPos.x / ChunkSize),
                Mathf.FloorToInt(worldPos.z / ChunkSize)
            );
            if (!_detailObjects.TryGetValue(key, out var list))
            {
                list = new List<GameObject>();
                _detailObjects[key] = list;
            }
            list.Add(go);
        }

        public void ConfigureForQuality(int presetLevel)
        {
            activeRadiusMeters = presetLevel switch
            {
                0 => 520f,   // LOW (WebGL integrated GPU)
                1 => 700f,   // MEDIUM
                2 => Application.platform == RuntimePlatform.WebGLPlayer ? 620f : 950f, // HIGH
                _ => 1600f   // ULTRA
            };
        }

        public int ActiveChunkCount { get; private set; }
        public int TotalChunkCount => _detailObjects.Count;

        private void Update()
        {
            _checkTimer -= Time.deltaTime;
            if (_checkTimer > 0f) return;
            _checkTimer = 0.45f;

            _player = GameManager.Instance?.ActiveVehicle != null ? GameManager.Instance.ActiveVehicle.transform : null;
            if (_player == null) return;

            Vector3 p = _player.position;
            int active = 0;
            foreach (var kv in _detailObjects)
            {
                Vector3 center = new((kv.Key.x + 0.5f) * ChunkSize, 0f, (kv.Key.y + 0.5f) * ChunkSize);
                float dist = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(center.x, center.z));
                bool show = dist <= activeRadiusMeters;
                if (show) active++;
                var list = kv.Value;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] != null && list[i].activeSelf != show)
                        list[i].SetActive(show);
                }
            }
            ActiveChunkCount = active;
        }
    }
}
