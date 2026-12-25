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
                return;
            }
            PatchWebGLForMobile(outDir);
        }

        private static void PatchWebGLForMobile(string outDir)
        {
            string cssPath = System.IO.Path.Combine(outDir, "TemplateData", "style.css");
            if (System.IO.File.Exists(cssPath))
            {
                string css = System.IO.File.ReadAllText(cssPath);
                if (!css.Contains("touch-action: none"))
                {
                    css += "\nhtml, body { width: 100%; height: 100%; overflow: hidden; touch-action: none; user-select: none; -webkit-user-select: none; -webkit-touch-callout: none; overscroll-behavior: none; background: #14161a; }\n#unity-container.unity-desktop { position: fixed; inset: 0; width: 100%; height: 100%; left: 0; top: 0; transform: none; }\n#unity-fullscreen-container { width: 100%; height: 100%; }\n#unity-footer { display: none; }\n#unity-canvas { width: 100%; height: 100%; touch-action: none; user-select: none; -webkit-user-select: none; }\n";
                    System.IO.File.WriteAllText(cssPath, css);
                }
            }

            string htmlPath = System.IO.Path.Combine(outDir, "index.html");
            if (System.IO.File.Exists(htmlPath))
            {
                string html = System.IO.File.ReadAllText(htmlPath);
                html = html.Replace(
                    "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">",
                    "<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">\n    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no, viewport-fit=cover\">");
                html = html.Replace(
                    "// config.devicePixelRatio = 1;",
                    "config.devicePixelRatio = Math.min(window.devicePixelRatio || 1, 1.5);");
                html = html.Replace(
                    "fullscreenContainer.style.width = \"1280px\";",
                    "fullscreenContainer.style.width = \"100vw\";");
                html = html.Replace(
                    "fullscreenContainer.style.height = \"720px\";",
                    "fullscreenContainer.style.height = \"100vh\";");
                System.IO.File.WriteAllText(htmlPath, html);
            }
            Debug.Log("[WebOptimizer] Applied mobile viewport, touch-action:none CSS, and DPR cap to Builds/WebGL.");
        }
    }
}
#endif
