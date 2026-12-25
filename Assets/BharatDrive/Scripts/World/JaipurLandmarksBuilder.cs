using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.World
{
    /// <summary>
    /// Builds the 4 multi-part modular Jaipur Heritage Landmarks + Ram Niwas Garden +
    /// Drivable Aravalli Ghat Mountain Pass (connecting Pink City / JLN Marg directly up to
    /// Maota Lake, Amber Fort, and the Nahargarh Viewpoint with smooth 6-9% spline grades).
    /// </summary>
    public static class JaipurLandmarksBuilder
    {
        public static void BuildAllLandmarksAndGhatPass(
            Transform root,
            Material pinkWall, Material trimMat, Material creamMat,
            Material ochreMat, Material rockMat, Material grassMat,
            Material treeTrunk, Material leafMat, Material bougMat,
            Material roadMat, Material stripeWhite, Material stripeYellow,
            List<Light> nightLights)
        {
            BuildRamNiwasAndAlbertHall(root, pinkWall, trimMat, creamMat, grassMat, treeTrunk, leafMat, bougMat, nightLights);
            BuildHawaMahal(root, pinkWall, trimMat, nightLights);
            BuildCityPalace(root, pinkWall, trimMat, creamMat, grassMat);
            BuildAmberFort(root, ochreMat, trimMat, creamMat, nightLights);
            BuildAravalliGhatMountainRoad(root, rockMat, roadMat, stripeWhite, stripeYellow, treeTrunk, leafMat);
        }

        private static void BuildRamNiwasAndAlbertHall(
            Transform root, Material pinkWall, Material trimMat, Material creamMat, Material grassMat,
            Material treeTrunk, Material leafMat, Material bougMat, List<Light> nightLights)
        {
            // Ram Niwas Garden park south (-Z) of MI Road East (x = 90..580)
            var masonry = ProceduralTextureLibrary.PinkSandstonePlaster();
            var garden = new GameObject("RamNiwasGardenAndAlbertHall").transform;
            garden.SetParent(root, false);

            JaipurWorldBuilder.CreateBox(garden, "ParkLawn", new Vector3(335f, 0.04f, -88f), new Vector3(480f, 0.08f, 145f), grassMat, false);
            var walkMat = ProceduralTextureLibrary.SidewalkPaving();
            JaipurWorldBuilder.CreateBox(garden, "ParkPathMain", new Vector3(325f, 0.09f, -38f), new Vector3(14f, 0.08f, 44f), walkMat, false);
            JaipurWorldBuilder.CreateBox(garden, "ParkPromenade", new Vector3(325f, 0.09f, -34f), new Vector3(180f, 0.08f, 8f), walkMat, false);

            // Showcase Left-Side (+Z) Pink Heritage Boundary Wall & Right-Side (-Z) Wrought-Iron Park Fence along MI Road East
            for (float x = 86f; x <= 575f; x += 28f)
            {
                bool pav = ((int)(x - 86f) % 84) < 28;
                JaipurBuildingFactory.CreateRamNiwasWallSegment(garden, new Vector3(x, 0f, 16.8f), 0f, 28f, masonry, trimMat, bougMat, pav);
                JaipurBuildingFactory.CreateRamNiwasParkFenceSegment(garden, new Vector3(x, 0f, -16.8f), 28f, masonry, trimMat, pav);
            }

            // Shade trees framing Ram Niwas Park without hiding Albert Hall facade
            for (int i = 0; i < 12; i++)
            {
                float tx = 135f + (i % 6) * 74f;
                float tz = i < 6 ? -26f : -124f;
                if (Mathf.Abs(tx - 325f) < 42f && tz > -60f) continue; // Keep clear sightline to Albert Hall dome!
                JaipurBuildingFactory.CreateLeafyNeemTree(garden, new Vector3(tx, 0f, tz), 1.15f, treeTrunk, leafMat, 700 + i);
            }

            // ---- ALBERT HALL MUSEUM (Prominent at 325, 0, -64 facing MI Road +Z) ----
            var ah = new GameObject("AlbertHallMuseum").transform;
            ah.SetParent(garden, false);
            ah.localPosition = new Vector3(325f, 0f, -64f);

            var sandstone = ProceduralTextureLibrary.Solid("albert_sandstone", new Color(0.84f, 0.67f, 0.56f), 0.22f);
            var warmArchBg = ProceduralTextureLibrary.Solid("albert_arch_dark", new Color(0.32f, 0.22f, 0.19f), 0.18f);
            var goldFinial = ProceduralTextureLibrary.Solid("albert_kalash", new Color(0.92f, 0.72f, 0.22f), 0.72f, 0.75f);
            // Podium & multi-tiered Indo-Saracenic palace wings with arched facade bays
            JaipurWorldBuilder.CreateBox(ah, "Podium", new Vector3(0, 1.1f, 0), new Vector3(88f, 2.2f, 34f), trimMat, true);
            JaipurWorldBuilder.CreateBox(ah, "CentralHall", new Vector3(0, 8.8f, 0), new Vector3(32f, 13.5f, 24f), sandstone, true);
            JaipurWorldBuilder.CreateBox(ah, "UpperTower", new Vector3(0, 17.8f, 0), new Vector3(19f, 5.2f, 19f), masonry, false);
            JaipurWorldBuilder.CreateBox(ah, "UpperCornice", new Vector3(0, 20.4f, 0), new Vector3(20.6f, 0.5f, 20.6f), trimMat, false);
            JaipurWorldBuilder.CreateBox(ah, "WingL", new Vector3(-28f, 6.8f, 0), new Vector3(26f, 9.6f, 18f), pinkWall, true);
            JaipurWorldBuilder.CreateBox(ah, "WingR", new Vector3(28f, 6.8f, 0), new Vector3(26f, 9.6f, 18f), pinkWall, true);
            JaipurWorldBuilder.CreateBox(ah, "WingRoofL", new Vector3(-28f, 11.7f, 0), new Vector3(27f, 0.45f, 19f), trimMat, false);
            JaipurWorldBuilder.CreateBox(ah, "WingRoofR", new Vector3(28f, 11.7f, 0), new Vector3(27f, 0.45f, 19f), trimMat, false);
            // Grand Entrance Portico facing MI Road
            JaipurWorldBuilder.CreateBox(ah, "EntryPortico", new Vector3(0, 6.2f, 13.5f), new Vector3(14f, 10.2f, 5.5f), sandstone, false);
            JaipurWorldBuilder.CreateBox(ah, "EntryArch", new Vector3(0, 4.4f, 16.0f), new Vector3(6.8f, 6.4f, 0.9f), warmArchBg, false);

            // Recessed arched loggia gallery + colonnade piers across front facade
            JaipurWorldBuilder.CreateBox(ah, "ColonnadeShadow", new Vector3(0, 5.5f, 11.1f), new Vector3(76f, 6.8f, 0.6f), warmArchBg, false);
            for (int p = -17; p <= 17; p += 3)
            {
                JaipurWorldBuilder.CreateBox(ah, $"ArchPier_{p}", new Vector3(p * 2.15f, 5.8f, 11.6f), new Vector3(0.90f, 8.2f, 1.2f), trimMat, false);
            }

            // Grand Central Dome + Golden Kalash Spire + 6 ornate flanking Chhatri cupolas
            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = "CentralDome";
            dome.transform.SetParent(ah, false);
            dome.transform.localPosition = new Vector3(0, 23.2f, 0);
            dome.transform.localScale = new Vector3(14.5f, 13.0f, 14.5f);
            dome.GetComponent<Renderer>().sharedMaterial = sandstone;
            Object.DestroyImmediate(dome.GetComponent<Collider>());
            JaipurWorldBuilder.CreateBox(ah, "CentralKalash", new Vector3(0, 30.8f, 0), new Vector3(0.6f, 2.8f, 0.6f), goldFinial, false);

            JaipurBuildingFactory.BuildChhatri(ah, new Vector3(-9f, 20.6f, 7f), 1.4f, sandstone, trimMat);
            JaipurBuildingFactory.BuildChhatri(ah, new Vector3(9f, 20.6f, 7f), 1.4f, sandstone, trimMat);
            JaipurBuildingFactory.BuildChhatri(ah, new Vector3(-19f, 11.8f, 5f), 2.3f, masonry, trimMat);
            JaipurBuildingFactory.BuildChhatri(ah, new Vector3(19f, 11.8f, 5f), 2.3f, masonry, trimMat);
            JaipurBuildingFactory.BuildChhatri(ah, new Vector3(-37f, 11.8f, 2f), 2.0f, masonry, trimMat);
            JaipurBuildingFactory.BuildChhatri(ah, new Vector3(37f, 11.8f, 2f), 2.0f, masonry, trimMat);

            // Garden courtyard fountain & extra park trees framing Albert Hall lawn
            JaipurWorldBuilder.CreateBox(garden, "CourtyardBasin", new Vector3(325f, 0.35f, -34f), new Vector3(12f, 0.6f, 12f), trimMat, false);
            JaipurWorldBuilder.CreateBox(garden, "CourtyardWater", new Vector3(325f, 0.68f, -34f), new Vector3(9.5f, 0.1f, 9.5f), ProceduralTextureLibrary.Solid("fountain_water", new Color(0.20f, 0.48f, 0.64f), 0.90f), false);
        }

        private static void BuildHawaMahal(Transform root, Material pinkWall, Material trimMat, List<Light> nightLights)
        {
            var masonry = ProceduralTextureLibrary.PinkSandstonePlaster();
            // Authentic 5-story pyramidal stepped honeycomb facade on Pink City main road (120, 0, -669 facing +Z)
            var hm = new GameObject("HawaMahal").transform;
            hm.SetParent(root, false);
            hm.position = new Vector3(120f, 0f, -669f);

            var goldMat = ProceduralTextureLibrary.Solid("hawa_gold", new Color(0.94f, 0.74f, 0.22f), 0.72f, 0.75f);
            var darkWin = ProceduralTextureLibrary.Solid("hawa_jharokha_win", new Color(0.24f, 0.16f, 0.14f), 0.25f);

            float[] widths = { 46f, 40f, 32f, 24f, 16f };
            float[] heights = { 5.2f, 4.6f, 4.2f, 3.8f, 3.4f };
            float yCur = 0f;

            for (int tier = 0; tier < 5; tier++)
            {
                float w = widths[tier];
                float h = heights[tier];
                float d = 11f - tier * 1.4f;
                JaipurWorldBuilder.CreateBox(hm, $"TierMass_{tier}", new Vector3(0, yCur + h * 0.5f, 0), new Vector3(w, h, d), masonry, tier == 0);
                JaipurWorldBuilder.CreateBox(hm, $"TierTrim_{tier}", new Vector3(0, yCur + h, 0.1f), new Vector3(w + 0.5f, 0.35f, d + 0.5f), trimMat, false);

                // Projecting semi-octagonal jharokha honeycomb bays across each tier
                int bayCount = Mathf.Max(3, 9 - tier * 2);
                for (int b = 0; b < bayCount; b++)
                {
                    float bx = Mathf.Lerp(-w * 0.41f, w * 0.41f, bayCount == 1 ? 0.5f : (float)b / (bayCount - 1));
                    float bz = d * 0.5f + 0.75f;
                    JaipurWorldBuilder.CreateBox(hm, $"Bay_{tier}_{b}", new Vector3(bx, yCur + h * 0.48f, bz), new Vector3(2.3f, h * 0.68f, 1.5f), masonry, false);
                    JaipurWorldBuilder.CreateBox(hm, $"BayWin_{tier}_{b}", new Vector3(bx, yCur + h * 0.48f, bz + 0.72f), new Vector3(1.1f, h * 0.42f, 0.12f), darkWin, false);
                    // Curved bangaldar canopy + golden kalash finial
                    JaipurWorldBuilder.CreateBox(hm, $"Bangaldar_{tier}_{b}", new Vector3(bx, yCur + h * 0.88f, bz + 0.12f), new Vector3(2.6f, 0.42f, 1.85f), trimMat, false);
                    JaipurWorldBuilder.CreateBox(hm, $"Kalash_{tier}_{b}", new Vector3(bx, yCur + h * 0.98f + 0.25f, bz + 0.12f), new Vector3(0.18f, 0.45f, 0.18f), goldMat, false);
                }
                yCur += h;
            }
            JaipurBuildingFactory.BuildChhatri(hm, new Vector3(0, yCur + 0.1f, 0), 1.6f, masonry, trimMat);
        }

        private static void BuildCityPalace(Transform root, Material pinkWall, Material trimMat, Material creamMat, Material grassMat)
        {
            var cp = new GameObject("CityPalaceComplex").transform;
            cp.SetParent(root, false);
            cp.position = new Vector3(-95f, 0f, -1105f);

            // Courtyard lawn & outer fortified walls
            JaipurWorldBuilder.CreateBox(cp, "CourtyardGarden", new Vector3(0, 0.05f, 0), new Vector3(88f, 0.10f, 72f), grassMat, false);
            JaipurWorldBuilder.CreateBox(cp, "WallL", new Vector3(-34f, 5.5f, 35f), new Vector3(24f, 11f, 4f), pinkWall, true);
            JaipurWorldBuilder.CreateBox(cp, "WallR", new Vector3(34f, 5.5f, 35f), new Vector3(24f, 11f, 4f), pinkWall, true);
            JaipurWorldBuilder.CreateBox(cp, "VirendraPolGate", new Vector3(0, 10.5f, 35f), new Vector3(44f, 4.5f, 5f), trimMat, true);
            JaipurBuildingFactory.BuildChhatri(cp, new Vector3(-16f, 12.8f, 35f), 1.5f, pinkWall, trimMat);
            JaipurBuildingFactory.BuildChhatri(cp, new Vector3(16f, 12.8f, 35f), 1.5f, pinkWall, trimMat);

            // 7-story Chandra Mahal tiered royal pavilion
            for (int t = 0; t < 6; t++)
            {
                float s = 1f - t * 0.12f;
                Material m = t % 2 == 0 ? creamMat : pinkWall;
                JaipurWorldBuilder.CreateBox(cp, $"ChandraTier_{t}", new Vector3(0, t * 3.8f + 1.9f, -12f), new Vector3(30f * s, 3.6f, 22f * s), m, t == 0);
                JaipurWorldBuilder.CreateBox(cp, $"ChandraEave_{t}", new Vector3(0, (t + 1) * 3.8f, -12f), new Vector3(31.5f * s, 0.3f, 23.5f * s), trimMat, false);
            }
            JaipurBuildingFactory.BuildChhatri(cp, new Vector3(0, 22.8f, -12f), 2.1f, pinkWall, trimMat);
        }

        private static void BuildAmberFort(Transform root, Material ochreMat, Material trimMat, Material creamMat, List<Light> nightLights)
        {
            // Dramatic hilltop Rajput fort overlooking Maota Lake & northern Aravalli Ghat Pass
            var af = new GameObject("AmberFortComplex").transform;
            af.SetParent(root, false);
            af.position = new Vector3(1320f, 38f, -1120f);

            var waterMat = ProceduralTextureLibrary.Solid("maota_lake", new Color(0.14f, 0.36f, 0.52f), 0.90f, 0.25f);
            JaipurWorldBuilder.CreateBox(root, "MaotaLake", new Vector3(1130f, 0.12f, -1020f), new Vector3(180f, 0.2f, 140f), waterMat, false);

            // Terraced hilltop sandstone plateau & fortified rampart walls
            JaipurWorldBuilder.CreateBox(af, "HillFoundation", new Vector3(0, -19.5f, 0), new Vector3(130f, 39f, 110f), ochreMat, true);
            JaipurWorldBuilder.CreateBox(af, "LowerCourtyard", new Vector3(0, 2f, 18f), new Vector3(95f, 4f, 48f), ochreMat, true);
            JaipurWorldBuilder.CreateBox(af, "PalaceMain", new Vector3(0, 9f, -12f), new Vector3(72f, 12f, 36f), creamMat, true);
            JaipurWorldBuilder.CreateBox(af, "SurajPolGate", new Vector3(-22f, 7f, 38f), new Vector3(18f, 12f, 8f), trimMat, true);

            // 4 Bastion watchtowers with Chhatri cupolas
            Vector3[] bastions = { new(-46f, 0, 38f), new(46f, 0, 38f), new(-42f, 0, -34f), new(42f, 0, -34f) };
            for (int i = 0; i < bastions.Length; i++)
            {
                var cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cyl.name = $"Bastion_{i}";
                cyl.transform.SetParent(af, false);
                cyl.transform.localPosition = bastions[i] + Vector3.up * 8f;
                cyl.transform.localScale = new Vector3(11f, 8f, 11f);
                cyl.GetComponent<Renderer>().sharedMaterial = ochreMat;
                JaipurBuildingFactory.BuildChhatri(af, bastions[i] + Vector3.up * 16f, 2.2f, ochreMat, trimMat);
            }
        }

        private static void BuildAravalliGhatMountainRoad(
            Transform root, Material rockMat, Material roadMat, Material stripeWhite, Material stripeYellow,
            Material trunkMat, Material leafMat)
        {
            // Smooth continuous winding Ghat mountain road spline (<= 9% gradient) up to Amber Fort & Nahargarh Viewpoint
            Vector3[] waypoints =
            {
                new(650f,  0f,  -650f),
                new(880f,  10f, -770f),
                new(1080f, 22f, -920f),
                new(1260f, 36f, -1080f), // Amber Fort approach
                new(1460f, 48f, -1240f),
                new(1580f, 56f, -1400f), // Nahargarh Summit Overlook
                new(1360f, 38f, -1520f),
                new(1040f, 18f, -1560f),
                new(650f,  0f,  -1400f)
            };

            var passRoot = new GameObject("AravalliGhatMountainPass").transform;
            passRoot.SetParent(root, false);

            var stoneWallMat = ProceduralTextureLibrary.Solid("ghat_stone_wall", new Color(0.56f, 0.50f, 0.42f), 0.14f);
            float roadWidth = 14f;

            // Replace coarse straight hill segments in RoadNetwork with smooth spline sub-segments!
            RoadNetwork.Roads.RemoveAll(r => r.id.StartsWith("hill_"));

            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                Vector3 a = waypoints[i];
                Vector3 b = waypoints[i + 1];
                RoadNetwork.Roads.Add(new RoadSegmentDef
                {
                    id = $"hill_{i + 1}",
                    name = i == 3 ? "Amber Fort Ghat Climb" : i == 5 ? "Nahargarh Summit Pass" : "Aravalli Ghat Pass",
                    district = JaipurDistrict.AravalliHills,
                    start = a,
                    end = b,
                    width = roadWidth,
                    lanesPerDir = 1,
                    hasDivider = false,
                    hasSidewalk = false,
                    speedLimitKmh = 45f
                });

                Vector3 delta = b - a;
                float len = delta.magnitude;
                Vector3 mid = (a + b) * 0.5f;
                Quaternion rot = Quaternion.LookRotation(delta.normalized, Vector3.up);
                Vector3 right = Vector3.Cross(Vector3.up, delta.normalized).normalized;

                var segMat = new Material(roadMat);
                segMat.SetTextureScale("_BaseMap", new Vector2(1.5f, Mathf.Max(1f, len / 8f)));
                var deck = JaipurWorldBuilder.CreateBox(passRoot, $"GhatDeck_{i}", mid - Vector3.up * 0.25f, new Vector3(roadWidth, 0.6f, len + 2.5f), segMat, true);
                deck.transform.localRotation = rot;

                // Double yellow centerline + white shoulder lines
                var y1 = JaipurWorldBuilder.CreateBox(passRoot, $"GhatYL_{i}", mid - right * 0.14f + Vector3.up * 0.08f, new Vector3(0.14f, 0.03f, len), stripeYellow, false);
                var y2 = JaipurWorldBuilder.CreateBox(passRoot, $"GhatYR_{i}", mid + right * 0.14f + Vector3.up * 0.08f, new Vector3(0.14f, 0.03f, len), stripeYellow, false);
                y1.transform.localRotation = rot; y2.transform.localRotation = rot;

                // Stone cliff retaining wall on drop-off side + rock embankment underneath
                var parapet = JaipurWorldBuilder.CreateBox(passRoot, $"StoneWall_{i}", mid + right * (roadWidth * 0.5f + 0.35f) + Vector3.up * 0.55f, new Vector3(0.7f, 1.1f, len), stoneWallMat, true);
                parapet.transform.localRotation = rot;
                var cliff = JaipurWorldBuilder.CreateBox(passRoot, $"Embankment_{i}", mid - Vector3.up * (mid.y * 0.5f + 4f), new Vector3(roadWidth + 8f, mid.y + 8f, len + 3f), rockMat, false);
                cliff.transform.localRotation = rot;

                // Hillside scrub trees
                JaipurBuildingFactory.CreateLeafyNeemTree(passRoot, mid - right * (roadWidth * 0.7f), 0.9f, trunkMat, leafMat, 900 + i);
            }

            // Scenic summit overlook parking pad at Nahargarh Viewpoint (1580, 56, -1400)
            JaipurWorldBuilder.CreateBox(passRoot, "NahargarhOverlookPad", new Vector3(1595f, 55.8f, -1400f), new Vector3(38f, 0.6f, 28f), roadMat, true);
        }
    }
}
