#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace LLMController.Junkyard
{
    /// <summary>
    /// Generates procedural junkyard clutter meshes and replaces the primitive-mesh
    /// clutter objects in Junkyard.unity with real geometry. Run from:
    ///   Assets > Junkyard > Generate Junkyard Meshes
    /// </summary>
    public static class JunkyardProceduralMeshes
    {
        const string MeshDir = "Assets/Junkyard/Meshes";
        const string PrefabDir = "Assets/Junkyard/Prefabs";

        [MenuItem("Assets/Junkyard/Generate Junkyard Meshes")]
        public static void GenerateAll()
        {
            EnsureFolders();
            Debug.Log("[Junkyard] Generating procedural junk meshes...");

            // Barrels
            CreateOrReplaceMesh("Barrel_Metal", BuildCylinderMesh(1.0f, 1.2f, 32, wobble: 0.06f, noise: 0.08f));
            CreateOrReplaceMesh("Barrel_Rusted", BuildCylinderMesh(1.0f, 1.2f, 32, wobble: 0.07f, noise: 0.1f, tilt: 0.05f));
            CreateOrReplaceMesh("Barrel_Tipped", BuildCylinderMesh(1.0f, 1.2f, 24, wobble: 0.08f, noise: 0.1f, tilt: 1.2f));

            // Tires
            CreateOrReplaceMesh("Tire_Loose", BuildTorusMesh(0.55f, 0.18f, 24, 12));
            CreateOrReplaceMesh("Tire_Stack", BuildTorusMesh(0.55f, 0.22f, 24, 12, stack: true));
            CreateOrReplaceMesh("Tire_Rim", BuildTorusMesh(0.55f, 0.18f, 24, 12, rim: true));

            // Crates
            CreateOrReplaceMesh("Crate_Wooden", BuildCrateMesh(1.0f, 0.9f, 1.0f, bevel: 0.06f));
            CreateOrReplaceMesh("Crate_Metal", BuildCrateMesh(1.0f, 1.0f, 1.0f, bevel: 0.04f, metal: true));
            CreateOrReplaceMesh("Crate_Broken", BuildCrateMesh(1.0f, 0.9f, 1.0f, bevel: 0.08f, broken: true));

            // Pallets
            CreateOrReplaceMesh("Pallet_Flat", BuildPalletMesh(1.2f, 1.0f));
            CreateOrReplaceMesh("Pallet_Stack", BuildPalletMesh(1.2f, 1.0f, stack: true));

            // Fence
            CreateOrReplaceMesh("Fence_Post_Scrap", BuildFencePostMesh());
            CreateOrReplaceMesh("Fence_Rail_Welded", BuildFenceRailMesh());

            // Debris
            CreateOrReplaceMesh("Debris_Rubble", BuildDebrisRubbleMesh());
            CreateOrReplaceMesh("Debris_Sheet_Metal", BuildDebrisSheetMesh());
            CreateOrReplaceMesh("Debris_Pipe", BuildDebrisPipeMesh());
            CreateOrReplaceMesh("Debris_Planks", BuildDebrisPlanksMesh());
            CreateOrReplaceMesh("Debris_CarParts", BuildDebrisCarPartsMesh());

            // Ground
            CreateOrReplaceMesh("Ground_Concrete", BuildGroundMesh(40f, 10f));

            // Truck
            CreateOrReplaceMesh("Truck_Exit", BuildTruckMesh());

            // Dumpster / container
            CreateOrReplaceMesh("Dumpster", BuildDumpsterMesh());

            Debug.Log("[Junkyard] Done. Meshes saved to " + MeshDir);
        }

        // ---------- Mesh Builders ----------

        static Mesh BuildCylinderMesh(float radius, float height, int segments, float wobble, float noise, float tilt = 0f)
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            float r2 = radius * (1f + wobble);
            for (int side = 0; side < 2; side++)
            {
                float z = side == 0 ? -height * 0.5f : height * 0.5f;
                for (int i = 0; i <= segments; i++)
                {
                    float a = (i / (float)segments) * Mathf.PI * 2f;
                    float w = 1f + Mathf.Sin(a * 3f) * wobble + Mathf.Sin(a * 7f) * noise;
                    float x = Mathf.Cos(a) * r2 * w;
                    float y = Mathf.Sin(a) * r2 * w;
                    verts.Add(new Vector3(x, y, z + (side == 0 ? 0 : 0)));
                    normals.Add(new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0).normalized);
                    uvs.Add(new Vector2(i / (float)segments, 0f));
                }
            }
            // Add tilt offset
            if (tilt != 0f)
            {
                float c = Mathf.Cos(tilt), s = Mathf.Sin(tilt);
                for (int i = 0; i < verts.Count; i++)
                {
                    Vector3 v = verts[i];
                    verts[i] = new Vector3(v.x * c - v.z * s, v.y, v.x * s + v.z * c);
                }
            }

            // Top and bottom caps
            verts.Add(new Vector3(0, 0, -height * 0.5f)); normals.Add(Vector3.down); uvs.Add(Vector2.zero);
            int bottomCap = verts.Count - 1;
            verts.Add(new Vector3(0, 0, height * 0.5f)); normals.Add(Vector3.up); uvs.Add(Vector2.zero);
            int topCap = verts.Count - 1;

            for (int i = 0; i < segments; i++)
            {
                int a = i, b = (i + 1) % segments;
                tris.Add(bottomCap); tris.Add(a); tris.Add(b);
                tris.Add(topCap); tris.Add(b + 1); tris.Add(a + 1);
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildTorusMesh(float radius, float tube, int majorSegments, int minorSegments, bool stack = false, bool rim = false)
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            for (int i = 0; i <= majorSegments; i++)
            {
                float u = i / (float)majorSegments * Mathf.PI * 2f;
                for (int j = 0; j <= minorSegments; j++)
                {
                    float v = j / (float)minorSegments * Mathf.PI * 2f;
                    float ringR = radius + tube * Mathf.Cos(v);
                    float x = ringR * Mathf.Cos(u);
                    float y = ringR * Mathf.Sin(u);
                    float z = tube * Mathf.Sin(v);
                    verts.Add(new Vector3(x, y, z));
                    normals.Add(new Vector3(Mathf.Cos(u) * Mathf.Cos(v), Mathf.Sin(u) * Mathf.Cos(v), Mathf.Sin(v)).normalized);
                    uvs.Add(new Vector2(i / (float)majorSegments, j / (float)minorSegments));
                }
            }

            for (int i = 0; i < majorSegments; i++)
            {
                for (int j = 0; j < minorSegments; j++)
                {
                    int a = i * (minorSegments + 1) + j;
                    int b = (i + 1) * (minorSegments + 1) + j;
                    tris.Add(a); tris.Add(b); tris.Add(b + 1);
                    tris.Add(a); tris.Add(b + 1); tris.Add(a + 1);
                }
            }

            if (stack || rim)
            {
                // Add a second torus offset to suggest stacked tires / rim
                var offsetVerts = new List<Vector3>();
                var offsetNormals = new List<Vector3>();
                var offsetUvs = new List<Vector2>();
                for (int i = 0; i <= majorSegments; i++)
                {
                    float u = i / (float)majorSegments * Mathf.PI * 2f;
                    for (int j = 0; j <= minorSegments; j++)
                    {
                        float v = j / (float)minorSegments * Mathf.PI * 2f;
                        float ringR = radius + tube * Mathf.Cos(v);
                        offsetVerts.Add(new Vector3(ringR * Mathf.Cos(u), ringR * Mathf.Sin(u), z: (stack ? tube * 1.8f : tube * 0.4f)));
                        offsetNormals.Add(new Vector3(Mathf.Cos(u) * Mathf.Cos(v), Mathf.Sin(u) * Mathf.Cos(v), Mathf.Sin(v)).normalized);
                        offsetUvs.Add(new Vector2(i / (float)majorSegments, j / (float)minorSegments));
                    }
                }
                int offsetStart = verts.Count;
                verts.AddRange(offsetVerts);
                normals.AddRange(offsetNormals);
                uvs.AddRange(offsetUvs);
                for (int i = 0; i < majorSegments; i++)
                {
                    for (int j = 0; j < minorSegments; j++)
                    {
                        int a = i * (minorSegments + 1) + j + offsetStart;
                        int b = (i + 1) * (minorSegments + 1) + j + offsetStart;
                        tris.Add(a); tris.Add(b); tris.Add(b + 1);
                        tris.Add(a); tris.Add(b + 1); tris.Add(a + 1);
                    }
                }
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildCrateMesh(float w, float h, float d, float bevel, bool metal = false, bool broken = false)
        {
            // Simple box with beveled edges (approximated with slightly inset box + edge trim)
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Use a rounded-box approach: 6 faces, each slightly inset
            float e = bevel;
            Vector3[] corners = {
                new Vector3(-w/2 + e, -h/2 + e, -d/2 + e),
                new Vector3(w/2 - e, -h/2 + e, -d/2 + e),
                new Vector3(w/2 - e, -h/2 + e, d/2 - e),
                new Vector3(-w/2 + e, -h/2 + e, d/2 - e),
                new Vector3(-w/2 + e, h/2 - e, -d/2 + e),
                new Vector3(w/2 - e, h/2 - e, -d/2 + e),
                new Vector3(w/2 - e, h/2 - e, d/2 - e),
                new Vector3(-w/2 + e, h/2 - e, d/2 - e),
            };

            // Define faces as (normal, 4 corner indices)
            int[,] faces = {
                {0, 3, 7, 4}, // bottom (normal down)
                {1, 5, 6, 2}, // top (normal up)
                {0, 1, 5, 4}, // -x
                {3, 7, 6, 2}, // +x
                {0, 4, 5, 1}, // -z
                {3, 2, 6, 7}, // +z
            };

            for (int f = 0; f < 6; f++)
            {
                int n = faces[f, 0];
                Vector3 normal = (f == 0) ? Vector3.down : (f == 1) ? Vector3.up : 
                                (f == 2) ? Vector3.left : (f == 3) ? Vector3.right :
                                (f == 4) ? Vector3.back : Vector3.forward;
                int baseIdx = verts.Count;
                for (int c = 0; c < 4; c++)
                {
                    verts.Add(corners[faces[f, c]]);
                    normals.Add(normal);
                    uvs.Add(new Vector2(c, 0));
                }
                tris.Add(baseIdx); tris.Add(baseIdx + 1); tris.Add(baseIdx + 2);
                tris.Add(baseIdx); tris.Add(baseIdx + 2); tris.Add(baseIdx + 3);
            }

            if (broken)
            {
                // Add broken edge trim
                for (int i = 0; i < 8; i += 2)
                {
                    Vector3 p = corners[i];
                    verts.Add(new Vector3(p.x, p.y - 0.15f, p.z));
                    normals.Add(Vector3.down);
                    uvs.Add(Vector2.zero);
                    tris.Add(verts.Count - 3); tris.Add(verts.Count - 1); tris.Add(verts.Count - 2);
                }
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildPalletMesh(float w, float d, bool stack = false)
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            float plankW = 0.14f, gap = 0.02f;
            float plankLen = w - 0.2f;
            float planksAcross = Mathf.Floor((d - 0.1f) / (plankW + gap));

            // Bottom slats
            for (int p = 0; p < 3; p++)
            {
                float y = 0.05f + p * 0.04f;
                for (int i = 0; i < planksAcross; i++)
                {
                    float x0 = -w/2 + 0.1f + i * (plankW + gap);
                    AddPlankQuad(verts, normals, uvs, tris, x0, -d/2 + 0.05f, plankLen, y, plankW, d - 0.1f);
                }
            }

            // Top frame (support blocks)
            for (int i = 0; i < 3; i++)
            {
                float x = -w/2 + 0.25f + i * (w - 0.5f) / 2f;
                AddBoxVerts(verts, normals, uvs, tris, x, 0.1f, -d/2 + 0.1f, 0.15f, 0.2f, 0.2f);
            }

            // Top slats (if stacked, double height)
            float topY = stack ? 0.5f : 0.2f;
            for (int p = 0; p < 3; p++)
            {
                float y = topY + p * 0.04f;
                for (int i = 0; i < planksAcross; i++)
                {
                    float x0 = -w/2 + 0.1f + i * (plankW + gap);
                    AddPlankQuad(verts, normals, uvs, tris, x0, -d/2 + 0.05f, plankLen, y, plankW, d - 0.1f);
                }
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static void AddPlankQuad(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float x, float z, float len, float y, float w, float depth)
        {
            int b = verts.Count;
            Vector3[] corners = {
                new Vector3(x, y, z - depth/2),
                new Vector3(x + w, y, z - depth/2),
                new Vector3(x + w, y, z + depth/2),
                new Vector3(x, y, z + depth/2),
            };
            for (int i = 0; i < 4; i++)
            {
                verts.Add(corners[i]);
                normals.Add(Vector3.up);
                uvs.Add(new Vector2(i * 0.5f, 0));
            }
            tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
            tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
        }

        static void AddBoxVerts(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float cx, float cy, float cz, float sx, float sy, float sz)
        {
            int b = verts.Count;
            Vector3[] corners = {
                new Vector3(cx - sx/2, cy - sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy - sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy - sy/2, cz + sz/2),
                new Vector3(cx - sx/2, cy - sy/2, cz + sz/2),
                new Vector3(cx - sx/2, cy + sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy + sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy + sy/2, cz + sz/2),
                new Vector3(cx - sx/2, cy + sy/2, cz + sz/2),
            };
            int[,] faces = {
                {0, 3, 7, 4}, {1, 5, 6, 2}, {0, 1, 5, 4}, {3, 7, 6, 2}, {0, 4, 5, 1}, {3, 2, 6, 7}
            };
            Vector3[] faceNormals = { Vector3.down, Vector3.up, Vector3.left, Vector3.right, Vector3.back, Vector3.forward };
            for (int f = 0; f < 6; f++)
            {
                for (int c = 0; c < 4; c++)
                {
                    verts.Add(corners[faces[f, c]]);
                    normals.Add(faceNormals[f]);
                    uvs.Add(Vector2.zero);
                }
                tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
            }
        }

        static Mesh BuildFencePostMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Scrap metal post: tapered cylinder with top plate
            AddCylinderSurface(verts, normals, uvs, tris, 0.12f, 2.0f, 16, 1.2f);
            // Top plate
            AddBoxVerts(verts, normals, uvs, tris, 0, 2.0f, 0, 0.4f, 0.05f, 0.4f);
            // Base plate
            AddBoxVerts(verts, normals, uvs, tris, 0, 0.05f, 0, 0.5f, 0.1f, 0.5f);

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildFenceRailMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Welded rail: horizontal bar with cross-brace
            AddBoxVerts(verts, normals, uvs, tris, 0, 1.2f, 0, 3.0f, 0.15f, 0.15f);
            // Cross brace
            AddBoxVerts(verts, normals, uvs, tris, 0, 1.2f, 0, 3.0f, 0.1f, 0.08f);

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildDebrisRubbleMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Random chunky rocks
            for (int i = 0; i < 8; i++)
            {
                float size = Random.Range(0.1f, 0.4f);
                float x = Random.Range(-2f, 2f);
                float z = Random.Range(-2f, 2f);
                float y = Random.Range(0.05f, 0.3f);
                AddRock(verts, normals, uvs, tris, x, y, z, size);
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildDebrisSheetMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Bent sheet metal: several overlapping planes at angles
            for (int i = 0; i < 5; i++)
            {
                float x = Random.Range(-1f, 1f);
                float z = Random.Range(-1f, 1f);
                float w = Random.Range(0.3f, 0.8f);
                float d = Random.Range(0.3f, 0.8f);
                float y = Random.Range(0.1f, 0.5f);
                float angle = Random.Range(0f, Mathf.PI * 2f);
                AddBentSheet(verts, normals, uvs, tris, x, y, z, w, d, angle);
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildDebrisPipeMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // 3 pipes at different angles
            for (int i = 0; i < 3; i++)
            {
                float x = Random.Range(-1f, 1f);
                float z = Random.Range(-1f, 1f);
                float len = Random.Range(1f, 2.5f);
                float angle = Random.Range(0f, Mathf.PI * 2f);
                AddPipe(verts, normals, uvs, tris, x, 0.2f, z, len, angle, 0.15f);
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildDebrisPlanksMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Stacked/leaning planks
            for (int i = 0; i < 6; i++)
            {
                float x = Random.Range(-1f, 1f);
                float z = Random.Range(-1f, 1f);
                float len = Random.Range(1f, 2f);
                float w = Random.Range(0.1f, 0.2f);
                float angle = Random.Range(0f, Mathf.PI);
                AddPlankLean(verts, normals, uvs, tris, x, 0.2f, z, len, w, angle);
            }

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildDebrisCarPartsMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Hood (wedge), bumper (bar), wheel (torus-ish)
            AddWedge(verts, normals, uvs, tris, -1f, 0.3f, -1f, 1.5f, 0.8f, 0.5f);
            AddBoxVerts(verts, normals, uvs, tris, 0, 0.15f, -1.5f, 1.8f, 0.2f, 0.3f);
            AddTorusSection(verts, normals, uvs, tris, 0, 0.6f, 1f, 0.4f, 0.15f, 16, 8);

            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildGroundMesh(float sizeX, float sizeZ)
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            verts.Add(new Vector3(-sizeX/2, 0, -sizeZ/2));
            verts.Add(new Vector3(sizeX/2, 0, -sizeZ/2));
            verts.Add(new Vector3(sizeX/2, 0, sizeZ/2));
            verts.Add(new Vector3(-sizeX/2, 0, sizeZ/2));
            normals.Add(Vector3.up);
            normals.Add(Vector3.up);
            normals.Add(Vector3.up);
            normals.Add(Vector3.up);
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(0, 1));
            tris.Add(0); tris.Add(1); tris.Add(2);
            tris.Add(0); tris.Add(2); tris.Add(3);

            var mesh = new Mesh();
            mesh.name = "Ground_Concrete";
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildTruckMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Flatbed truck: cab + bed + wheels
            AddBoxVerts(verts, normals, uvs, tris, -1.5f, 1.2f, 0, 1.8f, 1.0f, 2.5f); // cab
            AddBoxVerts(verts, normals, uvs, tris, 2.5f, 1.0f, 0, 4.0f, 1.0f, 2.5f); // bed
            AddBoxVerts(verts, normals, uvs, tris, 2.5f, 1.6f, 0, 4.0f, 0.3f, 2.5f); // bed rails
            // Wheels
            AddTorusSection(verts, normals, uvs, tris, -3f, 0.5f, -1.5f, 0.6f, 0.35f, 16, 12);
            AddTorusSection(verts, normals, uvs, tris, -3f, 0.5f, 1.5f, 0.6f, 0.35f, 16, 12);
            AddTorusSection(verts, normals, uvs, tris, 2f, 0.5f, -1.5f, 0.6f, 0.35f, 16, 12);
            AddTorusSection(verts, normals, uvs, tris, 2f, 0.5f, 1.5f, 0.6f, 0.35f, 16, 12);

            var mesh = new Mesh();
            mesh.name = "Truck_Exit";
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildDumpsterMesh()
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            // Dumpster: tapered box with lid and wheels
            AddBoxVerts(verts, normals, uvs, tris, 0, 1.2f, 0, 2.5f, 1.8f, 1.2f);
            // Lid
            AddBoxVerts(verts, normals, uvs, tris, 0, 2.2f, 0, 2.8f, 0.1f, 1.5f);
            // Wheels
            AddTorusSection(verts, normals, uvs, tris, -1f, 0.6f, -1f, 0.7f, 0.4f, 16, 12);
            AddTorusSection(verts, normals, uvs, tris, -1f, 0.6f, 1f, 0.7f, 0.4f, 16, 12);

            var mesh = new Mesh();
            mesh.name = "Dumpster";
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        // ---------- Helpers ----------

        static void AddCylinderSurface(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float radius, float height, int segments, float topRadius)
        {
            float h = height * 0.5f;
            for (int side = 0; side < 2; side++)
            {
                float z = side == 0 ? -h : h;
                float r = side == 0 ? radius : topRadius;
                for (int i = 0; i <= segments; i++)
                {
                    float a = i / (float)segments * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z));
                    normals.Add(new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0).normalized);
                    uvs.Add(new Vector2(i / (float)segments, side));
                }
            }
            for (int i = 0; i < segments; i++)
            {
                int a = i, b = (i + 1) % segments;
                tris.Add(a); tris.Add(b); tris.Add(b + 1);
                tris.Add(a); tris.Add(b + 1); tris.Add(a + 1);
            }
        }

        static void AddBoxVerts(...) // overload used above
        {
            // (same implementation as the one above - unified)
            int b = verts.Count;
            Vector3[] corners = {
                new Vector3(cx - sx/2, cy - sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy - sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy - sy/2, cz + sz/2),
                new Vector3(cx - sx/2, cy - sy/2, cz + sz/2),
                new Vector3(cx - sx/2, cy + sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy + sy/2, cz - sz/2),
                new Vector3(cx + sx/2, cy + sy/2, cz + sz/2),
                new Vector3(cx - sx/2, cy + sy/2, cz + sz/2),
            };
            int[,] faces = {
                {0, 3, 7, 4}, {1, 5, 6, 2}, {0, 1, 5, 4}, {3, 7, 6, 2}, {0, 4, 5, 1}, {3, 2, 6, 7}
            };
            Vector3[] faceNormals = { Vector3.down, Vector3.up, Vector3.left, Vector3.right, Vector3.back, Vector3.forward };
            for (int f = 0; f < 6; f++)
            {
                for (int c = 0; c < 4; c++)
                {
                    verts.Add(corners[faces[f, c]]);
                    normals.Add(faceNormals[f]);
                    uvs.Add(Vector2.zero);
                }
                tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
            }
        }

        static void AddRock(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float cx, float cy, float cz, float size)
        {
            int seg = 8;
            for (int i = 0; i <= seg; i++)
            {
                float a = i / (float)seg * Mathf.PI * 2f;
                float r = size * (0.7f + Mathf.PerlinNoise(Mathf.Cos(a) * 2f, Mathf.Sin(a) * 2f) * 0.6f);
                verts.Add(new Vector3(cx + Mathf.Cos(a) * r, cy + Mathf.PerlinNoise(Mathf.Cos(a) * 3f, Mathf.Sin(a) * 3f) * size * 0.5f, cz + Mathf.Sin(a) * r));
                normals.Add(new Vector3(Mathf.Cos(a), 0.5f, Mathf.Sin(a)).normalized);
                uvs.Add(new Vector2(i / (float)seg, 0));
            }
            int b = verts.Count - (seg + 1);
            for (int i = 0; i < seg; i++)
            {
                tris.Add(b + i); tris.Add(b + (i + 1) % seg); tris.Add(b + ((i + 1) % seg) + seg);
                tris.Add(b + i); tris.Add(b + ((i + 1) % seg) + seg); tris.Add(b + i + seg);
            }
        }

        static void AddBentSheet(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float cx, float cy, float cz, float w, float d, float angle)
        {
            // Two intersecting planes at an angle to simulate bent metal
            float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
            int b = verts.Count;
            // Plane 1
            verts.Add(new Vector3(cx - w/2, cy, cz - d/2));
            verts.Add(new Vector3(cx + w/2, cy, cz - d/2));
            verts.Add(new Vector3(cx + w/2, cy + 0.2f, cz + d/2));
            verts.Add(new Vector3(cx - w/2, cy + 0.2f, cz + d/2));
            normals.Add(Vector3.up); normals.Add(Vector3.up); normals.Add(Vector3.up); normals.Add(Vector3.up);
            uvs.Add(Vector2.zero); uvs.Add(Vector2.one); uvs.Add(new Vector2(1, 1)); uvs.Add(new Vector2(0, 1));
            tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
            tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
        }

        static void AddPipe(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float cx, float cy, float cz, float length, float angle, float radius)
        {
            // Simple horizontal pipe
            int b = verts.Count;
            float l = length / 2f;
            verts.Add(new Vector3(cx - l, cy, cz - radius));
            verts.Add(new Vector3(cx + l, cy, cz - radius));
            verts.Add(new Vector3(cx + l, cy, cz + radius));
            verts.Add(new Vector3(cx - l, cy, cz + radius));
            normals.Add(Vector3.up); normals.Add(Vector3.up); normals.Add(Vector3.up); normals.Add(Vector3.up);
            uvs.Add(Vector2.zero); uvs.Add(Vector2.one); uvs.Add(new Vector2(1, 1)); uvs.Add(new Vector2(0, 1));
            tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
            tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
        }

        static void AddPlankLean(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float cx, float cy, float cz, float len, float w, float angle)
        {
            // Leaning plank
            float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
            int b = verts.Count;
            verts.Add(new Vector3(cx - len/2 * c, cy - len/2 * s, cz - w/2));
            verts.Add(new Vector3(cx + len/2 * c, cy + len/2 * s, cz - w/2));
            verts.Add(new Vector3(cx + len/2 * c, cy + len/2 * s, cz + w/2));
            verts.Add(new Vector3(cx - len/2 * c, cy - len/2 * s, cz + w/2));
            normals.Add(Vector3.up); normals.Add(Vector3.up); normals.Add(Vector3.up); normals.Add(Vector3.up);
            uvs.Add(Vector2.zero); uvs.Add(Vector2.one); uvs.Add(new Vector2(1, 1)); uvs.Add(new Vector2(0, 1));
            tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
            tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
        }

        static void AddWedge(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float cx, float cy, float cz, float w, float h, float d)
        {
            int b = verts.Count;
            verts.Add(new Vector3(cx - w/2, cy - h/2, cz - d/2));
            verts.Add(new Vector3(cx + w/2, cy - h/2, cz - d/2));
            verts.Add(new Vector3(cx + w/2, cy, cz + d/2));
            verts.Add(new Vector3(cx - w/2, cy, cz + d/2));
            normals.Add(Vector3.down); normals.Add(Vector3.down); normals.Add(new Vector3(0, 0.5f, 0.8f).normalized); normals.Add(new Vector3(0, 0.5f, 0.8f).normalized);
            uvs.Add(Vector2.zero); uvs.Add(Vector2.one); uvs.Add(Vector2.one); uvs.Add(Vector2.zero);
            tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
            tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
        }

        static void AddTorusSection(List<Vector3> verts, List<Vector3> normals, List<Vector2> uvs, List<int> tris, float cx, float cy, float cz, float majorR, float tubeR, int majorSeg, int minorSeg)
        {
            int b = verts.Count;
            for (int i = 0; i <= majorSeg; i++)
            {
                float u = i / (float)majorSeg * Mathf.PI * 2f;
                for (int j = 0; j <= minorSeg; j++)
                {
                    float v = j / (float)minorSeg * Mathf.PI * 2f;
                    float ringR = majorR + tubeR * Mathf.Cos(v);
                    verts.Add(new Vector3(cx + ringR * Mathf.Cos(u), cy + tubeR * Mathf.Sin(v), cz + ringR * Mathf.Sin(u)));
                    normals.Add(new Vector3(Mathf.Cos(u) * Mathf.Cos(v), Mathf.Sin(v), Mathf.Sin(u) * Mathf.Cos(v)).normalized);
                    uvs.Add(new Vector2(i / (float)majorSeg, j / (float)minorSeg));
                }
            }
            for (int i = 0; i < majorSeg; i++)
            {
                for (int j = 0; j < minorSeg; j++)
                {
                    int a = i * (minorSeg + 1) + j;
                    int bb = (i + 1) * (minorSeg + 1) + j;
                    tris.Add(b + a); tris.Add(b + bb); tris.Add(b + bb + 1);
                    tris.Add(b + a); tris.Add(b + bb + 1); tris.Add(b + a + 1);
                }
            }
        }

        static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(MeshDir))
            {
                AssetDatabase.CreateFolder("Assets/Junkyard", "Meshes");
            }
            if (!AssetDatabase.IsValidFolder(PrefabDir))
            {
                AssetDatabase.CreateFolder("Assets/Junkyard", "Prefabs");
            }
        }

        static void CreateOrReplaceMesh(string name, Mesh mesh)
        {
            string path = $"{MeshDir}/{name}.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
            Debug.Log($"[Junkyard] Created mesh: {path}");
        }
    }
}
#endif
