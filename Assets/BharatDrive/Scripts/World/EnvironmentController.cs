using BharatDrive.Audio;
using BharatDrive.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace BharatDrive.World
{
    /// <summary>
    /// Controls Rajasthani Daylight / Dawn / Sunset / Night / Cycle lighting,
    /// Procedural Skybox tints, Trilight Sandstone bounce ambient, ExponentialSquared haze,
    /// Clear/Cloudy/Rain/Fog weather, rain particles, auto-streetlights, and live ReflectionProbe updates.
    /// </summary>
    public class EnvironmentController : MonoBehaviour
    {
        public Light sunLight;
        public Material roadMaterial;
        public Material skyboxMaterial;
        public ReflectionProbe reflectionProbe;
        public ParticleSystem rainParticles;
        public Light[] streetLights;
        public TimeOfDayPreset timePreset = TimeOfDayPreset.Day;
        public WeatherPreset weather = WeatherPreset.Clear;
        public bool cloudy;
        public float timeOfDayHours = 11.2f;

        private float _probeTimer = 0.25f;
        private TimeOfDayPreset _lastPreset = (TimeOfDayPreset)(-1);
        private WeatherPreset _lastWeather = (WeatherPreset)(-1);
        private bool _lastCloudy;

        private void Start()
        {
            if (skyboxMaterial == null) skyboxMaterial = RenderSettings.skybox;
            if (reflectionProbe == null) reflectionProbe = FindAnyObjectByType<ReflectionProbe>();
            ApplyLighting();
            ApplyWeather();
            RefreshReflectionProbe();
        }

        public void CreateRainSystem()
        {
            if (rainParticles != null) return;
            var go = new GameObject("RainFX");
            go.transform.SetParent(transform);
            rainParticles = go.AddComponent<ParticleSystem>();
            var main = rainParticles.main;
            main.loop = true;
            main.maxParticles = 450; // WebGL-friendly cap
            main.startLifetime = 0.75f;
            main.startSpeed = 28f;
            main.startSize = 0.08f;
            main.startColor = new Color(0.82f, 0.90f, 1.0f, 0.55f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = rainParticles.emission;
            em.rateOverTime = 360f;
            var shape = rainParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(42f, 0.5f, 42f);
            var vel = rainParticles.velocityOverLifetime;
            vel.enabled = true;
            vel.y = -28f;
            var pr = go.GetComponent<ParticleSystemRenderer>();
            if (pr != null) pr.sharedMaterial = ProceduralTextureLibrary.Solid("rain_drop", new Color(0.82f, 0.90f, 1.0f), 0.35f, 0f, true);
            rainParticles.Stop();
        }

        private void Update()
        {
            if (timePreset == TimeOfDayPreset.Cycle)
                timeOfDayHours = (timeOfDayHours + Time.deltaTime * 0.35f) % 24f;
            else
                timeOfDayHours = timePreset switch
                {
                    TimeOfDayPreset.Dawn => 6.4f,
                    TimeOfDayPreset.Day => 11.2f,
                    TimeOfDayPreset.Sunset => 17.6f,
                    TimeOfDayPreset.Night => 22.0f,
                    _ => 11.2f
                };

            var p = GameManager.Instance?.ActiveVehicle;
            if (rainParticles != null && p != null)
                rainParticles.transform.position = p.transform.position + Vector3.up * 18f;

            ApplyLighting();
            ApplyWeather();

            // Refresh ReflectionProbe smoothly when time/weather switches or every 4s during Cycle
            _probeTimer -= Time.deltaTime;
            bool stateChanged = timePreset != _lastPreset || weather != _lastWeather || cloudy != _lastCloudy;
            if (stateChanged || (timePreset == TimeOfDayPreset.Cycle && _probeTimer <= 0f))
            {
                _lastPreset = timePreset;
                _lastWeather = weather;
                _lastCloudy = cloudy;
                _probeTimer = 4f;
                RefreshReflectionProbe();
            }
        }

        public void RefreshReflectionProbe()
        {
            if (reflectionProbe == null) return;
            var player = GameManager.Instance?.ActiveVehicle;
            if (player != null)
                reflectionProbe.transform.position = player.transform.position + Vector3.up * 6f;
            DynamicGI.UpdateEnvironment();
            reflectionProbe.RenderProbe();
        }

        private void ApplyLighting()
        {
            float sunElev = Mathf.Sin(((timeOfDayHours - 6f) / 24f) * Mathf.PI * 2f);
            bool isNight = sunElev < 0.05f;
            bool isSunset = !isNight && sunElev < 0.34f;
            float dayFactor = Mathf.Clamp01(sunElev * 2.1f);

            if (sunLight != null)
            {
                float elevDeg = isNight ? 18f : (timePreset == TimeOfDayPreset.Day ? 40f : Mathf.Lerp(14f, 48f, Mathf.Clamp01(sunElev)));
                sunLight.transform.rotation = Quaternion.Euler(elevDeg, -52f, 0f);
                float cloudDim = (cloudy || weather == WeatherPreset.Rain) ? 0.68f : 1f;
                sunLight.intensity = (isNight ? 0.24f : Mathf.Lerp(1.05f, 1.52f, dayFactor)) * cloudDim;
                sunLight.color = isNight ? new Color(0.50f, 0.61f, 0.88f)
                    : isSunset ? new Color(1.0f, 0.68f, 0.42f)
                    : new Color(1.0f, 0.957f, 0.878f); // #FFF4E0
            }

            // Trilight ambient with warm sandstone ground bounce (#9BC1E8 / #E2D9CB / #B8947A)
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientIntensity = isNight ? 0.85f : 1.42f;
            if (isNight)
            {
                RenderSettings.ambientSkyColor = new Color(0.11f, 0.16f, 0.28f);
                RenderSettings.ambientEquatorColor = new Color(0.08f, 0.10f, 0.16f);
                RenderSettings.ambientGroundColor = new Color(0.06f, 0.06f, 0.08f);
            }
            else if (isSunset)
            {
                RenderSettings.ambientSkyColor = new Color(0.68f, 0.60f, 0.72f);
                RenderSettings.ambientEquatorColor = new Color(0.86f, 0.68f, 0.56f);
                RenderSettings.ambientGroundColor = new Color(0.58f, 0.40f, 0.30f);
            }
            else
            {
                RenderSettings.ambientSkyColor = new Color(0.608f, 0.757f, 0.910f);
                RenderSettings.ambientEquatorColor = new Color(0.886f, 0.851f, 0.796f);
                RenderSettings.ambientGroundColor = new Color(0.722f, 0.580f, 0.478f);
            }

            if (skyboxMaterial != null && skyboxMaterial.HasProperty("_SkyTint"))
            {
                skyboxMaterial.SetColor("_SkyTint", isNight ? new Color(0.05f, 0.08f, 0.18f)
                    : isSunset ? new Color(0.84f, 0.62f, 0.52f)
                    : new Color(0.70f, 0.82f, 0.94f));
                skyboxMaterial.SetColor("_GroundColor", isNight ? new Color(0.05f, 0.06f, 0.09f) : new Color(0.93f, 0.88f, 0.80f));
                skyboxMaterial.SetFloat("_Exposure", isNight ? 0.35f : isSunset ? 1.15f : (cloudy ? 1.10f : 1.52f));
                skyboxMaterial.SetFloat("_AtmosphereThickness", isSunset ? 1.15f : 0.84f);
            }

            if (streetLights != null)
            {
                foreach (var sl in streetLights)
                    if (sl != null) sl.enabled = isNight;
            }
        }

        private void ApplyWeather()
        {
            float sunElev = Mathf.Sin(((timeOfDayHours - 6f) / 24f) * Mathf.PI * 2f);
            bool isNight = sunElev < 0.05f;
            bool isSunset = !isNight && sunElev < 0.34f;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;

            if (weather == WeatherPreset.Rain)
            {
                RenderSettings.fogDensity = 0.0036f;
                RenderSettings.fogColor = isNight ? new Color(0.09f, 0.12f, 0.18f) : new Color(0.56f, 0.61f, 0.66f);
                if (rainParticles != null && !rainParticles.isPlaying) rainParticles.Play();
                if (roadMaterial != null) roadMaterial.SetFloat("_Smoothness", 0.82f);
                GameAudioManager.Instance?.SetRainActive(true);
            }
            else if (weather == WeatherPreset.Fog)
            {
                RenderSettings.fogDensity = 0.0064f;
                RenderSettings.fogColor = isNight ? new Color(0.14f, 0.17f, 0.22f) : new Color(0.80f, 0.80f, 0.78f);
                if (rainParticles != null && rainParticles.isPlaying) rainParticles.Stop();
                if (roadMaterial != null) roadMaterial.SetFloat("_Smoothness", 0.30f);
                GameAudioManager.Instance?.SetRainActive(false);
            }
            else
            {
                RenderSettings.fogDensity = cloudy ? 0.0014f : 0.00072f;
                RenderSettings.fogColor = isNight ? new Color(0.08f, 0.11f, 0.18f)
                    : isSunset ? new Color(0.84f, 0.71f, 0.60f)
                    : cloudy ? new Color(0.78f, 0.81f, 0.84f)
                    : new Color(0.89f, 0.88f, 0.85f); // Warm pale Jaipur horizon haze
                if (rainParticles != null && rainParticles.isPlaying) rainParticles.Stop();
                if (roadMaterial != null) roadMaterial.SetFloat("_Smoothness", 0.30f);
                GameAudioManager.Instance?.SetRainActive(false);
            }
        }
    }
}
