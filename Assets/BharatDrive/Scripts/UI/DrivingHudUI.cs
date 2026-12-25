using System;
using System.Runtime.InteropServices;
using BharatDrive.Audio;
using BharatDrive.Core;
using BharatDrive.Gameplay;
using BharatDrive.Vehicle;
using BharatDrive.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BharatDrive.UI
{
    /// <summary>
    /// Modern Dark-Glass Studio HUD matching the Jaipur target design:
    /// - Top-Left: Translucent dark mission/vehicle card with vertical golden-amber bar
    /// - Top-Right: Slim telemetry readout + sleek compact dark-glass action buttons
    /// - Bottom-Left: Circular masked GPS minimap (parks, road grid, route, blue arrow, N) + district pill
    /// - Bottom-Right: Circular dark-glass tachometer & speedometer (ticks, redline, red needle, KM/H, Gear, Fuel/Lights)
    /// </summary>
    public class DrivingHudUI : MonoBehaviour
    {
        public EnvironmentController envController;
        public CameraRig.VehicleCameraRig cameraRig;
        public WorldInteractor interactor;
        public WorldChunkManager chunkManager;

        private Canvas _canvas;
        private Font _font;
        private Text _speedNumText, _gearBadgeText, _missionTitleText, _missionSubText, _toastText, _promptText, _telemetryText, _districtPillText, _touchToggleText;
        private GameObject _hudPanel, _pausePanel, _garagePanel, _mapPanel, _hintPanel, _touchPanel, _touchInteractBtn;
        private RawImage _minimapImg, _fullMapImg;
        private Texture2D _mapTex;
        private RectTransform _playerDotMini, _playerDotFull, _rpmNeedle, _radarBezelRt, _pillRt, _tachRt, _fuelBgRt, _fuelTagRt, _hlBadgeRt;
        private Image _fuelFillBar, _headlightIcon;
        private float _toastTimer, _fpsAccum, _fpsTimer;
        private int _fpsFrames, _garageIndex, _qualityPreset = 2, _currentFps = 60;
        private Text _garageLabel;
        private bool _touchMode, _touchLeft, _touchRight, _touchGas, _touchBrake, _touchHandbrake;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern int BD_IsMobileTouchBrowser();
#endif

        private Sprite _circleSprite, _pillSprite, _tachDialSprite, _needleSprite, _arrowSprite;

        private static readonly Color[] PaintSwatches =
        {
            new(0.82f, 0.16f, 0.16f), new(0.94f, 0.95f, 0.97f), new(0.16f, 0.21f, 0.28f),
            new(0.14f, 0.34f, 0.68f), new(0.11f, 0.54f, 0.29f), new(0.95f, 0.72f, 0.14f)
        };

        public void BuildUI()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<InputSystemUIInputModule>();
            }

            CreateUiSprites();

            var cGo = new GameObject("BharatDriveCanvas");
            cGo.transform.SetParent(transform);
            _canvas = cGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = cGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            cGo.AddComponent<GraphicRaycaster>();

            _mapTex = GenerateWorldMapTexture(512);
            _touchMode = DetectTouchDevice();

            BuildHudPanel();
            BuildPausePanel();
            BuildGaragePanel();
            BuildFullMapPanel();
            ApplyTouchLayout();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnFlowChanged += SyncPanels;
                GameManager.Instance.OnToast += ShowToast;
            }
            SyncPanels(GameFlowState.Playing);
        }

        private void CreateUiSprites()
        {
            // 1. Crisp Anti-Aliased Circle Sprite
            var cTex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float dx = (x / 127f) * 2f - 1f;
                    float dy = (y / 127f) * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((1f - d) * 32f);
                    cTex.SetPixel(x, y, new Color(1, 1, 1, a));
                }
            }
            cTex.Apply();
            _circleSprite = Sprite.Create(cTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));

            // 2. Rounded Pill Sprite
            var pTex = new Texture2D(128, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float ny = (y / 31f) * 2f - 1f;
                    float rx = x < 16 ? (x - 16f) / 16f : x > 111 ? (x - 111f) / 16f : 0f;
                    float d = Mathf.Sqrt(rx * rx + ny * ny);
                    float a = Mathf.Clamp01((1f - d) * 16f);
                    pTex.SetPixel(x, y, new Color(1, 1, 1, a));
                }
            }
            pTex.Apply();
            _pillSprite = Sprite.Create(pTex, new Rect(0, 0, 128, 32), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(14, 14, 14, 14));

            // 3. Circular Dark-Glass Tachometer Dial (0-8 ticks + redline 6.5-8)
            const int ds = 256;
            var dTex = new Texture2D(ds, ds, TextureFormat.RGBA32, false);
            for (int y = 0; y < ds; y++)
            {
                for (int x = 0; x < ds; x++)
                {
                    float nx = (x / (float)(ds - 1)) * 2f - 1f;
                    float ny = (y / (float)(ds - 1)) * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    if (r > 1f) { dTex.SetPixel(x, y, Color.clear); continue; }

                    Color col = new(0.06f, 0.07f, 0.09f, 0.84f);
                    if (r > 0.955f) col = new Color(0.75f, 0.78f, 0.82f, 0.75f); // Slim metallic rim

                    // Gauge sweep from 225 deg (bottom-left = 0) clockwise to -45 deg (bottom-right = 8)
                    float deg = Mathf.Atan2(ny, nx) * Mathf.Rad2Deg; // -180..180, 0=right, 90=top
                    // Convert to clockwise from bottom-left (225 deg)
                    float sweep = (225f - deg + 360f) % 360f;
                    if (sweep <= 270f && r >= 0.78f && r <= 0.93f)
                    {
                        bool redline = sweep >= 220f;
                        // 16 tick marks across 270 deg
                        float tickStep = 270f / 16f;
                        float mod = Mathf.Abs((sweep % tickStep) - tickStep * 0.5f);
                        bool major = Mathf.Abs((sweep % (tickStep * 2f))) < 3.0f || Mathf.Abs((sweep % (tickStep * 2f)) - tickStep * 2f) < 3.0f;
                        if (major && r >= 0.79f)
                            col = redline ? new Color(0.95f, 0.22f, 0.18f, 1f) : new Color(0.96f, 0.97f, 0.98f, 0.95f);
                        else if (redline && r >= 0.89f)
                            col = new Color(0.90f, 0.18f, 0.15f, 0.92f);
                    }
                    dTex.SetPixel(x, y, col);
                }
            }
            dTex.Apply();
            _tachDialSprite = Sprite.Create(dTex, new Rect(0, 0, ds, ds), new Vector2(0.5f, 0.5f));

            // 4. Red RPM Needle (pointing UP from center)
            var nTex = new Texture2D(16, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    bool tip = y >= 72 && y <= 120 && Mathf.Abs(x - 8) <= Mathf.Lerp(2.2f, 0.6f, (y - 72f) / 48f);
                    nTex.SetPixel(x, y, tip ? new Color(0.96f, 0.22f, 0.18f, 1f) : Color.clear);
                }
            }
            nTex.Apply();
            _needleSprite = Sprite.Create(nTex, new Rect(0, 0, 16, 128), new Vector2(0.5f, 0.5f));

            // 5. Blue GPS Player Directional Arrow
            var aTex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float ny = y / 31f;
                    float halfW = Mathf.Lerp(10f, 0.5f, ny);
                    bool inside = y >= 4 && y <= 28 && Mathf.Abs(x - 16) <= halfW && !(y < 9 && Mathf.Abs(x - 16) < 4);
                    aTex.SetPixel(x, y, inside ? new Color(0.18f, 0.68f, 1f, 1f) : Color.clear);
                }
            }
            aTex.Apply();
            _arrowSprite = Sprite.Create(aTex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        }

        private Texture2D GenerateWorldMapTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color bg = new(0.16f, 0.18f, 0.21f, 1f);
            Color pink = new(0.28f, 0.21f, 0.20f, 1f);
            Color rural = new(0.20f, 0.28f, 0.17f, 1f);
            Color hills = new(0.28f, 0.24f, 0.19f, 1f);
            Color park = new(0.24f, 0.48f, 0.22f, 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float wx = Mathf.Lerp(-2000, 2000, (float)x / size);
                    float wz = Mathf.Lerp(-2000, 2000, (float)y / size);
                    // Highlight Ram Niwas Garden & Vaishali Park on GPS radar
                    if ((wx >= 90 && wx <= 580 && wz >= -160 && wz <= -18) ||
                        (wx >= -1080 && wx <= -920 && wz >= 245 && wz <= 375))
                    {
                        tex.SetPixel(x, y, park);
                        continue;
                    }
                    // Subtle secondary city street grid blocks across urban basins
                    bool secStreet = (Mathf.Abs(wx) < 800 && Mathf.Abs(wz) < 950) && (((x % 14) == 0) || ((y % 14) == 0));
                    if (secStreet)
                    {
                        tex.SetPixel(x, y, new Color(0.28f, 0.30f, 0.34f, 1f));
                        continue;
                    }
                    var d = RoadNetwork.GetDistrictAt(new Vector3(wx, 0, wz));
                    Color c = d == JaipurDistrict.PinkCity ? pink
                        : d == JaipurDistrict.JaipurOutskirts ? rural
                        : d == JaipurDistrict.AravalliHills ? hills : bg;
                    tex.SetPixel(x, y, c);
                }
            }

            // Crisp road lines + glowing golden arterial route
            foreach (var r in RoadNetwork.Roads)
            {
                Color rc = r.id == "mi_road" || r.district == JaipurDistrict.JaipurHighway
                    ? new Color(0.95f, 0.72f, 0.16f)
                    : r.district == JaipurDistrict.AravalliHills
                    ? new Color(0.86f, 0.68f, 0.36f)
                    : new Color(0.62f, 0.66f, 0.72f);

                int steps = 200;
                for (int i = 0; i <= steps; i++)
                {
                    Vector3 wp = Vector3.Lerp(r.start, r.end, (float)i / steps);
                    int px = Mathf.Clamp(Mathf.RoundToInt(Mathf.InverseLerp(-2000, 2000, wp.x) * (size - 1)), 2, size - 3);
                    int py = Mathf.Clamp(Mathf.RoundToInt(Mathf.InverseLerp(-2000, 2000, wp.z) * (size - 1)), 2, size - 3);
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            tex.SetPixel(px + dx, py + dy, rc);
                }
            }

            // Landmark pins (Albert Hall, Hawa Mahal, City Palace, Amber Fort, Fuel, Garage)
            foreach (var lm in RoadNetwork.Landmarks)
            {
                Color lc = lm.kind == "fuel" ? new Color(0.98f, 0.50f, 0.12f)
                    : lm.kind == "garage" ? new Color(0.22f, 0.88f, 0.52f)
                    : lm.kind == "hospital" ? Color.red
                    : new Color(0.98f, 0.76f, 0.22f);
                int px = Mathf.Clamp(Mathf.RoundToInt(Mathf.InverseLerp(-2000, 2000, lm.position.x) * (size - 1)), 3, size - 4);
                int py = Mathf.Clamp(Mathf.RoundToInt(Mathf.InverseLerp(-2000, 2000, lm.position.z) * (size - 1)), 3, size - 4);
                for (int dy = -3; dy <= 3; dy++)
                    for (int dx = -3; dx <= 3; dx++)
                        if (dx * dx + dy * dy <= 10) tex.SetPixel(px + dx, py + dy, lc);
            }
            tex.filterMode = FilterMode.Bilinear;
            tex.Apply();
            return tex;
        }

        private void BuildHudPanel()
        {
            _hudPanel = MakePanel(_canvas.transform, "HudPanel", Vector2.zero, Vector2.one, Color.clear);

            // 1. TOP-LEFT: Deep smoked charcoal glass mission card (stays dark neutral under ACES + postExposure)
            var card = MakePanel(_hudPanel.transform, "MissionCard", new Vector2(0.015f, 0.855f), new Vector2(0.31f, 0.975f), new Color32(7, 7, 8, 238));
            MakePanel(card.transform, "AmberAccentBar", new Vector2(0f, 0.10f), new Vector2(0.015f, 0.90f), new Color32(242, 174, 28, 255));
            _missionTitleText = MakeText(card.transform, "MissionTitle", "MISSION: DAYTIME PATROL", 14, TextAnchor.MiddleLeft, new Vector2(0.05f, 0.54f), new Vector2(0.96f, 0.94f), new Color32(246, 188, 42, 255));
            _missionTitleText.fontStyle = FontStyle.Bold;
            _missionSubText = MakeText(card.transform, "MissionSub", "- EXPLORE RAM NIWAS & JAIPUR | Rs. 22,000", 11, TextAnchor.MiddleLeft, new Vector2(0.05f, 0.08f), new Vector2(0.96f, 0.54f), new Color32(238, 240, 244, 255));

            // 2. TOP-RIGHT: Slim deep charcoal telemetry header + compact smoked-glass buttons
            var teleBar = MakePanel(_hudPanel.transform, "TelemetryStrip", new Vector2(0.66f, 0.938f), new Vector2(0.985f, 0.982f), new Color32(7, 7, 8, 236));
            _telemetryText = MakeText(teleBar.transform, "TeleTxt", "60 FPS | WebGL | DAYLIGHT | BHARAT DRIVE 3D", 11, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Color32(228, 232, 238, 255));

            var btnStrip = MakePanel(_hudPanel.transform, "ActionStrip", new Vector2(0.58f, 0.878f), new Vector2(0.985f, 0.930f), Color.clear);
            MakeGlassButton(btnStrip.transform, "Garage", new Vector2(0.00f, 0f), new Vector2(0.155f, 1f), () => GameManager.Instance?.SetFlowState(GameFlowState.Garage));
            MakeGlassButton(btnStrip.transform, "Map", new Vector2(0.165f, 0f), new Vector2(0.32f, 1f), ToggleFullMap);
            MakeGlassButton(btnStrip.transform, "Weather", new Vector2(0.33f, 0f), new Vector2(0.495f, 1f), CycleWeather);
            MakeGlassButton(btnStrip.transform, "Time", new Vector2(0.505f, 0f), new Vector2(0.66f, 1f), CycleTime);
            _touchToggleText = MakeGlassButtonWithLabel(btnStrip.transform, "Touch", new Vector2(0.67f, 0f), new Vector2(0.835f, 1f), ToggleTouchControls);
            MakeGlassButton(btnStrip.transform, "Pause", new Vector2(0.845f, 0f), new Vector2(1.00f, 1f), () => GameManager.Instance?.SetFlowState(GameFlowState.Paused));

            // 3. BOTTOM-LEFT: Circular Masked GPS Minimap + District Pill underneath
            var radarBezel = new GameObject("CircularRadarBezel", typeof(RectTransform), typeof(Image));
            radarBezel.transform.SetParent(_hudPanel.transform, false);
            var rbRt = _radarBezelRt = radarBezel.GetComponent<RectTransform>();
            rbRt.anchorMin = new Vector2(0.018f, 0.075f);
            rbRt.anchorMax = new Vector2(0.018f, 0.075f);
            rbRt.pivot = new Vector2(0f, 0f);
            rbRt.sizeDelta = new Vector2(158f, 158f);
            var rbImg = radarBezel.GetComponent<Image>();
            rbImg.sprite = _circleSprite;
            rbImg.color = new Color(0.14f, 0.16f, 0.20f, 0.92f);

            var maskGo = new GameObject("RadarMask", typeof(RectTransform), typeof(Image), typeof(Mask));
            maskGo.transform.SetParent(radarBezel.transform, false);
            var maskRt = maskGo.GetComponent<RectTransform>();
            maskRt.anchorMin = new Vector2(0.03f, 0.03f); maskRt.anchorMax = new Vector2(0.97f, 0.97f);
            maskRt.offsetMin = Vector2.zero; maskRt.offsetMax = Vector2.zero;
            maskGo.GetComponent<Image>().sprite = _circleSprite;
            maskGo.GetComponent<Mask>().showMaskGraphic = false;

            var miniGo = new GameObject("RadarMapTex", typeof(RectTransform), typeof(RawImage));
            miniGo.transform.SetParent(maskGo.transform, false);
            var mrt = miniGo.GetComponent<RectTransform>();
            mrt.anchorMin = Vector2.zero; mrt.anchorMax = Vector2.one;
            mrt.offsetMin = Vector2.zero; mrt.offsetMax = Vector2.zero;
            _minimapImg = miniGo.GetComponent<RawImage>();
            _minimapImg.texture = _mapTex;

            // Blue directional arrow at center of zoomed circular radar
            var arrowGo = new GameObject("PlayerArrowMini", typeof(RectTransform), typeof(Image));
            arrowGo.transform.SetParent(maskGo.transform, false);
            _playerDotMini = arrowGo.GetComponent<RectTransform>();
            _playerDotMini.anchorMin = new Vector2(0.5f, 0.5f); _playerDotMini.anchorMax = new Vector2(0.5f, 0.5f);
            _playerDotMini.sizeDelta = new Vector2(18f, 18f);
            arrowGo.GetComponent<Image>().sprite = _arrowSprite;

            MakeText(radarBezel.transform, "NorthTag", "N", 12, TextAnchor.UpperCenter, new Vector2(0.4f, 0.85f), new Vector2(0.6f, 0.98f), Color.white).fontStyle = FontStyle.Bold;

            var pillGo = new GameObject("DistrictPill", typeof(RectTransform), typeof(Image));
            pillGo.transform.SetParent(_hudPanel.transform, false);
            var pillRt = _pillRt = pillGo.GetComponent<RectTransform>();
            pillRt.anchorMin = new Vector2(0.014f, 0.022f); pillRt.anchorMax = new Vector2(0.014f, 0.022f);
            pillRt.pivot = new Vector2(0f, 0f); pillRt.sizeDelta = new Vector2(204f, 24f);
            var pImg = pillGo.GetComponent<Image>();
            pImg.sprite = _pillSprite; pImg.type = Image.Type.Sliced; pImg.color = new Color32(18, 18, 20, 228);
            _districtPillText = MakeText(pillGo.transform, "PillLbl", "RAM NIWAS - ALBERT HALL", 10, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Color32(244, 246, 250, 255));
            _districtPillText.fontStyle = FontStyle.Bold;

            // 4. BOTTOM-RIGHT: Circular Dark-Glass Tachometer & Speedometer
            var tachGo = new GameObject("TachometerDial", typeof(RectTransform), typeof(Image));
            tachGo.transform.SetParent(_hudPanel.transform, false);
            var tachRt = _tachRt = tachGo.GetComponent<RectTransform>();
            tachRt.anchorMin = new Vector2(0.982f, 0.028f);
            tachRt.anchorMax = new Vector2(0.982f, 0.028f);
            tachRt.pivot = new Vector2(1f, 0f);
            tachRt.sizeDelta = new Vector2(164f, 164f);
            tachGo.GetComponent<Image>().sprite = _tachDialSprite;

            var needleGo = new GameObject("RpmNeedle", typeof(RectTransform), typeof(Image));
            needleGo.transform.SetParent(tachGo.transform, false);
            _rpmNeedle = needleGo.GetComponent<RectTransform>();
            _rpmNeedle.anchorMin = new Vector2(0.5f, 0.5f); _rpmNeedle.anchorMax = new Vector2(0.5f, 0.5f);
            _rpmNeedle.sizeDelta = new Vector2(14f, 148f);
            needleGo.GetComponent<Image>().sprite = _needleSprite;

            _speedNumText = MakeText(tachGo.transform, "SpeedVal", "0", 34, TextAnchor.MiddleCenter, new Vector2(0.20f, 0.34f), new Vector2(0.80f, 0.72f), Color.white);
            _speedNumText.fontStyle = FontStyle.Bold;
            MakeText(tachGo.transform, "KmhLbl", "km/h", 11, TextAnchor.UpperCenter, new Vector2(0.25f, 0.27f), new Vector2(0.75f, 0.42f), new Color(0.75f, 0.78f, 0.82f));

            var gearBox = MakePanel(tachGo.transform, "GearBox", new Vector2(0.41f, 0.10f), new Vector2(0.59f, 0.26f), new Color32(42, 46, 52, 235));
            _gearBadgeText = MakeText(gearBox.transform, "GearLbl", "N", 13, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white);
            _gearBadgeText.fontStyle = FontStyle.Bold;

            // Sleek micro Fuel Gauge & Headlight Indicator cleanly framed left of Tachometer
            var fuelBg = MakePanel(_hudPanel.transform, "FuelBarBg", new Vector2(0.844f, 0.045f), new Vector2(0.850f, 0.145f), new Color32(26, 28, 32, 215));
            _fuelBgRt = fuelBg.GetComponent<RectTransform>();
            var fuelFill = MakePanel(fuelBg.transform, "FuelFill", Vector2.zero, new Vector2(1f, 1f), new Color32(240, 186, 40, 240));
            _fuelFillBar = fuelFill.GetComponent<Image>();
            var fuelTag = MakeText(_hudPanel.transform, "FuelTag", "F", 10, TextAnchor.MiddleCenter, new Vector2(0.828f, 0.088f), new Vector2(0.842f, 0.118f), new Color32(230, 234, 238, 220));
            fuelTag.fontStyle = FontStyle.Bold;
            _fuelTagRt = fuelTag.GetComponent<RectTransform>();

            var hlBadge = MakePanel(_hudPanel.transform, "HeadlightBadge", new Vector2(0.818f, 0.042f), new Vector2(0.838f, 0.072f), new Color32(26, 28, 32, 215));
            _hlBadgeRt = hlBadge.GetComponent<RectTransform>();
            _headlightIcon = hlBadge.GetComponent<Image>();
            MakeText(hlBadge.transform, "HlTxt", "L", 10, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white).fontStyle = FontStyle.Bold;

            // Subtle compact toast & interaction prompts
            _toastText = MakeText(_hudPanel.transform, "Toast", "", 15, TextAnchor.MiddleCenter, new Vector2(0.28f, 0.78f), new Vector2(0.72f, 0.84f), new Color(0.5f, 0.98f, 0.72f));
            _promptText = MakeText(_hudPanel.transform, "Prompt", "", 15, TextAnchor.MiddleCenter, new Vector2(0.25f, 0.21f), new Vector2(0.75f, 0.28f), new Color(1f, 0.92f, 0.45f));

            _hintPanel = MakePanel(_hudPanel.transform, "Hint", new Vector2(0.28f, 0.018f), new Vector2(0.72f, 0.056f), new Color32(20, 22, 26, 175));
            MakeText(_hintPanel.transform, "HintTxt", "WASD Drive | Space Brake | C Cam | M Map | H Horn | L Lights | F Interact | R Reset", 11, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Color32(220, 224, 230, 255));

            BuildTouchControlsOverlay();
        }

        private void BuildFullMapPanel()
        {
            _mapPanel = MakePanel(_canvas.transform, "FullMapPanel", Vector2.zero, Vector2.one, new Color(0.04f, 0.06f, 0.10f, 0.88f));
            var card = MakePanel(_mapPanel.transform, "MapCard", new Vector2(0.18f, 0.08f), new Vector2(0.82f, 0.92f), new Color(0.07f, 0.09f, 0.14f, 0.98f));
            MakeText(card.transform, "MTitle", "JAIPUR 4 KM x 4 KM - 8 DISTRICTS + GHAT MOUNTAIN PASS", 17, TextAnchor.MiddleCenter, new Vector2(0.04f, 0.90f), new Vector2(0.96f, 0.98f), Color.white);

            var imgGo = new GameObject("FullMapImg", typeof(RectTransform), typeof(RawImage));
            imgGo.transform.SetParent(card.transform, false);
            var rt = imgGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.14f, 0.12f); rt.anchorMax = new Vector2(0.86f, 0.88f); rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            _fullMapImg = imgGo.GetComponent<RawImage>();
            _fullMapImg.texture = _mapTex;
            _playerDotFull = MakeDot(_fullMapImg.transform, new Color(0.22f, 0.74f, 0.97f), 12f);

            MakeText(card.transform, "Legend", "Albert Hall | Hawa Mahal | City Palace | Amber Fort | MI Road | Vaishali | NH-48", 12, TextAnchor.MiddleCenter, new Vector2(0.04f, 0.03f), new Vector2(0.76f, 0.10f), new Color(0.85f, 0.90f, 0.96f));
            MakeGlassButton(card.transform, "Close [M]", new Vector2(0.78f, 0.03f), new Vector2(0.96f, 0.10f), ToggleFullMap);
            _mapPanel.SetActive(false);
        }

        private void BuildPausePanel()
        {
            _pausePanel = MakePanel(_canvas.transform, "PausePanel", Vector2.zero, Vector2.one, new Color(0.04f, 0.06f, 0.10f, 0.84f));
            var card = MakePanel(_pausePanel.transform, "Card", new Vector2(0.31f, 0.12f), new Vector2(0.69f, 0.88f), new Color(0.07f, 0.09f, 0.14f, 0.98f));
            MakeText(card.transform, "Title", "BHARAT DRIVE 3D — PAUSED", 21, TextAnchor.MiddleCenter, new Vector2(0.05f, 0.86f), new Vector2(0.95f, 0.96f), Color.white);
            MakeGlassButton(card.transform, "Resume", new Vector2(0.14f, 0.73f), new Vector2(0.86f, 0.83f), () => GameManager.Instance?.SetFlowState(GameFlowState.Playing));
            MakeGlassButton(card.transform, "Garage (16 Vehicles & Upgrades)", new Vector2(0.14f, 0.61f), new Vector2(0.86f, 0.71f), () => GameManager.Instance?.SetFlowState(GameFlowState.Garage));
            MakeGlassButton(card.transform, "Mission: Pink City Taxi", new Vector2(0.14f, 0.49f), new Vector2(0.86f, 0.59f), () => { MissionManager.Instance?.StartMission("m_taxi_pink"); GameManager.Instance?.SetFlowState(GameFlowState.Playing); });
            MakeGlassButton(card.transform, "Mission: Aravalli Ghat Pass", new Vector2(0.14f, 0.37f), new Vector2(0.86f, 0.47f), () => { MissionManager.Instance?.StartMission("m_hill_tour"); GameManager.Instance?.SetFlowState(GameFlowState.Playing); });
            MakeGlassButton(card.transform, "Graphics Preset (Cycle LOW–ULTRA)", new Vector2(0.14f, 0.25f), new Vector2(0.86f, 0.35f), CycleGraphics);
            MakeGlassButton(card.transform, "Reset Vehicle", new Vector2(0.14f, 0.13f), new Vector2(0.86f, 0.23f), () => { GameManager.Instance?.ActiveVehicle?.ResetToSafeRoad(); GameManager.Instance?.SetFlowState(GameFlowState.Playing); });
        }

        private void BuildGaragePanel()
        {
            _garagePanel = MakePanel(_canvas.transform, "GaragePanel", Vector2.zero, Vector2.one, new Color(0.04f, 0.06f, 0.10f, 0.86f));
            var card = MakePanel(_garagePanel.transform, "GarageCard", new Vector2(0.20f, 0.10f), new Vector2(0.80f, 0.90f), new Color(0.07f, 0.09f, 0.14f, 0.98f));
            MakeText(card.transform, "GTitle", "JAIPUR MOTORS GARAGE — 16 VEHICLES", 21, TextAnchor.MiddleCenter, new Vector2(0.05f, 0.86f), new Vector2(0.95f, 0.96f), new Color(0.98f, 0.78f, 0.26f));
            _garageLabel = MakeText(card.transform, "GLabel", "", 16, TextAnchor.MiddleCenter, new Vector2(0.06f, 0.56f), new Vector2(0.94f, 0.85f), Color.white);

            MakeGlassButton(card.transform, "< Prev", new Vector2(0.06f, 0.42f), new Vector2(0.28f, 0.52f), () => { _garageIndex = (_garageIndex + VehicleCatalog.Vehicles.Count - 1) % VehicleCatalog.Vehicles.Count; RefreshGarage(); });
            MakeGlassButton(card.transform, "Equip / Buy", new Vector2(0.32f, 0.42f), new Vector2(0.68f, 0.52f), EquipOrBuyCurrent);
            MakeGlassButton(card.transform, "Next >", new Vector2(0.72f, 0.42f), new Vector2(0.94f, 0.52f), () => { _garageIndex = (_garageIndex + 1) % VehicleCatalog.Vehicles.Count; RefreshGarage(); });

            MakeGlassButton(card.transform, "Upgrade Engine", new Vector2(0.06f, 0.28f), new Vector2(0.34f, 0.38f), () => TryUpgrade("engine"));
            MakeGlassButton(card.transform, "Upgrade Brakes", new Vector2(0.36f, 0.28f), new Vector2(0.64f, 0.38f), () => TryUpgrade("brakes"));
            MakeGlassButton(card.transform, "Upgrade Suspension", new Vector2(0.66f, 0.28f), new Vector2(0.94f, 0.38f), () => TryUpgrade("suspension"));

            for (int i = 0; i < PaintSwatches.Length; i++)
            {
                Color c = PaintSwatches[i];
                float x0 = 0.08f + i * 0.14f;
                var sw = MakePanel(card.transform, $"Swatch_{i}", new Vector2(x0, 0.16f), new Vector2(x0 + 0.11f, 0.24f), c);
                sw.AddComponent<Button>().onClick.AddListener(() => ApplyPaint(c));
            }

            MakeGlassButton(card.transform, "Repair & Refuel (Rs. 500)", new Vector2(0.14f, 0.04f), new Vector2(0.54f, 0.13f), RepairVehicle);
            MakeGlassButton(card.transform, "Close", new Vector2(0.58f, 0.04f), new Vector2(0.86f, 0.13f), () => GameManager.Instance?.SetFlowState(GameFlowState.Playing));
        }

        private void RefreshGarage()
        {
            var spec = VehicleCatalog.Vehicles[_garageIndex];
            var cust = GameManager.Instance.GetCustomization(spec.id);
            bool owned = GameManager.Instance.SaveData.ownedVehicles.Contains(spec.id);
            _garageLabel.text = $"{spec.displayName}\n{spec.description}\nTop {spec.maxSpeedKmh} KM/H | {spec.massKg} kg | {(owned ? "OWNED" : $"Rs. {spec.price:N0}")}\nEngine Lv.{cust.engineLevel}/3 | Brakes Lv.{cust.brakeLevel}/3 | Susp Lv.{cust.suspensionLevel}/3\nBalance: Rs. {GameManager.Instance.SaveData.money:N0}";
        }

        private void TryUpgrade(string stat)
        {
            var spec = VehicleCatalog.Vehicles[_garageIndex];
            var cust = GameManager.Instance.GetCustomization(spec.id);
            int cur = stat == "engine" ? cust.engineLevel : stat == "brakes" ? cust.brakeLevel : cust.suspensionLevel;
            if (cur >= VehicleCatalog.MaxUpgradeLevel) { ShowToast("Upgrade already maxed!"); return; }
            int cost = VehicleCatalog.UpgradeCosts[cur + 1];
            if (!GameManager.Instance.SpendRupees(cost)) { ShowToast($"Need Rs. {cost:N0} for upgrade."); return; }
            if (stat == "engine") cust.engineLevel++;
            else if (stat == "brakes") cust.brakeLevel++;
            else cust.suspensionLevel++;
            GameManager.Instance.SaveCurrentProgress();
            RefreshGarage();
            ShowToast($"Upgraded {stat} to Lv.{cur + 1}!");
        }

        private void ApplyPaint(Color color)
        {
            var spec = VehicleCatalog.Vehicles[_garageIndex];
            var cust = GameManager.Instance.GetCustomization(spec.id);
            cust.hexColor = "#" + ColorUtility.ToHtmlStringRGB(color);
            var av = GameManager.Instance.ActiveVehicle;
            if (av != null && av.vehicleId == spec.id)
                VehicleFactory.ApplyVehicleColor(av.transform, color);
            GameManager.Instance.SaveCurrentProgress();
            ShowToast("Paint updated.");
        }

        private void EquipOrBuyCurrent()
        {
            var spec = VehicleCatalog.Vehicles[_garageIndex];
            var gm = GameManager.Instance;
            if (!gm.SaveData.ownedVehicles.Contains(spec.id))
            {
                if (!gm.SpendRupees(spec.price)) { ShowToast($"Need Rs. {spec.price:N0} for {spec.displayName}"); return; }
                gm.SaveData.ownedVehicles.Add(spec.id);
            }
            gm.SaveData.selectedVehicleId = spec.id;
            Vector3 pos = gm.ActiveVehicle != null ? gm.ActiveVehicle.transform.position : new Vector3(110f, 0.25f, 4.5f);
            float yaw = gm.ActiveVehicle != null ? gm.ActiveVehicle.transform.eulerAngles.y : 90f;
            if (gm.ActiveVehicle != null) Destroy(gm.ActiveVehicle.gameObject);
            var spawned = VehicleFactory.CreatePlayerVehicle(spec.id, pos + Vector3.up * 0.35f, yaw);
            gm.ActiveVehicle = spawned;
            if (cameraRig != null) cameraRig.target = spawned;
            if (Audio.GameAudioManager.Instance != null) Audio.GameAudioManager.Instance.vehicle = spawned;
            gm.SaveCurrentProgress();
            ShowToast($"Driving {spec.displayName}");
            gm.SetFlowState(GameFlowState.Playing);
        }

        private void RepairVehicle()
        {
            if (GameManager.Instance.SpendRupees(VehicleCatalog.RepairCost))
            {
                GameManager.Instance.ActiveVehicle?.RepairAndRefuel();
                ShowToast("Vehicle repaired & refueled.");
            }
            else ShowToast("Need Rs. 500 for repair.");
        }

        private void CycleWeather()
        {
            if (envController == null) return;
            if (envController.weather == WeatherPreset.Clear && !envController.cloudy) envController.cloudy = true;
            else if (envController.cloudy) { envController.cloudy = false; envController.weather = WeatherPreset.Rain; }
            else if (envController.weather == WeatherPreset.Rain) envController.weather = WeatherPreset.Fog;
            else envController.weather = WeatherPreset.Clear;
            ShowToast(envController.cloudy ? "Weather: Cloudy" : $"Weather: {envController.weather}");
        }

        private void CycleTime()
        {
            if (envController == null) return;
            envController.timePreset = (TimeOfDayPreset)(((int)envController.timePreset + 1) % 5);
            ShowToast($"Time: {envController.timePreset}");
        }

        private void CycleGraphics()
        {
            _qualityPreset = (_qualityPreset + 1) % 4;
            string[] names = { "LOW (WebGL Fast)", "MEDIUM", "HIGH", "ULTRA" };
            chunkManager?.ConfigureForQuality(_qualityPreset);
            QualitySettings.shadowDistance = _qualityPreset switch { 0 => 65f, 1 => 95f, 2 => 120f, _ => 150f };
            ShowToast($"Graphics: {names[_qualityPreset]}");
        }

        private void ToggleFullMap()
        {
            if (_mapPanel == null) return;
            _mapPanel.SetActive(!_mapPanel.activeSelf);
        }

        private void SyncPanels(GameFlowState state)
        {
            if (_hudPanel != null) _hudPanel.SetActive(state == GameFlowState.Playing);
            if (_pausePanel != null) _pausePanel.SetActive(state == GameFlowState.Paused);
            if (_garagePanel != null)
            {
                _garagePanel.SetActive(state == GameFlowState.Garage);
                if (state == GameFlowState.Garage) RefreshGarage();
            }
        }

        private void ShowToast(string msg)
        {
            if (_toastText == null) return;
            _toastText.text = msg;
            _toastTimer = 3.2f;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.escapeKey.wasPressedThisFrame && GameManager.Instance != null)
                    GameManager.Instance.SetFlowState(GameManager.Instance.FlowState == GameFlowState.Paused ? GameFlowState.Playing : GameFlowState.Paused);
                if (kb.mKey.wasPressedThisFrame && GameManager.Instance?.FlowState == GameFlowState.Playing)
                    ToggleFullMap();
            }

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && _toastText != null) _toastText.text = "";
            }

            _fpsAccum += Time.unscaledDeltaTime;
            _fpsFrames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.4f)
            {
                _currentFps = Mathf.RoundToInt(_fpsFrames / Mathf.Max(0.01f, _fpsAccum));
                _fpsAccum = 0; _fpsFrames = 0; _fpsTimer = 0;
            }

            string tod = envController != null ? envController.timePreset.ToString().ToUpperInvariant() : "DAYLIGHT";
            if (_telemetryText != null)
                _telemetryText.text = $"{_currentFps} FPS | WebGL | {tod} | BHARAT DRIVE 3D";

            var v = GameManager.Instance?.ActiveVehicle;
            if (v != null && _speedNumText != null)
            {
                _speedNumText.text = Mathf.RoundToInt(v.SpeedKmh).ToString();
                _gearBadgeText.text = v.GearLabel;

                // Rotate RPM needle cleanly from +135 deg (0 RPM) to -135 deg (8 RPM)
                float needleDeg = Mathf.Lerp(135f, -135f, Mathf.Clamp01(v.RpmRatio));
                _rpmNeedle.localRotation = Quaternion.Euler(0, 0, needleDeg);

                if (_fuelFillBar != null)
                    _fuelFillBar.rectTransform.anchorMax = new Vector2(1f, Mathf.Clamp01(v.FuelPercent / 100f));
                if (_headlightIcon != null)
                    _headlightIcon.color = v.HeadlightsOn ? new Color32(48, 210, 96, 235) : new Color32(26, 28, 32, 215);

                var mm = MissionManager.Instance;
                if (mm != null && mm.ActiveMission != null)
                {
                    _missionTitleText.text = $"MISSION: {mm.ActiveMission.title.ToUpperInvariant()}";
                    _missionSubText.text = $"- {mm.ActiveMission.steps[mm.CurrentStepIndex].label} | DMG {Mathf.RoundToInt(v.DamagePercent)}%";
                }
                else
                {
                    _missionTitleText.text = $"MISSION: {v.Spec.displayName.ToUpperInvariant()}";
                    _missionSubText.text = $"- CRUISE JAIPUR | Rs. {GameManager.Instance.SaveData.money:N0} | LV {GameManager.Instance.SaveData.level} | DMG {Mathf.RoundToInt(v.DamagePercent)}%";
                }

                Vector3 p = v.transform.position;
                string districtLbl = (p.x > 60f && p.x < 590f && Mathf.Abs(p.z) < 160f)
                    ? "RAM NIWAS GARDEN - ALBERT HALL"
                    : RoadNetwork.DistrictDisplayName(RoadNetwork.GetDistrictAt(p)).ToUpperInvariant();
                _districtPillText.text = districtLbl;

                // Zoomed local GPS crop on circular minimap centered on player!
                if (_minimapImg != null)
                {
                    float u = Mathf.InverseLerp(-2000f, 2000f, p.x);
                    float vz = Mathf.InverseLerp(-2000f, 2000f, p.z);
                    float span = 0.22f; // ~880m crisp local radar view
                    _minimapImg.uvRect = new Rect(u - span * 0.5f, vz - span * 0.5f, span, span);
                }
                if (_playerDotMini != null)
                    _playerDotMini.localRotation = Quaternion.Euler(0, 0, -v.transform.eulerAngles.y);

                UpdateMapDot(_playerDotFull, p);
            }

            string prompt = interactor?.ActivePrompt ?? "";
            if (_promptText != null) _promptText.text = prompt;
            if (_touchInteractBtn != null)
                _touchInteractBtn.SetActive(_touchMode && !string.IsNullOrEmpty(prompt));

            if (v != null)
            {
                bool playing = GameManager.Instance == null || GameManager.Instance.FlowState == GameFlowState.Playing;
                if (!playing || !_touchMode)
                {
                    _touchLeft = _touchRight = _touchGas = _touchBrake = _touchHandbrake = false;
                }
                v.TouchThrottle = (_touchGas ? 1f : 0f) - (_touchBrake ? 1f : 0f);
                v.TouchSteer = (_touchRight ? 1f : 0f) - (_touchLeft ? 1f : 0f);
                v.TouchHandbrake = _touchHandbrake;
            }
        }

        private bool DetectTouchDevice()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            try { if (BD_IsMobileTouchBrowser() == 1) return true; } catch { }
#endif
            if (Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld) return true;
            if (Touchscreen.current != null && Input.touchSupported && Screen.width <= 1366) return true;
            return false;
        }

        private void ToggleTouchControls()
        {
            _touchMode = !_touchMode;
            ApplyTouchLayout();
            ShowToast(_touchMode ? "Touch Controls: ON" : "Touch Controls: OFF");
        }

        private void ApplyTouchLayout()
        {
            if (_touchToggleText != null)
                _touchToggleText.text = _touchMode ? "Touch*" : "Touch";
            if (_hintPanel != null)
                _hintPanel.SetActive(!_touchMode);
            if (_touchPanel != null)
                _touchPanel.SetActive(_touchMode);

            if (_touchMode)
            {
                if (_radarBezelRt != null)
                {
                    _radarBezelRt.anchorMin = _radarBezelRt.anchorMax = new Vector2(0.018f, 0.285f);
                    _radarBezelRt.sizeDelta = new Vector2(122f, 122f);
                }
                if (_pillRt != null)
                {
                    _pillRt.anchorMin = _pillRt.anchorMax = new Vector2(0.014f, 0.235f);
                    _pillRt.sizeDelta = new Vector2(168f, 22f);
                }
                if (_tachRt != null)
                {
                    _tachRt.anchorMin = _tachRt.anchorMax = new Vector2(0.982f, 0.320f);
                    _tachRt.sizeDelta = new Vector2(126f, 126f);
                }
                if (_fuelBgRt != null) { _fuelBgRt.anchorMin = new Vector2(0.868f, 0.335f); _fuelBgRt.anchorMax = new Vector2(0.874f, 0.425f); }
                if (_fuelTagRt != null) { _fuelTagRt.anchorMin = new Vector2(0.850f, 0.370f); _fuelTagRt.anchorMax = new Vector2(0.866f, 0.400f); }
                if (_hlBadgeRt != null) { _hlBadgeRt.anchorMin = new Vector2(0.840f, 0.335f); _hlBadgeRt.anchorMax = new Vector2(0.862f, 0.365f); }
            }
            else
            {
                if (_radarBezelRt != null)
                {
                    _radarBezelRt.anchorMin = _radarBezelRt.anchorMax = new Vector2(0.018f, 0.075f);
                    _radarBezelRt.sizeDelta = new Vector2(158f, 158f);
                }
                if (_pillRt != null)
                {
                    _pillRt.anchorMin = _pillRt.anchorMax = new Vector2(0.014f, 0.022f);
                    _pillRt.sizeDelta = new Vector2(204f, 24f);
                }
                if (_tachRt != null)
                {
                    _tachRt.anchorMin = _tachRt.anchorMax = new Vector2(0.982f, 0.028f);
                    _tachRt.sizeDelta = new Vector2(164f, 164f);
                }
                if (_fuelBgRt != null) { _fuelBgRt.anchorMin = new Vector2(0.844f, 0.045f); _fuelBgRt.anchorMax = new Vector2(0.850f, 0.145f); }
                if (_fuelTagRt != null) { _fuelTagRt.anchorMin = new Vector2(0.828f, 0.088f); _fuelTagRt.anchorMax = new Vector2(0.842f, 0.118f); }
                if (_hlBadgeRt != null) { _hlBadgeRt.anchorMin = new Vector2(0.818f, 0.042f); _hlBadgeRt.anchorMax = new Vector2(0.838f, 0.072f); }
            }
        }

        private void BuildTouchControlsOverlay()
        {
            _touchPanel = MakePanel(_hudPanel.transform, "TouchControls", Vector2.zero, Vector2.one, Color.clear);

            // Multi-touch Left/Right Steering Pads (Bottom-Left)
            MakeTouchHoldButton(_touchPanel.transform, "TouchSteerLeft", "<", new Vector2(0.018f, 0.032f), new Vector2(0.115f, 0.215f),
                new Color32(14, 15, 18, 224), new Color32(236, 178, 30, 240), 28, held => _touchLeft = held);
            MakeTouchHoldButton(_touchPanel.transform, "TouchSteerRight", ">", new Vector2(0.128f, 0.032f), new Vector2(0.225f, 0.215f),
                new Color32(14, 15, 18, 224), new Color32(236, 178, 30, 240), 28, held => _touchRight = held);

            // Multi-touch Brake/Reverse & Gas Pedals + Handbrake (Bottom-Right)
            MakeTouchHoldButton(_touchPanel.transform, "TouchBrake", "BRK\nREV", new Vector2(0.755f, 0.032f), new Vector2(0.855f, 0.210f),
                new Color32(48, 16, 18, 228), new Color32(220, 42, 42, 245), 14, held => _touchBrake = held);
            MakeTouchHoldButton(_touchPanel.transform, "TouchGas", "GAS", new Vector2(0.870f, 0.032f), new Vector2(0.980f, 0.265f),
                new Color32(16, 46, 26, 232), new Color32(34, 197, 94, 245), 18, held => _touchGas = held);
            MakeTouchHoldButton(_touchPanel.transform, "TouchHandbrake", "P BRAKE", new Vector2(0.755f, 0.224f), new Vector2(0.855f, 0.296f),
                new Color32(22, 22, 26, 225), new Color32(245, 158, 11, 240), 11, held => _touchHandbrake = held);

            // Bottom-Center Mobile Utility Buttons (Camera, Horn, Lights, Reset)
            MakeGlassButton(_touchPanel.transform, "CAM", new Vector2(0.305f, 0.028f), new Vector2(0.395f, 0.102f), () => cameraRig?.CycleCamera());
            MakeGlassButton(_touchPanel.transform, "HORN", new Vector2(0.405f, 0.028f), new Vector2(0.495f, 0.102f), () => GameAudioManager.Instance?.PlayHorn());
            MakeGlassButton(_touchPanel.transform, "LIGHTS", new Vector2(0.505f, 0.028f), new Vector2(0.595f, 0.102f), () => GameManager.Instance?.ActiveVehicle?.ToggleHeadlights());
            MakeGlassButton(_touchPanel.transform, "RESET", new Vector2(0.605f, 0.028f), new Vector2(0.695f, 0.102f), () => GameManager.Instance?.ActiveVehicle?.ResetToSafeRoad());

            // Contextual Interact button shown only near Fuel Pumps / Garage
            var interGo = MakePanel(_touchPanel.transform, "TouchInteract", new Vector2(0.38f, 0.118f), new Vector2(0.62f, 0.190f), new Color32(217, 119, 6, 238));
            var interBtn = interGo.AddComponent<Button>();
            interBtn.onClick.AddListener(() => interactor?.TriggerInteract());
            MakeText(interGo.transform, "InterLbl", "TAP TO INTERACT", 13, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white).fontStyle = FontStyle.Bold;
            _touchInteractBtn = interGo;
            _touchInteractBtn.SetActive(false);
        }

        private void MakeTouchHoldButton(Transform parent, string name, string label, Vector2 min, Vector2 max, Color32 idleBg, Color32 pressedBg, int fontSize, Action<bool> onHoldChanged)
        {
            var go = MakePanel(parent, name, min, max, idleBg);
            var img = go.GetComponent<Image>();
            var txt = MakeText(go.transform, "Lbl", label, fontSize, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white);
            txt.fontStyle = FontStyle.Bold;

            var trig = go.AddComponent<EventTrigger>();
            void Add(EventTriggerType t, UnityEngine.Events.UnityAction<BaseEventData> cb)
            {
                var entry = new EventTrigger.Entry { eventID = t };
                entry.callback.AddListener(cb);
                trig.triggers.Add(entry);
            }
            Add(EventTriggerType.PointerDown, _ => { img.color = pressedBg; onHoldChanged(true); });
            Add(EventTriggerType.PointerUp, _ => { img.color = idleBg; onHoldChanged(false); });
            Add(EventTriggerType.PointerExit, _ => { img.color = idleBg; onHoldChanged(false); });
            Add(EventTriggerType.Cancel, _ => { img.color = idleBg; onHoldChanged(false); });
        }

        private Text MakeGlassButtonWithLabel(Transform parent, string label, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction onClick)
        {
            var go = MakePanel(parent, $"Btn_{label}", min, max, new Color32(8, 8, 9, 238));
            var btn = go.AddComponent<Button>();
            var cb = btn.colors;
            cb.highlightedColor = new Color32(236, 178, 30, 120);
            cb.pressedColor = new Color32(236, 178, 30, 185);
            btn.colors = cb;
            btn.onClick.AddListener(onClick);
            var txt = MakeText(go.transform, "Lbl", label, 11, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Color32(242, 244, 248, 255));
            txt.fontStyle = FontStyle.Bold;
            return txt;
        }

        private static void UpdateMapDot(RectTransform dot, Vector3 worldPos)
        {
            if (dot == null) return;
            float u = Mathf.InverseLerp(-2000, 2000, worldPos.x);
            float v = Mathf.InverseLerp(-2000, 2000, worldPos.z);
            dot.anchorMin = new Vector2(u, v);
            dot.anchorMax = new Vector2(u, v);
            dot.anchoredPosition = Vector2.zero;
        }

        private RectTransform MakeDot(Transform parent, Color color, float size)
        {
            var go = new GameObject("PlayerDot", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(size, size);
            go.GetComponent<Image>().color = color;
            return rt;
        }

        private GameObject MakePanel(Transform parent, string name, Vector2 min, Vector2 max, Color bg)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = bg;
            return go;
        }

        private Text MakeText(Transform parent, string name, string content, int size, TextAnchor align, Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var txt = go.GetComponent<Text>();
            txt.font = _font;
            txt.fontSize = size;
            txt.text = content;
            txt.alignment = align;
            txt.color = color;
            return txt;
        }

        private void MakeGlassButton(Transform parent, string label, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction onClick)
        {
            var go = MakePanel(parent, $"Btn_{label}", min, max, new Color32(8, 8, 9, 238));
            var btn = go.AddComponent<Button>();
            var cb = btn.colors;
            cb.highlightedColor = new Color32(236, 178, 30, 120);
            cb.pressedColor = new Color32(236, 178, 30, 185);
            btn.colors = cb;
            btn.onClick.AddListener(onClick);
            var txt = MakeText(go.transform, "Lbl", label, 11, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Color32(242, 244, 248, 255));
            txt.fontStyle = FontStyle.Bold;
        }
    }
}
