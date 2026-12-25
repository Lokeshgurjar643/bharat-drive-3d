using UnityEngine;

namespace BharatDrive.World
{
    /// <summary>
    /// Modular 3D architectural & street-dressing generator for Jaipur:
    /// - 3D extruded Pink City heritage bazaar blocks (verandahs, jharokhas, merlons, chhatris)
    /// - 3D extruded Modern MI Road glass curtain-wall towers & commercial hotels
    /// - Vaishali Nagar residential bungalows with compound walls & gates
    /// - Ram Niwas Garden heritage boundary wall + bougainvillea & wrought-iron park fence
    /// - Alpha-clipped dappled-shadow Neem/Ashoka trees (zero spheres!)
    /// - Ornate Jaipur black-iron heritage lamps, utility poles + sagging wires, and detailed Thela carts
    /// </summary>
    public static class JaipurBuildingFactory
    {
        private static readonly Color[] AwningColors =
        {
            new(0.84f, 0.24f, 0.18f),
            new(0.92f, 0.56f, 0.14f),
            new(0.14f, 0.54f, 0.34f),
            new(0.16f, 0.42f, 0.78f),
            new(0.76f, 0.20f, 0.44f)
        };

        public static GameObject CreateBuilding(
            Transform parent, string name, JaipurDistrict district,
            Vector3 pos, float yawDeg, float w, float h, float d,
            Material pinkWallMat, Material pinkShopMat, Material trimMat,
            Material modernWallMat, Material curtainGlassMat, Material concreteMat,
            Material metalMat, Material tankMat, bool forceModern, System.Random rng)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = pos;
            root.transform.localRotation = Quaternion.Euler(0, yawDeg, 0);

            if (district == JaipurDistrict.IndustrialArea)
            {
                BuildIndustrialWarehouse(root.transform, w, h, d, metalMat, concreteMat);
                return root;
            }
            if (district == JaipurDistrict.JaipurOutskirts)
            {
                BuildRuralHome(root.transform, w, h, d, pinkWallMat, trimMat, rng);
                return root;
            }

            if (forceModern || district == JaipurDistrict.TonkRoad)
            {
                BuildModernCommercial(root.transform, w, h, d, modernWallMat, curtainGlassMat, concreteMat, metalMat, tankMat, rng);
            }
            else if (district == JaipurDistrict.VaishaliNagar)
            {
                BuildResidential(root.transform, w, h, d, modernWallMat, trimMat, curtainGlassMat, tankMat, rng);
            }
            else
            {
                // Pink City or heritage-blended MI Road facade
                BuildPinkHeritage(root.transform, w, h, d, pinkWallMat, pinkShopMat, trimMat, rng);
            }

            return root;
        }

        private static void BuildPinkHeritage(Transform root, float w, float h, float d, Material wallMat, Material shopMat, Material trimMat, System.Random rng)
        {
            float groundH = 4.0f;
            float upperH = Mathf.Max(4.2f, h - groundH);
            var masonryMat = ProceduralTextureLibrary.PinkSandstonePlaster();

            // Warm sunlit ground-floor bazaar shop interior (never pitch black!) + upper heritage mass
            var shopBackMat = ProceduralTextureLibrary.Solid("bazaar_warm_interior", new Color(0.54f, 0.42f, 0.34f), 0.16f);
            JaipurWorldBuilder.CreateBox(root, "UpperMass", new Vector3(0, groundH + upperH * 0.5f, 0), new Vector3(w, upperH, d), wallMat, true);
            JaipurWorldBuilder.CreateBox(root, "GroundCore", new Vector3(0, groundH * 0.5f, -0.65f), new Vector3(w - 0.5f, groundH, d - 1.3f), shopBackMat, true);

            // Ground-floor arched verandah piers along front (+Z) facing sidewalk (clean masonry, zero window grids!)
            int bays = Mathf.Clamp(Mathf.RoundToInt(w / 4.2f), 3, 6);
            float frontZ = d * 0.5f - 0.18f;
            for (int b = 0; b <= bays; b++)
            {
                float px = Mathf.Lerp(-w * 0.46f, w * 0.46f, (float)b / bays);
                JaipurWorldBuilder.CreateBox(root, $"Pier_{b}", new Vector3(px, groundH * 0.5f, frontZ), new Vector3(0.58f, groundH, 0.58f), masonryMat, false);
            }
            // Colorful bazaar shutter / textile display panels between piers
            var shutterMat = ProceduralTextureLibrary.Solid("shop_shutter", new Color(0.42f, 0.44f, 0.48f), 0.32f, 0.2f);
            for (int b = 0; b < bays; b++)
            {
                float bx = Mathf.Lerp(-w * 0.46f, w * 0.46f, (b + 0.5f) / bays);
                Material panelMat = (b % 2 == 0) ? shutterMat : ProceduralTextureLibrary.Solid($"bazaar_disp_{(b + rng.Next(3)) % 4}", AwningColors[(b + rng.Next(5)) % AwningColors.Length], 0.22f);
                JaipurWorldBuilder.CreateBox(root, $"ShopFront_{b}", new Vector3(bx, 1.55f, frontZ - 0.42f), new Vector3(w / bays * 0.72f, 2.7f, 0.14f), panelMat, false);
            }
            // Ground cornice & white trim belt
            JaipurWorldBuilder.CreateBox(root, "GroundBeam", new Vector3(0, groundH - 0.25f, frontZ + 0.08f), new Vector3(w + 0.2f, 0.55f, 0.65f), trimMat, false);
            // Flat terrace roof cap so aerial views show realistic Jaipur rooftops (never side window UVs!)
            JaipurWorldBuilder.CreateBox(root, "RoofTerrace", new Vector3(0, h + 0.14f, 0), new Vector3(w * 0.98f, 0.28f, d * 0.98f), masonryMat, false);
            JaipurWorldBuilder.CreateBox(root, "Parapet", new Vector3(0, h + 0.35f, 0), new Vector3(w + 0.45f, 0.65f, d + 0.45f), trimMat, false);

            // Scalloped merlon crenellations along front parapet
            int merlons = Mathf.Clamp(Mathf.RoundToInt(w / 1.4f), 6, 18);
            for (int m = 0; m < merlons; m++)
            {
                float mx = Mathf.Lerp(-w * 0.45f, w * 0.45f, (float)m / Mathf.Max(1, merlons - 1));
                JaipurWorldBuilder.CreateBox(root, $"Merlon_{m}", new Vector3(mx, h + 0.92f, d * 0.5f + 0.05f), new Vector3(0.65f, 0.52f, 0.22f), masonryMat, false);
            }

            // Protruding 3D Jharokha balconies on upper story
            int balCount = w > 18f ? 3 : 2;
            float balY = groundH + upperH * 0.50f;
            for (int b = 0; b < balCount; b++)
            {
                float bx = Mathf.Lerp(-w * 0.28f, w * 0.28f, balCount == 1 ? 0.5f : (float)b / (balCount - 1));
                JaipurWorldBuilder.CreateBox(root, $"JharokhaBase_{b}", new Vector3(bx, balY - 0.9f, d * 0.5f + 0.55f), new Vector3(2.8f, 0.28f, 1.1f), trimMat, false);
                JaipurWorldBuilder.CreateBox(root, $"JharokhaBox_{b}", new Vector3(bx, balY, d * 0.5f + 0.48f), new Vector3(2.4f, 1.6f, 0.9f), masonryMat, false);
                JaipurWorldBuilder.CreateBox(root, $"JharokhaCanopy_{b}", new Vector3(bx, balY + 0.95f, d * 0.5f + 0.62f), new Vector3(3.0f, 0.24f, 1.25f), trimMat, false);
            }

            // Colorful shop signboard & sloped striped awning over verandah
            Color sc = AwningColors[rng.Next(AwningColors.Length)];
            JaipurWorldBuilder.CreateBox(root, "Signboard", new Vector3(0, groundH + 0.48f, frontZ + 0.42f), new Vector3(w * 0.72f, 0.82f, 0.16f), ProceduralTextureLibrary.Solid($"sign_{ColorUtility.ToHtmlStringRGB(sc)}", sc, 0.35f), false);
            Color ac = AwningColors[rng.Next(AwningColors.Length)];
            var awning = JaipurWorldBuilder.CreateBox(root, "Awning", new Vector3(0, groundH - 0.55f, frontZ + 1.05f), new Vector3(w * 0.82f, 0.14f, 1.85f), ProceduralTextureLibrary.Solid($"awn_{ColorUtility.ToHtmlStringRGB(ac)}", ac, 0.18f), false);
            awning.transform.localRotation = Quaternion.Euler(16f, 0, 0);

            // Rooftop Chhatri Pavilion on larger havelis
            if (w >= 16f && rng.NextDouble() > 0.35)
            {
                BuildChhatri(root, new Vector3(-w * 0.24f, h + 0.65f, d * 0.22f), 2.2f, masonryMat, trimMat);
            }
        }

        private static void BuildModernCommercial(Transform root, float w, float h, float d, Material wallMat, Material glassMat, Material concreteMat, Material metalMat, Material tankMat, System.Random rng)
        {
            // Ground retail podium + sleek upper glass curtain-wall mass
            float podiumH = 4.4f;
            float towerH = Mathf.Max(8f, h - podiumH);
            JaipurWorldBuilder.CreateBox(root, "RetailPodium", new Vector3(0, podiumH * 0.5f, 0), new Vector3(w, podiumH, d), concreteMat, true);
            JaipurWorldBuilder.CreateBox(root, "TowerCore", new Vector3(0, podiumH + towerH * 0.5f, -0.3f), new Vector3(w * 0.96f, towerH, d * 0.92f), wallMat, true);
            // Front reflective blue curtain-wall glass facade proud of structural columns
            JaipurWorldBuilder.CreateBox(root, "CurtainGlass", new Vector3(0, podiumH + towerH * 0.5f, d * 0.45f), new Vector3(w * 0.86f, towerH * 0.92f, 0.25f), glassMat, false);

            // Concrete horizontal floor slab overhangs every 3.8m
            int floors = Mathf.Clamp(Mathf.FloorToInt(towerH / 3.8f), 2, 6);
            for (int f = 0; f <= floors; f++)
            {
                float fy = podiumH + f * (towerH / floors);
                JaipurWorldBuilder.CreateBox(root, $"Slab_{f}", new Vector3(0, fy, d * 0.47f), new Vector3(w * 0.98f, 0.30f, 0.85f), concreteMat, false);
            }

            // Ground showroom glass entrance & colorful signage board
            JaipurWorldBuilder.CreateBox(root, "ShowroomGlass", new Vector3(0, 1.85f, d * 0.5f + 0.05f), new Vector3(w * 0.78f, 3.3f, 0.22f), glassMat, false);
            Color sc = AwningColors[rng.Next(AwningColors.Length)];
            JaipurWorldBuilder.CreateBox(root, "CommercialSign", new Vector3(0, podiumH - 0.15f, d * 0.5f + 0.22f), new Vector3(w * 0.76f, 1.05f, 0.22f), ProceduralTextureLibrary.Solid($"csign_{ColorUtility.ToHtmlStringRGB(sc)}", sc, 0.45f, 0.1f, true), false);

            // Flat concrete roof slab strictly at podiumH + towerH (never below tower top!)
            float totalH = podiumH + towerH;
            JaipurWorldBuilder.CreateBox(root, "RoofSlab", new Vector3(0, totalH + 0.16f, -0.3f), new Vector3(w * 0.98f, 0.34f, d * 0.94f), concreteMat, false);
            JaipurWorldBuilder.CreateBox(root, "RoofHVAC", new Vector3(-w * 0.22f, totalH + 1.05f, 0), new Vector3(2.8f, 1.5f, 2.4f), metalMat, false);
            var tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tank.name = "WaterTank";
            tank.transform.SetParent(root, false);
            tank.transform.localPosition = new Vector3(w * 0.24f, h + 0.85f, -d * 0.15f);
            tank.transform.localScale = new Vector3(1.4f, 0.85f, 1.4f);
            tank.GetComponent<Renderer>().sharedMaterial = tankMat;
            Object.DestroyImmediate(tank.GetComponent<Collider>());
        }

        private static void BuildResidential(Transform root, float w, float h, float d, Material wallMat, Material trimMat, Material glassMat, Material tankMat, System.Random rng)
        {
            JaipurWorldBuilder.CreateBox(root, "HouseMass", new Vector3(0, h * 0.5f, 0), new Vector3(w, h, d), wallMat, true);
            JaipurWorldBuilder.CreateBox(root, "RoofSlab", new Vector3(0, h + 0.22f, 0), new Vector3(w + 0.65f, 0.42f, d + 0.65f), trimMat, false);

            int floors = Mathf.Clamp(Mathf.FloorToInt(h / 3.8f), 2, 4);
            var ironMat = ProceduralTextureLibrary.Solid("wrought_iron", new Color(0.11f, 0.12f, 0.14f), 0.55f, 0.72f);
            for (int f = 1; f < floors; f++)
            {
                float fy = f * 3.7f;
                JaipurWorldBuilder.CreateBox(root, $"Balcony_{f}", new Vector3(0, fy, d * 0.5f + 0.65f), new Vector3(w * 0.72f, 0.24f, 1.3f), trimMat, false);
                JaipurWorldBuilder.CreateBox(root, $"Rail_{f}", new Vector3(0, fy + 0.52f, d * 0.5f + 1.24f), new Vector3(w * 0.72f, 0.82f, 0.08f), ironMat, false);
            }
            // Front compound wall & double iron gate
            JaipurWorldBuilder.CreateBox(root, "CompoundL", new Vector3(-w * 0.34f, 0.75f, d * 0.5f + 2.2f), new Vector3(w * 0.38f, 1.5f, 0.32f), trimMat, false);
            JaipurWorldBuilder.CreateBox(root, "CompoundR", new Vector3(w * 0.34f, 0.75f, d * 0.5f + 2.2f), new Vector3(w * 0.38f, 1.5f, 0.32f), trimMat, false);
            JaipurWorldBuilder.CreateBox(root, "IronGate", new Vector3(0, 0.80f, d * 0.5f + 2.2f), new Vector3(w * 0.26f, 1.45f, 0.12f), ironMat, false);

            var tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tank.name = "SintexTank";
            tank.transform.SetParent(root, false);
            tank.transform.localPosition = new Vector3(w * 0.2f, h + 0.9f, 0);
            tank.transform.localScale = new Vector3(1.3f, 0.75f, 1.3f);
            tank.GetComponent<Renderer>().sharedMaterial = tankMat;
            Object.DestroyImmediate(tank.GetComponent<Collider>());
        }

        private static void BuildIndustrialWarehouse(Transform root, float w, float h, float d, Material metalMat, Material concreteMat)
        {
            JaipurWorldBuilder.CreateBox(root, "Bay", new Vector3(0, h * 0.5f, 0), new Vector3(w, h, d), metalMat, true);
            JaipurWorldBuilder.CreateBox(root, "Gable", new Vector3(0, h + 1.1f, 0), new Vector3(w * 0.92f, 2.0f, d * 0.65f), metalMat, false);
            JaipurWorldBuilder.CreateBox(root, "Dock", new Vector3(0, 0.6f, d * 0.5f + 1.2f), new Vector3(w * 0.72f, 1.1f, 2.4f), concreteMat, false);
        }

        private static void BuildRuralHome(Transform root, float w, float h, float d, Material wallMat, Material trimMat, System.Random rng)
        {
            JaipurWorldBuilder.CreateBox(root, "Hut", new Vector3(0, h * 0.5f, 0), new Vector3(w, h, d), wallMat, true);
            JaipurWorldBuilder.CreateBox(root, "Courtyard", new Vector3(0, 0.55f, d * 0.5f + 2.6f), new Vector3(w * 1.1f, 1.1f, 0.35f), trimMat, false);
        }

        public static void BuildChhatri(Transform parent, Vector3 localPos, float scale, Material pinkMat, Material trimMat)
        {
            var masonryMat = ProceduralTextureLibrary.PinkSandstonePlaster();
            var sandstoneDome = ProceduralTextureLibrary.Solid("chhatri_dome", new Color(0.84f, 0.60f, 0.50f), 0.22f);
            var goldFinial = ProceduralTextureLibrary.Solid("chhatri_kalash", new Color(0.92f, 0.72f, 0.22f), 0.72f, 0.75f);

            var g = new GameObject("Chhatri");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            float r = 0.82f * scale;
            for (int i = 0; i < 4; i++)
            {
                float sx = (i % 2 == 0 ? -1 : 1) * r * 0.75f;
                float sz = (i < 2 ? -1 : 1) * r * 0.75f;
                JaipurWorldBuilder.CreateBox(g.transform, $"Pillar_{i}", new Vector3(sx, 1.05f * scale, sz), new Vector3(0.22f * scale, 2.1f * scale, 0.22f * scale), masonryMat, false);
            }
            JaipurWorldBuilder.CreateBox(g.transform, "Eave", new Vector3(0, 2.15f * scale, 0), new Vector3(2.25f * scale, 0.22f * scale, 2.25f * scale), trimMat, false);
            JaipurWorldBuilder.CreateBox(g.transform, "Drum", new Vector3(0, 2.42f * scale, 0), new Vector3(1.55f * scale, 0.38f * scale, 1.55f * scale), masonryMat, false);

            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = "Dome";
            dome.transform.SetParent(g.transform, false);
            dome.transform.localPosition = new Vector3(0, 2.68f * scale, 0);
            dome.transform.localScale = new Vector3(1.48f * scale, 1.38f * scale, 1.48f * scale);
            dome.GetComponent<Renderer>().sharedMaterial = sandstoneDome;
            Object.DestroyImmediate(dome.GetComponent<Collider>());

            JaipurWorldBuilder.CreateBox(g.transform, "Kalash", new Vector3(0, 3.55f * scale, 0), new Vector3(0.14f * scale, 0.45f * scale, 0.14f * scale), goldFinial, false);
        }

        /// <summary>
        /// Carved terracotta-pink Ram Niwas Garden boundary wall with clean sandstone masonry,
        /// recessed arches, white trim, top merlons, and natural bougainvillea vines draped atop the wall.
        /// </summary>
        public static GameObject CreateRamNiwasWallSegment(Transform parent, Vector3 pos, float yawDeg, float length, Material pinkWall, Material trimMat, Material bougMat, bool withPavilion)
        {
            var masonry = ProceduralTextureLibrary.PinkSandstonePlaster();
            var g = new GameObject("RamNiwasHeritageWall");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, yawDeg, 0);

            JaipurWorldBuilder.CreateBox(g.transform, "WallBase", new Vector3(0, 1.65f, 0), new Vector3(length, 3.3f, 0.65f), masonry, true);
            JaipurWorldBuilder.CreateBox(g.transform, "TopCornice", new Vector3(0, 3.42f, 0), new Vector3(length + 0.1f, 0.28f, 0.85f), trimMat, false);

            int bays = Mathf.Max(4, Mathf.RoundToInt(length / 3.8f));
            var nicheMat = ProceduralTextureLibrary.Solid("wall_niche_warm", new Color(0.66f, 0.42f, 0.35f), 0.16f);
            var softTrim = ProceduralTextureLibrary.Solid("wall_sandstone_trim", new Color(0.92f, 0.86f, 0.79f), 0.18f);
            for (int i = 0; i < bays; i++)
            {
                float bx = Mathf.Lerp(-length * 0.44f, length * 0.44f, (float)i / Mathf.Max(1, bays - 1));
                JaipurWorldBuilder.CreateBox(g.transform, $"PanelFrame_{i}", new Vector3(bx, 1.68f, -0.30f), new Vector3(2.4f, 2.2f, 0.10f), softTrim, false);
                JaipurWorldBuilder.CreateBox(g.transform, $"Niche_{i}", new Vector3(bx, 1.68f, -0.33f), new Vector3(2.1f, 1.92f, 0.10f), nicheMat, false);
                JaipurWorldBuilder.CreateBox(g.transform, $"Merlon_{i}", new Vector3(bx, 3.72f, 0), new Vector3(0.75f, 0.42f, 0.32f), masonry, false);
            }

            if (withPavilion)
            {
                // Grand arched gatehouse pavilion matching reference image
                JaipurWorldBuilder.CreateBox(g.transform, "PavilionMass", new Vector3(0, 2.6f, -0.45f), new Vector3(6.2f, 5.2f, 2.2f), masonry, false);
                JaipurWorldBuilder.CreateBox(g.transform, "PavilionArchHollow", new Vector3(0, 1.9f, -1.25f), new Vector3(3.2f, 3.6f, 0.8f), nicheMat, false);
                JaipurWorldBuilder.CreateBox(g.transform, "PavilionEave", new Vector3(0, 5.3f, -0.45f), new Vector3(6.8f, 0.32f, 2.7f), trimMat, false);
                BuildChhatri(g.transform, new Vector3(0, 5.45f, -0.45f), 1.35f, masonry, trimMat);
            }

            // Grounded cascading bougainvillea along the top of the wall near pavilions
            if (withPavilion)
            {
                for (int k = 0; k < 2; k++)
                {
                    var card = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    card.name = $"Bougainvillea_{k}";
                    card.transform.SetParent(g.transform, false);
                    card.transform.localPosition = new Vector3(k == 0 ? -5.8f : 5.8f, 3.45f, -0.42f);
                    card.transform.localRotation = Quaternion.Euler(14f, k == 0 ? 22f : -22f, 0);
                    card.transform.localScale = new Vector3(3.8f, 2.1f, 1f);
                    card.GetComponent<Renderer>().sharedMaterial = bougMat;
                    Object.DestroyImmediate(card.GetComponent<Collider>());
                }
            }

            return g;
        }

        /// <summary>
        /// Low terracotta plinth + piers + ornate black wrought-iron park railings along Ram Niwas Garden.
        /// </summary>
        public static GameObject CreateRamNiwasParkFenceSegment(Transform parent, Vector3 pos, float length, Material pinkWall, Material trimMat, bool withChhatri)
        {
            var masonry = ProceduralTextureLibrary.PinkSandstonePlaster();
            var g = new GameObject("RamNiwasParkFence");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            var ironMat = ProceduralTextureLibrary.Solid("wrought_iron", new Color(0.08f, 0.09f, 0.11f), 0.55f, 0.72f);

            JaipurWorldBuilder.CreateBox(g.transform, "Plinth", new Vector3(0, 0.45f, 0), new Vector3(length, 0.90f, 0.48f), masonry, true);
            JaipurWorldBuilder.CreateBox(g.transform, "TopRail", new Vector3(0, 1.92f, 0), new Vector3(length, 0.08f, 0.10f), ironMat, false);

            int pickets = Mathf.Clamp(Mathf.RoundToInt(length * 1.1f), 8, 28);
            for (int i = 0; i < pickets; i++)
            {
                float px = Mathf.Lerp(-length * 0.48f, length * 0.48f, (float)i / (pickets - 1));
                var p = JaipurWorldBuilder.CreateBox(g.transform, $"P_{i}", new Vector3(px, 1.42f, 0), new Vector3(0.06f, 1.05f, 0.06f), ironMat, false);
                p.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            for (int p = -1; p <= 1; p++)
            {
                float px = p * (length * 0.46f);
                JaipurWorldBuilder.CreateBox(g.transform, $"Pier_{p}", new Vector3(px, 1.15f, 0), new Vector3(0.65f, 2.3f, 0.65f), masonry, false);
                JaipurWorldBuilder.CreateBox(g.transform, $"PierCap_{p}", new Vector3(px, 2.38f, 0), new Vector3(0.80f, 0.18f, 0.80f), trimMat, false);
            }
            if (withChhatri)
            {
                BuildChhatri(g.transform, new Vector3(0, 0.2f, -1.6f), 1.35f, masonry, trimMat);
            }
            return g;
        }

        /// <summary>
        /// Hero Neem/Ashoka roadside tree using branching trunk + 16 airy alpha-clipped foliage spray cards
        /// that cast crisp dappled sunlight shadows across the road and vehicles (zero spheres or ovals!).
        /// </summary>
        public static GameObject CreateLeafyNeemTree(Transform parent, Vector3 pos, float heightScale, Material trunkMat, Material leafMat, int seed)
        {
            var g = new GameObject("NeemTree");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            var rng = new System.Random(seed);

            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(g.transform, false);
            trunk.transform.localPosition = new Vector3(0, 2.1f * heightScale, 0);
            trunk.transform.localScale = new Vector3(0.42f * heightScale, 2.1f * heightScale, 0.42f * heightScale);
            trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;
            Object.DestroyImmediate(trunk.GetComponent<Collider>());

            for (int b = 0; b < 4; b++)
            {
                float ang = b * 90f + (float)rng.NextDouble() * 35f;
                var branch = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                branch.name = $"Branch_{b}";
                branch.transform.SetParent(g.transform, false);
                branch.transform.localPosition = new Vector3(Mathf.Cos(ang * Mathf.Deg2Rad) * 0.55f * heightScale, 3.9f * heightScale, Mathf.Sin(ang * Mathf.Deg2Rad) * 0.55f * heightScale);
                branch.transform.localRotation = Quaternion.Euler(26f, ang, 0);
                branch.transform.localScale = new Vector3(0.18f * heightScale, 0.95f * heightScale, 0.18f * heightScale);
                branch.GetComponent<Renderer>().sharedMaterial = trunkMat;
                Object.DestroyImmediate(branch.GetComponent<Collider>());
            }

            // 12 larger crossed feathery foliage spray cards (4 shadow-casting crown cards -> 65% less WebGL shadow cost!)
            for (int i = 0; i < 12; i++)
            {
                float a = i * (360f / 12f) + (float)rng.NextDouble() * 16f;
                float ringR = (i < 3 ? 0.45f : i < 8 ? 1.35f : 2.15f) * heightScale;
                float cy = (i < 3 ? 6.4f : i < 8 ? 5.3f : 4.35f) + ((float)rng.NextDouble() - 0.5f) * 0.45f;

                var card = GameObject.CreatePrimitive(PrimitiveType.Quad);
                card.name = $"FoliageCard_{i}";
                card.transform.SetParent(g.transform, false);
                card.transform.localPosition = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * ringR, cy * heightScale, Mathf.Sin(a * Mathf.Deg2Rad) * ringR);
                card.transform.localRotation = Quaternion.Euler(
                    ((float)rng.NextDouble() - 0.5f) * 65f,
                    i * 31f + (float)rng.NextDouble() * 20f,
                    ((float)rng.NextDouble() - 0.5f) * 40f);
                float cs = (3.3f + (float)rng.NextDouble() * 0.9f) * heightScale;
                card.transform.localScale = new Vector3(cs, cs, 1f);
                var mr = card.GetComponent<Renderer>();
                mr.sharedMaterial = leafMat;
                mr.shadowCastingMode = (i % 3 == 0)
                    ? UnityEngine.Rendering.ShadowCastingMode.TwoSided
                    : UnityEngine.Rendering.ShadowCastingMode.Off;
                Object.DestroyImmediate(card.GetComponent<Collider>());
            }

            return g;
        }

        public static GameObject CreateHeritageLamp(Transform parent, Vector3 pos, float yawDeg, Material ironMat, Material bulbMat, out Light nightLight)
        {
            var g = new GameObject("JaipurHeritageLamp");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, yawDeg, 0);

            JaipurWorldBuilder.CreateBox(g.transform, "Base", new Vector3(0, 0.4f, 0), new Vector3(0.45f, 0.8f, 0.45f), ironMat, false);
            JaipurWorldBuilder.CreateBox(g.transform, "Pole", new Vector3(0, 3.6f, 0), new Vector3(0.16f, 6.4f, 0.16f), ironMat, false);
            JaipurWorldBuilder.CreateBox(g.transform, "ScrollArm", new Vector3(0, 6.6f, 0.75f), new Vector3(0.10f, 0.12f, 1.5f), ironMat, false);
            JaipurWorldBuilder.CreateBox(g.transform, "LanternCap", new Vector3(0, 6.4f, 1.42f), new Vector3(0.44f, 0.16f, 0.44f), ironMat, false);
            JaipurWorldBuilder.CreateBox(g.transform, "LanternBulb", new Vector3(0, 6.08f, 1.42f), new Vector3(0.32f, 0.42f, 0.32f), bulbMat, false);

            var lGo = new GameObject("LampLight");
            lGo.transform.SetParent(g.transform, false);
            lGo.transform.localPosition = new Vector3(0, 5.9f, 1.42f);
            nightLight = lGo.AddComponent<Light>();
            nightLight.type = LightType.Point;
            nightLight.range = 28f;
            nightLight.intensity = 18f;
            nightLight.color = new Color(1.0f, 0.84f, 0.56f);
            nightLight.enabled = false;
            return g;
        }

        public static GameObject CreateUtilityPole(Transform parent, Vector3 pos, float yawDeg, Material concreteMat, Material wireMat, float spanToNext = 0f)
        {
            var g = new GameObject("UtilityPole");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, yawDeg, 0);

            JaipurWorldBuilder.CreateBox(g.transform, "ConcretePole", new Vector3(0, 3.8f, 0), new Vector3(0.24f, 7.6f, 0.24f), concreteMat, false);
            JaipurWorldBuilder.CreateBox(g.transform, "CrossArm", new Vector3(0, 7.2f, 0), new Vector3(1.8f, 0.12f, 0.14f), wireMat, false);

            if (spanToNext > 1f)
            {
                // Thin sagging overhead power wires
                for (int w = -1; w <= 1; w += 2)
                {
                    var lrGo = new GameObject($"PowerWire_{w}");
                    lrGo.transform.SetParent(g.transform, false);
                    var lr = lrGo.AddComponent<LineRenderer>();
                    lr.useWorldSpace = false;
                    lr.sharedMaterial = wireMat;
                    lr.startWidth = 0.045f;
                    lr.endWidth = 0.045f;
                    lr.positionCount = 7;
                    for (int s = 0; s <= 6; s++)
                    {
                        float t = s / 6f;
                        float sag = Mathf.Sin(t * Mathf.PI) * 0.65f;
                        lr.SetPosition(s, new Vector3(w * 0.72f, 7.25f - sag, t * spanToNext));
                    }
                    lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
            return g;
        }

        public static GameObject CreateVendorThela(Transform parent, Vector3 pos, float yawDeg, Material woodMat, Material clothMat)
        {
            var g = new GameObject("VendorThelaCart");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, yawDeg, 0);

            var ironMat = ProceduralTextureLibrary.Solid("thela_iron", new Color(0.18f, 0.19f, 0.21f), 0.5f, 0.6f);
            // Cart wooden deck & corner poles
            JaipurWorldBuilder.CreateBox(g.transform, "CartBed", new Vector3(0, 0.78f, 0), new Vector3(1.35f, 0.24f, 2.25f), woodMat, true);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    JaipurWorldBuilder.CreateBox(g.transform, "Pole", new Vector3(sx * 0.62f, 1.48f, sz * 1.02f), new Vector3(0.06f, 1.45f, 0.06f), ironMat, false);
                    var wh = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wh.name = "CartWheel";
                    wh.transform.SetParent(g.transform, false);
                    wh.transform.localPosition = new Vector3(sx * 0.72f, 0.36f, sz * 0.75f);
                    wh.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    wh.transform.localScale = new Vector3(0.72f, 0.05f, 0.72f);
                    wh.GetComponent<Renderer>().sharedMaterial = ironMat;
                    Object.DestroyImmediate(wh.GetComponent<Collider>());
                }
            }
            // Sloped awning & colorful fruit/spice display crates
            var roof = JaipurWorldBuilder.CreateBox(g.transform, "Awning", new Vector3(0, 2.22f, 0), new Vector3(1.65f, 0.08f, 2.55f), clothMat, false);
            roof.transform.localRotation = Quaternion.Euler(0, 0, 8f);
            JaipurWorldBuilder.CreateBox(g.transform, "CrateMango", new Vector3(0, 1.02f, -0.55f), new Vector3(0.9f, 0.28f, 0.65f), ProceduralTextureLibrary.Solid("crate_mango", new Color(0.94f, 0.68f, 0.14f), 0.22f), false);
            JaipurWorldBuilder.CreateBox(g.transform, "CrateApple", new Vector3(0, 1.02f, 0.22f), new Vector3(0.9f, 0.28f, 0.65f), ProceduralTextureLibrary.Solid("crate_apple", new Color(0.84f, 0.20f, 0.16f), 0.22f), false);
            JaipurWorldBuilder.CreateBox(g.transform, "CrateGreens", new Vector3(0, 1.02f, 0.85f), new Vector3(0.9f, 0.24f, 0.45f), ProceduralTextureLibrary.Solid("crate_green", new Color(0.24f, 0.62f, 0.22f), 0.22f), false);
            return g;
        }

        public static GameObject CreateBusShelter(Transform parent, Vector3 pos, float yawDeg, Material metalMat, Material roofMat, Material benchMat)
        {
            var g = new GameObject("BusShelter");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, yawDeg, 0);
            JaipurWorldBuilder.CreateBox(g.transform, "BackWall", new Vector3(0, 1.4f, -1.1f), new Vector3(6.4f, 2.8f, 0.18f), metalMat, true);
            JaipurWorldBuilder.CreateBox(g.transform, "Roof", new Vector3(0, 2.95f, 0), new Vector3(6.8f, 0.24f, 2.6f), roofMat, false);
            JaipurWorldBuilder.CreateBox(g.transform, "Bench", new Vector3(0, 0.55f, -0.55f), new Vector3(4.6f, 0.18f, 0.65f), benchMat, false);
            return g;
        }
    }
}
