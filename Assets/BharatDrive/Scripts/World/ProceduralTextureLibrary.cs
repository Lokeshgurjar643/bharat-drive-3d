using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BharatDrive.World
{
    /// <summary>
    /// Cached procedural PBR material & Texture2D library for WebGL:
    /// 1024x1024 weathered asphalt + normal map, Trilinear + Aniso 16,
    /// alpha-clipped double-sided Neem/Ashoka foliage cards for dappled shadows,
    /// bougainvillea vines, black-and-white curbs, yellow box grids, glass towers,
    /// terracotta Jaipur sandstone walls, and rocky Aravalli hillside shader blends.
    /// </summary>
    public static class ProceduralTextureLibrary
    {
        private static readonly Dictionary<string, Material> _matCache = new();
        private static Material _baseLitTemplate;
        private static Material _baseCutoutTemplate;

        public static void SetBaseLitTemplate(Material mat)
        {
            if (mat != null) _baseLitTemplate = mat;
        }

        public static void SetBaseCutoutTemplate(Material mat)
        {
            if (mat != null) _baseCutoutTemplate = mat;
        }

        private static Material CreateBaseMaterial()
        {
            if (_baseLitTemplate != null)
                return new Material(_baseLitTemplate) { enableInstancing = true };

            var rpDefault = GraphicsSettings.currentRenderPipeline != null
                ? GraphicsSettings.currentRenderPipeline.defaultMaterial
                : null;
            if (rpDefault != null)
            {
                _baseLitTemplate = rpDefault;
                return new Material(rpDefault) { enableInstancing = true };
            }

            Shader s = Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                ?? Shader.Find("Standard");
            if (s != null)
                return new Material(s) { enableInstancing = true };

            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var fallback = new Material(tmp.GetComponent<Renderer>().sharedMaterial) { enableInstancing = true };
            Object.DestroyImmediate(tmp);
            _baseLitTemplate = fallback;
            return fallback;
        }

        public static void ClearCache() => _matCache.Clear();

        private static Texture2D ConfigTex(Texture2D tex, bool repeat = true, FilterMode filter = FilterMode.Trilinear, int aniso = 16)
        {
            tex.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            tex.filterMode = filter;
            tex.anisoLevel = aniso;
            tex.mipMapBias = -0.2f;
            tex.Apply(true, false);
            return tex;
        }

        public static Material Solid(string key, Color color, float smoothness = 0.22f, float metallic = 0f, bool emission = false)
        {
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = CreateBaseMaterial();
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", metallic);
            if (emission)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * 2.1f);
            }
            _matCache[key] = m;
            return m;
        }

        public static Material Asphalt()
        {
            const string key = "asphalt_main_1024";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            var tex = MakeAsphaltTexture(1024);
            var bump = MakeNoiseNormalTexture(512, 0.28f);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetTexture("_BumpMap", bump);
            m.SetFloat("_BumpScale", 0.42f);
            m.SetFloat("_Smoothness", 0.30f);
            m.SetFloat("_Metallic", 0.02f);
            m.EnableKeyword("_NORMALMAP");
            _matCache[key] = m;
            return m;
        }

        public static Material CurbBW()
        {
            const string key = "curb_bw";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int w = 256, h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool whiteBlock = (x / 128) % 2 == 0;
                    float edgeDirt = y < 12 ? (12 - y) / 12f * 0.22f : 0f;
                    Color baseC = whiteBlock ? new Color(0.90f, 0.89f, 0.86f) : new Color(0.11f, 0.12f, 0.14f);
                    tex.SetPixel(x, y, Color.Lerp(baseC, new Color(0.45f, 0.41f, 0.36f), edgeDirt));
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 16);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Smoothness", 0.18f);
            _matCache[key] = m;
            return m;
        }

        public static Material ChevronDivider()
        {
            const string key = "chevron_divider";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool stripe = (y / 128) % 2 == 0;
                    Color c = stripe ? new Color(0.91f, 0.90f, 0.87f) : new Color(0.12f, 0.13f, 0.15f);
                    tex.SetPixel(x, y, c);
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 16);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Smoothness", 0.20f);
            _matCache[key] = m;
            return m;
        }

        public static Material DashedLaneLine()
        {
            const string key = "dashed_lane_line";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int w = 64, h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            for (int y = 0; y < h; y++)
            {
                bool dash = y >= 24 && y <= 148;
                for (int x = 0; x < w; x++)
                {
                    bool inBand = x >= 10 && x <= 54;
                    tex.SetPixel(x, y, (dash && inBand) ? new Color(0.94f, 0.94f, 0.92f, 1f) : new Color(0, 0, 0, 0));
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 16);
            return MakeAlphaCutoutMat(key, tex, 0.45f, 0.18f, false);
        }

        public static Material YellowBoxGrid()
        {
            const string key = "yellow_box_grid";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            Color yellow = new(0.94f, 0.72f, 0.16f, 0.95f);
            Color clear = new(0, 0, 0, 0);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    bool border = x < 8 || x > s - 9 || y < 8 || y > s - 9;
                    int d1 = Mathf.Abs(((x + y) % 64) - 32);
                    int d2 = Mathf.Abs(((x - y + 512) % 64) - 32);
                    bool diag = d1 < 4 || d2 < 4;
                    tex.SetPixel(x, y, (border || diag) ? yellow : clear);
                }
            }
            ConfigTex(tex, false, FilterMode.Trilinear, 16);
            return MakeAlphaCutoutMat(key, tex, 0.40f, 0.22f, false);
        }

        public static Material RoadArrow(string key)
        {
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            Color clear = new(0, 0, 0, 0);
            Color white = new(0.95f, 0.95f, 0.93f, 1f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    bool shaft = Mathf.Abs(x - 128) <= 14 && y >= 32 && y <= 168;
                    bool head = y > 154 && y <= 228 && Mathf.Abs(x - 128) <= (228 - y) * 0.76f;
                    tex.SetPixel(x, y, (shaft || head) ? white : clear);
                }
            }
            ConfigTex(tex, false, FilterMode.Trilinear, 16);
            return MakeAlphaCutoutMat(key, tex, 0.45f, 0.20f, false);
        }

        public static Material FoliageLeafCluster(string key, Color leafLight, Color leafDark)
        {
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            var pixels = new Color[s * s];
            var rng = new System.Random(key.GetHashCode());

            // 180 small feathery compound Neem leaflets in airy branching sprays (real dappled shadows!)
            Color twigCol = new(0.28f, 0.24f, 0.16f, 1f);
            for (int spray = 0; spray < 12; spray++)
            {
                float sx = Mathf.Lerp(54f, s - 54f, (float)rng.NextDouble());
                float sy = Mathf.Lerp(54f, s - 54f, (float)rng.NextDouble());
                float sAng = (float)rng.NextDouble() * Mathf.PI * 2f;
                float len = 38f + (float)rng.NextDouble() * 34f;
                float sc = Mathf.Cos(sAng), ss = Mathf.Sin(sAng);

                // Slender central petiole stem + paired small Neem leaflets
                for (int k = 0; k < 15; k++)
                {
                    float t = k / 14f;
                    float px = sx + sc * (t - 0.5f) * len;
                    float py = sy + ss * (t - 0.5f) * len;
                    int ix = Mathf.Clamp(Mathf.RoundToInt(px), 2, s - 3);
                    int iy = Mathf.Clamp(Mathf.RoundToInt(py), 2, s - 3);
                    pixels[iy * s + ix] = twigCol;

                    for (int side = -1; side <= 1; side += 2)
                    {
                        float lx = px + (-ss) * side * 8f;
                        float ly = py + sc * side * 8f;
                        float lAng = sAng + side * 0.95f;
                        float rx = 9.5f + (float)rng.NextDouble() * 3.5f;
                        float ry = 3.2f + (float)rng.NextDouble() * 1.4f;
                        Color leafC = Color.Lerp(leafDark, leafLight, (float)rng.NextDouble());

                        float cos = Mathf.Cos(lAng), sin = Mathf.Sin(lAng);
                        int minX = Mathf.Max(0, Mathf.FloorToInt(lx - rx - 1));
                        int maxX = Mathf.Min(s - 1, Mathf.CeilToInt(lx + rx + 1));
                        int minY = Mathf.Max(0, Mathf.FloorToInt(ly - rx - 1));
                        int maxY = Mathf.Min(s - 1, Mathf.CeilToInt(ly + rx + 1));
                        for (int y = minY; y <= maxY; y++)
                        {
                            for (int x = minX; x <= maxX; x++)
                            {
                                float dx = x - lx, dy = y - ly;
                                float u = (dx * cos + dy * sin) / rx;
                                float v = (-dx * sin + dy * cos) / ry;
                                if (u * u + v * v <= 1f)
                                    pixels[y * s + x] = new Color(leafC.r, leafC.g, leafC.b, 1f);
                            }
                        }
                    }
                }
            }
            tex.SetPixels(pixels);
            ConfigTex(tex, false, FilterMode.Trilinear, 8);
            return MakeAlphaCutoutMat(key, tex, 0.44f, 0.16f, true);
        }

        public static Material Bougainvillea()
        {
            const string key = "bougainvillea_cluster";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            var pixels = new Color[s * s];
            var rng = new System.Random(515);
            for (int i = 0; i < 65; i++)
            {
                float cx = Mathf.Lerp(18, s - 18, (float)rng.NextDouble());
                float cy = Mathf.Lerp(18, s - 18, (float)rng.NextDouble());
                float r = 4f + (float)rng.NextDouble() * 5f;
                bool greenLeaf = i % 2 == 0;
                Color c = greenLeaf ? new Color(0.18f, 0.36f, 0.14f, 1f)
                    : Color.Lerp(new Color(0.56f, 0.11f, 0.31f), new Color(0.72f, 0.18f, 0.42f), (float)rng.NextDouble());

                for (int y = Mathf.Max(0, (int)(cy - r)); y <= Mathf.Min(s - 1, (int)(cy + r)); y++)
                {
                    for (int x = Mathf.Max(0, (int)(cx - r)); x <= Mathf.Min(s - 1, (int)(cx + r)); x++)
                    {
                        if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                            pixels[y * s + x] = new Color(c.r, c.g, c.b, 1f);
                    }
                }
            }
            tex.SetPixels(pixels);
            ConfigTex(tex, false, FilterMode.Trilinear, 8);
            return MakeAlphaCutoutMat(key, tex, 0.45f, 0.16f, true);
        }

        public static Material PinkSandstonePlaster(string key = "pink_sandstone_masonry")
        {
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int w = 256, h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            var rng = new System.Random(414);
            Color baseC = new(0.80f, 0.54f, 0.46f);
            Color seamC = new(0.72f, 0.46f, 0.39f);
            for (int y = 0; y < h; y++)
            {
                int row = y / 32;
                int offsetX = (row % 2) * 32;
                for (int x = 0; x < w; x++)
                {
                    bool mortar = (y % 32 < 2) || ((x + offsetX) % 64 < 2);
                    float g = ((float)rng.NextDouble() - 0.5f) * 0.045f;
                    Color c = mortar ? seamC : baseC;
                    tex.SetPixel(x, y, new Color(Mathf.Clamp01(c.r + g), Mathf.Clamp01(c.g + g), Mathf.Clamp01(c.b + g), 1f));
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 16);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetTextureScale("_BaseMap", new Vector2(2f, 1f));
            m.SetFloat("_Smoothness", 0.18f);
            m.SetFloat("_Metallic", 0.02f);
            _matCache[key] = m;
            return m;
        }

        private static Material MakeAlphaCutoutMat(string key, Texture2D tex, float cutoff, float smoothness, bool doubleSided)
        {
            var m = _baseCutoutTemplate != null
                ? new Material(_baseCutoutTemplate) { enableInstancing = true }
                : CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", cutoff);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = 2450;
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", 0f);
            if (doubleSided) m.SetFloat("_Cull", 0f); // RenderFace.Both -> dappled two-sided shadows!
            _matCache[key] = m;
            return m;
        }

        public static Material Facade(string key, Color wall, Color trim, Color windowColor, int cols, int rows, bool archedWindows = false, float smoothness = 0.22f)
        {
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int w = 256, h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            var rng = new System.Random(key.GetHashCode());
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float noise = ((float)rng.NextDouble() - 0.5f) * 0.045f;
                    Color c = new(
                        Mathf.Clamp01(wall.r + noise),
                        Mathf.Clamp01(wall.g + noise),
                        Mathf.Clamp01(wall.b + noise), 1f);

                    int rowH = h / Mathf.Max(1, rows);
                    int ry = y % rowH;
                    if (ry < 5 || ry > rowH - 4) c = trim;

                    int colW = w / Mathf.Max(1, cols);
                    int rx = x % colW;
                    int padX = colW / 5;
                    int padY = rowH / 4;
                    bool inWinX = rx >= padX && rx <= colW - padX;
                    bool inWinY = ry >= padY && ry <= rowH - padY;
                    if (inWinX && inWinY)
                    {
                        if (archedWindows && ry > rowH - padY - 12)
                        {
                            float dx = (rx - colW * 0.5f) / (colW * 0.30f);
                            float dy = (ry - (rowH - padY - 12)) / 12f;
                            if (dx * dx + dy * dy <= 1f) c = windowColor;
                        }
                        else
                        {
                            // Clean architectural glass gradient + subtle perimeter frame (zero giant '+' crosses!)
                            float vGrad = Mathf.InverseLerp(padY, rowH - padY, ry);
                            c = Color.Lerp(windowColor, windowColor * 1.28f, vGrad * 0.55f);
                            if (rx <= padX + 1 || rx >= colW - padX - 1 || ry <= padY + 1)
                                c = Color.Lerp(trim, wall, 0.35f);
                        }
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 16);

            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", smoothness > 0.50f ? 0.32f : 0.04f);
            _matCache[key] = m;
            return m;
        }

        public static Material SidewalkPaving()
        {
            const string key = "sidewalk_paving";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            var rng = new System.Random(303);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    bool grout = (x % 64 < 2) || (y % 64 < 2);
                    bool alt = ((x / 64) + (y / 64)) % 2 == 0;
                    float g = ((float)rng.NextDouble() - 0.5f) * 0.04f;
                    Color c = grout ? new Color(0.52f, 0.47f, 0.42f)
                        : alt ? new Color(0.79f + g, 0.72f + g, 0.65f + g) : new Color(0.74f + g, 0.67f + g, 0.60f + g);
                    tex.SetPixel(x, y, c);
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 16);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Smoothness", 0.16f);
            _matCache[key] = m;
            return m;
        }

        public static Material UrbanBaseGround()
        {
            const string key = "urban_plaza_ground";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int s = 512;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            var rng = new System.Random(88);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float patch = Mathf.PerlinNoise(x * 0.022f, y * 0.022f);
                    float fine = Mathf.PerlinNoise(x * 0.09f, y * 0.09f);
                    float n = ((float)rng.NextDouble() - 0.5f) * 0.045f;
                    Color stone = new(0.45f, 0.42f, 0.37f, 1f);
                    Color earth = new(0.38f, 0.37f, 0.27f, 1f);
                    Color baseC = Color.Lerp(stone, earth, Mathf.SmoothStep(0.35f, 0.75f, patch * 0.7f + fine * 0.3f));
                    tex.SetPixel(x, y, new Color(Mathf.Clamp01(baseC.r + n), Mathf.Clamp01(baseC.g + n), Mathf.Clamp01(baseC.b + n), 1f));
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 8);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetTextureScale("_BaseMap", new Vector2(42f, 42f));
            m.SetFloat("_Smoothness", 0.12f);
            _matCache[key] = m;
            return m;
        }

        public static Material AravalliRockScrub()
        {
            const string key = "aravalli_rock_scrub";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int s = 512;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            var rng = new System.Random(909);
            Color rock = new(0.62f, 0.52f, 0.41f);
            Color scrub = new(0.42f, 0.45f, 0.29f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float strata = Mathf.Sin(y * 0.08f + Mathf.Sin(x * 0.03f) * 2.5f) * 0.06f;
                    float patch = Mathf.PerlinNoise(x * 0.025f, y * 0.025f);
                    float g = ((float)rng.NextDouble() - 0.5f) * 0.05f;
                    Color c = Color.Lerp(rock, scrub, Mathf.SmoothStep(0.42f, 0.72f, patch));
                    tex.SetPixel(x, y, new Color(
                        Mathf.Clamp01(c.r + strata + g),
                        Mathf.Clamp01(c.g + strata + g),
                        Mathf.Clamp01(c.b + strata + g), 1f));
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 16);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetTextureScale("_BaseMap", new Vector2(12f, 4f));
            m.SetFloat("_Smoothness", 0.12f);
            _matCache[key] = m;
            return m;
        }

        public static Material Farmland()
        {
            const string key = "farmland_rows";
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    bool row = (y / 8) % 2 == 0;
                    bool blossom = row && (x % 12 < 3) && (y % 8 < 4);
                    Color c = blossom ? new Color(0.95f, 0.80f, 0.16f)
                        : row ? new Color(0.32f, 0.52f, 0.20f) : new Color(0.46f, 0.36f, 0.22f);
                    tex.SetPixel(x, y, c);
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 8);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetTextureScale("_BaseMap", new Vector2(18f, 18f));
            m.SetFloat("_Smoothness", 0.10f);
            _matCache[key] = m;
            return m;
        }

        public static Material CorrugatedMetal(string key, Color baseColor)
        {
            if (_matCache.TryGetValue(key, out var cached) && cached != null) return cached;
            const int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float rib = Mathf.Sin(x * 0.48f) * 0.08f;
                    tex.SetPixel(x, y, new Color(
                        Mathf.Clamp01(baseColor.r + rib),
                        Mathf.Clamp01(baseColor.g + rib),
                        Mathf.Clamp01(baseColor.b + rib), 1f));
                }
            }
            ConfigTex(tex, true, FilterMode.Trilinear, 8);
            var m = CreateBaseMaterial();
            m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Smoothness", 0.35f);
            m.SetFloat("_Metallic", 0.45f);
            _matCache[key] = m;
            return m;
        }

        private static Texture2D MakeAsphaltTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            var pixels = new Color[size * size];
            var rng = new System.Random(1001);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float grain = ((float)rng.NextDouble() - 0.5f) * 0.075f;
                    float macro = (Mathf.PerlinNoise(x * 0.015f, y * 0.015f) - 0.5f) * 0.04f;
                    float v = Mathf.Clamp01(0.37f + grain + macro);
                    pixels[y * size + x] = new Color(v, v + 0.008f, v + 0.016f, 1f);
                }
            }
            tex.SetPixels(pixels);
            return ConfigTex(tex, true, FilterMode.Trilinear, 16);
        }

        private static Texture2D MakeNoiseNormalTexture(int size, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true);
            var pixels = new Color[size * size];
            var rng = new System.Random(77);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = ((float)rng.NextDouble() - 0.5f) * strength;
                    float ny = ((float)rng.NextDouble() - 0.5f) * strength;
                    pixels[y * size + x] = new Color(nx * 0.5f + 0.5f, ny * 0.5f + 0.5f, 1f, 1f);
                }
            }
            tex.SetPixels(pixels);
            return ConfigTex(tex, true, FilterMode.Trilinear, 16);
        }
    }
}
