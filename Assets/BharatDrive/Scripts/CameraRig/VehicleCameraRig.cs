using BharatDrive.Core;
using BharatDrive.Vehicle;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace BharatDrive.CameraRig
{
    /// <summary>
    /// Smooth 5-mode driving camera with speed-responsive FOV and raycast wall avoidance.
    /// </summary>
    public class VehicleCameraRig : MonoBehaviour
    {
        public PlayerVehicleController target;
        public CameraViewMode viewMode = CameraViewMode.ThirdPersonChase;
        public float followSmooth = 8f;
        public float rotSmooth = 6f;

        private Camera _cam;
        private Vector3 _velocity;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam != null)
            {
                var uac = _cam.GetComponent<UniversalAdditionalCameraData>() ?? _cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                uac.renderPostProcessing = true;
                uac.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            }
        }

        public void CycleCamera()
        {
            viewMode = (CameraViewMode)(((int)viewMode + 1) % 5);
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.cKey.wasPressedThisFrame)
            {
                CycleCamera();
            }
        }

        private void LateUpdate()
        {
            if (target == null || target.Spec == null) return;

            Transform t = target.transform;
            Vector3 desiredPos;
            Vector3 lookAt;
            float baseFov = 58f;

            switch (viewMode)
            {
                case CameraViewMode.CloseChase:
                    desiredPos = t.TransformPoint(target.Spec.chaseOffset * 0.72f + Vector3.up * 0.3f);
                    lookAt = t.TransformPoint(new Vector3(0, target.Spec.height * 0.55f, 3.5f));
                    break;
                case CameraViewMode.Hood:
                    desiredPos = t.TransformPoint(new Vector3(0, target.Spec.height * 0.78f, target.Spec.length * 0.25f));
                    lookAt = desiredPos + t.forward * 22f;
                    baseFov = 64f;
                    break;
                case CameraViewMode.CockpitFPV:
                    desiredPos = t.TransformPoint(target.Spec.cockpitOffset);
                    lookAt = desiredPos + t.forward * 24f;
                    baseFov = 66f;
                    break;
                case CameraViewMode.Overhead:
                    desiredPos = t.position + new Vector3(0, 26f + target.Spec.length * 1.4f, -8f);
                    lookAt = t.position + t.forward * 4f;
                    baseFov = 50f;
                    break;
                default: // ThirdPersonChase
                    desiredPos = t.TransformPoint(target.Spec.chaseOffset);
                    lookAt = t.TransformPoint(new Vector3(0, target.Spec.height * 0.6f, 4f));
                    break;
            }

            // Prevent chase camera from clipping inside buildings
            if (viewMode == CameraViewMode.ThirdPersonChase || viewMode == CameraViewMode.CloseChase)
            {
                Vector3 pivot = t.position + Vector3.up * (target.Spec.height * 0.65f);
                Vector3 dir = desiredPos - pivot;
                float dist = dir.magnitude;
                if (dist > 0.2f && Physics.Raycast(pivot, dir.normalized, out RaycastHit hit, dist))
                {
                    if (!hit.collider.transform.IsChildOf(t))
                    {
                        desiredPos = hit.point - dir.normalized * 0.45f;
                    }
                }
                transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref _velocity, 1f / followSmooth);
            }
            else
            {
                transform.position = desiredPos;
            }

            Quaternion desiredRot = Quaternion.LookRotation((lookAt - transform.position).normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotSmooth * Time.deltaTime);

            if (_cam != null)
            {
                float targetFov = baseFov + Mathf.Clamp01(target.SpeedKmh / 140f) * 10f;
                _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFov, 4f * Time.deltaTime);
            }
        }
    }
}
