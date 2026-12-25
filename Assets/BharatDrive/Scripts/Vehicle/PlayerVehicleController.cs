using BharatDrive.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BharatDrive.Vehicle
{
    /// <summary>
    /// Modular WheelCollider + Rigidbody controller supporting all 16 vehicle specs:
    /// cars, SUVs, sports cars, two-wheelers (lean stabilization), three-wheelers,
    /// buses, trucks, tractors, and emergency vehicles (siren + lightbar).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerVehicleController : MonoBehaviour
    {
        [Header("Vehicle Config")]
        public string vehicleId = "hatchback";
        public VehicleSpec Spec { get; private set; }

        [Header("Wheel Colliders & Visuals (FL, FR, RL, RR)")]
        public WheelCollider[] wheelColliders = new WheelCollider[4];
        public Transform[] wheelMeshes = new Transform[4];

        [Header("Lighting")]
        public Light[] headLights;
        public Renderer[] brakeLightRenderers;
        public Light emergencyRedLight;
        public Light emergencyBlueLight;

        [Header("Runtime State")]
        public float SpeedKmh { get; private set; }
        public int CurrentGear { get; private set; } = 1; // -1 = R, 0 = N, 1..6
        public float RpmRatio { get; private set; }
        public float FuelPercent { get; private set; } = 100f;
        public float DamagePercent { get; private set; }
        public bool HeadlightsOn { get; private set; }
        public bool SirenActive { get; private set; }
        public bool IsBraking { get; private set; }
        public bool ManualTransmission { get; set; }
        public float SteerAngleDeg { get; private set; }

        // Multi-touch virtual driving inputs (for mobile browsers & touchscreens)
        public float TouchThrottle { get; set; }
        public float TouchSteer { get; set; }
        public bool TouchHandbrake { get; set; }

        public void ToggleHeadlights() => HeadlightsOn = !HeadlightsOn;
        public void ToggleSiren() { if (Spec != null && Spec.isEmergency) SirenActive = !SirenActive; }

        public Rigidbody Rb { get; private set; }
        private Transform _bodyMeshRoot;
        private float _fuelLiters;
        private float _currentSteer;
        private float _sirenPhase;

        private void Awake()
        {
            Rb = GetComponent<Rigidbody>();
            ApplySpec(vehicleId);
        }

        public void ApplySpec(string id)
        {
            if (Rb == null) Rb = GetComponent<Rigidbody>();
            vehicleId = id;
            Spec = VehicleCatalog.GetVehicle(id);
            Rb.mass = Spec.massKg;
            Rb.linearDamping = 0.04f;
            Rb.angularDamping = 0.6f;
            Rb.centerOfMass = new Vector3(0f, Spec.isTwoWheeler ? 0.35f : 0.42f, 0f);
            _fuelLiters = Spec.fuelCapacityLiters;
            FuelPercent = 100f;
            DamagePercent = 0f;
            CurrentGear = 1;
            _bodyMeshRoot = transform.Find("VisualModel") ?? transform.Find("BodyVisual");

            var custom = GameManager.Instance != null ? GameManager.Instance.GetCustomization(id) : null;
            float brakeMult = 1f + (custom?.brakeLevel ?? 0) * 0.16f;
            float suspMult = 1f + (custom?.suspensionLevel ?? 0) * 0.12f;

            for (int i = 0; i < wheelColliders.Length; i++)
            {
                if (wheelColliders[i] == null) continue;
                var wc = wheelColliders[i];
                if (wc.radius <= 0.05f) wc.radius = Spec.wheelRadius;
                var spring = wc.suspensionSpring;
                spring.spring = Spec.massKg * 28f * suspMult;
                spring.damper = Spec.massKg * 3.8f * suspMult;
                wc.suspensionSpring = spring;
                wc.wheelDampingRate = 0.3f * brakeMult;
            }
        }

        public void RepairAndRefuel()
        {
            DamagePercent = 0f;
            _fuelLiters = Spec.fuelCapacityLiters;
            FuelPercent = 100f;
        }

        public void ResetToSafeRoad()
        {
            Vector3 p = transform.position;
            p.y += 1.2f;
            transform.position = p;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            Rb.linearVelocity = Vector3.zero;
            Rb.angularVelocity = Vector3.zero;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.FlowState != GameFlowState.Playing)
                return;

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.lKey.wasPressedThisFrame) HeadlightsOn = !HeadlightsOn;
                if (kb.eKey.wasPressedThisFrame && Spec.isEmergency) SirenActive = !SirenActive;
                if (kb.rKey.wasPressedThisFrame) ResetToSafeRoad();
                if (kb.tKey.wasPressedThisFrame) ManualTransmission = !ManualTransmission;

                if (ManualTransmission)
                {
                    if (kb.upArrowKey.wasPressedThisFrame && CurrentGear < 6) CurrentGear++;
                    if (kb.downArrowKey.wasPressedThisFrame && CurrentGear > -1) CurrentGear--;
                }
            }

            UpdateLights();
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance != null && GameManager.Instance.FlowState != GameFlowState.Playing)
                return;

            var kb = Keyboard.current;
            float throttle = TouchThrottle;
            float steerInput = TouchSteer;
            bool handbrake = TouchHandbrake;

            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) throttle += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) throttle -= 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) steerInput -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) steerInput += 1f;
                handbrake = handbrake || kb.spaceKey.isPressed;
            }
            throttle = Mathf.Clamp(throttle, -1f, 1f);
            steerInput = Mathf.Clamp(steerInput, -1f, 1f);

            float forwardSpeedMs = Vector3.Dot(Rb.linearVelocity, transform.forward);
            SpeedKmh = Mathf.Abs(forwardSpeedMs) * 3.6f;

            // Speed-sensitive steering avoids twitchy highway flips
            float steerFactor = Mathf.Lerp(1f, 0.36f, Mathf.Clamp01(SpeedKmh / 140f));
            float targetSteer = steerInput * Spec.maxSteerAngle * steerFactor;
            _currentSteer = Mathf.MoveTowards(_currentSteer, targetSteer, 160f * Time.fixedDeltaTime);
            SteerAngleDeg = _currentSteer;

            bool fuelEnabled = GameManager.Instance == null || GameManager.Instance.SaveData.fuelEnabled;
            bool hasFuel = !fuelEnabled || _fuelLiters > 0.01f;

            var custom = GameManager.Instance != null ? GameManager.Instance.GetCustomization(vehicleId) : null;
            float engineMult = 1f + (custom?.engineLevel ?? 0) * 0.14f;
            float brakeMult = 1f + (custom?.brakeLevel ?? 0) * 0.16f;

            // Auto or Manual transmission calculation
            if (!ManualTransmission)
            {
                if (throttle < -0.1f && forwardSpeedMs < 1.2f) CurrentGear = -1;
                else if (SpeedKmh < 1.2f && Mathf.Abs(throttle) < 0.1f) CurrentGear = 0;
                else CurrentGear = Mathf.Clamp(Mathf.FloorToInt(SpeedKmh / (Spec.maxSpeedKmh / 5f)) + 1, 1, 5);
            }

            float maxGearSpeed = CurrentGear == -1 ? Spec.reverseSpeedKmh : Spec.maxSpeedKmh * engineMult;
            float torque = 0f;
            float brake = 0f;

            if (hasFuel && throttle > 0.05f)
            {
                if (forwardSpeedMs < -1f) brake = Spec.brakeTorque * brakeMult;
                else if (SpeedKmh < maxGearSpeed)
                {
                    // Realistic Indian car torque curve: smooth launch & progressive taper (~9-11s 0-100 KM/H)
                    float speedNorm = Mathf.Clamp01(SpeedKmh / Mathf.Max(40f, maxGearSpeed));
                    float torqueScale = Mathf.Lerp(1.0f, 0.45f, speedNorm * speedNorm);
                    torque = Spec.motorTorque * engineMult * throttle * torqueScale;
                }
            }
            else if (throttle < -0.05f)
            {
                if (forwardSpeedMs > 1.5f) brake = Spec.brakeTorque * brakeMult * -throttle;
                else if (hasFuel && SpeedKmh < Spec.reverseSpeedKmh) torque = Spec.motorTorque * 0.65f * throttle;
            }
            else
            {
                brake = Spec.brakeTorque * 0.04f; // light engine braking
            }

            if (handbrake) brake = Spec.brakeTorque * 1.4f * brakeMult;
            IsBraking = brake > Spec.brakeTorque * 0.25f || handbrake;

            // Fuel consumption
            if (fuelEnabled && hasFuel && Mathf.Abs(throttle) > 0.1f)
            {
                float dist = Mathf.Abs(forwardSpeedMs) * Time.fixedDeltaTime;
                _fuelLiters = Mathf.Max(0f, _fuelLiters - dist * Spec.fuelBurnPerMeter);
                FuelPercent = (_fuelLiters / Mathf.Max(1f, Spec.fuelCapacityLiters)) * 100f;
            }

            // Drive all wheels with safe front/rear bias & centered pivot support for 2W/3W rigs
            for (int i = 0; i < wheelColliders.Length; i++)
            {
                var wc = wheelColliders[i];
                if (wc == null) continue;
                bool isFront = i < 2;
                wc.steerAngle = isFront ? _currentSteer : 0f;
                wc.motorTorque = isFront ? torque * 0.45f : torque * 0.55f;
                wc.brakeTorque = handbrake && !isFront ? brake * 1.4f : brake;
            }

            ApplyWheelPosePair(0, 1);
            ApplyWheelPosePair(2, 3);

            // Anti-roll, aerodynamic drag & gentle downforce keep vehicles grounded & realistic
            ApplyAntiRoll(0, 1);
            ApplyAntiRoll(2, 3);
            float spdMs = Rb.linearVelocity.magnitude;
            Rb.AddForce(-Rb.linearVelocity * (spdMs * 0.44f));
            Rb.AddForce(-transform.up * (Spec.massKg * Mathf.Clamp01(SpeedKmh / 100f) * 2.5f));

            // Two-wheeler visual lean into turns
            if (Spec.isTwoWheeler && _bodyMeshRoot != null)
            {
                float targetLean = -steerInput * Mathf.Clamp01(SpeedKmh / 45f) * 18f;
                Quaternion cur = _bodyMeshRoot.localRotation;
                _bodyMeshRoot.localRotation = Quaternion.Slerp(cur, Quaternion.Euler(0, 0, targetLean), 6f * Time.fixedDeltaTime);
            }

            // Compute normalized RPM ratio for engine sound and HUD tachometer
            float seg = Mathf.Max(15f, Spec.maxSpeedKmh / 5f);
            RpmRatio = SpeedKmh < 1f ? 0.14f + Mathf.Abs(throttle) * 0.25f : Mathf.Clamp01((SpeedKmh % seg) / seg * 0.72f + 0.28f);
        }

        private void ApplyWheelPosePair(int leftIdx, int rightIdx)
        {
            if (leftIdx >= wheelColliders.Length || rightIdx >= wheelColliders.Length) return;
            var wcL = wheelColliders[leftIdx];
            var wcR = wheelColliders[rightIdx];
            Transform mL = leftIdx < wheelMeshes.Length ? wheelMeshes[leftIdx] : null;
            Transform mR = rightIdx < wheelMeshes.Length ? wheelMeshes[rightIdx] : null;

            if (mL != null && mL == mR && wcL != null && wcR != null)
            {
                wcL.GetWorldPose(out Vector3 pL, out Quaternion rL);
                wcR.GetWorldPose(out Vector3 pR, out Quaternion _);
                mL.position = (pL + pR) * 0.5f;
                mL.rotation = rL;
                return;
            }
            if (mL != null && wcL != null)
            {
                wcL.GetWorldPose(out Vector3 pos, out Quaternion rot);
                mL.position = pos;
                mL.rotation = rot;
            }
            if (mR != null && wcR != null)
            {
                wcR.GetWorldPose(out Vector3 pos, out Quaternion rot);
                mR.position = pos;
                mR.rotation = rot;
            }
        }

        private void ApplyAntiRoll(int leftIdx, int rightIdx)
        {
            if (leftIdx >= wheelColliders.Length || rightIdx >= wheelColliders.Length) return;
            var left = wheelColliders[leftIdx];
            var right = wheelColliders[rightIdx];
            if (left == null || right == null) return;

            float travelL = 1f;
            float travelR = 1f;
            bool groundedL = left.GetGroundHit(out WheelHit hitL);
            if (groundedL) travelL = (-left.transform.InverseTransformPoint(hitL.point).y - left.radius) / left.suspensionDistance;
            bool groundedR = right.GetGroundHit(out WheelHit hitR);
            if (groundedR) travelR = (-right.transform.InverseTransformPoint(hitR.point).y - right.radius) / right.suspensionDistance;

            float antiRollForce = (travelL - travelR) * Spec.massKg * 4.5f;
            if (groundedL) Rb.AddForceAtPosition(left.transform.up * -antiRollForce, left.transform.position);
            if (groundedR) Rb.AddForceAtPosition(right.transform.up * antiRollForce, right.transform.position);
        }

        private void UpdateLights()
        {
            if (headLights != null)
            {
                foreach (var hl in headLights)
                {
                    if (hl != null) hl.enabled = HeadlightsOn;
                }
            }
            if (brakeLightRenderers != null)
            {
                Color c = IsBraking ? new Color(1.0f, 0.08f, 0.06f) * 4.5f : new Color(0.90f, 0.06f, 0.06f) * 1.4f;
                foreach (var r in brakeLightRenderers)
                {
                    if (r == null) continue;
                    foreach (var m in r.materials)
                    {
                        if (m != null && m.name.ToLowerInvariant().Contains("taillight"))
                        {
                            m.EnableKeyword("_EMISSION");
                            m.SetColor("_EmissionColor", c);
                        }
                    }
                }
            }
            if (Spec.isEmergency && (emergencyRedLight != null || emergencyBlueLight != null))
            {
                _sirenPhase += Time.deltaTime * 10f;
                bool redOn = SirenActive && Mathf.Sin(_sirenPhase) > 0f;
                if (emergencyRedLight != null) emergencyRedLight.enabled = redOn;
                if (emergencyBlueLight != null) emergencyBlueLight.enabled = SirenActive && !redOn;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            float impulse = collision.relativeVelocity.magnitude;
            if (impulse < 4.5f) return;
            DamagePercent = Mathf.Clamp(DamagePercent + (impulse - 4f) * 1.4f, 0f, 100f);
            Audio.GameAudioManager.Instance?.PlayImpact(Mathf.Clamp01(impulse / 22f));
        }

        public string GearLabel => CurrentGear switch
        {
            -1 => "R",
            0 => "N",
            _ => CurrentGear.ToString()
        };
    }
}
