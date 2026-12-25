#if UNITY_EDITOR
using System;
using System.IO;
using BharatDrive.Core;
using BharatDrive.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BharatDrive.Editor
{
    /// <summary>
    /// Sprint 1 Studio Foundation:
    /// Configures Linear Color Space, WebGL/PC URP MSAA & 2048px soft cascaded shadows,
    /// Graphics AlwaysIncludedShaders (including Skybox/Procedural & URP Lit),
    /// serialized ACES Filmic + Bloom + ColorAdjustments VolumeProfile sub-assets,
    /// Procedural Skybox material, Rajasthani Daylight rig, Trilight Ambient bounce,
    /// Aerial ExponentialSquared fog, and Realtime/Scripted ReflectionProbe in JaipurMain.unity.
    /// </summary>
    public static class Sprint1LightingSetup
    {
        private const string SkyboxMatPath = "Assets/Settings/JaipurProceduralSkybox.mat";
        private const string VolumeProfilePath = "Assets/Settings/BharatDriveVolumeProfile.asset";

        [MenuItem("Bharat Drive 3D/Sprint 1: Apply Lighting & Post-Processing Foundation")]
        public static void ApplyAndVerifySprint1()
        {
            Directory.CreateDirectory("Assets/Settings");

            // 1. Color Space & Shader Inclusion
            PlayerSettings.colorSpace = ColorSpace.Linear;
            EnsureAlwaysIncludedShaders();

            // 2. Tune URP Pipeline Assets (Mobile/WebGL & PC) + QualitySettings
            ConfigureRenderPipelineAssets();

            // 3. Create / Update Procedural Skybox Material
            Material skyMat = CreateOrUpdateProceduralSkybox();

            // 4. Create / Persist Global Volume Profile with real sub-assets (ACES + Bloom + ColorAdjustments)
            VolumeProfile volProfile = CreateOrUpdateVolumeProfile();

            // 5. Open Active Build Scene (EditorBuildSettings.scenes[0]) & wire Lighting Rig
            if (EditorBuildSettings.scenes.Length == 0)
            {
                Debug.LogError("[Sprint1] EditorBuildSettings.scenes is empty!");
                EditorApplication.Exit(1);
                return;
            }
            string activeScenePath = EditorBuildSettings.scenes[0].path;
            var scene = EditorSceneManager.OpenScene(activeScenePath, OpenSceneMode.Single);

            // Configure Camera for Post-Processing + FXAA + Far Clip
            var cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError("[Sprint1] Camera.main not found in active scene!");
                EditorApplication.Exit(1);
                return;
            }
            cam.farClipPlane = 4500f;
            var uac = cam.GetComponent<UniversalAdditionalCameraData>() ?? cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            uac.renderPostProcessing = true;
            uac.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            EditorUtility.SetDirty(cam.gameObject);

            // Configure Directional Sun Light (#FFF4E0, intensity 1.52, ~40 deg diagonal shadows)
            Light sun = FindMainDirectionalLight();
            if (sun != null)
            {
                sun.type = LightType.Directional;
                sun.color = new Color(1.0f, 0.957f, 0.878f); // #FFF4E0
                sun.intensity = 1.52f;
                sun.shadows = LightShadows.Soft;
                sun.shadowResolution = LightShadowResolution.VeryHigh;
                sun.shadowBias = 0.035f;
                sun.shadowNormalBias = 0.35f;
                sun.transform.rotation = Quaternion.Euler(42f, -52f, 0f);
                EditorUtility.SetDirty(sun.gameObject);
            }

            // Configure RenderSettings: Bright Sunlit Skybox, Trilight Ambient Bounce, Aerial Fog
            RenderSettings.skybox = skyMat;
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.608f, 0.757f, 0.910f);     // #9BC1E8
            RenderSettings.ambientEquatorColor = new Color(0.886f, 0.851f, 0.796f); // #E2D9CB
            RenderSettings.ambientGroundColor = new Color(0.722f, 0.580f, 0.478f);  // #B8947A
            RenderSettings.ambientIntensity = 1.42f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.89f, 0.88f, 0.85f);
            RenderSettings.fogDensity = 0.00072f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;

            // Configure ReflectionProbe for live WebGL metallic paint & glass sky reflections
            var probe = UnityEngine.Object.FindAnyObjectByType<ReflectionProbe>();
            if (probe == null)
            {
                var probeGo = new GameObject("JaipurReflectionProbe");
                probe = probeGo.AddComponent<ReflectionProbe>();
            }
            probe.transform.position = new Vector3(0f, 12f, 0f);
            probe.size = new Vector3(4400f, 220f, 4400f);
            probe.resolution = 128;
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
            probe.clearFlags = ReflectionProbeClearFlags.Skybox;
            probe.intensity = 1.0f;
            EditorUtility.SetDirty(probe.gameObject);

            // Configure Global Volume with persisted ACES/Bloom/ColorAdjustments Profile
            var vol = UnityEngine.Object.FindAnyObjectByType<Volume>();
            if (vol == null)
            {
                var volGo = new GameObject("GlobalVolume");
                vol = volGo.AddComponent<Volume>();
            }
            vol.isGlobal = true;
            vol.priority = 1f;
            vol.sharedProfile = volProfile;
            EditorUtility.SetDirty(vol.gameObject);

            // Create & bind BaseCutoutLit.mat so Unity WebGL never strips _ALPHATEST_ON (fixes tree/line black squares!)
            var cutoutMat = CreateOrUpdateCutoutLitMaterial();
            var bootstrap = UnityEngine.Object.FindAnyObjectByType<BharatDriveBootstrap>();
            if (bootstrap != null)
            {
                bootstrap.baseCutoutLitMaterial = cutoutMat;
                EditorUtility.SetDirty(bootstrap);
            }

            DynamicGI.UpdateEnvironment();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            VerifySprint1State(activeScenePath, skyMat, volProfile, uac, probe, sun);
        }

        private static void ConfigureRenderPipelineAssets()
        {
            var mobileRp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            if (mobileRp != null)
            {
                mobileRp.msaaSampleCount = 2; // 2x MSAA for WebGL (paired with FXAA)
                mobileRp.renderScale = 1.0f;
                mobileRp.supportsHDR = true;
                mobileRp.mainLightShadowmapResolution = 2048;
                mobileRp.shadowDistance = 85f;
                mobileRp.shadowCascadeCount = 2;
                mobileRp.cascade2Split = 0.28f;
                mobileRp.shadowDepthBias = 0.04f;
                mobileRp.shadowNormalBias = 0.35f;
                EditorUtility.SetDirty(mobileRp);
            }

            var pcRp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            if (pcRp != null)
            {
                pcRp.msaaSampleCount = 4; // 4x MSAA on Desktop
                pcRp.renderScale = 1.0f;
                pcRp.supportsHDR = true;
                pcRp.mainLightShadowmapResolution = 2048;
                pcRp.shadowDistance = 130f;
                pcRp.shadowCascadeCount = 4;
                pcRp.shadowDepthBias = 0.04f;
                pcRp.shadowNormalBias = 0.35f;
                EditorUtility.SetDirty(pcRp);
            }

            // Ensure QualitySettings Mobile tier (used by WebGL) enables anisotropic textures & soft shadows
            var qAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset");
            if (qAsset != null && qAsset.Length > 0)
            {
                var so = new SerializedObject(qAsset[0]);
                var settingsProp = so.FindProperty("m_QualitySettings");
                if (settingsProp != null && settingsProp.arraySize > 0)
                {
                    var mobile = settingsProp.GetArrayElementAtIndex(0);
                    mobile.FindPropertyRelative("anisotropicTextures").intValue = 2; // Enable per-texture Aniso 16
                    mobile.FindPropertyRelative("antiAliasing").intValue = 2;
                    mobile.FindPropertyRelative("shadowResolution").intValue = 2; // High
                    mobile.FindPropertyRelative("shadowDistance").floatValue = 85f;
                    so.ApplyModifiedProperties();
                }
            }
        }

        private static Material CreateOrUpdateCutoutLitMaterial()
        {
            const string cutoutPath = "Assets/Settings/BaseCutoutLit.mat";
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(cutoutPath);
            if (mat == null)
            {
                mat = new Material(litShader) { name = "BaseCutoutLit" };
                AssetDatabase.CreateAsset(mat, cutoutPath);
            }
            mat.shader = litShader;
            mat.enableInstancing = true;
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.42f);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.SetOverrideTag("RenderType", "TransparentCutout");
            mat.renderQueue = 2450;
            mat.SetFloat("_Cull", 0f);
            mat.SetFloat("_Smoothness", 0.16f);
            mat.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrUpdateProceduralSkybox()
        {
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader == null)
            {
                Debug.LogError("[Sprint1] Skybox/Procedural shader not found!");
                return null;
            }

            var mat = AssetDatabase.LoadAssetAtPath<Material>(SkyboxMatPath);
            if (mat == null)
            {
                mat = new Material(skyShader) { name = "JaipurProceduralSkybox" };
                AssetDatabase.CreateAsset(mat, SkyboxMatPath);
            }
            mat.shader = skyShader;
            mat.SetFloat("_SunDisk", 2f); // High Quality Sun Disk
            mat.SetFloat("_SunSize", 0.045f);
            mat.SetFloat("_SunSizeConvergence", 5.0f);
            mat.SetFloat("_AtmosphereThickness", 0.84f);
            mat.SetColor("_SkyTint", new Color(0.70f, 0.82f, 0.94f, 1f));
            mat.SetColor("_GroundColor", new Color(0.93f, 0.88f, 0.80f, 1f));
            mat.SetFloat("_Exposure", 1.52f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static VolumeProfile CreateOrUpdateVolumeProfile()
        {
            // Cleanly recreate profile with persisted sub-assets so components never become null {fileID: 0}
            if (File.Exists(VolumeProfilePath))
                AssetDatabase.DeleteAsset(VolumeProfilePath);

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "BharatDriveVolumeProfile";
            AssetDatabase.CreateAsset(profile, VolumeProfilePath);

            var tone = ScriptableObject.CreateInstance<Tonemapping>();
            tone.name = "Tonemapping";
            tone.active = true;
            tone.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;
            AssetDatabase.AddObjectToAsset(tone, profile);
            profile.components.Add(tone);

            var bloom = ScriptableObject.CreateInstance<Bloom>();
            bloom.name = "Bloom";
            bloom.active = true;
            bloom.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.15f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.22f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.65f;
            AssetDatabase.AddObjectToAsset(bloom, profile);
            profile.components.Add(bloom);

            var colorAdj = ScriptableObject.CreateInstance<ColorAdjustments>();
            colorAdj.name = "ColorAdjustments";
            colorAdj.active = true;
            colorAdj.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            colorAdj.postExposure.overrideState = true;
            colorAdj.postExposure.value = 0.30f;
            colorAdj.contrast.overrideState = true;
            colorAdj.contrast.value = 8f;
            colorAdj.saturation.overrideState = true;
            colorAdj.saturation.value = 7f;
            AssetDatabase.AddObjectToAsset(colorAdj, profile);
            profile.components.Add(colorAdj);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(VolumeProfilePath, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
        }

        private static void EnsureAlwaysIncludedShaders()
        {
            var graphicsAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (graphicsAsset == null || graphicsAsset.Length == 0) return;

            var so = new SerializedObject(graphicsAsset[0]);
            var prop = so.FindProperty("m_AlwaysIncludedShaders");
            if (prop == null) return;

            string[] required =
            {
                "Universal Render Pipeline/Lit",
                "Universal Render Pipeline/Unlit",
                "Universal Render Pipeline/Simple Lit",
                "Skybox/Procedural",
                "Sprites/Default",
                "UI/Default",
                "Shader Graphs/glTF-pbrMetallicRoughness"
            };

            foreach (string shaderName in required)
            {
                Shader s = Shader.Find(shaderName);
                if (s == null) continue;
                bool exists = false;
                for (int i = 0; i < prop.arraySize; i++)
                {
                    if (prop.GetArrayElementAtIndex(i).objectReferenceValue == s)
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    int idx = prop.arraySize;
                    prop.InsertArrayElementAtIndex(idx);
                    prop.GetArrayElementAtIndex(idx).objectReferenceValue = s;
                }
            }

            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        private static Light FindMainDirectionalLight()
        {
            foreach (var l in UnityEngine.Object.FindObjectsByType<Light>())
            {
                if (l.type == LightType.Directional) return l;
            }
            var go = new GameObject("Directional Light");
            return go.AddComponent<Light>();
        }

        private static void VerifySprint1State(string scenePath, Material skyMat, VolumeProfile volProfile, UniversalAdditionalCameraData uac, ReflectionProbe probe, Light sun)
        {
            bool ok = true;
            if (PlayerSettings.colorSpace != ColorSpace.Linear) { Debug.LogError("[Sprint1Verify] ColorSpace is not Linear!"); ok = false; }
            if (skyMat == null || RenderSettings.skybox != skyMat) { Debug.LogError("[Sprint1Verify] Procedural Skybox missing!"); ok = false; }
            if (volProfile == null || volProfile.components.Count < 3 || volProfile.components[0] == null) { Debug.LogError("[Sprint1Verify] VolumeProfile components are null/missing!"); ok = false; }
            if (!uac.renderPostProcessing) { Debug.LogError("[Sprint1Verify] Camera post-processing disabled!"); ok = false; }
            if (probe == null || probe.mode != ReflectionProbeMode.Realtime) { Debug.LogError("[Sprint1Verify] ReflectionProbe not configured!"); ok = false; }
            if (sun == null || sun.shadows != LightShadows.Soft) { Debug.LogError("[Sprint1Verify] Sun soft shadows disabled!"); ok = false; }

            var mobileRp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            if (mobileRp == null || mobileRp.msaaSampleCount < 2 || mobileRp.mainLightShadowmapResolution < 2048)
            {
                Debug.LogError("[Sprint1Verify] Mobile_RPAsset MSAA or Shadowmap resolution insufficient!");
                ok = false;
            }

            Debug.Log($"[Sprint1Verify] Scene={scenePath} | Linear={PlayerSettings.colorSpace == ColorSpace.Linear} | Sky={skyMat?.name} | VolumeComps={volProfile?.components.Count} (ACES/Bloom/ColorAdj) | MobileMSAA={mobileRp?.msaaSampleCount}x | ShadowRes={mobileRp?.mainLightShadowmapResolution}px | FogDensity={RenderSettings.fogDensity:F4} | ProbeMode={probe?.mode}");
            if (!ok) EditorApplication.Exit(1);
            else Debug.Log("[Sprint1Verify] ALL SPRINT 1 ASSERTIONS PASSED!");
        }
    }
}
#endif
