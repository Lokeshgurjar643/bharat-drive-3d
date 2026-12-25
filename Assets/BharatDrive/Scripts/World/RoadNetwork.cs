using System;
using System.Collections.Generic;
using BharatDrive.Core;
using UnityEngine;

namespace BharatDrive.World
{
    public enum JaipurDistrict
    {
        PinkCity,
        MIRoad,
        VaishaliNagar,
        TonkRoad,
        JaipurHighway,
        IndustrialArea,
        JaipurOutskirts,
        AravalliHills
    }

    [Serializable]
    public class RoadSegmentDef
    {
        public string id;
        public string name;
        public JaipurDistrict district;
        public Vector3 start;
        public Vector3 end;
        public float width;
        public int lanesPerDir;
        public bool hasDivider;
        public bool hasSidewalk;
        public float speedLimitKmh;
    }

    [Serializable]
    public class LandmarkDef
    {
        public string id;
        public string name;
        public JaipurDistrict district;
        public Vector3 position;
        public string kind; // landmark, fuel, garage, hospital, toll, bus_station, viewpoint, collectible
    }

    /// <summary>
    /// Connected 4 km × 4 km (expandable to 8 km × 8 km) Jaipur road graph & landmark registry
    /// shared across JaipurWorldBuilder, Minimap/World Map UI, GPS routing, and AI traffic.
    /// </summary>
    public static class RoadNetwork
    {
        public const float WorldHalfExtent = 2000f; // 4,000 m × 4,000 m playable world

        public static readonly List<RoadSegmentDef> Roads = new()
        {
            // East–West Arterials (full 4 km connectivity)
            new() { id = "pink_bazaar", name = "Johari Bazaar / Hawa Mahal Rd", district = JaipurDistrict.PinkCity, start = new(-650, 0, -650), end = new(650, 0, -650), width = 16, lanesPerDir = 1, hasDivider = false, hasSidewalk = true, speedLimitKmh = 35 },
            new() { id = "pink_north", name = "City Palace Avenue", district = JaipurDistrict.PinkCity, start = new(-650, 0, -1050), end = new(650, 0, -1050), width = 16, lanesPerDir = 1, hasDivider = false, hasSidewalk = true, speedLimitKmh = 40 },
            new() { id = "mi_road", name = "Mirza Ismail (MI) Road", district = JaipurDistrict.MIRoad, start = new(-1850, 0, 0), end = new(1850, 0, 0), width = 26, lanesPerDir = 2, hasDivider = false, hasSidewalk = true, speedLimitKmh = 55 },
            new() { id = "vaishali_main", name = "Vaishali Nagar Boulevard", district = JaipurDistrict.VaishaliNagar, start = new(-1850, 0, 480), end = new(-600, 0, 480), width = 20, lanesPerDir = 2, hasDivider = true, hasSidewalk = true, speedLimitKmh = 50 },
            new() { id = "tonk_cross", name = "Tonk Road / JLN Link", district = JaipurDistrict.TonkRoad, start = new(-650, 0, 820), end = new(1850, 0, 820), width = 24, lanesPerDir = 2, hasDivider = true, hasSidewalk = true, speedLimitKmh = 65 },
            new() { id = "rural_track", name = "Bagru Village Road", district = JaipurDistrict.JaipurOutskirts, start = new(-1850, 0, 1080), end = new(-600, 0, 1080), width = 12, lanesPerDir = 1, hasDivider = false, hasSidewalk = false, speedLimitKmh = 40 },
            new() { id = "nh48_highway", name = "Jaipur Highway (NH-48)", district = JaipurDistrict.JaipurHighway, start = new(-1950, 0, 1600), end = new(1950, 0, 1600), width = 34, lanesPerDir = 3, hasDivider = true, hasSidewalk = false, speedLimitKmh = 100 },

            // North–South Spines connecting all 8 districts
            new() { id = "west_ring", name = "West Ring / Vaishali Rd", district = JaipurDistrict.VaishaliNagar, start = new(-1250, 0, -450), end = new(-1250, 0, 1600), width = 20, lanesPerDir = 2, hasDivider = true, hasSidewalk = true, speedLimitKmh = 60 },
            new() { id = "west_city", name = "Tripolia / Queens Rd", district = JaipurDistrict.PinkCity, start = new(-650, 0, -1050), end = new(-650, 0, 1600), width = 18, lanesPerDir = 1, hasDivider = false, hasSidewalk = true, speedLimitKmh = 50 },
            new() { id = "central_tonk", name = "Tonk Road (Central Spine)", district = JaipurDistrict.TonkRoad, start = new(0, 0, -1050), end = new(0, 0, 1600), width = 28, lanesPerDir = 2, hasDivider = true, hasSidewalk = true, speedLimitKmh = 70 },
            new() { id = "east_city", name = "Ghat Gate / JLN Marg", district = JaipurDistrict.MIRoad, start = new(650, 0, -1400), end = new(650, 0, 1600), width = 22, lanesPerDir = 2, hasDivider = true, hasSidewalk = true, speedLimitKmh = 65 },
            new() { id = "sitapura_spine", name = "Sitapura Industrial Rd", district = JaipurDistrict.IndustrialArea, start = new(1350, 0, 0), end = new(1350, 0, 1600), width = 22, lanesPerDir = 2, hasDivider = true, hasSidewalk = false, speedLimitKmh = 60 },

            // Scenic Curved Aravalli Hill Road (District 8)
            new() { id = "hill_1", name = "Aravalli Climb East", district = JaipurDistrict.AravalliHills, start = new(650, 0, -650), end = new(1150, 26, -980), width = 14, lanesPerDir = 1, hasDivider = false, hasSidewalk = false, speedLimitKmh = 45 },
            new() { id = "hill_2", name = "Aravalli Ridge Drive", district = JaipurDistrict.AravalliHills, start = new(1150, 26, -980), end = new(1580, 38, -1380), width = 14, lanesPerDir = 1, hasDivider = false, hasSidewalk = false, speedLimitKmh = 45 },
            new() { id = "hill_3", name = "Nahargarh Viewpoint Loop", district = JaipurDistrict.AravalliHills, start = new(1580, 38, -1380), end = new(1100, 18, -1580), width = 14, lanesPerDir = 1, hasDivider = false, hasSidewalk = false, speedLimitKmh = 40 },
            new() { id = "hill_4", name = "Aravalli Descent North", district = JaipurDistrict.AravalliHills, start = new(1100, 18, -1580), end = new(650, 0, -1400), width = 14, lanesPerDir = 1, hasDivider = false, hasSidewalk = false, speedLimitKmh = 45 }
        };

        public static readonly List<Vector3> SignalIntersections = new()
        {
            new(0, 0, -650),   // Badi Chaupar
            new(0, 0, 0),      // MI Road Central
            new(-650, 0, 0),   // Panch Batti / West
            new(650, 0, 0),    // Ghat Gate / MI East
            new(0, 0, 820),    // Tonk Road Junction
            new(-1250, 0, 480),// Vaishali Nagar Circle
            new(650, 0, 820),  // JLN Marg Crossing
            new(1350, 0, 820)  // Sitapura Hub
        };

        public static readonly List<LandmarkDef> Landmarks = new()
        {
            new() { id = "albert_hall", name = "Albert Hall Museum (Ram Niwas)", district = JaipurDistrict.MIRoad, position = new(370, 0, -82), kind = "landmark" },
            new() { id = "hawa_mahal", name = "Hawa Mahal", district = JaipurDistrict.PinkCity, position = new(120, 0, -669), kind = "landmark" },
            new() { id = "city_palace", name = "City Palace (Chandra Mahal)", district = JaipurDistrict.PinkCity, position = new(-95, 0, -1105), kind = "landmark" },
            new() { id = "amber_fort", name = "Amber Fort (Amer)", district = JaipurDistrict.AravalliHills, position = new(1320, 38, -1120), kind = "landmark" },
            new() { id = "badi_chaupar", name = "Badi Chaupar", district = JaipurDistrict.PinkCity, position = new(0, 0, -650), kind = "landmark" },
            new() { id = "fuel_mi", name = "Bharat Fuel Station (MI Rd)", district = JaipurDistrict.MIRoad, position = new(95, 0, -55), kind = "fuel" },
            new() { id = "garage_mi", name = "Jaipur Motors Garage", district = JaipurDistrict.MIRoad, position = new(-95, 0, -55), kind = "garage" },
            new() { id = "vaishali_park", name = "Vaishali Central Park", district = JaipurDistrict.VaishaliNagar, position = new(-1000, 0, 310), kind = "landmark" },
            new() { id = "vaishali_hosp", name = "Jaipur Metro Hospital", district = JaipurDistrict.VaishaliNagar, position = new(-1420, 0, 360), kind = "hospital" },
            new() { id = "tonk_bus", name = "Tonk Road Bus Station", district = JaipurDistrict.TonkRoad, position = new(140, 0, 740), kind = "bus_station" },
            new() { id = "fuel_tonk", name = "NH-48 Highway Fuel", district = JaipurDistrict.JaipurHighway, position = new(-280, 0, 1525), kind = "fuel" },
            new() { id = "toll_nh48", name = "Jaipur Toll Plaza", district = JaipurDistrict.JaipurHighway, position = new(340, 0, 1600), kind = "toll" },
            new() { id = "sitapura_hub", name = "Sitapura Cargo Depot", district = JaipurDistrict.IndustrialArea, position = new(1440, 0, 620), kind = "landmark" },
            new() { id = "rural_dhaba", name = "Jaipur Rural Dhaba", district = JaipurDistrict.JaipurOutskirts, position = new(-1420, 0, 1140), kind = "landmark" },
            new() { id = "aravalli_view", name = "Nahargarh Ghat Viewpoint", district = JaipurDistrict.AravalliHills, position = new(1580, 56, -1400), kind = "viewpoint" }
        };

        /// <summary>
        /// Directed junction connectivity: for a road segment endpoint (reaching end/start),
        /// returns candidate next (segmentId, forwardDirection) pairs so traffic AI turns
        /// naturally Left, Right, or Straight across Jaipur intersections.
        /// </summary>
        public static List<(RoadSegmentDef seg, bool forward)> GetNextSegments(RoadSegmentDef current, bool goingForward)
        {
            Vector3 exitPt = goingForward ? current.end : current.start;
            Vector3 curDir = ((goingForward ? current.end : current.start) - (goingForward ? current.start : current.end)).normalized;
            var options = new List<(RoadSegmentDef, bool)>();

            // Check intersections along or at endpoints of other roads
            foreach (var r in Roads)
            {
                if (r.id == current.id) continue;
                // Endpoint-to-endpoint or T-junction intersection proximity check
                if (IsPointOnSegment(exitPt, r.start, r.end, 18f))
                {
                    if (Vector3.Distance(exitPt, r.end) > 25f)
                        options.Add((r, true));
                    if (Vector3.Distance(exitPt, r.start) > 25f)
                        options.Add((r, false));
                }
            }

            // Prefer intermediate cross-streets where signal intersections sit
            if (options.Count == 0)
            {
                options.Add((current, !goingForward)); // Safe U-turn at outer highway/village edge
            }
            return options;
        }

        public static RoadSegmentDef FindById(string id)
        {
            foreach (var r in Roads) if (r.id == id) return r;
            return Roads[0];
        }

        private static bool IsPointOnSegment(Vector3 p, Vector3 a, Vector3 b, float tol)
        {
            Vector3 ab = b - a;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 0.01f) return false;
            float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / lenSq);
            Vector3 proj = a + ab * t;
            return Vector3.Distance(new Vector3(p.x, 0, p.z), new Vector3(proj.x, 0, proj.z)) <= tol;
        }

        public static JaipurDistrict GetDistrictAt(Vector3 pos)
        {
            if (pos.x > 650 && pos.z < -250) return JaipurDistrict.AravalliHills;
            if (pos.z > 1350) return JaipurDistrict.JaipurHighway;
            if (pos.x > 700) return JaipurDistrict.IndustrialArea;
            if (pos.x < -700 && pos.z > 820) return JaipurDistrict.JaipurOutskirts;
            if (pos.x < -700) return JaipurDistrict.VaishaliNagar;
            if (pos.z < -300) return JaipurDistrict.PinkCity;
            if (pos.z > 520) return JaipurDistrict.TonkRoad;
            return JaipurDistrict.MIRoad;
        }

        public static string DistrictDisplayName(JaipurDistrict d) => d switch
        {
            JaipurDistrict.PinkCity => "Pink City",
            JaipurDistrict.MIRoad => "MI Road",
            JaipurDistrict.VaishaliNagar => "Vaishali Nagar",
            JaipurDistrict.TonkRoad => "Tonk Road",
            JaipurDistrict.JaipurHighway => "Jaipur Highway (NH-48)",
            JaipurDistrict.IndustrialArea => "Industrial Area (Sitapura)",
            JaipurDistrict.JaipurOutskirts => "Jaipur Outskirts",
            JaipurDistrict.AravalliHills => "Aravalli Scenic Hills",
            _ => "Jaipur"
        };
    }
}
