using UnityEngine;

namespace BharatDrive.World
{
    /// <summary>
    /// Generates multi-layered rocky Aravalli mountain ridge geometry using ridged
    /// multifractal noise and blended sandstone-rock + olive-scrub textures, anchored
    /// deeply at Y = -25m so horizon ridges never clip or float.
    /// </summary>
    public static class AravalliRidgeGenerator
    {
        public static void BuildHorizonRidges(Transform parent)
        {
            var mat = ProceduralTextureLibrary.AravalliRockScrub();
            // Foreground rocky ridge strictly inside 4500m far plane & seated cleanly on ground skirt
            CreateRidgeLayer(parent, "AravalliInnerRidge", 1840f, 135f, 240f, 144, mat, 11f, -32f);
            // Midground mountain range
            CreateRidgeLayer(parent, "AravalliMidRidge", 2100f, 210f, 300f, 160, mat, 27f, -32f);
            // Distant atmospheric ridge silhouette
            CreateRidgeLayer(parent, "AravalliOuterRidge", 2380f, 285f, 360f, 160, mat, 53f, -32f);
        }

        private static void CreateRidgeLayer(
            Transform parent, string name, float radius, float maxHeight, float radialWidth,
            int segments, Material mat, float seedOffset, float baseAnchorY)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // 5 cross-section verts per radial slice: inner foot (-25m) -> lower slope -> crest -> back slope -> outer foot (-25m)
            const int cols = 5;
            int vertCount = segments * cols;
            var verts = new Vector3[vertCount];
            var uvs = new Vector2[vertCount];
            var tris = new int[segments * (cols - 1) * 6];

            for (int i = 0; i < segments; i++)
            {
                float a = (i / (float)segments) * Mathf.PI * 2f;
                Vector3 radial = new(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float u = i / (float)segments;

                // Ridged multifractal Perlin noise for craggy rocky Aravalli peaks
                float nx = Mathf.Cos(a) * 2.4f + seedOffset;
                float nz = Mathf.Sin(a) * 2.4f + seedOffset * 0.7f;
                float n1 = 1f - Mathf.Abs(Mathf.PerlinNoise(nx, nz) * 2f - 1f);
                float n2 = 1f - Mathf.Abs(Mathf.PerlinNoise(nx * 2.3f, nz * 2.3f) * 2f - 1f);
                float n3 = Mathf.PerlinNoise(nx * 5.1f, nz * 5.1f);
                float ridgeH = maxHeight * (0.28f + 0.42f * (n1 * n1) + 0.22f * n2 + 0.14f * n3);
                float crestJitter = (Mathf.PerlinNoise(nx * 3.1f, nz * 3.1f) - 0.5f) * radialWidth * 0.45f;

                Vector3 p0 = radial * (radius - radialWidth * 0.65f) + Vector3.up * baseAnchorY;
                Vector3 p1 = radial * (radius - radialWidth * 0.28f) + Vector3.up * (ridgeH * 0.46f);
                Vector3 p2 = radial * (radius + crestJitter) + Vector3.up * ridgeH;
                Vector3 p3 = radial * (radius + radialWidth * 0.34f) + Vector3.up * (ridgeH * 0.52f);
                Vector3 p4 = radial * (radius + radialWidth * 0.72f) + Vector3.up * baseAnchorY;

                int vi = i * cols;
                verts[vi + 0] = p0;
                verts[vi + 1] = p1;
                verts[vi + 2] = p2;
                verts[vi + 3] = p3;
                verts[vi + 4] = p4;

                for (int c = 0; c < cols; c++)
                    uvs[vi + c] = new Vector2(u * 10f, c / (float)(cols - 1));
            }

            int ti = 0;
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                for (int c = 0; c < cols - 1; c++)
                {
                    int a0 = i * cols + c;
                    int a1 = i * cols + c + 1;
                    int b0 = next * cols + c;
                    int b1 = next * cols + c + 1;

                    tris[ti++] = a0; tris[ti++] = a1; tris[ti++] = b1;
                    tris[ti++] = a0; tris[ti++] = b1; tris[ti++] = b0;
                }
            }

            var mesh = new Mesh { name = name };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mf.sharedMesh = mesh;
        }
    }
}
