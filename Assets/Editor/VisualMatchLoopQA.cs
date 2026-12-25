#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BharatDrive.AI;
using BharatDrive.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BharatDrive.Editor
{
    /// <summary>
    /// Autonomous Studio Visual-Matching QA Harness:
    /// Launches active build scene in Play Mode, drives simulation so traffic & pedestrians
    /// populate and move cleanly, captures 6 deterministic 1280x720 views (3D URP + HUD)
    /// into QA_Captures/Loop_XX/, counts any Console Errors/Exceptions, and writes QA_METRICS.txt.
    /// </summary>
    public static class VisualMatchLoopQA
    {
        private static int _stage;
        private static double _stageStartTime;
        private static string _outDir;
        private static int _errorCount;
        private static readonly List<string> _capturedErrors = new();
        private static float _fpsSum;
        private static int _fpsSamples;

        [MenuItem("Bharat Drive 3D/QA: Run Visual Match Loop Capture")]
        public static void RunCapture()
        {
            if (EditorBuildSettings.scenes.Length == 0)
            {
                Debug.LogError("[VisualMatchLoopQA] EditorBuildSettings.scenes is empty!");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }

            string scenePath = EditorBuildSettings.scenes[0].path;
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            _outDir = GetNextLoopFolder();
            Directory.CreateDirectory(_outDir);

            _errorCount = 0;
            _capturedErrors.Clear();
            _fpsSum = 0f;
            _fpsSamples = 0;
            _stage = 0;

            Application.logMessageReceived -= OnLogMessage;
            Application.logMessageReceived += OnLogMessage;
            EditorApplication.update -= TickLoop;
            EditorApplication.update += TickLoop;

            EditorApplication.isPlaying = true;
        }

        private static void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Assert || type == LogType.Exception)
            {
                // Ignore Unity Hub licensing noise in headless mode
                if (condition.Contains("LicensingClient") || condition.Contains("Access token is unavailable")) return;
                _errorCount++;
                if (_capturedErrors.Count < 25)
                    _capturedErrors.Add($"[{type}] {condition}");
            }
        }

        private static void TickLoop()
        {
            double now = EditorApplication.timeSinceStartup;

            if (_stage == 0)
            {
                if (!EditorApplication.isPlaying) return;
                if (GameManager.Instance == null || GameManager.Instance.ActiveVehicle == null) return;
                _stage = 1;
                _stageStartTime = now;
                return;
            }

            if (_stage == 1)
            {
                if (Time.unscaledDeltaTime > 0.0001f)
                {
                    _fpsSum += 1f / Time.unscaledDeltaTime;
                    _fpsSamples++;
                }
                // Let traffic AI, pedestrians & physics settle and move for 2.2 seconds
                if (now - _stageStartTime < 2.2) return;
                _stage = 2;
                CaptureAllSixViews();
                return;
            }

            if (_stage == 2)
            {
                EditorApplication.update -= TickLoop;
                Application.logMessageReceived -= OnLogMessage;
                WriteMetricsReport();
                EditorApplication.isPlaying = false;
                if (Application.isBatchMode)
                {
                    EditorApplication.delayCall += () => EditorApplication.Exit(_errorCount > 0 ? 1 : 0);
                }
            }
        }

        private static void CaptureAllSixViews()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError("[VisualMatchLoopQA] Camera.main missing in Play Mode!");
                return;
            }

            // Temporarily pause rig script updates while moving camera across 6 inspection viewpoints
            var rig = cam.GetComponent<CameraRig.VehicleCameraRig>();
            bool rigWasEnabled = rig != null && rig.enabled;
            if (rig != null) rig.enabled = false;

            var player = GameManager.Instance != null ? GameManager.Instance.ActiveVehicle : null;
            Vector3 heroPos = player != null ? player.transform.position : new Vector3(-4f, 0f, -110f);
            Vector3 heroFwd = player != null ? player.transform.forward : Vector3.forward;

            // 1. Hero behind car on main tree-lined avenue (with HUD visible!)
            CaptureView(cam, Path.Combine(_outDir, "01_Hero_BehindCar.png"),
                heroPos - heroFwd * 6.8f + Vector3.up * 2.5f,
                heroPos + heroFwd * 16f + Vector3.up * 1.3f,
                includeHud: true);

            // 2. Dense Pink City Heritage Street toward Hawa Mahal / Badi Chaupar
            CaptureView(cam, Path.Combine(_outDir, "02_PinkCity_Street.png"),
                new Vector3(-4.5f, 3.4f, -646f),
                new Vector3(120f, 10f, -685f),
                includeHud: false);

            // 3. Dense Modern Commercial MI Road (glass towers & hotels)
            CaptureView(cam, Path.Combine(_outDir, "03_Modern_MIRoad.png"),
                new Vector3(-160f, 4.2f, -4.5f),
                new Vector3(120f, 10f, 4f),
                includeHud: false);

            // 4. Ram Niwas Garden Pink Heritage Wall + Wrought-Iron Park Fence + Albert Hall
            CaptureView(cam, Path.Combine(_outDir, "04_AlbertHall_Garden.png"),
                new Vector3(235f, 4.8f, 10.5f),
                new Vector3(325f, 9.5f, -64f),
                includeHud: false);

            // 5. Signalized Intersection with Multi-Vehicle Indian Traffic + Zebra + Pedestrians
            CaptureView(cam, Path.Combine(_outDir, "05_Traffic_Intersection.png"),
                new Vector3(-16f, 8.8f, -24f),
                new Vector3(14f, 1.5f, 12f),
                includeHud: false);

            // 6. Elevated 45-deg Aerial Map Density Overview (Zero Empty Sand Check)
            CaptureView(cam, Path.Combine(_outDir, "06_Map_Aerial_Density.png"),
                new Vector3(-160f, 130f, -180f),
                new Vector3(80f, 0f, -20f),
                includeHud: false);

            if (rig != null) rig.enabled = rigWasEnabled;
            Debug.Log($"[VisualMatchLoopQA] Captured 6 verification PNGs into {_outDir}");
        }

        private static void CaptureView(Camera cam, string outPath, Vector3 pos, Vector3 lookAt, bool includeHud)
        {
            cam.transform.position = pos;
            cam.transform.LookAt(lookAt);

            var canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
            RenderMode prevMode = RenderMode.ScreenSpaceOverlay;
            Camera prevWorldCam = null;
            float prevPlaneDist = 100f;

            if (canvas != null)
            {
                prevMode = canvas.renderMode;
                prevWorldCam = canvas.worldCamera;
                prevPlaneDist = canvas.planeDistance;
                if (includeHud)
                {
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = cam;
                    canvas.planeDistance = 0.6f;
                    canvas.enabled = true;
                }
                else
                {
                    canvas.enabled = false;
                }
                Canvas.ForceUpdateCanvases();
            }

            const int w = 1280, h = 720;
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.antiAliasing = 2;
            rt.Create();

            var prevRt = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture prevActive = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();

            File.WriteAllBytes(outPath, tex.EncodeToPNG());

            cam.targetTexture = prevRt;
            RenderTexture.active = prevActive;
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tex);

            if (canvas != null)
            {
                canvas.enabled = true;
                canvas.renderMode = prevMode;
                canvas.worldCamera = prevWorldCam;
                canvas.planeDistance = prevPlaneDist;
                Canvas.ForceUpdateCanvases();
            }
        }

        private static void WriteMetricsReport()
        {
            var traffic = UnityEngine.Object.FindAnyObjectByType<TrafficManager>();
            float avgFps = _fpsSamples > 0 ? (_fpsSum / _fpsSamples) : 0f;
            var sb = new StringBuilder();
            sb.AppendLine($"LoopDir={_outDir}");
            sb.AppendLine($"AvgEditorPlayFPS={avgFps:F1}");
            sb.AppendLine($"ActiveTrafficCount={(traffic != null ? traffic.ActiveNpcCount : 0)}");
            sb.AppendLine($"ConsoleErrors={_errorCount}");
            foreach (string err in _capturedErrors) sb.AppendLine($"ERR: {err}");
            File.WriteAllText(Path.Combine(_outDir, "QA_METRICS.txt"), sb.ToString());
            Debug.Log($"[VisualMatchLoopQA] Metrics written: Traffic={(traffic != null ? traffic.ActiveNpcCount : 0)}, AvgFPS={avgFps:F1}, Errors={_errorCount}");
        }

        private static string GetNextLoopFolder()
        {
            string baseDir = "QA_Captures";
            Directory.CreateDirectory(baseDir);
            for (int i = 1; i <= 99; i++)
            {
                string cand = Path.Combine(baseDir, $"Loop_{i:D2}");
                if (!Directory.Exists(cand)) return cand;
            }
            return Path.Combine(baseDir, "Loop_99");
        }
    }
}
#endif
