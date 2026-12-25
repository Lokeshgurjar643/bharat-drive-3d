using BharatDrive.AI;
using BharatDrive.Audio;
using BharatDrive.CameraRig;
using BharatDrive.Gameplay;
using BharatDrive.UI;
using BharatDrive.Vehicle;
using BharatDrive.World;
using UnityEngine;

namespace BharatDrive.Core
{
    /// <summary>
    /// Root scene bootstrapper wiring the 4 km × 4 km 8-district Jaipur world,
    /// chunk streamer, traffic signals, LHD traffic AI, pedestrians, missions,
    /// world interactions, rain VFX, procedural audio, localization, camera, and uGUI HUD.
    /// </summary>
    public class BharatDriveBootstrap : MonoBehaviour
    {
        [Tooltip("Referenced URP Lit material asset so Unity never strips the shader in WebGL builds.")]
        public Material baseLitMaterial;

        [Tooltip("Referenced URP Cutout Lit material asset so Unity never strips _ALPHATEST_ON in WebGL builds.")]
        public Material baseCutoutLitMaterial;

        [Tooltip("Registry of imported GLB vehicle & character prefabs.")]
        public VehicleAssetRegistry vehicleRegistry;

        private void Start()
        {
            ProceduralTextureLibrary.ClearCache();
            if (baseLitMaterial != null) ProceduralTextureLibrary.SetBaseLitTemplate(baseLitMaterial);
            if (baseCutoutLitMaterial != null) ProceduralTextureLibrary.SetBaseCutoutTemplate(baseCutoutLitMaterial);
            if (vehicleRegistry != null) VehicleFactory.Registry = vehicleRegistry;

            var gm = GetComponent<GameManager>() ?? gameObject.AddComponent<GameManager>();
            if (LocalizationManager.Instance == null) gameObject.AddComponent<LocalizationManager>();

            var chunks = gameObject.AddComponent<WorldChunkManager>();
            var world = gameObject.AddComponent<JaipurWorldBuilder>();
            world.BuildCity();

            var signals = gameObject.AddComponent<TrafficSignalController>();
            signals.Initialize(world.SignalPositions);

            // Spawn hero Thar SUV FIRST on Indian left-hand lane (+Z when heading East +X) toward Ram Niwas & Albert Hall
            string initialVehicle = (gm.SaveData != null && !string.IsNullOrEmpty(gm.SaveData.selectedVehicleId)) ? gm.SaveData.selectedVehicleId : "suv";
            if (initialVehicle == "hatchback") initialVehicle = "suv";
            var player = VehicleFactory.CreatePlayerVehicle(initialVehicle, new Vector3(195f, 0.25f, 4.5f), 90f);
            gm.ActiveVehicle = player;

            var traffic = gameObject.AddComponent<TrafficManager>();
            traffic.SpawnTraffic();

            var peds = gameObject.AddComponent<PedestrianManager>();
            peds.SpawnCrowd();

            gameObject.AddComponent<MissionManager>();
            var interactor = gameObject.AddComponent<WorldInteractor>();
            interactor.Coins = world.CollectibleCoins;

            var env = gameObject.AddComponent<EnvironmentController>();
            env.roadMaterial = world.RoadMat;
            env.skyboxMaterial = RenderSettings.skybox;
            env.reflectionProbe = FindAnyObjectByType<ReflectionProbe>();
            env.streetLights = world.StreetLights.ToArray();
            env.sunLight = FindAnyObjectByType<Light>();
            env.CreateRainSystem();

            var audio = gameObject.AddComponent<GameAudioManager>();
            audio.vehicle = player;

            var mainCam = Camera.main;
            VehicleCameraRig rig = null;
            if (mainCam != null)
            {
                rig = mainCam.GetComponent<VehicleCameraRig>() ?? mainCam.gameObject.AddComponent<VehicleCameraRig>();
                rig.target = player;
                mainCam.farClipPlane = 4500f;
            }

            var hud = gameObject.AddComponent<DrivingHudUI>();
            hud.envController = env;
            hud.cameraRig = rig;
            hud.interactor = interactor;
            hud.chunkManager = chunks;
            hud.BuildUI();
        }
    }
}
