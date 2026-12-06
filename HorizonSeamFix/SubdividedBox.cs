using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.Rendering;

namespace HorizonSeamFix
{
    internal static class SubdividedBox
    {
        // The light volume shader only draws faces wound opposite to Unity's built-in cube.
        public static Mesh Build(Bounds bounds, string name, int n)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();

            Vector3[] normals = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (Vector3 normal in normals)
            {
                Vector3 u = Mathf.Abs(normal.y) > 0.5f ? Vector3.right : Vector3.up;
                Vector3 v = Vector3.Cross(normal, u);
                int start = verts.Count;
                for (int j = 0; j <= n; j++)
                {
                    for (int i = 0; i <= n; i++)
                    {
                        Vector3 unit = normal * 0.5f + u * ((float)i / n - 0.5f) + v * ((float)j / n - 0.5f);
                        verts.Add(bounds.center + Vector3.Scale(unit, bounds.size));
                    }
                }
                for (int j = 0; j < n; j++)
                {
                    for (int i = 0; i < n; i++)
                    {
                        int a = start + j * (n + 1) + i;
                        int c = a + n + 1;
                        tris.AddRange(new[] { a, c, a + 1, a + 1, c, c + 1 });
                    }
                }
            }

            if (FacesOutward(verts, tris, bounds.center) == UnityCubeFacesOutward())
            {
                for (int k = 0; k < tris.Count; k += 3)
                {
                    (tris[k + 1], tris[k + 2]) = (tris[k + 2], tris[k + 1]);
                }
            }

            var mesh = new Mesh
            {
                name = name + " (subdivided)",
                indexFormat = IndexFormat.UInt32,
            };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.bounds = bounds;
            mesh.UploadMeshData(markNoLongerReadable: true);
            return mesh;
        }

        private static bool UnityCubeFacesOutward()
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh mesh = cube.GetComponent<MeshFilter>().sharedMesh;
            bool result = FacesOutward(mesh.vertices.ToList(), mesh.triangles.ToList(), mesh.bounds.center);
            Object.Destroy(cube);
            return result;
        }

        private static bool FacesOutward(List<Vector3> verts, List<int> tris, Vector3 center)
        {
            Vector3 a = verts[tris[0]], b = verts[tris[1]], c = verts[tris[2]];
            Vector3 centroid = (a + b + c) / 3f;
            return Vector3.Dot(Vector3.Cross(b - a, c - a), centroid - center) > 0f;
        }
    }
}
