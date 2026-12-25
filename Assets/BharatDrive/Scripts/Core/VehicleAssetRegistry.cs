using System;
using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.Core
{
    [Serializable]
    public class VehicleAssetEntry
    {
        public string id;
        public GameObject prefab;
        public int meshCount;
        public int materialCount;
    }

    public class VehicleAssetRegistry : ScriptableObject
    {
        public List<VehicleAssetEntry> entries = new();

        public static string ResolveAssetId(string vehicleId)
        {
            return vehicleId switch
            {
                "luxury_sedan" => "sedan",
                "supercar" => "sports",
                _ => vehicleId
            };
        }

        public GameObject GetPrefab(string vehicleId)
        {
            string mapped = ResolveAssetId(vehicleId);
            foreach (var e in entries)
            {
                if (string.Equals(e.id, mapped, StringComparison.OrdinalIgnoreCase) && e.prefab != null)
                    return e.prefab;
            }
            return null;
        }
    }
}
