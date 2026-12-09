using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.World
{
    /// <summary>
    /// Small deterministic mesh authoring kit used by the D20 world visuals.
    /// It produces real indexed meshes for structures, terrain shells and the
    /// Act I causeway; nothing here depends on editor-only APIs, so the same
    /// geometry is built in the player.
    /// </summary>
    public static class D20MeshBuilder
    {
        public sealed class Builder
        {
            public readonly List<Vector3> Vertices = new List<Vector3>();
            public readonly List<Vector3> Normals = new List<Vector3>();
            public readonly List<Vector2> Uvs = new List<Vector2>();
            public readonly List<int> Triangles = new List<int>();

            public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 uvA,
                Vector2 uvB, Vector2 uvC, Vector2 uvD)
            {
                int start = Vertices.Count;
                Vertices.Add(a);
                Vertices.Add(b);
                Vertices.Add(c);
                Vertices.Add(d);
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                Normals.Add(normal);
                Normals.Add(normal);
                Normals.Add(normal);
                Normals.Add(normal);
                Uvs.Add(uvA);
                Uvs.Add(uvB);
                Uvs.Add(uvC);
                Uvs.Add(uvD);
                Triangles.Add(start);
                Triangles.Add(start + 1);
                Triangles.Add(start + 2);
                Triangles.Add(start);
                Triangles.Add(start + 2);
                Triangles.Add(start + 3);
            }

            public void AddBox(Vector3 centre, Vector3 size, float rotationY = 0f,
                float uvScale = 1f)
            {
                Quaternion rotation = Quaternion.Euler(0f, rotationY, 0f);
                Vector3 h = size * 0.5f;
                Vector3[] p =
                {
                    centre + rotation * new Vector3(-h.x, -h.y, -h.z),
                    centre + rotation * new Vector3(h.x, -h.y, -h.z),
                    centre + rotation * new Vector3(h.x, -h.y, h.z),
                    centre + rotation * new Vector3(-h.x, -h.y, h.z),
                    centre + rotation * new Vector3(-h.x, h.y, -h.z),
                    centre + rotation * new Vector3(h.x, h.y, -h.z),
                    centre + rotation * new Vector3(h.x, h.y, h.z),
                    centre + rotation * new Vector3(-h.x, h.y, h.z)
                };
                float u = size.x * uvScale;
                float v = size.y * uvScale;
                AddQuad(p[0], p[1], p[2], p[3], new Vector2(0, 0), new Vector2(u, 0),
                    new Vector2(u, v), new Vector2(0, v));
                AddQuad(p[7], p[6], p[5], p[4], new Vector2(0, 0), new Vector2(u, 0),
                    new Vector2(u, v), new Vector2(0, v));
                AddQuad(p[4], p[5], p[1], p[0], new Vector2(0, 0), new Vector2(u, 0),
                    new Vector2(u, v), new Vector2(0, v));
                AddQuad(p[6], p[7], p[3], p[2], new Vector2(0, 0), new Vector2(u, 0),
                    new Vector2(u, v), new Vector2(0, v));
                AddQuad(p[5], p[6], p[2], p[1], new Vector2(0, 0), new Vector2(u, 0),
                    new Vector2(u, v), new Vector2(0, v));
                AddQuad(p[7], p[4], p[0], p[3], new Vector2(0, 0), new Vector2(u, 0),
                    new Vector2(u, v), new Vector2(0, v));
            }

            /// <summary>Vertical cylinder, base at baseCentre.</summary>
            public void AddCylinder(Vector3 baseCentre, float bottomRadius, float topRadius,
                float height, int sides, bool capTop = true, bool capBottom = false)
            {
                int start = Vertices.Count;
                for (int ring = 0; ring < 2; ring++)
                {
                    float y = baseCentre.y + (ring == 0 ? 0f : height);
                    float radius = ring == 0 ? bottomRadius : topRadius;
                    for (int i = 0; i < sides; i++)
                    {
                        float angle = i / (float)sides * Mathf.PI * 2f;
                        Vertices.Add(new Vector3(baseCentre.x + Mathf.Cos(angle) * radius, y,
                            baseCentre.z + Mathf.Sin(angle) * radius));
                        Normals.Add(new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)));
                        Uvs.Add(new Vector2(i / (float)sides, ring));
                    }
                }
                for (int i = 0; i < sides; i++)
                {
                    int next = (i + 1) % sides;
                    Triangles.Add(start + i);
                    Triangles.Add(start + sides + i);
                    Triangles.Add(start + next);
                    Triangles.Add(start + next);
                    Triangles.Add(start + sides + i);
                    Triangles.Add(start + sides + next);
                }

                if (capTop)
                {
                    int centre = Vertices.Count;
                    Vertices.Add(baseCentre + Vector3.up * height);
                    Normals.Add(Vector3.up);
                    Uvs.Add(new Vector2(0.5f, 0.5f));
                    for (int i = 0; i < sides; i++)
                    {
                        int next = (i + 1) % sides;
                        Triangles.Add(centre);
                        Triangles.Add(start + sides + i);
                        Triangles.Add(start + sides + next);
                    }
                }

                if (capBottom)
                {
                    int centre = Vertices.Count;
                    Vertices.Add(baseCentre);
                    Normals.Add(Vector3.down);
                    Uvs.Add(new Vector2(0.5f, 0.5f));
                    for (int i = 0; i < sides; i++)
                    {
                        int next = (i + 1) % sides;
                        Triangles.Add(centre);
                        Triangles.Add(start + next);
                        Triangles.Add(start + i);
                    }
                }
            }

            public void AddCone(Vector3 baseCentre, float radius, float height, int sides)
            {
                int start = Vertices.Count;
                for (int i = 0; i < sides; i++)
                {
                    float angle = i / (float)sides * Mathf.PI * 2f;
                    Vertices.Add(new Vector3(baseCentre.x + Mathf.Cos(angle) * radius,
                        baseCentre.y, baseCentre.z + Mathf.Sin(angle) * radius));
                    Normals.Add(new Vector3(Mathf.Cos(angle), 0.4f, Mathf.Sin(angle)).normalized);
                    Uvs.Add(new Vector2(i / (float)sides, 0f));
                }
                int tip = Vertices.Count;
                Vertices.Add(baseCentre + Vector3.up * height);
                Normals.Add(Vector3.up);
                Uvs.Add(new Vector2(0.5f, 1f));
                for (int i = 0; i < sides; i++)
                {
                    int next = (i + 1) % sides;
                    Triangles.Add(start + i);
                    Triangles.Add(tip);
                    Triangles.Add(start + next);
                }
            }

            /// <summary>Low-poly rock: irregular dome with a flat base.</summary>
            public void AddRock(Vector3 centre, float radius, float height, int seed)
            {
                var random = new System.Random(seed);
                const int sides = 9;
                int start = Vertices.Count;
                for (int ring = 0; ring < 3; ring++)
                {
                    float t = ring / 2f;
                    float y = centre.y + height * t * 0.82f;
                    float r = radius * (1f - Mathf.Pow(t, 1.6f) * 0.72f);
                    for (int i = 0; i < sides; i++)
                    {
                        float angle = i / (float)sides * Mathf.PI * 2f;
                        float jitter = 0.78f + (float)random.NextDouble() * 0.42f;
                        Vertices.Add(new Vector3(
                            centre.x + Mathf.Cos(angle) * r * jitter, y,
                            centre.z + Mathf.Sin(angle) * r * jitter));
                        Normals.Add(new Vector3(Mathf.Cos(angle), 0.55f,
                            Mathf.Sin(angle)).normalized);
                        Uvs.Add(new Vector2(i / (float)sides, t));
                    }
                }
                for (int ring = 0; ring < 2; ring++)
                {
                    int row = start + ring * sides;
                    int nextRow = row + sides;
                    for (int i = 0; i < sides; i++)
                    {
                        int next = (i + 1) % sides;
                        Triangles.Add(row + i);
                        Triangles.Add(nextRow + i);
                        Triangles.Add(row + next);
                        Triangles.Add(row + next);
                        Triangles.Add(nextRow + i);
                        Triangles.Add(nextRow + next);
                    }
                }
                int cap = Vertices.Count;
                Vertices.Add(centre + Vector3.up * height);
                Normals.Add(Vector3.up);
                Uvs.Add(new Vector2(0.5f, 1f));
                int topRow = start + 2 * sides;
                for (int i = 0; i < sides; i++)
                {
                    int next = (i + 1) % sides;
                    Triangles.Add(cap);
                    Triangles.Add(topRow + next);
                    Triangles.Add(topRow + i);
                }
            }

            /// <summary>Lattice mast: four legs, cross bracing and a platform.</summary>
            public void AddLatticeTower(Vector3 baseCentre, float baseWidth, float topWidth,
                float height, int sections, float rotationY = 0f)
            {
                float sectionHeight = height / sections;
                for (int section = 0; section < sections; section++)
                {
                    float t0 = section / (float)sections;
                    float t1 = (section + 1) / (float)sections;
                    float w0 = Mathf.Lerp(baseWidth, topWidth, t0);
                    float w1 = Mathf.Lerp(baseWidth, topWidth, t1);
                    float y0 = baseCentre.y + t0 * height;
                    float y1 = baseCentre.y + t1 * height;
                    Vector3[] a = Corners(baseCentre, w0, y0, rotationY);
                    Vector3[] b = Corners(baseCentre, w1, y1, rotationY);
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 nextA = a[(i + 1) % 4];
                        Vector3 nextB = b[(i + 1) % 4];
                        AddBeam(a[i], b[i], 0.32f);
                        AddBeam(a[i], nextA, 0.22f);
                        AddBeam(b[i], nextB, 0.22f);
                        AddBeam(a[i], nextB, 0.14f);
                        AddBeam(nextA, b[i], 0.14f);
                    }
                    if (section == sections - 1)
                        AddBox(new Vector3(baseCentre.x, y1, baseCentre.z),
                            new Vector3(w1 * 1.35f, 0.45f, w1 * 1.35f), rotationY);
                }
            }

            private static Vector3[] Corners(Vector3 centre, float width, float y, float rotationY)
            {
                Quaternion rotation = Quaternion.Euler(0f, rotationY, 0f);
                float h = width * 0.5f;
                return new[]
                {
                    new Vector3(centre.x, y, centre.z) + rotation * new Vector3(-h, 0f, -h),
                    new Vector3(centre.x, y, centre.z) + rotation * new Vector3(h, 0f, -h),
                    new Vector3(centre.x, y, centre.z) + rotation * new Vector3(h, 0f, h),
                    new Vector3(centre.x, y, centre.z) + rotation * new Vector3(-h, 0f, h)
                };
            }

            public void AddBeam(Vector3 a, Vector3 b, float thickness)
            {
                Vector3 direction = b - a;
                float length = direction.magnitude;
                if (length < 0.001f) return;
                Vector3 midpoint = (a + b) * 0.5f;
                Quaternion rotation = Quaternion.FromToRotation(Vector3.up, direction / length);
                float h = thickness * 0.5f;
                Vector3[] p =
                {
                    midpoint + rotation * new Vector3(-h, -length * 0.5f, -h),
                    midpoint + rotation * new Vector3(h, -length * 0.5f, -h),
                    midpoint + rotation * new Vector3(h, -length * 0.5f, h),
                    midpoint + rotation * new Vector3(-h, -length * 0.5f, h),
                    midpoint + rotation * new Vector3(-h, length * 0.5f, -h),
                    midpoint + rotation * new Vector3(h, length * 0.5f, -h),
                    midpoint + rotation * new Vector3(h, length * 0.5f, h),
                    midpoint + rotation * new Vector3(-h, length * 0.5f, h)
                };
                AddQuad(p[0], p[1], p[2], p[3], Vector2.zero, Vector2.right,
                    Vector2.one, Vector2.up);
                AddQuad(p[7], p[6], p[5], p[4], Vector2.zero, Vector2.right,
                    Vector2.one, Vector2.up);
                AddQuad(p[4], p[5], p[1], p[0], Vector2.zero, Vector2.right,
                    Vector2.one, Vector2.up);
                AddQuad(p[6], p[7], p[3], p[2], Vector2.zero, Vector2.right,
                    Vector2.one, Vector2.up);
                AddQuad(p[5], p[6], p[2], p[1], Vector2.zero, Vector2.right,
                    Vector2.one, Vector2.up);
                AddQuad(p[7], p[4], p[0], p[3], Vector2.zero, Vector2.right,
                    Vector2.one, Vector2.up);
            }

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name };
                if (Vertices.Count > 65000) mesh.indexFormat =
                    UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(Vertices);
                mesh.SetNormals(Normals);
                mesh.SetUVs(0, Uvs);
                mesh.SetTriangles(Triangles, 0);
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
