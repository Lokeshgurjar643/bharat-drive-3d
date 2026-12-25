using System.Collections.Generic;
using BharatDrive.Core;
using BharatDrive.Vehicle;
using BharatDrive.World;
using UnityEngine;

namespace BharatDrive.AI
{
    public class NpcVehicleAgent
    {
        public Transform root;
        public string vehicleId;
        public RoadSegmentDef segment;
        public bool forwardDir;
        public float dist;
        public float segLen;
        public float laneOffsetFrac;
        public float targetSpeedMs;
        public float currentSpeedMs;
        public float halfLength;
        public float wheelRadius;
        public float turnBlend = 1f;
        public Vector3 p0, p1, p2, p3;
        public readonly List<Transform> wheels = new();
        public readonly List<Material> tailMats = new();
        public TrafficAIState state = TrafficAIState.Driving;
    }

    /// <summary>
    /// Active Indian Left-Hand-Driving (LHD) traffic simulation:
    /// maintains 24 pooled 3D GLB vehicles dynamically within a 220m bubble around the player,
    /// drives left lanes, executes smooth Bezier intersection turns, obeys signals,
    /// brakes safely behind obstacles with glowing taillights, and spins wheels smoothly.
    /// </summary>
    public class TrafficManager : MonoBehaviour
    {
        public TrafficDensity density = TrafficDensity.Medium;
        private readonly List<NpcVehicleAgent> _agents = new();
        private readonly System.Random _rng = new(1402);

        private readonly string[] _poolTypes =
        {
            "auto", "hatchback", "sedan", "suv", "scooter", "motorcycle",
            "pickup", "auto", "hatchback", "bus", "truck", "sedan",
            "loader", "motorcycle", "suv", "coach", "ambulance", "police_suv",
            "luxury_sedan", "sports"
        };

        private static readonly Color[] CivilianPalette =
        {
            new(0.92f, 0.93f, 0.95f), // Pearl White
            new(0.76f, 0.14f, 0.15f), // Crimson Red
            new(0.14f, 0.30f, 0.64f), // Royal Blue
            new(0.72f, 0.75f, 0.79f), // Metallic Silver
            new(0.24f, 0.27f, 0.31f), // Granite Grey
            new(0.18f, 0.44f, 0.34f)  // Emerald Green
        };

        public int ActiveNpcCount => _agents.Count;

        public void SpawnTraffic()
        {
            int count = density switch
            {
                TrafficDensity.Low => 18,
                TrafficDensity.High => 32,
                _ => 24
            };

            var player = GameManager.Instance?.ActiveVehicle;
            Vector3 center = player != null ? player.transform.position : new Vector3(195f, 0f, 4.5f);
            var nearSegs = CollectNearSegments(center, 320f);
            if (nearSegs.Count == 0) nearSegs = new List<RoadSegmentDef>(RoadNetwork.Roads);
            RoadSegmentDef miRoad = RoadNetwork.Roads.Find(r => r.id == "mi_road") ?? nearSegs[0];

            // Stagger first 8 hero-corridor vehicles right along Ram Niwas / MI Road for lively Indian LHD traffic
            (string vid, bool fwd, float xOffset)[] heroCast =
            {
                ("auto", true, 16f),
                ("hatchback", false, 36f),
                ("motorcycle", false, 28f),
                ("truck", false, 58f),
                ("scooter", false, 46f),
                ("bus", true, 78f),
                ("sedan", false, 84f),
                ("pickup", true, -24f)
            };

            for (int i = 0; i < count; i++)
            {
                RoadSegmentDef seg = (i < heroCast.Length) ? miRoad : nearSegs[i % nearSegs.Count];
                string vid = (i < heroCast.Length) ? heroCast[i].vid : _poolTypes[i % _poolTypes.Length];
                var spec = VehicleCatalog.GetVehicle(vid);

                var go = BuildPooledNpcVehicle(vid, spec, i, out var wheels, out var tails);
                if (go == null) continue;
                go.name = $"NPC_{vid}_{i}";
                go.transform.SetParent(transform, false);

                bool forward = (i < heroCast.Length) ? heroCast[i].fwd : (i % 2 == 0);
                float segLen = Vector3.Distance(seg.start, seg.end);
                float dist;
                if (i < heroCast.Length)
                {
                    float targetX = center.x + heroCast[i].xOffset;
                    dist = forward ? Mathf.InverseLerp(seg.start.x, seg.end.x, targetX) * segLen
                                   : Mathf.InverseLerp(seg.end.x, seg.start.x, targetX) * segLen;
                    dist = Mathf.Clamp(dist, 24f, segLen - 24f);
                }
                else
                {
                    dist = FindSpawnDistNearPoint(seg, forward, center, 44f + (i % 6) * 28f, segLen);
                }

                float speedScale = vid == "bus" || vid == "truck" ? 0.68f : vid == "auto" ? 0.72f : vid == "tractor" ? 0.45f : 1.0f;

                var agent = new NpcVehicleAgent
                {
                    root = go.transform,
                    vehicleId = vid,
                    segment = seg,
                    forwardDir = forward,
                    segLen = segLen,
                    dist = dist,
                    laneOffsetFrac = (vid == "motorcycle" || vid == "scooter") ? 0.16f : (seg.lanesPerDir > 1 ? 0.30f : 0.23f),
                    targetSpeedMs = (seg.speedLimitKmh / 3.6f) * (0.68f + (float)_rng.NextDouble() * 0.26f) * speedScale,
                    currentSpeedMs = 7.5f,
                    halfLength = spec.length * 0.5f,
                    wheelRadius = Mathf.Max(0.22f, spec.wheelRadius)
                };
                agent.wheels.AddRange(wheels);
                agent.tailMats.AddRange(tails);

                ComputeLanePose(agent, out Vector3 initPos, out Quaternion initRot, out _);
                go.transform.position = initPos;
                go.transform.rotation = initRot;
                _agents.Add(agent);
            }
        }

        private GameObject BuildPooledNpcVehicle(string id, VehicleSpec spec, int seedIdx, out List<Transform> wheels, out List<Material> tailMats)
        {
            wheels = new List<Transform>();
            tailMats = new List<Material>();
            string resolved = VehicleAssetRegistry.ResolveAssetId(id);

            if (VehicleFactory.Registry == null)
            {
                Debug.LogError($"[TrafficManager] VehicleFactory.Registry is NULL while spawning NPC '{id}' (expected Assets/Prefabs/Vehicles/{resolved}.prefab).");
                return null;
            }

            GameObject prefab = VehicleFactory.Registry.GetPrefab(id);
            if (prefab == null)
            {
                Debug.LogError($"[TrafficManager] Failed to load baked vehicle prefab for NPC '{id}' at 'Assets/Prefabs/Vehicles/{resolved}.prefab'. Box fallbacks disabled.");
                return null;
            }

            var g = new GameObject();
            var inst = Instantiate(prefab, g.transform, false);
            inst.name = "VisualModel";
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;

            if (id == "hatchback" || id == "sedan" || id == "suv" || id == "luxury_sedan" || id == "sports")
                VehicleFactory.ApplyVehicleColor(inst.transform, CivilianPalette[seedIdx % CivilianPalette.Length]);

            foreach (var c in inst.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            foreach (var t in inst.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name;
                if (n == "Wheel_FL" || n == "Wheel_FR" || n == "Wheel_RL" || n == "Wheel_RR" || n == "Wheel_F" || n == "Wheel_R")
                    wheels.Add(t);
            }
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
            {
                foreach (var m in r.materials)
                {
                    if (m != null && m.name.ToLowerInvariant().Contains("taillight"))
                        tailMats.Add(m);
                }
            }

            var col = g.AddComponent<BoxCollider>();
            col.size = new Vector3(spec.width * 0.9f, spec.height * 0.7f, spec.length * 0.9f);
            col.center = new Vector3(0, spec.height * 0.5f, 0);
            return g;
        }

        private static List<RoadSegmentDef> CollectNearSegments(Vector3 center, float radius)
        {
            var list = new List<RoadSegmentDef>();
            foreach (var r in RoadNetwork.Roads)
            {
                Vector3 ab = r.end - r.start;
                float t = Mathf.Clamp01(Vector3.Dot(center - r.start, ab) / Mathf.Max(1f, ab.sqrMagnitude));
                Vector3 proj = r.start + ab * t;
                if (Vector2.Distance(new Vector2(center.x, center.z), new Vector2(proj.x, proj.z)) <= radius)
                    list.Add(r);
            }
            return list;
        }

        private float FindSpawnDistNearPoint(RoadSegmentDef seg, bool forward, Vector3 refPos, float targetRadius, float segLen)
        {
            Vector3 pA = forward ? seg.start : seg.end;
            Vector3 pB = forward ? seg.end : seg.start;
            Vector3 dir = (pB - pA).normalized;
            float projT = Vector3.Dot(refPos - pA, dir);
            float sign = (_rng.Next(2) == 0 ? 1f : -1f);
            return Mathf.Clamp(projT + sign * targetRadius, 24f, Mathf.Max(26f, segLen - 24f));
        }

        private static void ComputeLanePose(NpcVehicleAgent a, out Vector3 pos, out Quaternion rot, out Vector3 fwd)
        {
            Vector3 pA = a.forwardDir ? a.segment.start : a.segment.end;
            Vector3 pB = a.forwardDir ? a.segment.end : a.segment.start;
            fwd = (pB - pA).normalized;
            Vector3 left = Vector3.Cross(fwd, Vector3.up).normalized; // Strict Indian Left-Hand Driving
            float laneOff = Mathf.Max(2.9f, a.segment.width * a.laneOffsetFrac);
            float t = Mathf.Clamp01(a.dist / Mathf.Max(1f, a.segLen));
            pos = Vector3.Lerp(pA, pB, t) + left * laneOff + Vector3.up * 0.08f;
            rot = Quaternion.LookRotation(fwd, Vector3.up);
        }

        private static Vector3 EvalBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.FlowState != GameFlowState.Playing) return;

            var player = GameManager.Instance?.ActiveVehicle;
            Vector3 playerPos = player != null ? player.transform.position : new Vector3(110f, 0f, 4.5f);
            bool playerSiren = player != null && player.SirenActive;

            for (int i = 0; i < _agents.Count; i++)
            {
                var a = _agents[i];
                ComputeLanePose(a, out Vector3 targetPos, out _, out Vector3 fwd);
                float dToPlayer = Vector2.Distance(new Vector2(a.root.position.x, a.root.position.z), new Vector2(playerPos.x, playerPos.z));

                // Keep active traffic pooled strictly inside a 220m bubble around the player
                if (dToPlayer > 250f)
                {
                    RecycleIntoPlayerBubble(a, playerPos, i);
                    continue;
                }

                bool nearPlayer = dToPlayer < 220f;
                float desiredSpeed = a.targetSpeedMs;
                a.state = TrafficAIState.Driving;

                if (nearPlayer)
                {
                    if (TrafficSignalController.Instance != null && TrafficSignalController.Instance.IsRedForDirection(targetPos, fwd, 26f))
                    {
                        desiredSpeed = 0f;
                        a.state = TrafficAIState.Stopped;
                    }
                    if (playerSiren && dToPlayer < 32f)
                    {
                        desiredSpeed = 0f;
                        a.state = TrafficAIState.Yielding;
                    }
                    if (player != null && dToPlayer < 14f + a.halfLength && Vector3.Dot((playerPos - targetPos).normalized, fwd) > 0.78f)
                    {
                        desiredSpeed = 0f;
                        a.state = TrafficAIState.Braking;
                    }
                    for (int j = 0; j < _agents.Count; j++)
                    {
                        if (i == j) continue;
                        var b = _agents[j];
                        Vector3 diff = b.root.position - targetPos;
                        float dist = diff.magnitude;
                        if (dist < 14f + a.halfLength + b.halfLength && Vector3.Dot(diff.normalized, fwd) > 0.85f)
                        {
                            desiredSpeed = Mathf.Min(desiredSpeed, dist < 8.5f + a.halfLength + b.halfLength ? 0f : b.currentSpeedMs * 0.8f);
                            a.state = desiredSpeed == 0f ? TrafficAIState.Braking : TrafficAIState.Following;
                        }
                    }
                }

                if (a.segLen - a.dist < 22f)
                {
                    desiredSpeed = Mathf.Min(desiredSpeed, 6.2f);
                    a.state = TrafficAIState.Turning;
                }

                float accel = desiredSpeed > a.currentSpeedMs ? 4.2f : 11f;
                a.currentSpeedMs = Mathf.MoveTowards(a.currentSpeedMs, desiredSpeed, accel * Time.deltaTime);
                a.dist += a.currentSpeedMs * Time.deltaTime;

                if (a.dist >= a.segLen)
                {
                    Vector3 curPos = a.root.position;
                    Vector3 curFwd = a.root.forward;
                    var choices = RoadNetwork.GetNextSegments(a.segment, a.forwardDir);
                    var pick = choices[(i + Mathf.FloorToInt(Time.time)) % choices.Count];
                    a.segment = pick.seg;
                    a.forwardDir = pick.forward;
                    a.segLen = Vector3.Distance(a.segment.start, a.segment.end);

                    Vector3 sA = a.forwardDir ? a.segment.start : a.segment.end;
                    Vector3 sB = a.forwardDir ? a.segment.end : a.segment.start;
                    a.dist = Mathf.Clamp(Vector3.Dot(targetPos - sA, (sB - sA).normalized) + 12f, 8f, Mathf.Max(10f, a.segLen * 0.7f));
                    ComputeLanePose(a, out Vector3 endPos, out _, out Vector3 endFwd);

                    a.p0 = curPos;
                    a.p1 = curPos + curFwd * 7f;
                    a.p2 = endPos - endFwd * 7f;
                    a.p3 = endPos;
                    a.turnBlend = 0f;
                }

                if (a.turnBlend < 1f)
                {
                    a.turnBlend = Mathf.MoveTowards(a.turnBlend, 1f, Time.deltaTime * 1.8f);
                    Vector3 bezPos = EvalBezier(a.p0, a.p1, a.p2, a.p3, a.turnBlend);
                    Vector3 nextBez = EvalBezier(a.p0, a.p1, a.p2, a.p3, Mathf.Min(1f, a.turnBlend + 0.05f));
                    Vector3 dir = (nextBez - bezPos);
                    if (dir.sqrMagnitude > 0.001f) a.root.rotation = Quaternion.Slerp(a.root.rotation, Quaternion.LookRotation(dir.normalized, Vector3.up), 10f * Time.deltaTime);
                    a.root.position = bezPos;
                }
                else
                {
                    ComputeLanePose(a, out Vector3 nextPos, out Quaternion nextRot, out _);
                    a.root.position = nextPos;
                    a.root.rotation = nextRot;
                }

                // Spin wheels + brighten taillights when braking/stopped
                bool braking = a.state == TrafficAIState.Braking || a.state == TrafficAIState.Stopped || a.state == TrafficAIState.Yielding;
                Color tailGlow = braking ? new Color(1f, 0.08f, 0.06f) * 3.8f : new Color(0.85f, 0.06f, 0.06f) * 1.1f;
                for (int t = 0; t < a.tailMats.Count; t++)
                    a.tailMats[t].SetColor("_EmissionColor", tailGlow);

                if (nearPlayer && a.currentSpeedMs > 0.2f)
                {
                    float deg = (a.currentSpeedMs / a.wheelRadius) * Mathf.Rad2Deg * Time.deltaTime;
                    for (int w = 0; w < a.wheels.Count; w++)
                        if (a.wheels[w] != null) a.wheels[w].Rotate(deg, 0f, 0f, Space.Self);
                }
            }
        }

        private void RecycleIntoPlayerBubble(NpcVehicleAgent a, Vector3 playerPos, int seedIdx)
        {
            var nearSegs = CollectNearSegments(playerPos, 210f);
            if (nearSegs.Count == 0) return;

            var seg = nearSegs[(seedIdx + _rng.Next(nearSegs.Count)) % nearSegs.Count];
            bool fwd = _rng.Next(2) == 0;
            float segLen = Vector3.Distance(seg.start, seg.end);
            float dist = FindSpawnDistNearPoint(seg, fwd, playerPos, 155f + (seedIdx % 4) * 14f, segLen);

            a.segment = seg;
            a.forwardDir = fwd;
            a.segLen = segLen;
            a.dist = dist;
            a.turnBlend = 1f;
            ComputeLanePose(a, out Vector3 p, out Quaternion r, out _);
            a.root.position = p;
            a.root.rotation = r;
        }
    }
}
