#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using BharatDrive.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace BharatDrive.Editor
{
    /// <summary>
    /// Checkpoint 1 Editor Pipeline:
    /// Imports all 19 .glb models from Assets/BharatDrive/Models/, normalizes scale, +Z forward
    /// orientation, Y=0 ground contact, centered Wheel_FL/FR/RL/RR (or Wheel_F/R) pivots, upgrades all
    /// materials to calibrated URP Lit PBR assets, attaches a radial ContactShadow quad at Y=0.03m,
    /// registers URP Lit/Unlit in GraphicsSettings AlwaysIncludedShaders, bakes standalone prefabs into
    /// Assets/Prefabs/Vehicles/, updates VehicleAssetRegistry, and wires the active build scene.
    /// </summary>
    public static class BakeVehicleGLBs
    {
        private const string ModelsDir = "Assets/BharatDrive/Models";
        private const string PrefabsDir = "Assets/Prefabs/Vehicles";
        private const string MeshesDir = "Assets/Prefabs/Vehicles/Meshes";
        private const string MatsDir = "Assets/Prefabs/Vehicles/Materials";
        private const string TexDir = "Assets/Prefabs/Vehicles/Textures";
        private const string RegistryPath = "Assets/Settings/VehicleAssetRegistry.asset";

        private static float GetTargetLength(string id) => id switch
        {
            "hatchback" => 3.85f,
            "sedan" => 4.32f,
            "suv" => 4.45f,
            "sports" => 4.46f,
            "pickup" => 4.92f,
            "ambulance" => 5.20f,
            "police_suv" => 4.52f,
            "auto" => 2.62f,
            "loader" => 3.22f,
            "rickshaw" => 2.26f,
            "motorcycle" => 2.06f,
            "scooter" => 1.80f,
            "bus" => 9.55f,
            "coach" => 10.60f,
            "truck" => 7.60f,
            "tractor" => 3.12f,
            _ => -1f
        };

        [MenuItem("Bharat Drive 3D/Checkpoint 1: Bake All 19 Vehicle GLBs")]
        public static void BakeAll()
        {
            Directory.CreateDirectory(PrefabsDir);
            Directory.CreateDirectory(MeshesDir);
            Directory.CreateDirectory(MatsDir);
            Directory.CreateDirectory(TexDir);

            EnsureAlwaysIncludedShaders();

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Shader urpUnlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Transparent");
            if (urpLit == null)
            {
                Debug.LogError("[BakeVehicleGLBs] Could not locate Universal Render Pipeline/Lit shader!");
                EditorApplication.Exit(1);
                return;
            }

            Material shadowMat = CreateOrLoadContactShadowMaterial(urpUnlit);
            Mesh quadMesh = CreateQuadMeshAsset();

            var registry = AssetDatabase.LoadAssetAtPath<VehicleAssetRegistry>(RegistryPath);
            if (registry == null)
            {
                registry = ScriptableObject.CreateInstance<VehicleAssetRegistry>();
                AssetDatabase.CreateAsset(registry, RegistryPath);
            }
            registry.entries.Clear();

            string[] glbPaths = Directory.GetFiles(ModelsDir, "*.glb");
            Array.Sort(glbPaths, StringComparer.OrdinalIgnoreCase);

            if (glbPaths.Length != 19)
            {
                Debug.LogWarning($"[BakeVehicleGLBs] Expected 19 GLBs in {ModelsDir}, found {glbPaths.Length}.");
            }

            int bakedCount = 0;
            foreach (string rawPath in glbPaths)
            {
                string normPath = rawPath.Replace("\\", "/");
                string id = Path.GetFileNameWithoutExtension(normPath);

                AssetDatabase.ImportAsset(normPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                var sourceAsset = AssetDatabase.LoadAssetAtPath<GameObject>(normPath);
                if (sourceAsset == null)
                {
                    Debug.LogError($"[BakeVehicleGLBs] FAILED to import GLB at {normPath}. Check glTFast importer.");
                    continue;
                }

                bool isCharacter = id == "pedestrian" || id == "police" || id == "vendor";
                var prefab = BakeSingleAsset(id, normPath, sourceAsset, isCharacter, urpLit, shadowMat, quadMesh, out int tris, out Bounds finalBounds, out string matSummary);
                if (prefab != null)
                {
                    var filters = prefab.GetComponentsInChildren<MeshFilter>(true);
                    var renderers = prefab.GetComponentsInChildren<Renderer>(true);
                    registry.entries.Add(new VehicleAssetEntry
                    {
                        id = id,
                        prefab = prefab,
                        meshCount = filters.Length,
                        materialCount = renderers.Length
                    });
                    bakedCount++;
                    Debug.Log($"[BakeVehicleGLBs] BAKED {normPath} -> {PrefabsDir}/{id}.prefab | tris={tris} | size=({finalBounds.size.x:F2}x{finalBounds.size.y:F2}x{finalBounds.size.z:F2}m) | minY={finalBounds.min.y:F3} | fwd=+Z | mats=[{matSummary}]");
                }
            }

            EditorUtility.SetDirty(registry);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            WireActiveScene(registry, urpLit);
            Debug.Log($"[BakeVehicleGLBs] COMPLETE: {bakedCount}/{glbPaths.Length} prefabs baked cleanly into {PrefabsDir}/");
        }

        [MenuItem("Bharat Drive 3D/Checkpoint 1: Bake & Verify Vehicles")]
        public static void BakeAndVerifyCheckpoint1()
        {
            BakeAll();
            VerifyCheckpoint1Only();
        }

        [MenuItem("Bharat Drive 3D/Checkpoint 1: Verify Baked Vehicles Only")]
        public static void VerifyCheckpoint1Only()
        {
            var registry = AssetDatabase.LoadAssetAtPath<VehicleAssetRegistry>(RegistryPath);
            if (registry == null || registry.entries.Count < 19)
            {
                Debug.LogError($"[Checkpoint1Verify] Registry missing entries! Found {(registry == null ? 0 : registry.entries.Count)}/19.");
                EditorApplication.Exit(1);
                return;
            }

            BharatDrive.Vehicle.VehicleFactory.Registry = registry;
            string[] testIds = { "sedan", "hatchback", "suv", "auto", "motorcycle", "bus", "truck", "tractor" };
            foreach (string vid in testIds)
            {
                var ctrl = BharatDrive.Vehicle.VehicleFactory.CreatePlayerVehicle(vid, new Vector3(0f, 0.25f, 0f), 0f);
                if (ctrl == null)
                {
                    Debug.LogError($"[Checkpoint1Verify] FAILED to spawn '{vid}'!");
                    EditorApplication.Exit(1);
                    return;
                }

                Transform vm = ctrl.transform.Find("VisualModel");
                int tris = 0;
                int verts = 0;
                int mfCount = 0;
                bool hasPaintPbr = false, hasGlass = false, hasTire = false, hasContactShadow = vm != null && vm.Find("ContactShadow") != null;
                foreach (var mf in vm.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.gameObject.name == "ContactShadow") continue;
                    mfCount++;
                    if (mf.sharedMesh == null)
                    {
                        Debug.LogWarning($"[Checkpoint1Verify] '{vid}' child '{mf.gameObject.name}' has NULL sharedMesh!");
                        continue;
                    }
                    verts += mf.sharedMesh.vertexCount;
                    for (int s = 0; s < mf.sharedMesh.subMeshCount; s++)
                        tris += (int)mf.sharedMesh.GetIndexCount(s) / 3;
                }
                foreach (var r in vm.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null) continue;
                        string mn = m.name.ToLowerInvariant();
                        if (mn.Contains("paint_") && m.HasProperty("_Metallic") && m.GetFloat("_Metallic") >= 0.45f && m.GetFloat("_Smoothness") >= 0.80f)
                            hasPaintPbr = true;
                        if (mn.Contains("glass") && m.GetFloat("_Smoothness") >= 0.90f)
                            hasGlass = true;
                        if (mn.Contains("tire") && m.GetFloat("_Smoothness") <= 0.20f)
                            hasTire = true;
                    }
                }

                int validWheels = 0;
                foreach (var w in ctrl.wheelMeshes) if (w != null) validWheels++;

                Debug.Log($"[Checkpoint1Verify] OK '{vid}' ({ctrl.Spec.displayName}) -> mf={mfCount}, verts={verts}, tris={tris}, wheelBindings={validWheels}/4, paintPBR={hasPaintPbr}, glass={hasGlass}, tire={hasTire}, contactShadow={hasContactShadow}");
                UnityEngine.Object.DestroyImmediate(ctrl.gameObject);

                if (tris < 1000 || validWheels < 4 || !hasPaintPbr || !hasTire || !hasContactShadow)
                {
                    Debug.LogError($"[Checkpoint1Verify] Verification assertion failed on '{vid}'!");
                    EditorApplication.Exit(1);
                    return;
                }
            }
            Debug.Log("[Checkpoint1Verify] ALL CHECKPOINT 1 ASSERTIONS PASSED!");
        }

        private static GameObject BakeSingleAsset(
            string id, string sourcePath, GameObject sourceAsset, bool isCharacter,
            Shader urpLit, Material shadowMat, Mesh quadMesh,
            out int totalTris, out Bounds bounds, out string matSummary)
        {
            totalTris = 0;
            var matNames = new HashSet<string>();

            var srcInst = (GameObject)PrefabUtility.InstantiatePrefab(sourceAsset);
            srcInst.name = id;

            // Build clean non-variant standalone root so baked prefab has zero Variant/ShaderGraph fragility
            var root = new GameObject(id);
            string meshFolder = $"{MeshesDir}/{id}";
            Directory.CreateDirectory(meshFolder);

            var meshIndex = 0;
            var nodeMap = new Dictionary<Transform, Transform> { { srcInst.transform, root.transform } };

            // 1. Copy hierarchy recursively & flush created Mesh/Material assets before baking prefab
            CopyHierarchy(srcInst.transform, root.transform, nodeMap, ref meshIndex, meshFolder, id, urpLit, matNames, ref totalTris);
            AssetDatabase.SaveAssets();

            // Preserve Animator / Animation clips on characters if present
            if (isCharacter)
            {
                var srcAnim = srcInst.GetComponent<Animation>();
                if (srcAnim != null)
                {
                    var dstAnim = root.AddComponent<Animation>();
                    dstAnim.playAutomatically = srcAnim.playAutomatically;
                    dstAnim.clip = srcAnim.clip;
                    foreach (AnimationState st in srcAnim)
                    {
                        if (st.clip != null) dstAnim.AddClip(st.clip, st.name);
                    }
                }
                var srcAnimator = srcInst.GetComponent<Animator>();
                if (srcAnimator != null && srcAnimator.runtimeAnimatorController != null)
                {
                    var dstAnimator = root.AddComponent<Animator>();
                    dstAnimator.runtimeAnimatorController = srcAnimator.runtimeAnimatorController;
                    dstAnimator.avatar = srcAnimator.avatar;
                }
            }

            UnityEngine.Object.DestroyImmediate(srcInst);

            // 2. For vehicles: normalize forward +Z, target Indian meter length, Y=0 ground contact, centered wheel pivots & ContactShadow
            if (!isCharacter)
            {
                // Orientation guard: ensure front wheel Z > rear wheel Z
                Transform wf = FindDeepCI(root.transform, "Wheel_FL") ?? FindDeepCI(root.transform, "Wheel_F") ?? FindDeepCI(root.transform, "wheel_fl") ?? FindDeepCI(root.transform, "wheel_f");
                Transform wr = FindDeepCI(root.transform, "Wheel_RL") ?? FindDeepCI(root.transform, "Wheel_R") ?? FindDeepCI(root.transform, "wheel_rl") ?? FindDeepCI(root.transform, "wheel_r");
                if (wf != null && wr != null && wf.position.z < wr.position.z)
                {
                    foreach (Transform child in root.transform)
                        child.RotateAround(Vector3.zero, Vector3.up, 180f);
                }

                // Scale normalization to target real-world Indian vehicle length
                Bounds b0 = ComputeCombinedBounds(root);
                float targetLen = GetTargetLength(id);
                if (targetLen > 0f && b0.size.z > 0.2f)
                {
                    float scale = targetLen / b0.size.z;
                    if (Mathf.Abs(scale - 1f) > 0.015f)
                    {
                        foreach (Transform child in root.transform)
                        {
                            child.localPosition *= scale;
                            child.localScale *= scale;
                        }
                    }
                }

                // Ground bottom of tires strictly to Y = 0
                Bounds b1 = ComputeCombinedBounds(root);
                if (Mathf.Abs(b1.min.y) > 0.0005f)
                {
                    Vector3 shift = new(0f, -b1.min.y, 0f);
                    foreach (Transform child in root.transform)
                        child.localPosition += shift;
                }

                // Standardize Wheel_FL/FR/RL/RR (or Wheel_F/R) names and recenter pivots to exact wheel mesh bounds center
                NormalizeWheelPivots(root.transform);

                // Attach soft radial ContactShadow quad at Y = 0.025m
                Bounds finalB = ComputeCombinedBounds(root);
                var shadowGo = new GameObject("ContactShadow");
                shadowGo.transform.SetParent(root.transform, false);
                shadowGo.transform.localPosition = new Vector3(finalB.center.x, 0.025f, finalB.center.z);
                shadowGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                shadowGo.transform.localScale = new Vector3(finalB.size.x * 1.18f, finalB.size.z * 1.08f, 1f);
                var smf = shadowGo.AddComponent<MeshFilter>();
                smf.sharedMesh = quadMesh;
                var smr = shadowGo.AddComponent<MeshRenderer>();
                smr.sharedMaterial = shadowMat;
                smr.shadowCastingMode = ShadowCastingMode.Off;
                smr.receiveShadows = false;
            }

            bounds = ComputeCombinedBounds(root);
            matSummary = string.Join(", ", matNames);

            string outPrefabPath = $"{PrefabsDir}/{id}.prefab";
            var savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, outPrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return savedPrefab;
        }

        private static void CopyHierarchy(
            Transform src, Transform dst, Dictionary<Transform, Transform> map,
            ref int meshIndex, string meshFolder, string vehicleId, Shader urpLit,
            HashSet<string> matNames, ref int totalTris)
        {
            var srcFilter = src.GetComponent<MeshFilter>();
            var srcRenderer = src.GetComponent<MeshRenderer>();
            if (srcFilter != null && srcFilter.sharedMesh != null && srcRenderer != null)
            {
                string cleanMeshName = $"{vehicleId}_{meshIndex++}_{Sanitize(src.name)}";
                string meshAssetPath = $"{meshFolder}/{cleanMeshName}.asset";
                Mesh targetMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath);
                if (targetMesh != null)
                {
                    EditorUtility.CopySerialized(srcFilter.sharedMesh, targetMesh);
                    targetMesh.name = cleanMeshName;
                    EditorUtility.SetDirty(targetMesh);
                }
                else
                {
                    targetMesh = UnityEngine.Object.Instantiate(srcFilter.sharedMesh);
                    targetMesh.name = cleanMeshName;
                    AssetDatabase.CreateAsset(targetMesh, meshAssetPath);
                }

                for (int s = 0; s < targetMesh.subMeshCount; s++)
                    totalTris += (int)targetMesh.GetIndexCount(s) / 3;

                var dstFilter = dst.gameObject.AddComponent<MeshFilter>();
                dstFilter.sharedMesh = targetMesh;

                var dstRenderer = dst.gameObject.AddComponent<MeshRenderer>();
                var srcMats = srcRenderer.sharedMaterials;
                var newMats = new Material[srcMats.Length];
                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material srcM = srcMats[i];
                    string mName = srcM != null ? srcM.name : "trim";
                    matNames.Add(mName);
                    newMats[i] = BuildOrLoadCalibratedUrpMaterial(vehicleId, mName, srcM, urpLit);
                }
                dstRenderer.sharedMaterials = newMats;
                dstRenderer.shadowCastingMode = mNameContainsGlass(srcRenderer.sharedMaterials)
                    ? ShadowCastingMode.Off
                    : ShadowCastingMode.On;
            }

            foreach (Transform srcChild in src)
            {
                var dstChild = new GameObject(CanonicalNodeName(srcChild.name));
                dstChild.transform.SetParent(dst, false);
                dstChild.transform.localPosition = srcChild.localPosition;
                dstChild.transform.localRotation = srcChild.localRotation;
                dstChild.transform.localScale = srcChild.localScale;
                map[srcChild] = dstChild.transform;
                CopyHierarchy(srcChild, dstChild.transform, map, ref meshIndex, meshFolder, vehicleId, urpLit, matNames, ref totalTris);
            }
        }

        private static bool mNameContainsGlass(Material[] mats)
        {
            if (mats == null || mats.Length != 1 || mats[0] == null) return false;
            return mats[0].name.IndexOf("glass", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string CanonicalNodeName(string raw)
        {
            return raw.ToLowerInvariant() switch
            {
                "wheel_fl" => "Wheel_FL",
                "wheel_fr" => "Wheel_FR",
                "wheel_rl" => "Wheel_RL",
                "wheel_rr" => "Wheel_RR",
                "wheel_f" => "Wheel_F",
                "wheel_r" => "Wheel_R",
                _ => raw
            };
        }

        private static Material BuildOrLoadCalibratedUrpMaterial(string vehicleId, string rawName, Material srcMat, Shader urpLit)
        {
            string lower = rawName.ToLowerInvariant();
            bool isPaint = lower.Contains("paint_body") || lower == "body";
            string key = isPaint ? $"Paint_{vehicleId}" : $"Shared_{Sanitize(lower)}";
            string matPath = $"{MatsDir}/{key}.mat";

            Color srcColor = Color.gray;
            if (srcMat != null)
            {
                if (srcMat.HasProperty("baseColorFactor")) srcColor = srcMat.GetColor("baseColorFactor");
                else if (srcMat.HasProperty("_BaseColor")) srcColor = srcMat.GetColor("_BaseColor");
                else if (srcMat.HasProperty("_Color")) srcColor = srcMat.GetColor("_Color");
            }

            var existing = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Material m = existing != null ? existing : new Material(urpLit) { name = key };
            if (m.shader != urpLit) m.shader = urpLit;
            m.enableInstancing = true;

            if (isPaint)
            {
                // Studio Automotive Clearcoat PBR Paint: rich sunlit metallic finish (visible even on shaded faces)
                m.SetFloat("_Surface", 0f);
                m.SetFloat("_WorkflowMode", 1f);
                Color paintCol = vehicleId switch
                {
                    "suv" => new Color(0.68f, 0.10f, 0.09f, 1f),
                    "auto" => new Color(0.03f, 0.14f, 0.05f, 1f),
                    "hatchback" => new Color(0.86f, 0.87f, 0.90f, 1f),
                    "sedan" => new Color(0.76f, 0.78f, 0.82f, 1f),
                    "truck" => new Color(0.78f, 0.30f, 0.07f, 1f),
                    "bus" => new Color(0.82f, 0.14f, 0.14f, 1f),
                    "scooter" => new Color(0.24f, 0.54f, 0.76f, 1f),
                    "motorcycle" => new Color(0.14f, 0.14f, 0.16f, 1f),
                    _ => srcColor
                };
                m.SetColor("_BaseColor", paintCol);
                m.SetFloat("_Metallic", 0.34f);
                m.SetFloat("_Smoothness", 0.86f);
                m.SetFloat("_ClearCoatMask", 1.0f);
                m.SetFloat("_ClearCoatSmoothness", 0.90f);
                m.EnableKeyword("_CLEARCOAT");
                m.SetFloat("_SpecularHighlights", 1f);
                m.SetFloat("_EnvironmentReflections", 1f);
            }
            else if (lower.Contains("glass") || lower.Contains("windshield"))
            {
                // Reflective smoked automotive glass (subtle interior depth, zero pitch-black cutout)
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.DisableKeyword("_ALPHATEST_ON");
                m.SetOverrideTag("RenderType", "Transparent");
                m.renderQueue = 3000;
                m.SetColor("_BaseColor", new Color(0.14f, 0.18f, 0.23f, 0.72f));
                m.SetFloat("_Metallic", 0.08f);
                m.SetFloat("_Smoothness", 0.94f);
            }
            else if (lower.Contains("tire"))
            {
                // Matte dark charcoal rubber tires (separates cleanly from rim and shadow)
                m.SetColor("_BaseColor", new Color(0.032f, 0.034f, 0.038f, 1f));
                m.SetFloat("_Metallic", 0.0f);
                m.SetFloat("_Smoothness", 0.16f);
            }
            else if (!lower.Contains("gold") && (lower.Contains("trim") || lower.Contains("interior")))
            {
                // Must precede "rim" check because "trim".Contains("rim")! True matte charcoal (#222428 sRGB)
                m.SetColor("_BaseColor", new Color(0.020f, 0.022f, 0.026f, 1f));
                m.SetFloat("_Metallic", 0.04f);
                m.SetFloat("_Smoothness", 0.15f);
            }
            else if (lower == "rim" || lower.Contains("alloy") || lower.Contains("chrome"))
            {
                // Bright satin silver alloy rims & chrome accents (crisp specular even in rear shadow)
                Color c = lower.Contains("chrome") ? new Color(0.92f, 0.93f, 0.96f, 1f) : new Color(0.84f, 0.86f, 0.90f, 1f);
                m.SetColor("_BaseColor", c);
                m.SetFloat("_Metallic", 0.48f);
                m.SetFloat("_Smoothness", 0.82f);
            }
            else if (lower.Contains("hub"))
            {
                m.SetColor("_BaseColor", new Color(0.24f, 0.26f, 0.30f, 1f));
                m.SetFloat("_Metallic", 0.75f);
                m.SetFloat("_Smoothness", 0.70f);
            }
            else if (lower.Contains("headlight"))
            {
                m.SetColor("_BaseColor", new Color(1.0f, 0.97f, 0.88f, 1f));
                m.SetFloat("_Metallic", 0.20f);
                m.SetFloat("_Smoothness", 0.90f);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(1.0f, 0.95f, 0.80f) * 2.4f);
            }
            else if (lower.Contains("taillight"))
            {
                m.SetColor("_BaseColor", new Color(0.84f, 0.08f, 0.08f, 1f));
                m.SetFloat("_Metallic", 0.20f);
                m.SetFloat("_Smoothness", 0.88f);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(0.95f, 0.07f, 0.07f) * 1.8f);
            }
            else if (lower.Contains("indicator") || lower.Contains("clearance") || lower.Contains("dest_board"))
            {
                m.SetColor("_BaseColor", srcColor);
                m.SetFloat("_Metallic", 0.12f);
                m.SetFloat("_Smoothness", 0.78f);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", srcColor * 1.3f);
            }
            else if (lower.Contains("siren_red") || lower.Contains("siren_blue"))
            {
                m.SetColor("_BaseColor", srcColor);
                m.SetFloat("_Metallic", 0.15f);
                m.SetFloat("_Smoothness", 0.90f);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", srcColor * 2.6f);
            }
            else if (!lower.Contains("gold") && (lower.Contains("trim") || lower.Contains("interior")))
            {
                // True deep matte charcoal black (#202226 in sRGB) for Linear Color Space
                m.SetColor("_BaseColor", new Color(0.018f, 0.020f, 0.024f, 1f));
                m.SetFloat("_Metallic", 0.04f);
                m.SetFloat("_Smoothness", 0.14f);
            }
            else if (lower.Contains("canopy") || lower.Contains("seat"))
            {
                m.SetColor("_BaseColor", srcColor);
                m.SetFloat("_Metallic", 0.0f);
                m.SetFloat("_Smoothness", 0.18f);
            }
            else if (lower.Contains("skin") || lower.Contains("shirt") || lower.Contains("pants") || lower.Contains("hair") || lower.Contains("hat") || lower.Contains("shoe") || lower.Contains("sash") || lower.Contains("#"))
            {
                m.SetColor("_BaseColor", srcColor);
                m.SetFloat("_Metallic", 0.0f);
                m.SetFloat("_Smoothness", 0.20f);
            }
            else
            {
                // Accent paints (cargo_red, crown_blue, paint_cream, stripe_red, stripe_blue, trim_gold, plate)
                m.SetColor("_BaseColor", srcColor);
                m.SetFloat("_Metallic", lower.Contains("gold") ? 0.55f : 0.28f);
                m.SetFloat("_Smoothness", lower.Contains("plate") ? 0.35f : 0.65f);
            }

            if (existing == null) AssetDatabase.CreateAsset(m, matPath);
            else EditorUtility.SetDirty(m);
            return m;
        }

        private static void NormalizeWheelPivots(Transform root)
        {
            string[] wheelNames = { "Wheel_FL", "Wheel_FR", "Wheel_RL", "Wheel_RR", "Wheel_F", "Wheel_R" };
            foreach (string wn in wheelNames)
            {
                Transform wt = FindDeepCI(root, wn);
                if (wt == null) continue;
                var mf = wt.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null && mf.sharedMesh.isReadable)
                {
                    Bounds b = mf.sharedMesh.bounds;
                    Vector3 centerOffset = b.center;
                    if (centerOffset.sqrMagnitude > 1e-6f)
                    {
                        var verts = mf.sharedMesh.vertices;
                        for (int i = 0; i < verts.Length; i++) verts[i] -= centerOffset;
                        mf.sharedMesh.vertices = verts;
                        mf.sharedMesh.RecalculateBounds();
                        wt.localPosition += wt.localRotation * Vector3.Scale(centerOffset, wt.localScale);
                    }
                }
            }
        }

        private static Material CreateOrLoadContactShadowMaterial(Shader urpUnlit)
        {
            string texPath = $"{TexDir}/VehicleContactShadow.png";
            {
                const int size = 256;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float nx = (x / (float)(size - 1)) * 2f - 1f;
                        float ny = (y / (float)(size - 1)) * 2f - 1f;
                        float ellipse = Mathf.Clamp01(Mathf.Sqrt((nx / 0.88f) * (nx / 0.88f) + (ny / 0.94f) * (ny / 0.94f)));
                        float alpha = Mathf.Pow(1f - ellipse, 2.2f) * 0.72f;
                        tex.SetPixel(x, y, new Color(0.01f, 0.01f, 0.02f, alpha));
                    }
                }
                tex.Apply();
                File.WriteAllBytes(texPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceSynchronousImport);
            }
            var loadedTex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);

            string matPath = $"{MatsDir}/VehicleContactShadow.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(urpUnlit) { name = "VehicleContactShadow" };
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.shader = urpUnlit;
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = 2950;
            mat.SetTexture("_BaseMap", loadedTex);
            mat.SetColor("_BaseColor", Color.white);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Mesh CreateQuadMeshAsset()
        {
            string path = $"{MeshesDir}/ContactShadowQuad.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            var mesh = new Mesh { name = "ContactShadowQuad" };
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, -0.5f, 0f),
                new Vector3(0.5f, -0.5f, 0f),
                new Vector3(0.5f, 0.5f, 0f),
                new Vector3(-0.5f, 0.5f, 0f),
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0f, 1f),
            };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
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

        private static void WireActiveScene(VehicleAssetRegistry registry, Shader urpLit)
        {
            if (EditorBuildSettings.scenes.Length == 0)
            {
                Debug.LogError("[BakeVehicleGLBs] EditorBuildSettings.scenes is empty!");
                return;
            }
            string activeScenePath = EditorBuildSettings.scenes[0].path;
            var scene = EditorSceneManager.OpenScene(activeScenePath, OpenSceneMode.Single);
            var boot = UnityEngine.Object.FindAnyObjectByType<BharatDriveBootstrap>();
            if (boot != null)
            {
                boot.vehicleRegistry = registry;
                if (boot.baseLitMaterial == null || boot.baseLitMaterial.shader != urpLit)
                {
                    var baseMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Settings/BharatDriveBaseLit.mat");
                    if (baseMat == null)
                    {
                        baseMat = new Material(urpLit) { enableInstancing = true };
                        AssetDatabase.CreateAsset(baseMat, "Assets/Settings/BharatDriveBaseLit.mat");
                    }
                    else
                    {
                        baseMat.shader = urpLit;
                        EditorUtility.SetDirty(baseMat);
                    }
                    boot.baseLitMaterial = baseMat;
                }
                EditorUtility.SetDirty(boot);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[BakeVehicleGLBs] Wired VehicleAssetRegistry & URP Lit shader in active build scene: {activeScenePath}");
            }
            else
            {
                Debug.LogError($"[BakeVehicleGLBs] BharatDriveBootstrap not found in {activeScenePath}");
            }
        }

        private static Bounds ComputeCombinedBounds(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            Bounds b = new(Vector3.zero, Vector3.zero);
            bool any = false;
            foreach (var r in renderers)
            {
                if (r.gameObject.name == "ContactShadow") continue;
                if (!any) { b = r.bounds; any = true; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        private static Transform FindDeepCI(Transform parent, string name)
        {
            foreach (Transform c in parent)
            {
                if (string.Equals(c.name, name, StringComparison.OrdinalIgnoreCase)) return c;
                var sub = FindDeepCI(c, name);
                if (sub != null) return sub;
            }
            return null;
        }

        private static string Sanitize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "mat";
            foreach (char ch in Path.GetInvalidFileNameChars()) s = s.Replace(ch, '_');
            return s.Replace(" ", "_").Replace("#", "hex_");
        }
    }
}
#endif
