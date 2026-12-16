using UnityEngine;
using static UnityEngine.Mathf;

namespace StarRush
{
    public sealed partial class SkyParkArt
    {
        void Daisy(Vector3 p, float radius, Color32 paint)
        {
            // Slightly cupped petals, tilted towards the front of the bed.
            Vector3 dir = V(0,.69f,.724f);
            Vector3 normal = V(0,.724f,-.69f);
            for (int k = 0; k < 7; k++)
            {
                float a = Turn * k / 7;
                Vector3 axis = (X * Sin(a) + dir * Cos(a)) * radius;
                Vector3 perp = (X * Cos(a) - dir * Sin(a)) * (.3f * radius);
                Vector3 tip = p + axis + normal * (.12f * radius);
                Vector3 center = p + axis * .61f;
                m.Face(p,center-perp,tip,center+perp,paint);
                m.Facet(p + normal * (.31f * radius),p + axis * .33f,
                    p + (X * Sin(a+Turn/7) + dir * Cos(a+Turn/7)) * (.33f * radius),Lemon);
            }
        }

        void Hedge(Vector3 p, float length, float depth = .88f)
        {
            m.Case(p + Y*.304f,V(length,.61f,depth),Pearl,.14f,.055f);
            m.Case(p + Y*.594f,V(length+.08f,.116f,depth+.07f),Porcelain,.16f,.033f);
            m.Case(p + Y*.703f,V(length-.18f,.217f,depth-.138f),Moss,.235f,.072f);
            int count = CeilToInt(length/.716f);
            for (int k = 0; k < count; k++)
            {
                var q = p + V(length*((k+.5f)/count-.5f),.78f,0);
                m.Dome(q,V(.565f,.315f + .06f*Cos(k*4),depth*.472f),Pine,k%2==0?Grass:Lime,7,4,.136f,k);
                Daisy(q + V(.09f,.225f,-depth*.34f),.177f,k%3 == 0 ? Lemon : Porcelain);
                if (detailed) Daisy(q + V(-.16f,.12f,-depth*.44f),.118f,k%2 == 0 ? Coral : Porcelain);
            }
            for (int i = 0; i < 2; i++)
            {
                var light = p + V(length * (i-.5f)*.57f,.3f,-depth*.5f);
                m.Case(light,V(.864f,.275f,.094f),Cobalt,.046f,.019f,1);
                m.Case(light-Z*.043f,V(.69f,.148f,.073f),Ice,.034f,.016f,1);
            }
        }

        void Topiary(Vector3 p, float size)
        {
            m.Rod(p,p+Y*size*.66f,.084f*size,Bark,7,.76f);
            for (int i = 0; i < 3; i++)
            {
                float t = i/3f;
                Vector3 a = p + Y*(size * (.17f + .195f*i));
                Vector3 b = a + Y*(size * (.45f - .045f*t));
                float r = size * (.258f - t*.138f);
                m.Rod(a,b,r,i==0?Pine:i==1?Grass:Lime,11,i==2?.035f:.27f,true);
                m.Dome(a+Y*(.043f*size),V(r,r*.483f,r),Moss,i==0?Pine:Grass,10,4,.08f,i);
            }
        }

        void Tree(Vector3 p, float scale, int seed)
        {
            // Bent trunk with spreading roots, a fork and offset leaf clusters.
            var spine = new[]
            {
                p, p + V(-.15f,1.17f,.06f)*scale, p + V(.12f,2.22f,0)*scale,
                p + V(.06f,3.62f,.16f)*scale, p + V(-.16f,4.53f,0)*scale
            };
            m.Tube(spine,.342f*scale,Bark,9,.35f);
            for (int i = 0; i < 5; i++)
            {
                Vector3 radial = RingPoint(i * Turn/5 + seed);
                m.Rod(p+Y*(.65f*scale),p+radial*(.75f*scale),.191f*scale,Bark,6,.36f);
                var joint = spine[2] + (radial*.88f + Y*(.62f+.24f*Sin(i*8)))*scale;
                Vector3 crown = joint + (radial * .42f + Y*.78f)*scale;
                m.Rod(spine[2],joint,.201f*scale,Bark,7,.78f);
                m.Rod(joint,crown,.162f*scale,Bark,7,.64f);
                Color32 tip = i % 2 == 0 ? Grass : Lime;
                m.Dome(crown,V(1.13f,1.14f,1.08f)*scale,Pine,tip,9,5,.143f,i*1.2f+seed);
                if (!detailed) continue;
                for (int j = -1; j <= 1; j += 2)
                {
                    Vector3 off = radial*.82f + Vector3.Cross(Y,radial)*(.39f*j);
                    m.Dome(crown+(off + Y*(.3f+.16f*j))*scale,
                        V(.532f,.534f,.561f)*scale,Pine,tip,7,4,.141f,j+i);
                }
            }
            m.Dome(spine[4],V(1.876f,1.48f,1.811f)*scale,Moss,Lime,11,6,.142f,seed);
            for (int k = 0; k < 3; k++)
            {
                var q = spine[4] + (RingPoint(k*Turn/3+seed) * 1.11f + Y*.63f) * scale;
                m.Dome(q,V(.997f,.727f,.99f)*scale,Grass,Lime,8,4,.09f,k);
            }
        }

        void GardenRoundel(Vector3 p, int seed)
        {
            m.Drum(p+Y*.195f,2.736f,.389f,Slate,.079f,32);
            m.Drum(p+Y*.55f,2.628f,.667f,Pearl,.095f,32);
            m.Drum(p+Y*.89f,2.694f,.146f,Sun,.04f,32);
            m.Drum(p+Y*.997f,2.594f,.139f,Grass,.04f,32);
            for (int k = 0; k < 17; k++)
            using (m.At(p,k*(360f/17)))
            {
                m.Dome(V(0,1.148f,-2.216f),V(.59f,.397f,.47f),Moss,k%3==0?Grass:Lime,7,4,.08f,k);
                Daisy(V(0,1.454f,-2.49f),.216f,k%3==0?Coral:Porcelain);
            }
            Tree(p + Y*1.034f,1.11f,seed);
            Topiary(p + V(1.287f,.986f,.7f),2.29f);
            Topiary(p + V(-1.303f,.986f,-.294f),1.778f);
        }

        void Lamp(Vector3 p)
        {
            m.Drum(p+Y*.2f,.296f,.4f,Ink,.054f,12,.82f);
            m.Drum(p+Y*.487f,.242f,.294f,Blue,.03f,12,.74f);
            m.Drum(p+Y*.66f,.193f,.079f,Sun,.024f,12);
            m.Rod(p+Y*.657f,p+Y*3.75f,.124f,Pearl,9,.76f);
            var canopy = new[]{ p+Y*3.48f,p+Y*3.75f,p+V(0,4.01f,-.16f),
                p+V(0,4.15f,-.384f),p+V(0,4.17f,-.79f),p+V(0,4.01f,-.913f) };
            m.Tube(canopy,.096f,Cobalt,8,.75f);
            Vector3 cap = p + V(0,3.963f,-.913f);
            m.Drum(cap,.39f,.147f,Sun,.023f,14,.57f);
            m.Dome(cap-Y*.231f,V(.312f,.366f,.312f),Ice,Lit,12,6);
            m.Drum(cap-Y*.529f,.203f,.094f,Cobalt,.029f,12,.96f);
        }

        void Bench(Vector3 p)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 a = p + X*(s*1.043f);
                var leg = new[]{a-Z*.36f,a+V(0,.44f,-.28f),a+V(0,.521f,-.17f),
                    a+V(0,.521f,.226f),a+V(0,.436f,.318f),a+Z*.415f};
                m.Tube(leg,.082f,Cobalt);
                m.Rod(a+V(0,.441f,.252f),a+V(0,1.19f,.468f),.078f,Ink);
                m.Tube(new[]{a+V(0,.519f,-.257f),a+V(0,.81f,-.24f),
                    a+V(0,.84f,-.139f),a+V(0,.84f,.35f)},.052f,Sun);
            }
            for (int i = 0; i < 4; i++)
                m.Case(p+V(0,.587f,-.293f+.19f*i),V(2.63f,.094f,.169f),i%2==0?Wood:Tangerine,.052f,.02f,1);
            for (int i = 0; i < 3; i++)
                m.Case(p+V(0,.798f+.167f*i,.274f+.045f*i),V(2.63f,.146f,.113f),Wood,.047f,.02f,1);
        }

        // The decorative promenade sits outside the playable rectangle. A
        // continuous lip and separated posts preserve sightlines from the court.
        void Railing(Vector3 start, Vector3 end, int sections, bool tall = false)
        {
            float h = tall ? 1.08f : .81f;
            m.Rod(start+Y*h,end+Y*h,.077f,Cobalt,8);
            m.Rod(start+Y*(h*.58f),end+Y*(h*.58f),.047f,Aqua,7);
            m.Rod(start+Y*.166f,end+Y*.166f,.063f,Pearl,7);
            if (!detailed && sections >= 12) sections = sections*2/3;
            for (int j = 0; j <= sections; j++)
            {
                Vector3 p = Vector3.Lerp(start,end,(float)j/sections);
                m.Rod(p,p+Y*(h+.06f),.092f,Blue,7,.87f);
                if (detailed || !tall) m.Drum(p+Y*.142f,.16f,.229f,Pearl,.025f,8,.82f);
                m.Drum(p+Y*(h+.063f),.134f,.127f,j%3==0?Sun:Porcelain,.034f,8,.79f);
            }
        }

        partial void BuildPromenade()
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int t = -1; t <= 1; t += 2)
                    GardenRoundel(V(34*side,0,26*t),side*3+t);
                Batch(side<0?"West • terrace gardens":"East • terrace gardens");
                m.Distant = true;
                using (m.At(Z*(side*32),side < 0 ? 180 : 0))
                {
                    m.Case(V(0,-.64f,1.92f),V(96,1.27f,4.39f),Pearl,.83f,.19f,3);
                    Railing(V(-47,0,3.38f),V(47,0,3.38f),36,true);
                    for (int i = -4; i <= 4; i++)
                    {
                        float x = 10.49f*i;
                        if (side < 0 && Abs(x+20) < 9) continue;
                        Hedge(V(x,0,1.76f),5.45f);
                        if (i%2==0)
                        {
                            Topiary(V(x,0,2.35f),3.45f+i*.21f);
                            Lamp(V(x-3.486f,0,1.13f));
                        }
                        else
                        {
                            Tree(V(x,.051f,2.796f),.84f,i);
                            Bench(V(x-4.148f,0,1.82f));
                        }
                    }
                }
                Batch(side<0?"South • riverside walk":"North • café walk",m.Quality>=2);
                using (m.At(X*(side*48),side*90))
                {
                    m.Case(V(0,-.67f,1.962f),V(71,1.325f,4.45f),Pearl,.82f,.16f,3);
                    Railing(V(-34,0,3.41f),V(34,0,3.41f),26,true);
                    for (int i = -3; i <= 3; i++)
                    {
                        float x = i*9.58f;
                        Hedge(V(x,0,1.15f),4.92f);
                        Lamp(V(x+3.17f,0,1.63f));
                        if (i%2!=0) Tree(V(x,0,2.66f),1.12f,i);
                        else Topiary(V(x,0,2.33f),4.254f);
                    }
                }
                Batch(side<0?"Azure • outer garden":"Coral • outer garden",m.Quality>=2);
                m.Distant = false;
            }
        }
    }
}
