#if UNITY_EDITOR
using BharatDrive.Core;
using UnityEditor;

namespace BharatDrive.Editor
{
    public static class GlbModelImporter
    {
        public static VehicleAssetRegistry BuildRegistryAndInspect()
        {
            BakeVehicleGLBs.BakeAll();
            return AssetDatabase.LoadAssetAtPath<VehicleAssetRegistry>("Assets/Settings/VehicleAssetRegistry.asset");
        }
    }
}
#endif
