#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace BharatDrive.Editor
{
    /// <summary>
    /// Applies recommended Unity WebGL release settings (compression, stripping,
    /// memory growth, targetFrameRate = -1) for smooth browser gameplay.
    /// </summary>
    public static class WebOptimizer
    {
        [MenuItem("Bharat Drive 3D/Apply WebGL Release Settings")]
        public static void ApplyWebSettings()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Medium);

            // Gzip works reliably over both HTTP local preview and HTTPS CDNs without extra setup.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.initialMemorySize = 256;
            PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;

            // Let browser requestAnimationFrame drive pacing & keep WebGL viewport responsive at 1280x720
            Application.targetFrameRate = -1;
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;

            // Preserve crisp cascaded shadows while staying fast in WebGL
            QualitySettings.shadowDistance = 85f;

            AssetDatabase.SaveAssets();
            Debug.Log("[WebOptimizer] Applied WebGL release settings (Gzip + DecompressionFallback, 256MB Geometric, StripEngineCode=true, ShadowDist=95m).");
        }

        [MenuItem("Bharat Drive 3D/Build WebGL Player")]
        public static void BuildWebGL()
        {
            if (!System.IO.File.Exists("Assets/Scenes/JaipurMain.unity") || !System.IO.File.Exists("Assets/Settings/VehicleAssetRegistry.asset"))
                BharatDriveSceneSetup.SetupMainScene();
            ApplyWebSettings();
            string outDir = "Builds/WebGL";
            System.IO.Directory.CreateDirectory(outDir);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/JaipurMain.unity" },
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[WebOptimizer] WebGL Build result: {report.summary.result}, size: {report.summary.totalSize / (1024 * 1024)} MB, errors: {report.summary.totalErrors}");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
#endif
