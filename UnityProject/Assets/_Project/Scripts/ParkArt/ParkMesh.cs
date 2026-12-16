using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace StarRush
{
    // The park is built in local frames. Each frame can contain other frames, but
    // their vertices go into the same spatial batch. Local -Z faces the visitor.
    internal sealed class ParkMesh
    {
        internal const float Turn = PI * 2;
        static readonly Vector3 X = Vector3.right, Y = Vector3.up, Z = Vector3.forward;
        // Keep coarse variants at build time instead of storing several copies
        // of the park. Silhouettes and collision heights are common to all tiers.
        internal readonly int Quality;
        internal bool Distant;
        bool Coarse => Quality == 0 || (Distant && Quality == 1);

        internal ParkMesh(int quality) { Quality = quality; }

        readonly List<Vector3> points = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Color32> colours = new List<Color32>();
        readonly List<Vector2> uv = new List<Vector2>();
        readonly List<int> indices = new List<int>();
        Quaternion basis = Quaternion.identity;
        Vector3 origin;

        internal readonly struct Frame : IDisposable
        {
            readonly ParkMesh owner;
            readonly Vector3 position;
            readonly Quaternion rotation;

            internal Frame(ParkMesh mesh, Vector3 p, Quaternion r)
            {
                owner = mesh;
                position = owner.origin;
                rotation = owner.basis;
                owner.origin += rotation * p;
                owner.basis *= r;
            }

            public void Dispose()
            {
                owner.origin = position;
                owner.basis = rotation;
            }
        }

        internal Frame At(Vector3 p, float yaw = 0) => new Frame(this, p, Quaternion.Euler(0, yaw, 0));
        internal Frame At(Vector3 p, Quaternion rotation) => new Frame(this, p, rotation);

        internal Mesh Finish(string name, float margin)
        {
            var mesh = new Mesh { name = name };
            if (points.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetColors(colours);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(indices, 0, true);
            var bounds = mesh.bounds;
            bounds.Expand(margin * 2);
            mesh.bounds = bounds;
            mesh.UploadMeshData(true);
            points.Clear();
            normals.Clear();
            colours.Clear();
            uv.Clear();
            indices.Clear();
            return mesh;
        }

        internal static Color32 Tint(Color32 c, float brightness) =>
            new Color32((byte)Min(255, c.r * brightness), (byte)Min(255, c.g * brightness),
                        (byte)Min(255, c.b * brightness), c.a);

        int Vertex(Vector3 p, Vector3 normal, Color32 c, float u = 0, float v = 0)
        {
            int index = points.Count;
            points.Add(origin + basis * p);
            normals.Add(basis * normal);
            colours.Add(c);
            uv.Add(new Vector2(u, v));
            return index;
        }

        void Tri(int a, int b, int c)
        {
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
        }

        void Quad(int a, int b, int c, int d)
        {
            Tri(a, b, c);
            Tri(a, c, d);
        }

        internal void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 colour,
            float u0 = 0, float u1 = 1)
        {
            Vector3 normal = Vector3.Cross(b - a, d - a).normalized;
            int i = Vertex(a, normal, colour, u0, 0);
            Vertex(b, normal, colour, u0, 1);
            Vertex(c, normal, colour, u1, 1);
            Vertex(d, normal, colour, u1, 0);
            Quad(i, i + 1, i + 2, i + 3);
        }

        internal void Facet(Vector3 a, Vector3 b, Vector3 c, Color32 colour)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            int i = Vertex(a, normal, colour);
            Vertex(b, normal, colour);
            Vertex(c, normal, colour);
            Tri(i, i + 1, i + 2);
        }

        // Profiles run clockwise when seen from above. Strip seams do not split
        // normals, and caps have independent normals for a crisp bevel highlight.
        void Stitch(int lower, int upper, int sides, bool closed = true)
        {
            int count = closed ? sides : sides - 1;
            for (int i = 0; i < count; i++)
            {
                int j = i + 1 == sides ? 0 : i + 1;
                Quad(lower + i, lower + j, upper + j, upper + i);
            }
        }

        void Cap(int first, int sides, Vector3 center, Vector3 normal, Color32 paint, bool up)
        {
            int hub = Vertex(center, normal, paint);
            Vector3 n = basis * normal;
            for (int i = 0; i < sides; i++)
            {
                points.Add(points[first + i]);
                normals.Add(n);
                colours.Add(paint);
                uv.Add(Vector2.zero);
                int a = hub + 1 + i;
                int b = i + 1 == sides ? hub + 1 : a + 1;
                if (up) Tri(hub, a, b);
                else Tri(hub, b, a);
            }
        }

        internal static Vector3 Radial(float angle) => new Vector3(Sin(angle), 0, Cos(angle));

        // A rolled case, a tapered plinth and a circular band share a profile.
        // The corner radius and the edge bevel are deliberately independent.
        internal void Case(Vector3 p, Vector3 size, Color32 paint, float radius = .15f,
            float bevel = .055f, int segments = 2)
        {
            float r = Min(radius, Min(size.x, size.z) * .499f);
            if (r < .101f || (Coarse && r < .36f)) segments = 1;
            if (bevel < (Coarse ? .04f : Quality == 1 ? .023f : .013f)) bevel = 0;
            Shell(p, size.x * .5f - r, size.z * .5f - r, size.y, r, r, paint,
                bevel, (segments + 1) * 4, segments);
        }

        internal void Drum(Vector3 p, float radius, float height, Color32 paint,
            float bevel = .035f, int sides = 24, float taper = 1)
        {
            if (Coarse) sides = Max(6, sides * 3 / 4);
            if (radius < .296f) sides = Min(sides, Coarse ? 6 : 9);
            if (Abs(radius * (1-taper)) < height * .74f)
            {
                if (radius < .54f && bevel < (Coarse ? .061f : .024f)) bevel = 0;
                if (Distant && Coarse) bevel = 0;
            }
            Shell(p, 0, 0, height, radius, radius * taper, paint, bevel, sides, 0);
        }

        void Shell(Vector3 p, float cx, float cz, float height, float r0, float r1,
            Color32 paint, float bevel, int sides, int corners)
        {
            float edge = Min(Min(r0, r1) * .86f, Min(height * .48f, bevel));
            int rings = edge > .001f ? 4 : 2;
            float tilt = (r0 - r1) / height;
            int first = points.Count;
            for (int i = 0; i < sides; i++)
            {
                Vector3 radial;
                Vector3 center = p;
                if (corners == 0) radial = Radial(Turn * i / sides);
                else
                {
                    int corner = i / (corners + 1);
                    float t = (float)(i % (corners + 1)) / corners;
                    radial = Radial((corner + t) * PI * .5f);
                    center += new Vector3(corner < 2 ? cx : -cx, 0,
                        corner == 0 || corner == 3 ? cz : -cz);
                }
                var sideN = (radial + Y * tilt).normalized;
                var lower = center + radial * r0 - Y * (.5f * height);
                var upper = center + radial * r1 + Y * (.5f * height);
                if (rings == 4)
                {
                    Vertex(lower - radial * edge, (radial * .26f - Y).normalized, paint);
                    Vertex(lower + Y * edge, sideN, Tint(paint, .92f));
                    Vertex(upper - Y * edge, sideN, paint);
                    Vertex(upper - radial * edge, (radial * .26f + Y).normalized, paint);
                }
                else
                {
                    Vertex(lower, (sideN - Y*.36f).normalized, Tint(paint, .94f));
                    Vertex(upper, (sideN + Y*.36f).normalized, paint);
                }
            }
            int bottom = Vertex(p - Y * (.5f * height), -Y, paint);
            int top = Vertex(p + Y * (.5f * height), Y, paint);
            for (int i = 0; i < sides; i++)
            {
                int a = first + i * rings;
                int b = first + ((i + 1) % sides) * rings;
                for (int j = 1; j < rings; j++) Quad(a+j-1, b+j-1, b+j, a+j);
                Tri(bottom, b, a);
                Tri(top, a+rings-1, b+rings-1);
            }
        }

        internal void Ring(Vector3 p, float inner, float outer, Color32 paint,
            int steps = 48, float start = 0, float sweep = Turn)
        {
            int first = points.Count;
            for (int i = 0; i <= steps; i++)
            {
                Vector3 radial = Radial(start + sweep * i / steps);
                Vertex(p + radial * outer, Y, paint);
                Vertex(p + radial * inner, Y, paint);
                int a = first + (i - 1) * 2;
                if (i > 0) Quad(a, a+2, a+3, a+1);
            }
        }

        // Ellipsoids with optional lobes are used for foliage, sculpted glazing,
        // domed roofs and rounded robot helmets. Colours ramp from base to crown.
        internal void Dome(Vector3 p, Vector3 radius, Color32 bottom, Color32 top,
            int sides = 10, int rows = 6, float lobes = 0, float phase = 0)
        {
            if (Coarse)
            {
                sides = Max(6, sides * 3 / 4);
                rows = Max(3, rows * 3 / 4);
            }
            else if (Quality == 1 && radius.x < .42f)
            {
                sides = Min(7,sides);
                rows = Min(4,rows);
            }
            // A single vertex at each pole prevents slivers on the skyline.
            // Blend the pigment only, never interpolate between finish IDs.
            bottom.a = top.a;
            int lower = Vertex(p - Y*radius.y, -Y, bottom);
            int upper = Vertex(p + Y*radius.y, Y, top);
            int last = 0;
            for (int j = 1; j < rows; j++)
            {
                float t = (float)j / rows;
                float h = (t - .5f) * PI;
                float y = Sin(h);
                float width = Cos(h);
                int first = points.Count;
                Color32 c = Color32.Lerp(bottom, top, t);
                for (int i = 0; i < sides; i++)
                {
                    float angle = Turn * i / sides;
                    Vector3 dir = Radial(angle) * width + Y * y;
                    float noise = lobes * width * Sin(3 * angle + phase + y * 2);
                    Vector3 n = new Vector3(dir.x / radius.x, dir.y / radius.y, dir.z / radius.z);
                    Vertex(p + Vector3.Scale(dir, radius) * (1 + noise), n.normalized,
                        Tint(c, 1 + noise * .42f));
                }
                if (j != 1) Stitch(last, first, sides);
                if (j == 1 || j == rows-1)
                    for (int k = 0; k < sides; k++)
                    {
                        int next = first + (k+1)%sides;
                        if (j == 1) Tri(lower,next,first+k);
                        if (j == rows-1) Tri(upper,first+k,next);
                    }
                last = first;
            }
        }

        internal void Rod(Vector3 a, Vector3 b, float radius, Color32 paint, int sides = 8,
            float taper = 1, bool cap = false)
        {
            if (Coarse) sides = Max(5,sides*3/4);
            Vector3 tangent = (b - a).normalized;
            Vector3 axis = Vector3.Cross(Abs(tangent.y) > .92f ? X : Y, tangent).normalized;
            int lower = Section(a, axis, tangent, radius, paint, sides, 0);
            int upper = Section(b, axis, tangent, radius * taper, paint, sides, 1);
            Stitch(lower, upper, sides);
            if (cap)
            {
                Cap(lower, sides, a, -tangent, paint, false);
                Cap(upper, sides, b, tangent, paint, true);
            }
        }

        int Section(Vector3 p, Vector3 axis, Vector3 tangent, float r, Color32 paint,
            int sides, float t)
        {
            Vector3 second = Vector3.Cross(tangent, axis);
            int first = points.Count;
            for (int j = 0; j < sides; j++)
            {
                float a = Turn * j / sides;
                Vector3 n = axis * Cos(a) + second * Sin(a);
                Vertex(p + n * r, n, paint, t, (float)j / sides);
            }
            return first;
        }

        // Transport the section along a curve. The frame stays continuous even
        // where the coaster helix and water jets pass through a horizontal tangent.
        internal void Tube(Vector3[] path, float r, Color32 paint, int sides = 8,
            float endScale = 1, bool cap = false)
        {
            if (Coarse) sides = Max(5,sides*3/4);
            Vector3 axis = Vector3.zero;
            int last = 0;
            for (int i = 0; i < path.Length; i++)
            {
                Vector3 tangent = (path[Min(i + 1, path.Length - 1)] - path[Max(i - 1, 0)]).normalized;
                axis = i == 0
                    ? Vector3.Cross(Abs(tangent.y) > .92f ? X : Y, tangent).normalized
                    : (axis - tangent * Vector3.Dot(axis, tangent)).normalized;
                float t = (float)i / (path.Length - 1);
                int first = Section(path[i], axis, tangent, r * Lerp(1, endScale, t), paint, sides, t);
                if (i > 0) Stitch(last, first, sides);
                if (cap && i == 0) Cap(first, sides, path[i], -tangent, paint, false);
                if (cap && i + 1 == path.Length) Cap(first, sides, path[i], tangent, paint, true);
                last = first;
            }
        }

        internal void Arc(Vector3 p, float rx, float ry, float r, Color32 paint,
            int steps = 20, float begin = 0, float end = PI, int sides = 8)
        {
            var path = new Vector3[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float a = Lerp(begin, end, (float)i / steps);
                path[i] = p + new Vector3(rx * Cos(a), ry * Sin(a), 0);
            }
            Tube(path, r, paint, sides);
        }

        // A die-cast five-point star, with a convex central ridge, deep gold
        // sidewalls and a narrow rolled edge catching the sun from either side.
        internal void Star(Vector3 p, float r, float depth, Color32 paint,
            float turn = 0, float valley = .53f)
        {
            for (int i = 0; i < 10; i++)
            {
                float a = turn + i * Turn / 10;
                float b = a + Turn / 10;
                bool tip = i % 2 == 0;
                Vector3 v = new Vector3(Sin(a), Cos(a), 0) * (r * (tip ? 1 : valley));
                Vector3 w = new Vector3(Sin(b), Cos(b), 0) * (r * (tip ? valley : 1));
                Vector3 edge = Z * (.26f * depth);
                Face(p + v - edge, p + v + edge, p + w + edge, p + w - edge, Tint(paint, .83f));
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Vector3 f = Z * (sign * depth);
                    Vector3 va = sign < 0 ? v : w;
                    Vector3 vb = sign < 0 ? w : v;
                    Vector3 innerA = p + va * .922f + f * .52f;
                    Vector3 innerB = p + vb * .922f + f * .52f;
                    Face(p + va + f * .26f, p + vb + f * .26f, innerB, innerA, paint);
                    Facet(p + f, innerA, innerB, Tint(paint, tip ? 1.05f : .95f));
                }
            }
        }
    }
}
