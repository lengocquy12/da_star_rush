using UnityEngine;
using static UnityEngine.Mathf;

namespace StarRush
{
    public sealed partial class SkyParkArt
    {
        partial void BuildHorizon()
        {
            // Offset the banks from the court axes to leave windows through to
            // the existing sky panorama. No skyline object submits shadow draws.
            for (int i = 0; i < 4; i++)
            {
                using (m.At(Vector3.zero,90*i))
                {
                    float distance = i%2 == 0 ? 56 : 69;
                    using (m.At(V(-22,8.131f+2.26f*i,distance),i*37))
                        SkyIsland(9.27f,true);
                    using (m.At(V(39,4.832f+1.89f*i,distance+7),i*52))
                        SkyIsland(7.191f,false);
                    if (detailed)
                    using (m.At(V(9,16.07f-i,86),i*43))
                        SkyIsland(4.831f,false);
                    Clouds(V(-14,1.991f,distance+7),1.24f,i);
                    Clouds(V(32,.629f,distance-3),.97f,i+1);
                    Clouds(V(-47,9.359f,distance+17),.846f,i+3);
                }
                Batch("Cloud district " + (i+1),false);
            }
            Clouds(Vector3.zero,1.04f,6);
            Drift(Batch("Cirrus • north layer",false),V(8,11,74),V(7,.5f,2),3.89f);
            Clouds(Vector3.zero,.883f,1);
            Drift(Batch("Cirrus • south layer",false),V(6,14,-72),V(8,.62f,2),1.23f);

            Balloon(V(24,14.84f,29.341f),3.824f,Blue,Lemon,2.377f,58);
            Balloon(V(-47,13.849f,-15.625f),3.184f,Rose,Tangerine,4.67f,-110);
            Balloon(V(-19,19.858f,41.011f),3.164f,Purple,Mint,1.208f,-16);
            if (detailed) Balloon(V(55,21.382f,-14.323f),2.796f,Mint,Aqua,5.271f,102);
        }

        void Clouds(Vector3 center, float scale, int seed)
        {
            var shadow = C(0xb8d8ff,Cloud);
            var white = C(0xfffeff,Cloud);
            for (int i = 0; i < 8; i++)
            {
                float r = (1.863f + Sin(4.718f*i+seed)*.734f) * (i==3 ? 1.637f : 1);
                Vector3 p = center + V((i-3.5f)*2.61f, .86f*Sin(i+seed), Cos(i*2)*2.335f)*scale;
                m.Dome(p,V(r*1.813f,r*.865f,r*1.971f)*scale,shadow,white,9,5,.076f,i+seed);
            }
        }

        void SkyIsland(float radius, bool palace)
        {
            m.Drum(Y*(-.34f*radius),radius*.429f,.711f*radius,Slate,.41f,16,2.25f);
            m.Drum(Y*(-.038f*radius),radius*.946f,.119f*radius,Moss,.128f,22,1.05f);
            m.Drum(Y*(.026f*radius),radius,.088f*radius,Grass,.213f,22,.973f);
            for (int i = 0; i < 15; i++)
            {
                float t = i * Turn/15;
                Vector3 radial = RingPoint(t);
                float h = (.61f+.42f*Sin(3.71f*i))*radius;
                Vector3 rock = radial * (radius*.799f) - Y*(radius*.1f);
                m.Rod(rock,rock*.82f-Y*h,.214f*radius,i%2==0?Slate:Silver,6,.091f,true);
                Vector3 crown = radial*(radius*.891f)+Y*(.063f*radius);
                m.Dome(crown,V(.224f,.123f,.201f)*radius,Pine,i%2==0?Grass:Lime,7,4,.095f,i);
                if (i%4==1) Topiary(radial*(.68f*radius),(.326f+.167f*Cos(i))*radius);
                if (i%6!=3) continue;
                // Pale streaks of water dip into the lower bank of clouds.
                Vector3 lip = radial*(radius*.93f)+Y*(.098f*radius);
                m.Tube(new[]{lip,lip+radial*(.108f*radius),
                    lip+radial*(.157f*radius)-Y*(.176f*radius),lip+radial*(.169f*radius)-Y*(1.44f*radius)},
                    .068f*radius,Pool,7,.394f);
            }
            if (!palace)
            {
                Spire(Y*(radius*.069f),radius*.86f);
                return;
            }
            m.Drum(Y*1.741f,radius*.612f,2.43f,Pearl,.224f,20,.846f);
            m.Drum(Y*3.07f,radius*.558f,.375f,Sun,.091f,20);
            Spire(Y*3.12f,radius*1.368f);
            for (int i = 0; i < 5; i++)
                Spire(RingPoint(i*Turn/5)*(radius*.456f)+Y*2.65f,radius*(.667f+.131f*Cos(2*i)));
            using (m.At(Y*6.231f,Quaternion.Euler(86,0,0)))
            {
                m.Arc(Vector3.zero,radius*.917f,radius*.917f,.117f,Sun,38,0,Turn,6);
                m.Arc(Z*.221f,radius*.978f,radius*.978f,.081f,Ice,38,0,Turn,6);
            }
        }

        void Spire(Vector3 p, float height)
        {
            float r = height * .154f;
            m.Drum(p+Y*(height*.173f),r,height*.346f,Pearl,r*.089f,10,.915f);
            m.Drum(p+Y*(height*.311f),r*1.068f,height*.045f,Sun,r*.055f,10);
            m.Drum(p+Y*(height*.598f),r*.943f,height*.543f,Blue,r*.051f,10,.179f);
            for (int j = 0; j < 5; j++)
            {
                Vector3 side = RingPoint(j*Turn/5);
                m.Rod(p+Y*(height*.32f)+side*(r*.897f),
                    p+Y*(height*.846f)+side*(r*.18f),.167f*r,Porcelain,5,.36f);
            }
            m.Rod(p+Y*(height*.85f),p+Y*height,r*.241f,Sun,6,.12f);
            m.Dome(p+Y*(height*.887f),Vector3.one*(.196f*r),Amber,Lemon,7,4);
        }

        void Balloon(Vector3 anchor, float size, Color32 primary, Color32 secondary, float phase, float yaw)
        {
            // Latitudes and colour gores are modelled separately so each panel
            // bows gently away from the stitched seams of the envelope.
            const int panels = 12, slices = 3;
            float[] heights = { -1.363f,-1.119f,-.986f,-.777f,-.427f,-.067f,.245f,.551f,.791f,.958f,1.056f };
            float[] widths = { .239f,.347f,.466f,.662f,.872f,.979f,.956f,.821f,.622f,.397f,.109f };
            using (m.At(Vector3.zero,yaw))
            {
                for (int k = 0; k < panels*slices; k++)
                {
                    float a = Turn*k/(panels*slices), b = Turn*(k+1)/(panels*slices);
                    Vector3 left = RingPoint(a) * (k%slices==0?.969f:1);
                    Vector3 right = RingPoint(b) * ((k+1)%slices==0?.969f:1);
                    int panel = k/slices;
                    for (int i = 0; i < heights.Length-1; i++)
                    {
                        Vector3 lo = Y * heights[i], hi = Y * heights[i+1];
                        Color32 c = panel%2==0 ? primary : Porcelain;
                        if (i==1 || i==9) c = secondary;
                        if (i==0) c = Cobalt;
                        m.Face((lo+left*widths[i])*size,(lo+right*widths[i])*size,
                            (hi+right*widths[i+1])*size,(hi+left*widths[i+1])*size,c);
                    }
                }
                m.Drum(Y*(1.049f*size),.156f*size,.061f*size,Sun,.024f*size,12,.792f);
                m.Drum(Y*(-1.358f*size),.278f*size,.092f*size,Sun,.028f*size,12);
                m.Drum(Y*(-1.871f*size),.247f*size,.322f*size,Wood,.039f*size,12,1.159f);
                m.Drum(Y*(-1.715f*size),.314f*size,.084f*size,Sun,.021f*size,12);
                m.Drum(Y*(-1.944f*size),.266f*size,.067f*size,Cobalt,.017f*size,12);
                for (int j = 0; j < 4; j++)
                {
                    Vector3 n = RingPoint(Turn*j/4 + .785f);
                    m.Rod((n*.219f-Y*1.36f)*size,(n*.271f-Y*1.713f)*size,.026f*size,Ink,6);
                }
                m.Dome(-Z*(.887f*size),V(.486f,.496f,.124f)*size,Cobalt,Blue,14,7);
                m.Star(-Z*size,.422f*size,.103f*size,Sun,.121f);
            }
            Drift(Batch("Sky ferry • striped balloon",false),anchor,V(3.861f,1.349f,3.111f),phase);
        }
    }
}
