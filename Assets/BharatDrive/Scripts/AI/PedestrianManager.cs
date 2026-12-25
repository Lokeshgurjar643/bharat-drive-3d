using System.Collections.Generic;
using BharatDrive.Core;
using BharatDrive.Vehicle;
using BharatDrive.World;
using UnityEngine;

namespace BharatDrive.AI
{
    public class PedestrianAgent
    {
        public Transform root;
        public Transform armL, armR, legL, legR, torso;
        public Vector3 pointA;
        public Vector3 pointB;
        public float t;
        public float dir = 1f;
        public float speed;
        public float walkPhase;
        public bool isPolice;
    }

    /// <summary>
    /// Populates Jaipur sidewalks with procedurally animated walking pedestrians
    /// (leg/arm stride swing on exact GLB rig pivots) and traffic police directing intersections.
    /// </summary>
    public class PedestrianManager : MonoBehaviour
    {
        private readonly List<PedestrianAgent> _peds = new();

        private static readonly Color[] AttireColors =
        {
            new(0.86f, 0.36f, 0.22f),
            new(0.18f, 0.50f, 0.80f),
            new(0.84f, 0.66f, 0.20f),
            new(0.18f, 0.58f, 0.42f),
            new(0.76f, 0.24f, 0.48f),
            new(0.92f, 0.90f, 0.86f)
        };

        public void SpawnCrowd()
        {
            // Populate sidewalks along Ram Niwas / MI Road (both sides), Pink City & Vaishali Nagar
            for (int i = 0; i < 48; i++)
            {
                bool onMiRoad = i < 30;
                float zBase = onMiRoad
                    ? ((i % 2 == 0) ? 14.8f : -14.8f)
                    : ((i % 2 == 0) ? -659.5f : -640.5f);
                float startX = onMiRoad
                    ? 145f + (i / 2) * 24f
                    : -320f + ((i - 30) / 2) * 48f;

                var go = BuildPerson("pedestrian", AttireColors[i % AttireColors.Length]);
                if (go == null) continue;
                go.name = $"Pedestrian_{i}";
                go.transform.SetParent(transform, false);

                var agent = new PedestrianAgent
                {
                    root = go.transform,
                    armL = FindDeep(go.transform, "arm_l"),
                    armR = FindDeep(go.transform, "arm_r"),
                    legL = FindDeep(go.transform, "leg_l"),
                    legR = FindDeep(go.transform, "leg_r"),
                    torso = FindDeep(go.transform, "torso"),
                    pointA = new Vector3(startX, 0.19f, zBase),
                    pointB = new Vector3(startX + 42f, 0.19f, zBase),
                    t = (i * 0.19f) % 1f,
                    dir = (i % 3 == 0) ? -1f : 1f,
                    speed = 0.048f + (i % 4) * 0.012f,
                    walkPhase = i * 1.1f
                };
                go.transform.position = Vector3.Lerp(agent.pointA, agent.pointB, agent.t);
                _peds.Add(agent);
            }

            // Traffic Police directing intersections
            Vector3[] policeSpots =
            {
                new(14f, 0.18f, -638f),
                new(15f, 0.18f, -15f),
                new(15f, 0.18f, 805f),
                new(-1236f, 0.18f, 466f)
            };
            for (int i = 0; i < policeSpots.Length; i++)
            {
                var p = BuildPerson("police", null);
                if (p == null) continue;
                p.name = $"TrafficPolice_{i}";
                p.transform.SetParent(transform, false);
                p.transform.position = policeSpots[i];
                _peds.Add(new PedestrianAgent
                {
                    root = p.transform,
                    armL = FindDeep(p.transform, "arm_l"),
                    armR = FindDeep(p.transform, "arm_r"),
                    isPolice = true,
                    walkPhase = i * 0.8f
                });
            }
        }

        private GameObject BuildPerson(string prefabId, Color? shirtTint)
        {
            GameObject prefab = VehicleFactory.Registry != null ? VehicleFactory.Registry.GetPrefab(prefabId) : null;
            if (prefab == null)
            {
                Debug.LogError($"[PedestrianManager] Missing baked prefab '{prefabId}' in VehicleAssetRegistry!");
                return null;
            }
            var inst = Instantiate(prefab);
            foreach (var c in inst.GetComponentsInChildren<Collider>(true)) c.enabled = false;

            if (shirtTint.HasValue)
            {
                foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.materials)
                    {
                        if (m != null && m.name.ToLowerInvariant().Contains("shirt"))
                            m.SetColor("_BaseColor", shirtTint.Value);
                    }
                }
            }
            return inst;
        }

        private static Transform FindDeep(Transform parent, string target)
        {
            foreach (Transform c in parent)
            {
                if (c.name == target) return c;
                var sub = FindDeep(c, target);
                if (sub != null) return sub;
            }
            return null;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.FlowState != GameFlowState.Playing) return;

            var player = GameManager.Instance?.ActiveVehicle;
            Vector3 playerPos = player != null ? player.transform.position : Vector3.zero;

            for (int i = 0; i < _peds.Count; i++)
            {
                var p = _peds[i];
                if (p.root == null) continue;
                float dPlayer = Vector2.Distance(new Vector2(p.root.position.x, p.root.position.z), new Vector2(playerPos.x, playerPos.z));
                if (dPlayer > 280f) continue; // Distance throttle for WebGL 60 FPS

                if (p.isPolice)
                {
                    p.walkPhase += Time.deltaTime * 2.8f;
                    if (p.armR != null) p.armR.localRotation = Quaternion.Euler(-45f + Mathf.Sin(p.walkPhase) * 28f, 0f, -15f);
                    continue;
                }

                // Pause politely if player car is very close
                bool yieldCar = player != null && dPlayer < 6.5f;
                if (!yieldCar)
                {
                    p.t += p.dir * p.speed * Time.deltaTime;
                    if (p.t >= 1f) { p.t = 1f; p.dir = -1f; }
                    else if (p.t <= 0f) { p.t = 0f; p.dir = 1f; }

                    p.root.position = Vector3.Lerp(p.pointA, p.pointB, p.t);
                    Vector3 f = (p.dir > 0f ? (p.pointB - p.pointA) : (p.pointA - p.pointB));
                    if (f.sqrMagnitude > 0.001f) p.root.rotation = Quaternion.LookRotation(f.normalized, Vector3.up);

                    // Natural walking arm & leg stride cycle
                    p.walkPhase += Time.deltaTime * 7.2f;
                    float swing = Mathf.Sin(p.walkPhase) * 28f;
                    if (p.legL != null) p.legL.localRotation = Quaternion.Euler(swing, 0f, 0f);
                    if (p.legR != null) p.legR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
                    if (p.armL != null) p.armL.localRotation = Quaternion.Euler(-swing * 0.75f, 0f, 0f);
                    if (p.armR != null) p.armR.localRotation = Quaternion.Euler(swing * 0.75f, 0f, 0f);
                }
            }
        }
    }
}
