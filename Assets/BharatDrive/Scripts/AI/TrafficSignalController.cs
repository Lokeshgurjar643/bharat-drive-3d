using System.Collections.Generic;
using BharatDrive.Core;
using BharatDrive.World;
using UnityEngine;

namespace BharatDrive.AI
{
    public class TrafficSignalNode
    {
        public Vector3 position;
        public SignalPhase phase;
        public float timer;
        public Renderer nsBulb;
        public Renderer ewBulb;
    }

    /// <summary>
    /// Controls Jaipur intersection traffic lights with Green / Yellow / Red phases.
    /// </summary>
    public class TrafficSignalController : MonoBehaviour
    {
        public static TrafficSignalController Instance { get; private set; }
        public readonly List<TrafficSignalNode> Signals = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void Initialize(List<Vector3> positions)
        {
            var poleMat = JaipurWorldBuilder.MakeUrpMat(new Color(0.18f, 0.20f, 0.24f), 0.45f, 0.65f);
            for (int i = 0; i < positions.Count; i++)
            {
                Vector3 p = positions[i];
                var gantry = new GameObject($"SignalGantry_{i}").transform;
                gantry.SetParent(transform, false);
                gantry.position = p;

                // Overhead L-shaped traffic signal cantilever gantry
                JaipurWorldBuilder.CreateBox(gantry, "Post", new Vector3(12.5f, 3.2f, 12.5f), new Vector3(0.32f, 6.4f, 0.32f), poleMat, false);
                JaipurWorldBuilder.CreateBox(gantry, "ArmNS", new Vector3(7.2f, 6.2f, 12.5f), new Vector3(10.8f, 0.22f, 0.24f), poleMat, false);
                JaipurWorldBuilder.CreateBox(gantry, "ArmEW", new Vector3(12.5f, 6.2f, 7.2f), new Vector3(0.24f, 0.22f, 10.8f), poleMat, false);
                JaipurWorldBuilder.CreateBox(gantry, "HousingNS", new Vector3(4.5f, 5.85f, 12.5f), new Vector3(0.7f, 1.4f, 0.45f), poleMat, false);
                JaipurWorldBuilder.CreateBox(gantry, "HousingEW", new Vector3(12.5f, 5.85f, 4.5f), new Vector3(0.45f, 1.4f, 0.7f), poleMat, false);

                var nsMat = new Material(ProceduralTextureLibrary.Solid("sig_ns_tpl", Color.green, 0.4f, 0f, true));
                var ewMat = new Material(ProceduralTextureLibrary.Solid("sig_ew_tpl", Color.red, 0.4f, 0f, true));

                var nsBulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                nsBulb.transform.SetParent(gantry, false);
                nsBulb.transform.localPosition = new Vector3(4.5f, 5.85f, 12.22f);
                nsBulb.transform.localScale = new Vector3(0.48f, 0.48f, 0.25f);
                nsBulb.GetComponent<Renderer>().material = nsMat;
                DestroyImmediate(nsBulb.GetComponent<Collider>());

                var ewBulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ewBulb.transform.SetParent(gantry, false);
                ewBulb.transform.localPosition = new Vector3(12.22f, 5.85f, 4.5f);
                ewBulb.transform.localScale = new Vector3(0.25f, 0.48f, 0.48f);
                ewBulb.GetComponent<Renderer>().material = ewMat;
                DestroyImmediate(ewBulb.GetComponent<Collider>());

                Signals.Add(new TrafficSignalNode
                {
                    position = p,
                    phase = i % 2 == 0 ? SignalPhase.NorthSouthGreen : SignalPhase.EastWestGreen,
                    timer = (i * 2.5f) % 10f,
                    nsBulb = nsBulb.GetComponent<Renderer>(),
                    ewBulb = ewBulb.GetComponent<Renderer>()
                });
            }
        }

        private void Update()
        {
            foreach (var s in Signals)
            {
                s.timer += Time.deltaTime;
                switch (s.phase)
                {
                    case SignalPhase.NorthSouthGreen when s.timer >= 10f: s.phase = SignalPhase.NorthSouthYellow; s.timer = 0; break;
                    case SignalPhase.NorthSouthYellow when s.timer >= 2.2f: s.phase = SignalPhase.EastWestGreen; s.timer = 0; break;
                    case SignalPhase.EastWestGreen when s.timer >= 10f: s.phase = SignalPhase.EastWestYellow; s.timer = 0; break;
                    case SignalPhase.EastWestYellow when s.timer >= 2.2f: s.phase = SignalPhase.NorthSouthGreen; s.timer = 0; break;
                }

                Color nsCol = s.phase == SignalPhase.NorthSouthGreen ? Color.green : s.phase == SignalPhase.NorthSouthYellow ? Color.yellow : Color.red;
                Color ewCol = s.phase == SignalPhase.EastWestGreen ? Color.green : s.phase == SignalPhase.EastWestYellow ? Color.yellow : Color.red;
                if (s.nsBulb != null) s.nsBulb.material.SetColor("_EmissionColor", nsCol * 2.2f);
                if (s.ewBulb != null) s.ewBulb.material.SetColor("_EmissionColor", ewCol * 2.2f);
            }
        }

        public bool IsRedForDirection(Vector3 pos, Vector3 dir, float maxDist = 20f)
        {
            bool goingNS = Mathf.Abs(dir.z) >= Mathf.Abs(dir.x);
            foreach (var s in Signals)
            {
                Vector3 toSig = s.position - pos;
                float dist = toSig.magnitude;
                if (dist > maxDist || dist < 6f) continue;
                if (Vector3.Dot(toSig.normalized, dir.normalized) < 0.7f) continue;
                if (goingNS && s.phase != SignalPhase.NorthSouthGreen) return true;
                if (!goingNS && s.phase != SignalPhase.EastWestGreen) return true;
            }
            return false;
        }
    }
}
