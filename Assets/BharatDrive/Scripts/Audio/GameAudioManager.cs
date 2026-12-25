using BharatDrive.Core;
using BharatDrive.Vehicle;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BharatDrive.Audio
{
    /// <summary>
    /// Procedural Web-Audio-style synthesizer producing engine idle/acceleration,
    /// Indian dual-tone horn, emergency siren, collision thud, and rain ambience
    /// with zero external audio-file dependencies.
    /// </summary>
    public class GameAudioManager : MonoBehaviour
    {
        public static GameAudioManager Instance { get; private set; }
        public PlayerVehicleController vehicle;

        private AudioSource _engineSrc;
        private AudioSource _sirenSrc;
        private AudioSource _rainSrc;
        private AudioSource _sfxSrc;
        private AudioClip _hornClip;
        private AudioClip _impactClip;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            _engineSrc = CreateLoopSource(CreateEngineClip(), 0.25f);
            _sirenSrc = CreateLoopSource(CreateSirenClip(), 0.28f);
            _sirenSrc.Stop();
            _rainSrc = CreateLoopSource(CreateNoiseClip(2.0f), 0.16f);
            _rainSrc.Stop();

            _sfxSrc = gameObject.AddComponent<AudioSource>();
            _sfxSrc.playOnAwake = false;
            _hornClip = CreateHornClip();
            _impactClip = CreateImpactClip();
        }

        private AudioSource CreateLoopSource(AudioClip clip, float vol)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            src.volume = vol;
            src.Play();
            return src;
        }

        private void Update()
        {
            if (vehicle == null) return;
            var save = GameManager.Instance?.SaveData;
            float engVol = save != null ? save.engineVolume : 0.6f;
            float ambVol = save != null ? save.ambienceVolume : 0.45f;

            _engineSrc.volume = engVol * (0.14f + vehicle.RpmRatio * 0.28f);
            _engineSrc.pitch = vehicle.Spec.baseEnginePitch * (0.72f + vehicle.RpmRatio * 1.15f);

            if (vehicle.SirenActive && !_sirenSrc.isPlaying) _sirenSrc.Play();
            else if (!vehicle.SirenActive && _sirenSrc.isPlaying) _sirenSrc.Stop();
            _sirenSrc.volume = ambVol * 0.4f;

            var kb = Keyboard.current;
            if (kb != null && kb.hKey.wasPressedThisFrame) PlayHorn();
        }

        public void SetRainActive(bool active)
        {
            if (active && !_rainSrc.isPlaying) _rainSrc.Play();
            else if (!active && _rainSrc.isPlaying) _rainSrc.Stop();
        }

        public void PlayHorn()
        {
            float vol = GameManager.Instance != null ? GameManager.Instance.SaveData.ambienceVolume : 0.5f;
            _sfxSrc.PlayOneShot(_hornClip, vol * 0.7f);
        }

        public void PlayImpact(float intensity)
        {
            float vol = GameManager.Instance != null ? GameManager.Instance.SaveData.masterVolume : 0.65f;
            _sfxSrc.PlayOneShot(_impactClip, vol * Mathf.Clamp01(intensity));
        }

        private AudioClip CreateEngineClip()
        {
            int sr = 22050, len = sr;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                data[i] = Mathf.Sin(t * 2f * Mathf.PI * 62f) * 0.5f + Mathf.Sin(t * 2f * Mathf.PI * 124f) * 0.25f + Mathf.Sin(t * 2f * Mathf.PI * 186f) * 0.1f;
            }
            var c = AudioClip.Create("EngineLoop", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private AudioClip CreateHornClip()
        {
            int sr = 22050, len = sr / 3;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Sin(Mathf.PI * i / len);
                data[i] = (Mathf.Sin(t * 2f * Mathf.PI * 410f) + Mathf.Sin(t * 2f * Mathf.PI * 515f)) * 0.3f * env;
            }
            var c = AudioClip.Create("IndianHorn", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private AudioClip CreateSirenClip()
        {
            int sr = 22050, len = sr;
            float[] data = new float[len];
            float phase = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / sr;
                float freq = Mathf.Lerp(620f, 980f, (Mathf.Sin(t * 2f * Mathf.PI * 1.4f) + 1f) * 0.5f);
                phase += freq / sr;
                data[i] = Mathf.Sin(phase * 2f * Mathf.PI) * 0.35f;
            }
            var c = AudioClip.Create("EmergencySiren", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private AudioClip CreateNoiseClip(float seconds)
        {
            int sr = 22050, len = (int)(sr * seconds);
            float[] data = new float[len];
            var rng = new System.Random(108);
            for (int i = 0; i < len; i++) data[i] = ((float)rng.NextDouble() * 2f - 1f) * 0.2f;
            var c = AudioClip.Create("RainAmbience", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private AudioClip CreateImpactClip()
        {
            int sr = 22050, len = sr / 4;
            float[] data = new float[len];
            var rng = new System.Random(7);
            for (int i = 0; i < len; i++)
            {
                float env = Mathf.Exp(-14f * i / len);
                data[i] = (((float)rng.NextDouble() * 2f - 1f) * 0.6f + Mathf.Sin(i * 0.05f) * 0.4f) * env;
            }
            var c = AudioClip.Create("ImpactThud", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }
    }
}
