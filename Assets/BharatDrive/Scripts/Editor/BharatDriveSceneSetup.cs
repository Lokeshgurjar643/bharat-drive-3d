#if UNITY_EDITOR
using BharatDrive.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BharatDrive.Editor
{
    public static class BharatDriveSceneSetup
    {
        [MenuItem("Bharat Drive 3D/Setup Jaipur Main Scene")]
        public static void SetupMainScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Configure main camera for URP post-processing & 4 km view distance
            var cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(4.5f, 4.5f, -130f);
                cam.transform.LookAt(new Vector3(4.5f, 1.5f, -110f));
                cam.farClipPlane = 2600f;
                var uac = cam.GetComponent<UniversalAdditionalCameraData>() ?? cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                uac.renderPostProcessing = true;
            }

            // Realtime/Baked ReflectionProbe for crisp metallic vehicle paint & glass
            var probeGo = new GameObject("JaipurReflectionProbe");
            probeGo.transform.position = new Vector3(0f, 18f, 0f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.size = new Vector3(4200f, 180f, 4200f);
            probe.resolution = 128;
            probe.mode = ReflectionProbeMode.Baked;

            // Configure crisp sunlit directional shadows with calibrated bias to prevent hood stair-stepping
            var sun = Object.FindAnyObjectByType<Light>();
            if (sun != null)
            {
                sun.type = LightType.Directional;
                sun.intensity = 1.75f;
                sun.color = new Color(1f, 0.95f, 0.86f);
                sun.shadows = LightShadows.Soft;
                sun.shadowResolution = LightShadowResolution.High;
                sun.shadowBias = 0.05f;
                sun.shadowNormalBias = 0.4f;
                sun.transform.rotation = Quaternion.Euler(48f, -38f, 0f);
            }

            // Tune active WebGL URP asset shadow cascades & soft filtering cleanly
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.shadowCascadeCount = 2;
                urp.shadowDepthBias = 0.05f;
                urp.shadowNormalBias = 0.4f;
                EditorUtility.SetDirty(urp);
            }

            // Global URP Post-Processing Volume (ACES Tonemapping + subtle Bloom + Vignette)
            var volGo = new GameObject("GlobalVolume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 0.95f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.35f;
            var vig = profile.Add<Vignette>(true);
            vig.intensity.overrideState = true;
            vig.intensity.value = 0.2f;
            AssetDatabase.CreateAsset(profile, "Assets/Settings/BharatDriveVolumeProfile.asset");
            vol.sharedProfile = profile;

            // Save a real URP Lit material asset & assign it on BharatDriveBootstrap so WebGL never strips the shader
            var rpDefault = GraphicsSettings.currentRenderPipeline != null
                ? GraphicsSettings.currentRenderPipeline.defaultMaterial
                : null;
            var baseShader = rpDefault != null ? rpDefault.shader : Shader.Find("Universal Render Pipeline/Lit");
            var baseMat = new Material(baseShader) { enableInstancing = true };
            AssetDatabase.CreateAsset(baseMat, "Assets/Settings/BharatDriveBaseLit.mat");

            // Preserve SphereCollider & CapsuleCollider in WebGL builds using StripEngineCode
            var keepAlive = new GameObject("WebGLColliderKeepAlive");
            keepAlive.AddComponent<SphereCollider>().enabled = false;
            keepAlive.AddComponent<CapsuleCollider>().enabled = false;

            // Import & bind all 19 validated GLB models into VehicleAssetRegistry
            var registry = GlbModelImporter.BuildRegistryAndInspect();

            // Attach game bootstrapper
            var root = new GameObject("BharatDriveRoot");
            var boot = root.AddComponent<BharatDriveBootstrap>();
            boot.baseLitMaterial = baseMat;
            boot.vehicleRegistry = registry;

            // Set highest desktop quality tier & road-ready shadow distance
            int bestTier = Mathf.Max(0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(bestTier, true);
            QualitySettings.shadowDistance = 95f;

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/JaipurMain.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/JaipurMain.unity", true) };
            AssetDatabase.SaveAssets();
            Sprint1LightingSetup.ApplyAndVerifySprint1();
            Debug.Log("[BharatDriveSceneSetup] Saved Assets/Scenes/JaipurMain.unity with Sprint 1 foundation.");
        }
    }
}
#endif
