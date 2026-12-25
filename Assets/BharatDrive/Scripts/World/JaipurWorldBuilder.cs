using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.World
{
    /// <summary>
    /// Builds the 4,000 m × 4,000 m Jaipur open world across all 8 interconnected districts:
    /// - Zero empty desert sand inside city blocks (street-edge 0.5m-1.2m setbacks + filled interiors)
    /// - 50/50 Pink Heritage & Modern Commercial architecture
    /// - High-res PBR asphalt (1024x1024, Aniso 16), double yellow centerlines, B&W curbs, tiled sidewalks
    /// - Alpha-clipped dappled-shadow Neem/Ashoka trees, Jaipur iron lamps, utility poles + wires, Thelas
    /// - Iconic Albert Hall, 5-story Hawa Mahal, City Palace, Hilltop Amber Fort, & Aravalli Ghat Pass
    /// </summary>
    public class JaipurWorldBuilder : MonoBehaviour
    {
        public Material RoadMat { get; private set; }
        public List<Vector3> SignalPositions => RoadNetwork.SignalIntersections;
        public List<Light> StreetLights { get; } = new();
        public List<GameObject> CollectibleCoins { get; } = new();

        private WorldChunkManager _chunks;

        public static Material MakeUrpMat(Color color, float smoothness = 0.22f, float metallic = 0f)
        {
            return ProceduralTextureLibrary.Solid($"solid_{ColorUtility.ToHtmlStringRGBA(color)}_{smoothness:F2}_{metallic:F2}", color, smoothness, metallic);
        }

        public void BuildCity()
        {
            _chunks = GetComponent<WorldChunkManager>() ?? gameObject.AddComponent<WorldChunkManager>();

            var root = new GameObject("JaipurCity4KM").transform;
            root.SetParent(transform);

            // Cached PBR & Alpha-Cutout Materials
            var urbanGroundMat = ProceduralTextureLibrary.UrbanBaseGround();
            var farmMat = ProceduralTextureLibrary.Farmland();
            var parkMat = ProceduralTextureLibrary.Solid("park_grass", new Color(0.24f, 0.40f, 0.19f), 0.12f);
            var parkingAsphaltMat = ProceduralTextureLibrary.Solid("parking_lot", new Color(0.28f, 0.29f, 0.31f), 0.24f);
            RoadMat = ProceduralTextureLibrary.Asphalt();
            var dividerMat = ProceduralTextureLibrary.ChevronDivider();
            var curbBWMat = ProceduralTextureLibrary.CurbBW();
            var sidewalkMat = ProceduralTextureLibrary.SidewalkPaving();
            var dashedLineMat = ProceduralTextureLibrary.DashedLaneLine();
            var yellowBoxMat = ProceduralTextureLibrary.YellowBoxGrid();
            var stripeWhite = ProceduralTextureLibrary.Solid("stripe_white", new Color(0.94f, 0.95f, 0.95f), 0.22f);
            var stripeYellow = ProceduralTextureLibrary.Solid("stripe_yellow", new Color(0.94f, 0.74f, 0.18f), 0.22f);
            var concreteMat = ProceduralTextureLibrary.Solid("concrete", new Color(0.76f, 0.74f, 0.70f), 0.20f);
            var fuelOrangeMat = ProceduralTextureLibrary.Solid("fuel_orange", new Color(0.94f, 0.44f, 0.12f), 0.35f);
            var pinkTrimMat = ProceduralTextureLibrary.Solid("pink_trim", new Color(0.96f, 0.93f, 0.89f), 0.18f);
            var ochreMat = ProceduralTextureLibrary.Solid("amber_ochre", new Color(0.84f, 0.67f, 0.46f), 0.18f);
            var rockMat = ProceduralTextureLibrary.AravalliRockScrub();
            var tankBlue = ProceduralTextureLibrary.Solid("sintex_blue", new Color(0.14f, 0.42f, 0.76f), 0.45f);
            var trunkMat = ProceduralTextureLibrary.Solid("tree_trunk", new Color(0.36f, 0.26f, 0.18f), 0.10f);
            var leafNeem = ProceduralTextureLibrary.FoliageLeafCluster("leaf_neem_alpha", new Color(0.36f, 0.62f, 0.22f), new Color(0.18f, 0.39f, 0.13f));
            var bougMat = ProceduralTextureLibrary.Bougainvillea();
            var ironMat = ProceduralTextureLibrary.Solid("heritage_iron", new Color(0.11f, 0.12f, 0.14f), 0.55f, 0.72f);
            var lampBulbMat = ProceduralTextureLibrary.Solid("lamp_bulb", new Color(1.0f, 0.90f, 0.68f), 0.4f, 0f, true);
            var wireMat = ProceduralTextureLibrary.Solid("power_wire", new Color(0.12f, 0.12f, 0.14f), 0.3f);
            var coinMat = ProceduralTextureLibrary.Solid("gold_coin", new Color(0.98f, 0.80f, 0.14f), 0.75f, 0.7f, true);

            // District PBR architectural materials (Pink Heritage + Modern Commercial + Residential + Industrial)
            var pinkHaveliMat = ProceduralTextureLibrary.Facade("pink_haveli", new Color(0.80f, 0.50f, 0.41f), new Color(0.96f, 0.92f, 0.88f), new Color(0.24f, 0.18f, 0.16f), 4, 3, true, 0.18f);
            var pinkShopMat = ProceduralTextureLibrary.Facade("pink_shop", new Color(0.76f, 0.44f, 0.36f), new Color(0.96f, 0.91f, 0.85f), new Color(0.22f, 0.16f, 0.14f), 3, 2, true, 0.20f);
            var modernCreamMat = ProceduralTextureLibrary.Facade("modern_cream", new Color(0.88f, 0.85f, 0.80f), new Color(0.45f, 0.48f, 0.52f), new Color(0.18f, 0.34f, 0.52f), 4, 5, false, 0.32f);
            var curtainGlassMat = ProceduralTextureLibrary.Facade("curtain_glass", new Color(0.14f, 0.28f, 0.44f), new Color(0.78f, 0.82f, 0.86f), new Color(0.08f, 0.18f, 0.30f), 6, 6, false, 0.86f);
            var vaishaliMat = ProceduralTextureLibrary.Facade("vaishali_apt", new Color(0.92f, 0.87f, 0.78f), new Color(0.70f, 0.60f, 0.50f), new Color(0.22f, 0.28f, 0.34f), 4, 3, false, 0.22f);
            var industrialMat = ProceduralTextureLibrary.CorrugatedMetal("sitapura_metal", new Color(0.56f, 0.62f, 0.68f));

            // Base 6.5 km × 6.5 km textured Jaipur city basin ground (extending past Aravalli ridges)
            CreateBox(root, "Ground_4KM", new Vector3(0, -0.5f, 0), new Vector3(6500, 1, 6500), urbanGroundMat);

            // District lush parks & rural farmland
            CreateBox(root, "VaishaliPark", new Vector3(-1000, 0.02f, 310), new Vector3(160, 0.08f, 130), parkMat, false);
            CreateBox(root, "RuralFarmlandW", new Vector3(-1400, 0.02f, 1180), new Vector3(950, 0.08f, 480), farmMat, false);
            CreateBox(root, "RuralFarmlandS", new Vector3(-1400, 0.02f, 760), new Vector3(620, 0.08f, 220), farmMat, false);

            // ---- 1. LANDMARKS & ARAVALLI MOUNTAIN PASS (replaces hill_1..4 with smooth Ghat spline) ----
            JaipurLandmarksBuilder.BuildAllLandmarksAndGhatPass(
                root,
                pinkHaveliMat, pinkTrimMat, modernCreamMat,
                ochreMat, rockMat, parkMat,
                trunkMat, leafNeem, bougMat,
                RoadMat, stripeWhite, stripeYellow, StreetLights);

            // ---- 2. ALL CONNECTED CITY & HIGHWAY ROAD SEGMENTS (Asphalt + Markings + B&W Curbs + Sidewalks) ----
            foreach (var r in RoadNetwork.Roads)
            {
                if (r.id.StartsWith("hill_")) continue; // Already built as smooth mountain pass
                BuildRoadSegment(root, r, RoadMat, dividerMat, curbBWMat, sidewalkMat, dashedLineMat, stripeWhite, stripeYellow);
            }

            // ---- 3. INTERSECTIONS: ZEBRA CROSSINGS, STOP LINES, ARROWS & YELLOW BOX GRIDS ----
            var arrowMat = ProceduralTextureLibrary.RoadArrow("road_arrow_white");
            foreach (var p in RoadNetwork.SignalIntersections)
            {
                // Seamless asphalt cross-box cover over intersection core + yellow criss-cross box grid
                var pad = CreateBox(root, "IntersectionAsphaltPad", p + new Vector3(0, 0.044f, 0), new Vector3(32f, 0.082f, 32f), RoadMat, false);
                var ybox = CreateBox(root, "YellowBox", p + new Vector3(0, 0.092f, 0), new Vector3(17f, 0.02f, 17f), yellowBoxMat, false);
                _chunks.RegisterObject(pad, p);
                _chunks.RegisterObject(ybox, p);

                for (int i = -3; i <= 3; i++)
                {
                    var z1 = CreateBox(root, "ZebraN", p + new Vector3(i * 1.9f, 0.095f, -15f), new Vector3(0.95f, 0.02f, 3.8f), stripeWhite, false);
                    var z2 = CreateBox(root, "ZebraS", p + new Vector3(i * 1.9f, 0.095f, 15f), new Vector3(0.95f, 0.02f, 3.8f), stripeWhite, false);
                    var z3 = CreateBox(root, "ZebraE", p + new Vector3(15f, 0.095f, i * 1.9f), new Vector3(3.8f, 0.02f, 0.95f), stripeWhite, false);
                    var z4 = CreateBox(root, "ZebraW", p + new Vector3(-15f, 0.095f, i * 1.9f), new Vector3(3.8f, 0.02f, 0.95f), stripeWhite, false);
                    _chunks.RegisterObject(z1, p); _chunks.RegisterObject(z2, p);
                    _chunks.RegisterObject(z3, p); _chunks.RegisterObject(z4, p);
                }

                // Stop lines & LHD painted directional arrows on all 4 approach arms
                var stopN = CreateBox(root, "StopN", p + new Vector3(-4.2f, 0.096f, -18.5f), new Vector3(6.8f, 0.02f, 0.65f), stripeWhite, false);
                var stopS = CreateBox(root, "StopS", p + new Vector3(4.2f, 0.096f, 18.5f), new Vector3(6.8f, 0.02f, 0.65f), stripeWhite, false);
                var stopE = CreateBox(root, "StopE", p + new Vector3(18.5f, 0.096f, 4.2f), new Vector3(0.65f, 0.02f, 6.8f), stripeWhite, false);
                var stopW = CreateBox(root, "StopW", p + new Vector3(-18.5f, 0.096f, -4.2f), new Vector3(0.65f, 0.02f, 6.8f), stripeWhite, false);

                var arrN = CreateBox(root, "ArrowN", p + new Vector3(-4.2f, 0.096f, -26f), new Vector3(2.2f, 0.02f, 4.2f), arrowMat, false);
                var arrS = CreateBox(root, "ArrowS", p + new Vector3(4.2f, 0.096f, 26f), new Vector3(2.2f, 0.02f, 4.2f), arrowMat, false);
                arrS.transform.localRotation = Quaternion.Euler(0, 180f, 0);
                var arrE = CreateBox(root, "ArrowE", p + new Vector3(26f, 0.096f, 4.2f), new Vector3(2.2f, 0.02f, 4.2f), arrowMat, false);
                arrE.transform.localRotation = Quaternion.Euler(0, 90f, 0);
                var arrW = CreateBox(root, "ArrowW", p + new Vector3(-26f, 0.096f, -4.2f), new Vector3(2.2f, 0.02f, 4.2f), arrowMat, false);
                arrW.transform.localRotation = Quaternion.Euler(0, -90f, 0);

                _chunks.RegisterObject(stopN, p); _chunks.RegisterObject(stopS, p);
                _chunks.RegisterObject(stopE, p); _chunks.RegisterObject(stopW, p);
                _chunks.RegisterObject(arrN, p); _chunks.RegisterObject(arrS, p);
                _chunks.RegisterObject(arrE, p); _chunks.RegisterObject(arrW, p);
            }

            // Showcase Ram Niwas Pedestrian Zebra Crossing directly ahead of Albert Hall approach (X = 228)
            for (int z = -5; z <= 5; z++)
            {
                if (z == 0) continue; // Keep double yellow centerline clean
                var rz = CreateBox(root, $"RamNiwasZebra_{z}", new Vector3(228f, 0.096f, z * 2.15f), new Vector3(4.2f, 0.02f, 1.05f), stripeWhite, false);
                _chunks.RegisterObject(rz, new Vector3(228f, 0, 0));
            }

            // ---- 4. FUEL STATIONS, GARAGE, BUS STATION, FLYOVER & TOLL PLAZA ----
            BuildFuelStation(root, new Vector3(95, 0, -55), fuelOrangeMat, concreteMat, curtainGlassMat);
            BuildFuelStation(root, new Vector3(-280, 0, 1525), fuelOrangeMat, concreteMat, curtainGlassMat);
            var gar = CreateBox(root, "JaipurMotorsGarage", new Vector3(-95, 4.2f, -55), new Vector3(24, 8.4f, 16), industrialMat);
            CreateBox(gar.transform, "Sign", new Vector3(0, 0.56f, 0.52f), new Vector3(0.9f, 0.14f, 0.04f), fuelOrangeMat, false);

            var hosp = CreateBox(root, "VaishaliHospital", new Vector3(-1420, 10, 360), new Vector3(34, 20, 24), curtainGlassMat);
            CreateBox(hosp.transform, "Cross", new Vector3(0, 0.35f, -0.52f), new Vector3(0.18f, 0.12f, 0.03f), ProceduralTextureLibrary.Solid("red_cross", Color.red, 0.4f, 0f, true), false);

            CreateBox(root, "TonkBusStationRoof", new Vector3(140, 6.2f, 740), new Vector3(38, 1.0f, 18), fuelOrangeMat, false);
            CreateBox(root, "TonkBusStationHall", new Vector3(140, 2.8f, 750), new Vector3(32, 5.6f, 8), modernCreamMat);

            CreateBox(root, "AjmerFlyoverDeck", new Vector3(0, 6.2f, 1600), new Vector3(180, 0.6f, 14), concreteMat);
            var rw = CreateBox(root, "FlyoverRampW", new Vector3(-135, 3.0f, 1600), new Vector3(92, 0.6f, 14), concreteMat);
            rw.transform.rotation = Quaternion.Euler(0, 0, Mathf.Rad2Deg * Mathf.Atan2(6.2f, 90f));
            var re = CreateBox(root, "FlyoverRampE", new Vector3(135, 3.0f, 1600), new Vector3(92, 0.6f, 14), concreteMat);
            re.transform.rotation = Quaternion.Euler(0, 0, -Mathf.Rad2Deg * Mathf.Atan2(6.2f, 90f));
            CreateBox(root, "FlyoverBarrierL", new Vector3(0, 7.0f, 1593.3f), new Vector3(180, 1.1f, 0.6f), dividerMat, false);
            CreateBox(root, "FlyoverBarrierR", new Vector3(0, 7.0f, 1606.7f), new Vector3(180, 1.1f, 0.6f), dividerMat, false);
            CreateBox(root, "TollCanopy", new Vector3(340, 6.8f, 1600), new Vector3(12, 1.4f, 38), fuelOrangeMat, false);
            CreateBox(root, "TollBoothL", new Vector3(340, 1.8f, 1591), new Vector3(4, 3.6f, 2), concreteMat);
            CreateBox(root, "TollBoothR", new Vector3(340, 1.8f, 1609), new Vector3(4, 3.6f, 2), concreteMat);

            CreateBox(root, "SitapuraWarehouseMain", new Vector3(1440, 6.5f, 620), new Vector3(48, 13, 28), industrialMat);
            CreateBox(root, "RuralDhaba", new Vector3(-1420, 2.8f, 1140), new Vector3(18, 5.6f, 12), pinkHaveliMat);
            CreateBox(root, "DhabaCanopy", new Vector3(-1420, 4.6f, 1131), new Vector3(20, 0.5f, 6), fuelOrangeMat, false);

            // ---- 5. DENSE STREET-EDGE JAIPUR ARCHITECTURE + FILLED INTERIOR BLOCKS (ZERO SAND GAPS!) ----
            var rng = new System.Random(2026);
            PopulateStreetEdgeBuildings(root, pinkHaveliMat, pinkShopMat, pinkTrimMat, modernCreamMat, curtainGlassMat, concreteMat, industrialMat, tankBlue, rng);
            PopulateInteriorUrbanBlocks(root, pinkHaveliMat, pinkShopMat, pinkTrimMat, modernCreamMat, curtainGlassMat, concreteMat, industrialMat, tankBlue, parkMat, parkingAsphaltMat, trunkMat, leafNeem, rng);

            // ---- 6. HERO ALPHA-CLIPPED NEEM TREES, HERITAGE LAMPS, UTILITY POLES & THELA CARTS ----
            PopulateRoadsideLife(root, trunkMat, leafNeem, ironMat, lampBulbMat, concreteMat, wireMat, rng);

            // ---- 7. MULTI-LAYERED ROCKY ARAVALLI RIDGES ----
            AravalliRidgeGenerator.BuildHorizonRidges(root);

            // 12 Collectible Gold Tokens
            Vector3[] coinSpots =
            {
                new(0, 1.5f, -480), new(120, 1.5f, -650), new(370, 1.5f, -45), new(-250, 1.5f, 0),
                new(-1000, 1.5f, 480), new(-1250, 1.5f, 200), new(0, 1.5f, 820), new(420, 1.5f, 820),
                new(0, 7.8f, 1600), new(1350, 1.5f, 420), new(-1420, 1.5f, 1080), new(1580, 57.5f, -1400)
            };
            for (int i = 0; i < coinSpots.Length; i++)
            {
                var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                coin.name = $"CollectibleCoin_{i}";
                coin.transform.SetParent(root);
                coin.transform.position = coinSpots[i];
                coin.transform.rotation = Quaternion.Euler(90, 0, 0);
                coin.transform.localScale = new Vector3(2.2f, 0.25f, 2.2f);
                coin.GetComponent<Renderer>().sharedMaterial = coinMat;
                DestroyImmediate(coin.GetComponent<Collider>());
                CollectibleCoins.Add(coin);
            }
        }

        private void BuildRoadSegment(
            Transform root, RoadSegmentDef r, Material roadMat, Material dividerMat,
            Material curbBWMat, Material sidewalkMat, Material dashedLineMat,
            Material stripeWhite, Material stripeYellow)
        {
            Vector3 delta = r.end - r.start;
            float len = delta.magnitude;
            Vector3 mid = (r.start + r.end) * 0.5f;
            Quaternion rot = Quaternion.LookRotation(delta.normalized, Vector3.up);
            Vector3 right = Vector3.Cross(Vector3.up, delta.normalized).normalized;

            // Tiled 1024x1024 PBR asphalt deck
            var segRoadMat = new Material(roadMat);
            segRoadMat.SetTextureScale("_BaseMap", new Vector2(Mathf.Max(1f, r.width / 10f), Mathf.Max(1f, len / 10f)));
            var deck = CreateBox(root, $"Road_{r.id}", mid + Vector3.up * 0.04f, new Vector3(r.width, 0.08f, len), segRoadMat, true);
            deck.transform.localRotation = rot;

            // Compute clean non-overlapping spans between perpendicular road intersections
            var segDir = delta.normalized;
            var gaps = new List<float> { 0f };
            foreach (var other in RoadNetwork.Roads)
            {
                if (other.id == r.id || other.id.StartsWith("hill_")) continue;
                Vector3 od = other.end - other.start;
                if (Mathf.Abs(Vector3.Dot(segDir, od.normalized)) > 0.7f) continue;
                Vector3 oNorm = Vector3.Cross(Vector3.up, od.normalized);
                float denom = Vector3.Dot(segDir, oNorm);
                if (Mathf.Abs(denom) < 0.05f) continue;
                float tHit = Vector3.Dot(other.start - r.start, oNorm) / denom;
                if (tHit > 0.5f && tHit < len - 0.5f)
                {
                    float crossW = other.width * 0.5f + 4.2f;
                    gaps.Add(Mathf.Max(0f, tHit - crossW));
                    gaps.Add(Mathf.Min(len, tHit + crossW));
                }
            }
            gaps.Add(len);
            var clearRanges = new List<(float a, float b)>();
            float cursor = 0f;
            var blocks = new List<(float s, float e)>();
            for (int gi = 1; gi < gaps.Count - 1; gi += 2)
                blocks.Add((gaps[gi], gaps[gi + 1]));
            blocks.Sort((x, y) => x.s.CompareTo(y.s));
            foreach (var blk in blocks)
            {
                if (blk.s > cursor + 1.5f) clearRanges.Add((cursor, blk.s));
                cursor = Mathf.Max(cursor, blk.e);
            }
            if (len > cursor + 1.5f) clearRanges.Add((cursor, len));

            foreach (var span in clearRanges)
            {
                float spanLen = span.b - span.a;
                Vector3 spanMid = r.start + segDir * ((span.a + span.b) * 0.5f);

                // Center divider: raised B&W concrete median OR double solid yellow centerline (never crossing intersections!)
                if (r.hasDivider)
                {
                    var segDivMat = new Material(dividerMat);
                    segDivMat.SetTextureScale("_BaseMap", new Vector2(1f, Mathf.Max(1f, spanLen * 0.35f)));
                    var div = CreateBox(root, $"Median_{r.id}_{span.a:F0}", spanMid + Vector3.up * 0.20f, new Vector3(0.75f, 0.24f, spanLen), segDivMat, true);
                    div.transform.localRotation = rot;
                }
                else
                {
                    var yL = CreateBox(root, $"DoubleYellowL_{r.id}_{span.a:F0}", spanMid - right * 0.14f + Vector3.up * 0.095f, new Vector3(0.13f, 0.02f, spanLen), stripeYellow, false);
                    var yR = CreateBox(root, $"DoubleYellowR_{r.id}_{span.a:F0}", spanMid + right * 0.14f + Vector3.up * 0.095f, new Vector3(0.13f, 0.02f, spanLen), stripeYellow, false);
                    yL.transform.localRotation = rot;
                    yR.transform.localRotation = rot;
                }

                // Edge yellow lines & multi-lane dashed white lines cleanly split between intersections
                float edgeOff = r.width * 0.5f - 0.55f;
                var eL = CreateBox(root, $"EdgeYellowL_{r.id}_{span.a:F0}", spanMid - right * edgeOff + Vector3.up * 0.095f, new Vector3(0.18f, 0.02f, spanLen), stripeYellow, false);
                var eR = CreateBox(root, $"EdgeYellowR_{r.id}_{span.a:F0}", spanMid + right * edgeOff + Vector3.up * 0.095f, new Vector3(0.18f, 0.02f, spanLen), stripeYellow, false);
                eL.transform.localRotation = rot;
                eR.transform.localRotation = rot;

                if (r.width >= 16f)
                {
                    var segDashMat = new Material(dashedLineMat);
                    segDashMat.SetTextureScale("_BaseMap", new Vector2(1f, Mathf.Max(1f, spanLen / 10f)));
                    float laneSplit = r.width * 0.25f;
                    var dL = CreateBox(root, $"DashL_{r.id}_{span.a:F0}", spanMid - right * laneSplit + Vector3.up * 0.096f, new Vector3(0.24f, 0.015f, spanLen), segDashMat, false);
                    var dR = CreateBox(root, $"DashR_{r.id}_{span.a:F0}", spanMid + right * laneSplit + Vector3.up * 0.096f, new Vector3(0.24f, 0.015f, spanLen), segDashMat, false);
                    dL.transform.localRotation = rot;
                    dR.transform.localRotation = rot;
                }

                if (r.hasSidewalk)
                {
                    float curbOff = r.width * 0.5f + 0.16f;
                    float swOff = r.width * 0.5f + 1.82f;

                    var segCurbMat = new Material(curbBWMat);
                    segCurbMat.SetTextureScale("_BaseMap", new Vector2(Mathf.Max(1f, spanLen * 0.35f), 1f));
                    var cL = CreateBox(root, $"CurbL_{r.id}_{span.a:F0}", spanMid - right * curbOff + Vector3.up * 0.12f, new Vector3(0.32f, 0.20f, spanLen), segCurbMat, false);
                    var cR = CreateBox(root, $"CurbR_{r.id}_{span.a:F0}", spanMid + right * curbOff + Vector3.up * 0.12f, new Vector3(0.32f, 0.20f, spanLen), segCurbMat, false);
                    cL.transform.localRotation = rot;
                    cR.transform.localRotation = rot;

                    var segSwMat = new Material(sidewalkMat);
                    segSwMat.SetTextureScale("_BaseMap", new Vector2(1.5f, Mathf.Max(1f, spanLen * 0.35f)));
                    var swL = CreateBox(root, $"SW_L_{r.id}_{span.a:F0}", spanMid - right * swOff + Vector3.up * 0.11f, new Vector3(3.0f, 0.18f, spanLen), segSwMat, false);
                    var swR = CreateBox(root, $"SW_R_{r.id}_{span.a:F0}", spanMid + right * swOff + Vector3.up * 0.11f, new Vector3(3.0f, 0.18f, spanLen), segSwMat, false);
                    swL.transform.localRotation = rot;
                    swR.transform.localRotation = rot;
                }
            }

            // Road end barricades where non-loop roads terminate
            var barMat = dividerMat;
            if (r.start.x <= -1800f || r.start.z <= -1040f)
                CreateBox(root, $"BarricadeStart_{r.id}", r.start + Vector3.up * 0.55f, new Vector3(r.width * 0.85f, 1.0f, 0.6f), barMat, true).transform.localRotation = rot;
            if (r.end.x >= 1800f)
                CreateBox(root, $"BarricadeEnd_{r.id}", r.end + Vector3.up * 0.55f, new Vector3(r.width * 0.85f, 1.0f, 0.6f), barMat, true).transform.localRotation = rot;
        }

        private void PopulateStreetEdgeBuildings(
            Transform root, Material pinkHaveli, Material pinkShop, Material trimMat,
            Material modernCream, Material curtainGlass, Material concreteMat, Material metalMat, Material tankMat, System.Random rng)
        {
            int idx = 0;
            foreach (var r in RoadNetwork.Roads)
            {
                if (!r.hasSidewalk || r.id.StartsWith("hill_")) continue;
                Vector3 delta = r.end - r.start;
                float len = delta.magnitude;
                Vector3 dir = delta.normalized;
                Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;
                float roadYaw = Quaternion.LookRotation(dir, Vector3.up).eulerAngles.y;

                // Snap buildings directly 0.8m behind the 3.0m sidewalk outer edge (zero sand gaps!)
                float lotStep = 24f;
                for (float dAlong = 28f; dAlong < len - 28f; dAlong += lotStep)
                {
                    Vector3 centerOnRoad = r.start + dir * dAlong;
                    if (IsNearCrossRoad(centerOnRoad, r, 26f)) continue;

                    for (int side = -1; side <= 1; side += 2)
                    {
                        // Leave Ram Niwas Showcase Corridor open for its dedicated Heritage Wall & Albert Hall Park
                        if (r.id == "mi_road" && centerOnRoad.x >= 75f && centerOnRoad.x <= 595f) continue;

                        float bWidth = 19f + (float)rng.NextDouble() * 3.5f;
                        float bDepth = 15f + (float)rng.NextDouble() * 5f;
                        // 50/50 Pink Heritage & Modern Commercial mix on MI Road & Tonk Road!
                        bool forceModern = (r.district == JaipurDistrict.MIRoad || r.district == JaipurDistrict.TonkRoad)
                            && ((idx + side) % 2 == 0);
                        float bHeight = forceModern
                            ? 14f + (float)rng.NextDouble() * 14f
                            : (r.district == JaipurDistrict.PinkCity ? 9.5f + (float)rng.NextDouble() * 5f : 9f + (float)rng.NextDouble() * 8f);

                        float lotOffset = r.width * 0.5f + 3.4f + 0.7f + bDepth * 0.5f;
                        Vector3 bPos = centerOnRoad + right * (side * lotOffset);
                        if (Vector2.Distance(new Vector2(bPos.x, bPos.z), new Vector2(120f, -669f)) < 46f) continue; // Hawa Mahal clearance
                        if (Vector2.Distance(new Vector2(bPos.x, bPos.z), new Vector2(-95f, -1105f)) < 68f) continue; // City Palace clearance
                        if (Vector2.Distance(new Vector2(bPos.x, bPos.z), new Vector2(370f, -82f)) < 95f) continue; // Albert Hall clearance
                        if (Vector2.Distance(new Vector2(bPos.x, bPos.z), new Vector2(95f, -55f)) < 32f) continue; // Fuel station
                        if (Vector2.Distance(new Vector2(bPos.x, bPos.z), new Vector2(-95f, -55f)) < 32f) continue; // Garage

                        // Rotate building +Z facade strictly toward the sidewalk!
                        float facingYaw = side > 0 ? roadYaw - 90f : roadYaw + 90f;
                        var b = JaipurBuildingFactory.CreateBuilding(
                            root, $"StreetBldg_{r.id}_{idx++}", r.district,
                            bPos, facingYaw, bWidth, bHeight, bDepth,
                            pinkHaveli, pinkShop, trimMat, modernCream, curtainGlass, concreteMat, metalMat, tankMat, forceModern, rng);
                        _chunks.RegisterObject(b, bPos);
                    }
                }
            }
        }

        private void PopulateInteriorUrbanBlocks(
            Transform root, Material pinkHaveli, Material pinkShop, Material trimMat,
            Material modernCream, Material curtainGlass, Material concreteMat, Material metalMat, Material tankMat,
            Material parkMat, Material parkingMat, Material trunkMat, Material leafMat, System.Random rng)
        {
            // Fill EVERY interior urban quadrant densely (58m step across central Jaipur -720..+720) -> ZERO desert sand!
            int bi = 0;
            for (float bx = -720f; bx <= 720f; bx += 58f)
            {
                for (float bz = -980f; bz <= 780f; bz += 58f)
                {
                    Vector3 p = new(bx, 0f, bz);
                    // Exclude Ram Niwas Garden park bounds & main roads / landmarks
                    if (bx >= 75f && bx <= 595f && bz >= -165f && bz <= 20f) continue;
                    if (IsNearAnyRoadOrLandmark(p, 35f)) continue;
                    var dist = RoadNetwork.GetDistrictAt(p);
                    if (dist == JaipurDistrict.AravalliHills || dist == JaipurDistrict.JaipurOutskirts) continue;

                    int kind = bi % 6;
                    if (kind == 5)
                    {
                        var park = CreateBox(root, $"BlockPark_{bi}", p + Vector3.up * 0.03f, new Vector3(46f, 0.08f, 44f), parkMat, false);
                        _chunks.RegisterObject(park, p);
                        var tree = JaipurBuildingFactory.CreateLeafyNeemTree(root, p + new Vector3(8f, 0, 6f), 1.0f, trunkMat, leafMat, 400 + bi);
                        _chunks.RegisterObject(tree, p);
                    }
                    else if (kind == 4)
                    {
                        var lot = CreateBox(root, $"ParkingPlaza_{bi}", p + Vector3.up * 0.03f, new Vector3(44f, 0.07f, 40f), parkingMat, false);
                        _chunks.RegisterObject(lot, p);
                    }
                    else
                    {
                        bool pinkZone = bz < -140f;
                        bool modern = !pinkZone && (dist == JaipurDistrict.MIRoad || dist == JaipurDistrict.TonkRoad || (bi % 2 == 0));
                        float h = modern ? 15f + (float)rng.NextDouble() * 15f : 9.5f + (float)rng.NextDouble() * 7f;
                        var b = JaipurBuildingFactory.CreateBuilding(
                            root, $"InfillBldg_{bi}", dist,
                            p, (bi % 4) * 90f, 36f, h, 30f,
                            pinkHaveli, pinkShop, trimMat, modernCream, curtainGlass, concreteMat, metalMat, tankMat, modern, rng);
                        _chunks.RegisterObject(b, p);
                    }
                    bi++;
                }
            }
        }

        private void PopulateRoadsideLife(
            Transform root, Material trunkMat, Material leafNeem, Material ironMat, Material bulbMat,
            Material concreteMat, Material wireMat, System.Random rng)
        {
            var woodMat = ProceduralTextureLibrary.Solid("stall_wood", new Color(0.45f, 0.28f, 0.16f), 0.18f);
            var clothA = ProceduralTextureLibrary.Solid("stall_cloth_a", new Color(0.90f, 0.34f, 0.16f), 0.16f);
            var clothB = ProceduralTextureLibrary.Solid("stall_cloth_b", new Color(0.16f, 0.56f, 0.34f), 0.16f);

            int seed = 100;
            foreach (var r in RoadNetwork.Roads)
            {
                if (!r.hasSidewalk || r.id.StartsWith("hill_")) continue;
                Vector3 delta = r.end - r.start;
                float len = delta.magnitude;
                Vector3 dir = delta.normalized;
                Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;
                float roadYaw = Quaternion.LookRotation(dir, Vector3.up).eulerAngles.y;

                // Alpha-clipped Neem trees every 22m along BOTH sidewalks + heritage lamps every 34m
                for (float d = 30f; d < len - 30f; d += 22f)
                {
                    Vector3 onRoad = r.start + dir * d;
                    if (IsNearCrossRoad(onRoad, r, 24f)) continue;

                    float treeOff = r.width * 0.5f + 2.35f;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 tPos = onRoad + right * (side * treeOff);
                        var tree = JaipurBuildingFactory.CreateLeafyNeemTree(root, tPos, 0.92f + (seed % 3) * 0.12f, trunkMat, leafNeem, seed++);
                        _chunks.RegisterObject(tree, tPos);
                    }

                    // Heritage Jaipur iron streetlight every ~44m alternating sides
                    if (seed % 2 == 0)
                    {
                        int lSide = (seed % 4 == 0) ? 1 : -1;
                        Vector3 lPos = onRoad + right * (lSide * (r.width * 0.5f + 1.25f));
                        float lYaw = lSide > 0 ? roadYaw - 90f : roadYaw + 90f;
                        var lamp = JaipurBuildingFactory.CreateHeritageLamp(root, lPos, lYaw, ironMat, bulbMat, out Light nl);
                        StreetLights.Add(nl);
                        _chunks.RegisterObject(lamp, lPos);
                    }

                    // Utility poles + sagging wires along right edge every 44m in residential/market avenues
                    if (seed % 3 == 0 && (r.district == JaipurDistrict.PinkCity || r.district == JaipurDistrict.VaishaliNagar || r.id == "mi_road"))
                    {
                        Vector3 pPos = onRoad - right * (r.width * 0.5f + 1.45f);
                        var pole = JaipurBuildingFactory.CreateUtilityPole(root, pPos, roadYaw, concreteMat, wireMat, d + 44f < len - 30f ? 22f : 0f);
                        _chunks.RegisterObject(pole, pPos);
                    }

                    // Detailed Thela vendor carts neatly on Pink City / Ram Niwas sidewalks
                    if (seed % 5 == 0 && (r.district == JaipurDistrict.PinkCity || r.id == "mi_road"))
                    {
                        Vector3 cPos = onRoad + right * (r.width * 0.5f + 2.1f);
                        var cart = JaipurBuildingFactory.CreateVendorThela(root, cPos, roadYaw + 90f, woodMat, (seed % 2 == 0) ? clothA : clothB);
                        _chunks.RegisterObject(cart, cPos);
                    }
                }
            }

            var bs1 = JaipurBuildingFactory.CreateBusShelter(root, new Vector3(-240, 0.16f, -18f), 0f, concreteMat, ProceduralTextureLibrary.Solid("bs_roof", new Color(0.92f, 0.44f, 0.12f), 0.3f), woodMat);
            var bs2 = JaipurBuildingFactory.CreateBusShelter(root, new Vector3(610, 0.16f, 18f), 180f, concreteMat, ProceduralTextureLibrary.Solid("bs_roof", new Color(0.92f, 0.44f, 0.12f), 0.3f), woodMat);
            _chunks.RegisterObject(bs1, bs1.transform.position);
            _chunks.RegisterObject(bs2, bs2.transform.position);
        }

        private static bool IsNearCrossRoad(Vector3 p, RoadSegmentDef self, float tol)
        {
            foreach (var r in RoadNetwork.Roads)
            {
                if (r.id == self.id) continue;
                Vector3 ab = r.end - r.start;
                float lenSq = ab.sqrMagnitude;
                if (lenSq < 1f) continue;
                float t = Mathf.Clamp01(Vector3.Dot(p - r.start, ab) / lenSq);
                Vector3 proj = r.start + ab * t;
                if (Vector2.Distance(new Vector2(p.x, p.z), new Vector2(proj.x, proj.z)) < tol)
                    return true;
            }
            return false;
        }

        private static bool IsNearAnyRoadOrLandmark(Vector3 p, float roadTol)
        {
            foreach (var r in RoadNetwork.Roads)
            {
                Vector3 ab = r.end - r.start;
                float lenSq = ab.sqrMagnitude;
                if (lenSq < 1f) continue;
                float t = Mathf.Clamp01(Vector3.Dot(p - r.start, ab) / lenSq);
                Vector3 proj = r.start + ab * t;
                if (Vector2.Distance(new Vector2(p.x, p.z), new Vector2(proj.x, proj.z)) < roadTol)
                    return true;
            }
            foreach (var lm in RoadNetwork.Landmarks)
            {
                if (Vector2.Distance(new Vector2(p.x, p.z), new Vector2(lm.position.x, lm.position.z)) < 85f)
                    return true;
            }
            return false;
        }

        private void BuildFuelStation(Transform root, Vector3 pos, Material orange, Material concrete, Material glass)
        {
            CreateBox(root, "FuelCanopy", pos + new Vector3(0, 5.2f, 0), new Vector3(22, 0.9f, 14), orange, false);
            CreateBox(root, "FuelOffice", pos + new Vector3(0, 2.4f, -10), new Vector3(16, 4.8f, 6), glass);
            CreateBox(root, "FuelPillarL", pos + new Vector3(-8, 2.6f, 0), new Vector3(0.8f, 5.2f, 0.8f), concrete);
            CreateBox(root, "FuelPillarR", pos + new Vector3(8, 2.6f, 0), new Vector3(0.8f, 5.2f, 0.8f), concrete);
        }

        public static GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool withCollider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!withCollider)
            {
                var c = go.GetComponent<Collider>();
                if (c != null) DestroyImmediate(c);
            }
            return go;
        }
    }
}
