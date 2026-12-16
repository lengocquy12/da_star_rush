using UnityEngine;
using static UnityEngine.Mathf;

namespace StarRush
{
    public sealed partial class SkyParkArt
    {
        // Reusable inlaid court graphics. Height is measured from the contact
        // surface, keeping the uppermost layer below the foot shadow plane.
        void Stripe(Vector3 center, float w, float length, Color32 c)
        {
            Vector3 x = X * (w * .5f);
            Vector3 z = Z * (length * .5f);
            m.Face(center-x-z, center-x+z, center+x+z, center+x-z, c);
        }

        void Arrow(Vector3 p, float w, float length, float thickness, Color32 c)
        {
            Vector3 left = p - X * (.5f * w);
            Vector3 right = p + X * (.5f * w);
            Vector3 peak = p + Z * length;
            Vector3 t = Z * thickness;
            m.Face(left, left+t, peak+t, peak, c);
            m.Face(peak, peak+t, right+t, right, c);
        }

        void InsetStar(Vector3 p, float r, Color32 c, int tips = 5, float valley = .52f)
        {
            for (int i = 0; i < tips * 2; i++)
            {
                float a = i * PI / tips;
                bool tip = i % 2 == 0;
                m.Facet(p, p + RingPoint(a) * (r * (tip ? 1 : valley)),
                    p + RingPoint(a + PI / tips) * (r * (tip ? valley : 1)), c);
            }
        }

        // A pair of swept enamel wings. The longer outer vane is raised so all
        // three bands remain readable on the small barrier crests as well.
        void Wings(Vector3 p, float scale, Color32 c, Color32 edge)
        {
            for (int s = -1; s <= 1; s += 2)
            for (int k = 0; k < 3; k++)
            {
                Vector3 root = p + V(.36f * s, .22f - .3f*k, .025f*k) * scale;
                float reach = (1.58f - .3f*k) * scale;
                Blade(root, reach, scale, s, k, edge);
                Blade(root - Z * (.04f * scale), reach * .936f, scale * .76f, s, k, c);
            }
        }

        void Blade(Vector3 root, float width, float height, int sign, int row, Color32 c)
        {
            Vector3 a = Vector3.zero, b = Vector3.zero;
            int segments = height < 1 ? (detailed ? 4 : 3) : 6;
            for (int j = 0; j <= segments; j++)
            {
                float t = (float)j / segments;
                float arc = t * t * (.52f - .13f * row);
                Vector3 p = root + V(sign * width * t, height * arc, height * .048f * t);
                Vector3 low = p - Y * (height * .19f * (1 - t*t*t*t));
                Vector3 high = p + Y * (height * .156f);
                if (j > 0)
                {
                    Vector3 back = Z * (.13f * height);
                    if (sign > 0)
                    {
                        m.Face(a,b,high,low,c);
                        m.Face(b,b+back,high+back,high,c);
                        m.Face(a,low,low+back,a+back,c);
                        m.Face(a+back,low+back,high+back,b+back,c);
                    }
                    else
                    {
                        m.Face(a,low,high,b,c);
                        m.Face(b,high,high+back,b+back,c);
                        m.Face(a,a+back,low+back,low,c);
                        m.Face(a+back,b+back,high+back,low+back,c);
                    }
                    if (j == segments)
                    {
                        if (sign > 0) m.Face(low,high,high+back,low+back,c);
                        else m.Face(low,low+back,high+back,high,c);
                    }
                }
                a = low;
                b = high;
            }
        }

        void Crest(Vector3 p, float scale, bool winged = true)
        {
            if (winged) Wings(p + Z * (.07f * scale), scale, Porcelain, Blue);
            m.Star(p, scale * .76f, scale * .16f, Amber);
            m.Star(p - Z * (.08f * scale), scale * .68f, scale * .23f, Sun);
        }

        void Comet(Vector3 origin, float scale)
        {
            for (int k = 0; k < 3; k++)
            {
                var path = new Vector3[14];
                for (int i = 0; i < path.Length; i++)
                {
                    float t = (float)i / (path.Length - 1);
                    path[i] = origin + scale * V(
                        Lerp(-1.85f + k * .52f, .36f, t) + t * t * (.08f + .19f * k),
                        -1.42f + .17f*k + 1.74f * (2*t-t*t) - .14f*k*t,
                        .16f - k * .13f);
                }
                m.Tube(path, .025f * scale, k == 1 ? Amber : Sun, 10, k == 1 ? 6.5f : 8.5f, true);
            }
            m.Star(origin + V(.54f,.33f,-.17f) * scale, .88f * scale, .38f * scale, Sun, .24f);
        }

        void Screen(Vector3 center, float width, float height, Color32 colour)
        {
            using (m.At(center))
            {
                m.Case(Vector3.zero, V(width + .38f,height + .38f,.42f), Pearl, .18f, .082f);
                m.Case(-Z * .15f, V(width + .2f,height + .2f,.24f), Ink, .1f, .05f);
                Vector3 x = X * (.5f * width), y = Y * (.5f * height), z = -Z * .278f;
                var screen = colour;
                screen.a = Marquee;
                m.Face(z-x-y,z-x+y,z+x+y,z+x-y,screen);
                float r = Min(width * .26f, height * .52f);
                Comet(-Z * .52f, r * .68f);
                // The same animated scan sweeps across each speed mark.
                for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < 3; i++)
                {
                    float x0 = side * width * (.30f + i * .064f);
                    float shift = side * width * .043f;
                    float d = width * .04f;
                    float h = height * .26f;
                    Color32 c = C(i == 0 ? 0x3caddf : i == 1 ? 0xa0f8ff : 0xe5fff7, Marquee);
                    m.Face(V(x0,-h,-.296f),V(x0+shift,0,-.296f),
                        V(x0+shift+d,0,-.296f),V(x0+d,-h,-.296f),c,i*.24f,(i+1)*.24f);
                    m.Face(V(x0+shift,0,-.296f),V(x0,h,-.296f),
                        V(x0+d,h,-.296f),V(x0+d+shift,0,-.296f),c,i*.24f,(i+1)*.24f);
                }
            }
        }

        void Pennant(Vector3 origin, float poleHeight, Color32 paint, int direction)
        {
            m.Drum(origin + Y * .21f, .32f, .42f, Cobalt, .04f, 12, .76f);
            m.Drum(origin + Y * .42f, .26f, .095f, Sun, .024f, 12);
            m.Rod(origin + Y*.43f,origin + Y*poleHeight,.095f,Pearl,10,.66f);
            Vector3 top = origin + Y * poleHeight;
            m.Dome(top,V(.18f,.23f,.18f),Amber,Sun,8,5);
            m.Rod(top - Y*.32f, top + V(direction * 2.16f,-.32f,0), .066f, Sun, 8, 1, true);
            Color32 cloth = paint, trim = Lemon, bright = Pearl;
            cloth.a = Fabric;
            trim.a = Fabric;
            bright.a = Fabric;
            const int count = 12;
            for (int i = 0; i < count; i++)
            {
                float t0 = (float)i / count, t1 = (float)(i + 1) / count;
                Vector3 a = top + V((.22f + t0 * 1.82f) * direction,-.39f,0);
                Vector3 b = top + V((.22f + t1 * 1.82f) * direction,-.39f,0);
                float h0 = 2.96f - Abs(t0-.5f) * 1.15f;
                float h1 = 2.96f - Abs(t1-.5f) * 1.15f;
                float v0 = Abs(t0-.5f) * .57f;
                float v1 = Abs(t1-.5f) * .57f;
                ClothPanel(a,b,0,0,.34f-v0,.34f-v1,t0,t1,trim);
                ClothPanel(a,b,.34f-v0,.34f-v1,.97f-v0,.97f-v1,t0,t1,cloth);
                ClothPanel(a,b,.97f-v0,.97f-v1,1.11f-v0,1.11f-v1,t0,t1,bright);
                ClothPanel(a,b,1.11f-v0,1.11f-v1,h0-.14f,h1-.14f,t0,t1,cloth);
                ClothPanel(a,b,h0-.14f,h1-.14f,h0,h1,t0,t1,trim);
            }
        }

        void ClothPanel(Vector3 l, Vector3 r, float topL, float topR, float bottomL,
            float bottomR, float u0, float u1, Color32 c)
        {
            Vector3 a = l - Y * bottomL, b = l - Y * topL;
            Vector3 d = r - Y * bottomR, e = r - Y * topR;
            m.Face(a,b,e,d,c,u0,u1);
            m.Face(d,e,b,a,c,u1,u0);
        }
    }
}
