using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace StarRush
{
    /// <summary>
    /// Visual layer for the existing SkyPark FBX. The FBX remains authoritative
    /// for grounding, camera collision, jump pads, lanes and ramp inclinations.
    /// No decorative object is involved in gameplay raycasts.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed partial class SkyParkArt : MonoBehaviour
    {
        public Shader parkShader;

        static readonly Vector3 X = Vector3.right, Y = Vector3.up, Z = Vector3.forward;
        static Vector3 V(float x, float y, float z) => new Vector3(x,y,z);
        static Vector3 RingPoint(float a) => ParkMesh.Radial(a);
        const float Turn = ParkMesh.Turn;
        const byte Paint = 0, Alloy = 1, Glass = 2, Glow = 3, Tile = 4,
            Rubber = 5, Leaf = 6, Water = 7, Fabric = 8, Marquee = 9, Cloud = 10;
        static Color32 C(int rgb, byte finish = Paint) =>
            new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, finish);
        static Color32 Darken(Color32 colour, float scale) => ParkMesh.Tint(colour, scale);

        static readonly Color32
            Porcelain = C(0xfffbf7), Pearl = C(0xe7eeff), Silver = C(0xa0badc),
            Slate = C(0x4966a1), Ink = C(0x23326e), RubberBlue = C(0x253063, Rubber),
            Cobalt = C(0x214ccc), Blue = C(0x2278f6), Aqua = C(0x29c5fb),
            SkyGlass = C(0x137ace, Glass), Visor = C(0x102452, Glass),
            Sun = C(0xffc526, Alloy), Amber = C(0xf68e17, Alloy), Lemon = C(0xffdc38),
            Tangerine = C(0xff8c27), Coral = C(0xf7526f), Rose = C(0xf55ab5),
            Purple = C(0x8054e6), Mint = C(0x18dabe), Ice = C(0x66f8ff, Glow),
            Lit = C(0xfffce2, Glow), Pool = C(0x17c5f4, Water),
            Moss = C(0x197756, Leaf), Grass = C(0x66b931, Leaf),
            Lime = C(0xb7e638, Leaf), Pine = C(0x218450, Leaf),
            Bark = C(0x995441, Rubber), Wood = C(0xcb743a);

        // One writer is cleared and reused between batches, then released.
        ParkMesh m;
        Material material;
        Texture2D grain;
        readonly List<Mesh> meshes = new List<Mesh>();
        bool detailed;
        Transform rotor;
        Transform[] cabins;
        readonly List<Drifter> drifters = new List<Drifter>();
        struct Drifter
        {
            public Transform part;
            public Vector3 anchor, movement;
            public float phase;
        }

        void Start()
        {
            if (!parkShader) parkShader = Shader.Find("StarRush/SkyPark");
            if (!parkShader || !parkShader.isSupported)
            {
                Debug.LogError("SkyPark shader unavailable. Keeping original court visible.", this);
                return;
            }
            detailed = QualitySettings.GetQualityLevel() > 0;
            grain = CreateGrain();
            material = new Material(parkShader) { name = "Sky Park • enamel, foliage and stone" };
            material.SetTexture("_Paving", grain);
            m = new ParkMesh(QualitySettings.GetQualityLevel());
            BuildPlaza();
            BuildRoutes();
            BuildPromenade();
            BuildAttractions();
            if(TrainingRound.Choice==Drill.Match)BuildMatch();
            m.Distant = true;
            BuildHorizon();
            m = null;

            HideRenderers("SkyPark");
            HideRenderers("LeagueBeacon");
            HideRenderers("Park trim");
        }

        partial void BuildPlaza();
        partial void BuildRoutes();
        partial void BuildPromenade();
        partial void BuildAttractions();
        partial void BuildHorizon();

        void HideRenderers(string rootName)
        {
            GameObject root = GameObject.Find(rootName);
            if (!root || root.scene != gameObject.scene) return;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                if (r.name != "Ground shadow" && r.name != "Contact")
                    r.enabled = false;
        }

        Transform Batch(string label, bool shadows = true, Transform parent = null, float margin = 0)
        {
            var go = new GameObject(label, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent ? parent : transform, false);
            var mesh = m.Finish(label, margin);
            meshes.Add(mesh);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            return go.transform;
        }

        void Drift(Transform part, Vector3 anchor, Vector3 movement, float phase)
        {
            part.localPosition = anchor;
            drifters.Add(new Drifter { part = part, anchor = anchor, movement = movement, phase = phase });
        }

        void Update()
        {
            float t = Time.timeSinceLevelLoad;
            if (rotor)
            {
                Quaternion roll = Quaternion.AngleAxis(t * 3.8f, Z);
                rotor.localRotation = roll;
                // Each cabin hangs vertically from its own spoke while travelling.
                Quaternion upright = Quaternion.Inverse(roll);
                for (int i = 0; i < cabins.Length; i++) cabins[i].localRotation = upright;
            }
            for (int i = 0; i < drifters.Count; i++)
            {
                Drifter d = drifters[i];
                float a = d.phase + t * .18f;
                d.part.localPosition = d.anchor + Vector3.Scale(d.movement,
                    V(Sin(a), Cos(a * 1.8f), Sin(a + 2)));
            }
        }

        // Periodic grain with independent fine, broad and streaked variations.
        // Small, filtered and local to this scene so paving does not shimmer.
        static Texture2D CreateGrain()
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true)
            {
                name = "Ceramic grain", wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear, anisoLevel = 4
            };
            var pixels = new Color32[size * size];
            var rng = new System.Random(1609);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float a = Turn * x / size, b = Turn * y / size;
                float broad = .49f * Sin(a + 2 * b) + .24f * Cos(3 * a - 2 * b)
                            + .18f * Sin(6 * a + 3 * b) + .09f * Sin(13 * a - 3 * b);
                float streak = Sin(4 * a + b + broad * 2) * .55f + Sin(9 * a + 2 * b) * .45f;
                pixels[y * size + x] = new Color32((byte)rng.Next(52,204),
                    (byte)(128 + broad * 106), (byte)(128 + streak * 94), 255);
            }
            tex.SetPixels32(pixels);
            tex.Apply(true, true);
            return tex;
        }

        void OnDestroy()
        {
            foreach (var mesh in meshes) if (mesh) Destroy(mesh);
            if (material) Destroy(material);
            if (grain) Destroy(grain);
        }
    }
}
