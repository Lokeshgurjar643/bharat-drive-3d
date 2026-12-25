using System;
using System.Collections.Generic;
using BharatDrive.Core;
using UnityEngine;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Modular vehicle factory enforcing strict separation between Physics Root
    /// (Rigidbody, BoxCollider, WheelColliders, PlayerVehicleController) and baked 3D
    /// GLB VisualModel prefabs in Assets/Prefabs/Vehicles/. Zero primitive cube fallbacks.
    /// </summary>
    public static class VehicleFactory
    {
        public static VehicleAssetRegistry Registry { get; set; }

        public static PlayerVehicleController CreatePlayerVehicle(string vehicleId, Vector3 spawnPos, float yawDeg = 180f)
        {
            string resolvedId = VehicleAssetRegistry.ResolveAssetId(vehicleId);
            if (Registry == null)
            {
                Debug.LogError($"[VehicleFactory] VehicleAssetRegistry is NULL while spawning '{vehicleId}'. Expected Assets/Prefabs/Vehicles/{resolvedId}.prefab.");
                return null;
            }

            GameObject glbPrefab = Registry.GetPrefab(vehicleId);
            if (glbPrefab == null)
            {
                Debug.LogError($"[VehicleFactory] Failed to load baked vehicle prefab for '{vehicleId}' at 'Assets/Prefabs/Vehicles/{resolvedId}.prefab'. Box-car fallbacks are strictly disabled.");
                return null;
            }

            var spec = VehicleCatalog.GetVehicle(vehicleId);
            var root = new GameObject($"PlayerVehicle_{spec.id}");
            root.transform.position = spawnPos;
            root.transform.rotation = Quaternion.Euler(0, yawDeg, 0);

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = spec.massKg;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            var visual = UnityEngine.Object.Instantiate(glbPrefab, root.transform, false);
            visual.name = "VisualModel";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            // Measure actual baked mesh bounds for crisp collider sizing
            Bounds modelBounds = MeasureLocalBounds(visual);
            float colW = modelBounds.size.x > 0.3f ? modelBounds.size.x : spec.width;
            float colH = modelBounds.size.y > 0.3f ? modelBounds.size.y : spec.height;
            float colL = modelBounds.size.z > 0.3f ? modelBounds.size.z : spec.length;

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(colW * 0.88f, colH * 0.62f, colL * 0.90f);
            col.center = new Vector3(modelBounds.center.x, colH * 0.56f, modelBounds.center.z);

            // Disable any embedded colliders inside visual prefab so WheelColliders drive cleanly
            foreach (var c in visual.GetComponentsInChildren<Collider>(true)) c.enabled = false;

            var ctrl = root.AddComponent<PlayerVehicleController>();

            // Bind taillight renderers & headlights directly to baked VisualModel
            var tailRenderers = new List<Renderer>();
            foreach (var r in visual.GetComponentsInChildren<Renderer>(true))
            {
                foreach (var sm in r.sharedMaterials)
                {
                    if (sm != null && sm.name.ToLowerInvariant().Contains("taillight"))
                    {
                        tailRenderers.Add(r);
                        break;
                    }
                }
            }
            ctrl.brakeLightRenderers = tailRenderers.ToArray();

            float hlZ = modelBounds.max.z - 0.1f;
            float hlY = colH * 0.42f;
            float hlX = colW * 0.32f;
            ctrl.headLights = new[]
            {
                CreateHeadlight(visual.transform, new Vector3(-hlX, hlY, hlZ)),
                CreateHeadlight(visual.transform, new Vector3(hlX, hlY, hlZ))
            };

            if (spec.isEmergency)
            {
                ctrl.emergencyRedLight = CreateLightbar(visual.transform, new Vector3(-0.32f, colH + 0.14f, 0.1f), Color.red);
                ctrl.emergencyBlueLight = CreateLightbar(visual.transform, new Vector3(0.32f, colH + 0.14f, 0.1f), Color.blue);
            }

            // Apply custom garage paint color to calibrated URP paint material
            var custom = GameManager.Instance != null ? GameManager.Instance.GetCustomization(vehicleId) : null;
            if (custom != null && ColorUtility.TryParseHtmlString(custom.hexColor, out Color paintCol))
                ApplyVehicleColor(visual.transform, paintCol);

            // Bind Wheel_FL/FR/RL/RR (or Wheel_F/R) transforms & match WheelCollider offsets/radii to actual hubs
            Transform[] boundWheels = BindBakedWheels(visual.transform);

            float defaultTrack = spec.isTwoWheeler ? 0.08f : colW * 0.42f;
            float defaultZ = colL * 0.32f;
            Vector3[] fallbackOffsets =
            {
                new(-defaultTrack, spec.wheelRadius, defaultZ),
                new(defaultTrack, spec.wheelRadius, defaultZ),
                new(-defaultTrack, spec.wheelRadius, -defaultZ),
                new(defaultTrack, spec.wheelRadius, -defaultZ)
            };

            bool singleFront = boundWheels[0] != null && boundWheels[0] == boundWheels[1];
            bool singleRear = boundWheels[2] != null && boundWheels[2] == boundWheels[3];

            for (int i = 0; i < 4; i++)
            {
                Transform wt = boundWheels[i];
                Vector3 hubLocal = fallbackOffsets[i];
                float wRadius = spec.wheelRadius;

                if (wt != null)
                {
                    hubLocal = root.transform.InverseTransformPoint(wt.position);
                    var wr = wt.GetComponent<Renderer>();
                    if (wr != null && wr.bounds.extents.y > 0.10f)
                        wRadius = wr.bounds.extents.y;

                    if (singleFront && (i == 0 || i == 1))
                        hubLocal.x = i == 0 ? -0.10f : 0.10f;
                    if (singleRear && (i == 2 || i == 3))
                        hubLocal.x = i == 2 ? -0.10f : 0.10f;
                }

                var wcGo = new GameObject($"WC_{i}");
                wcGo.transform.SetParent(root.transform, false);
                wcGo.transform.localPosition = hubLocal;

                var wc = wcGo.AddComponent<WheelCollider>();
                wc.radius = wRadius;
                wc.suspensionDistance = Mathf.Clamp(wRadius * 0.55f, 0.14f, 0.24f);
                var fFric = wc.forwardFriction; fFric.stiffness = 2.1f; wc.forwardFriction = fFric;
                var sFric = wc.sidewaysFriction; sFric.stiffness = 2.0f; wc.sidewaysFriction = sFric;

                ctrl.wheelColliders[i] = wc;
                ctrl.wheelMeshes[i] = wt;
            }

            ctrl.ApplySpec(vehicleId);
            return ctrl;
        }

        public static void ApplyVehicleColor(Transform root, Color color)
        {
            if (root == null) return;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                foreach (var m in r.materials)
                {
                    if (m == null) continue;
                    string mn = m.name.ToLowerInvariant();
                    if ((mn.StartsWith("paint_") || mn.Contains("paint_body")) && !mn.Contains("cream"))
                    {
                        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
                    }
                }
            }
        }

        private static Transform[] BindBakedWheels(Transform visual)
        {
            Transform fl = FindDeepCI(visual, "Wheel_FL") ?? FindDeepCI(visual, "Wheel_F");
            Transform fr = FindDeepCI(visual, "Wheel_FR") ?? FindDeepCI(visual, "Wheel_F");
            Transform rl = FindDeepCI(visual, "Wheel_RL") ?? FindDeepCI(visual, "Wheel_R");
            Transform rr = FindDeepCI(visual, "Wheel_RR") ?? FindDeepCI(visual, "Wheel_R");
            return new[] { fl, fr, rl, rr };
        }

        private static Bounds MeasureLocalBounds(GameObject root)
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
            if (!any) return new Bounds(Vector3.zero, Vector3.one);
            b.center = root.transform.InverseTransformPoint(b.center);
            return b;
        }

        private static Transform FindDeepCI(Transform parent, string targetName)
        {
            foreach (Transform c in parent)
            {
                if (string.Equals(c.name, targetName, StringComparison.OrdinalIgnoreCase)) return c;
                var sub = FindDeepCI(c, targetName);
                if (sub != null) return sub;
            }
            return null;
        }

        private static Light CreateHeadlight(Transform parent, Vector3 localPos)
        {
            var go = new GameObject("Headlight");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot; l.range = 48f; l.spotAngle = 56f; l.intensity = 34f;
            l.color = new Color(1f, 0.96f, 0.85f); l.enabled = false;
            return l;
        }

        private static Light CreateLightbar(Transform parent, Vector3 localPos, Color color)
        {
            var go = new GameObject("SirenLight");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.range = 18f; l.intensity = 24f; l.color = color; l.enabled = false;
            return l;
        }
    }
}
