using UnityEngine;
using static UnityEngine.Mathf;

namespace StarRush
{
    public sealed partial class SkyParkArt
    {
        partial void BuildRoutes()
        {
            Bridge();
            Batch("Skyway • bridge, ramps and vaulted spans",true,null,.34f);
            for (int s = -1; s <= 1; s += 2)
            {
                Color32 team = s < 0 ? Blue : Coral;
                Viaduct(s);
                Kiosk(s,team);
                Batch(s < 0 ? "Sunrise • west market" : "Sunrise • east market",true,null,.34f);
                for (int t = -1; t <= 1; t += 2)
                {
                    using (m.At(V(s*10,0,t*7),-s*t*.28f*Rad2Deg))
                        Bumper(6,1.5f,1.36f,team);
                    using (m.At(V(26*s,0,12*t),s*90))
                        Bumper(4,5,2.3f,team);
                }
                using (m.At(V(8*s,4,-22),s*90))
                    Bumper(5,2,1.4f,team);
                Batch(s < 0 ? "Azure • lane barriers" : "Coral • lane barriers");
                using (m.At(V(37*s,0,0),s*90))
                    Gate(team);
                Batch(s < 0 ? "Azure • departure arch" : "Coral • departure arch",true,null,.34f);
            }
        }

        void Bumper(float width, float depth, float height, Color32 team)
        {
            float hw = width * .5f;
            float front = -.5f * depth;
            float half = height * .5f;
            m.Case(Y*.14f,V(width,.28f,depth),RubberBlue,.24f,.064f,3);
            m.Case(Y*.234f,V(width+.009f,.088f,depth+.009f),Ice,.238f,.022f);
            m.Case(Y*(half+.023f),V(width-.047f,height-.361f,depth-.064f),Cobalt,.227f,.083f,3);
            m.Case(Y*(height-.114f),V(width,.228f,depth),Porcelain,.206f,.069f,3);
            m.Case(Y*(height-.007f),V(width-.836f,.027f,depth-.396f),team,.138f,.012f);
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s*(hw-.246f);
                m.Case(V(x,half,0),V(.487f,height-.024f,depth+.029f),Pearl,.161f,.081f,3);
                m.Case(V(x-s*.249f,half,0),V(.124f,height+.016f,depth+.044f),Sun,.058f,.022f);
                for (int j = 0; j < 3; j++)
                    m.Case(V(s*(hw-.012f),half + (j-1)*.143f,0),
                        V(.083f,.073f,Min(1.83f,depth-.72f)),Slate,.037f,.02f,1);
            }
            for (int face = 0; face < 2; face++)
            using (m.At(Vector3.zero,180*face))
            {
                m.Case(V(0,half,front+.026f),V(width-1.36f,height-.658f,.096f),Ink,.04f,.021f,1);
                m.Case(V(0,half+.027f,front-.011f),V(width-1.493f,height-.771f,.071f),Cobalt,.033f,.014f,1);
                float scale = Min(.7f*height-.287f,(width-1.59f)*.223f);
                Crest(V(0,half+.042f,front-.115f),scale,depth<2.5f);
                for (int s = -1; s <= 1; s += 2)
                {
                    m.Dome(V(s*(hw-.231f),half+.137f,front-.03f),V(.083f,.083f,.037f),Amber,Sun,7,4);
                    m.Dome(V(s*(hw-.231f),half-.137f,front-.03f),V(.06f,.06f,.04f),Aqua,Ice,7,4);
                    if (width<4.5f) continue;
                    for (int j = 0; j < 2; j++)
                    using (m.At(V(s*(hw-.883f-j*.28f),half+.03f,front-.064f),
                        Quaternion.Euler(0,0,-s*23)))
                        m.Case(Vector3.zero,V(.131f,.378f,.073f),j==0?team:Ice,.026f,.016f,1);
                }
            }
        }

        void Gate(Color32 team)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                // Original Gate and Deflector mesh bounds, in the gate frame.
                Vector3 p = X*(s*7);
                m.Case(p+Y*1.696f,V(5,3.392f,2),Pearl,.256f,.105f,3);
                m.Case(p+Y*.265f,V(5.04f,.54f,2.039f),Cobalt,.28f,.078f);
                m.Case(p+Y*2.723f,V(5.038f,.864f,2.039f),team,.29f,.09f);
                m.Case(p+Y*3.322f,V(5.153f,.194f,2.143f),Sun,.29f,.061f);
                Screen(p+V(0,1.734f,-1.132f),3.72f,1.56f,team);

                Vector3 q = V(s*4,0,-5);
                m.Case(q+Y*1.6f,V(8,3.2f,2),Pearl,.274f,.094f,3);
                m.Case(q+Y*.294f,V(8,.593f,2.04f),Ink,.276f,.069f);
                m.Case(q+Y*2.966f,V(8.011f,.478f,2.045f),team,.25f,.077f);
                m.Case(q+Y*2.713f,V(8.012f,.094f,2.048f),Sun,.25f,.033f);
                for (int face = -1; face <= 1; face += 2)
                {
                    m.Case(q+V(0,1.666f,face),V(6.933f,1.724f,.128f),Slate,.06f,.039f);
                    m.Case(q+V(0,1.687f,face*1.058f),V(6.739f,1.54f,.069f),SkyGlass,.03f,.016f);
                    for (int k = -1; k <= 1; k++)
                    {
                        m.Case(q+V(k*1.62f,1.66f,face*1.096f),V(.108f,1.68f,.108f),Porcelain,.044f,.028f);
                        m.Case(q+V(k*2.42f,.308f,face*1.014f),V(1.041f,.129f,.088f),Ice,.036f,.021f);
                    }
                }
                // Masts stay anchored to the walls, off the centre lane.
                Pennant(V(7.38f*s,3.18f,-5),5.81f,team,s);
            }
            m.Case(Y*4,V(19,1.25f,2),Cobalt,.306f,.156f,3);
            m.Case(Y*3.507f,V(19.093f,.249f,2.136f),Pearl,.323f,.079f,3);
            m.Case(Y*4.621f,V(19.156f,.167f,2.151f),Sun,.328f,.062f,3);
            // Upper semicircle and winged crown form the landmark beyond the
            // deflectors. The original horizontal beam below remains walkable.
            Vector3 origin = Y*4.516f;
            m.Arc(origin,5.18f,4.14f,.727f,Cobalt,30);
            m.Arc(origin-Z*.488f,5.18f,4.14f,.412f,Porcelain,30);
            m.Arc(origin-Z*.752f,5.18f,4.14f,.212f,Sun,30);
            m.Arc(origin,4.37f,3.44f,.164f,Ice,30);
            m.Arc(origin-Z*.212f,4.68f,3.64f,.067f,Blue,30);
            for (int i = 0; i <= 10; i++)
            {
                float a = i * PI/10;
                Vector3 q = origin + V(5.18f*Cos(a),4.14f*Sin(a),-.945f);
                m.Dome(q,V(.105f,.105f,.092f),Ice,Lit,7,4);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                m.Case(V(5.19f*s,4.947f,0),V(1.808f,1.05f,2.08f),Porcelain,.238f,.101f);
                m.Case(V(5.19f*s,4.924f,-1.021f),V(1.199f,.67f,.14f),team,.069f,.035f);
                m.Case(V(6.531f*s,4.062f,-1.034f),V(4.29f,.167f,.117f),Ice,.054f,.019f);
                Crest(V(5.19f*s,4.997f,-1.177f),.51f,false);
                Topiary(V(8.076f*s,4.695f,.223f),2.933f);
            }
            Crest(V(0,8.481f,-1.132f),2.832f);
        }

        // Recessed arch bands only dip into the headroom above the player.
        void Span(Vector3 p, float width, float rise)
        {
            float rx = width * .5f;
            m.Arc(p,rx,rise,.191f,Slate,24);
            m.Arc(p-Z*.091f,rx,rise,.152f,Pearl,24);
            m.Arc(p-Z*.198f,rx,rise,.062f,Sun,24,0,PI,6);
            m.Arc(p-Y*.187f,rx-.121f,rise,.053f,Aqua,24,0,PI,6);
            for (int k = 0; k < 12; k++)
            {
                float t = k * PI/12;
                float u = (k+1)*PI/12;
                Vector3 a = p + V(rx*Cos(t),rise*Sin(t),0);
                Vector3 b = p + V(rx*Cos(u),rise*Sin(u),0);
                Vector3 topA = V(a.x,p.y+rise,p.z), topB = V(b.x,p.y+rise,p.z);
                if (k == 5) m.Facet(a,b,topA,Cobalt);
                else if (k == 6) m.Facet(a,b,topB,Blue);
                else m.Face(a,b,topB,topA,k%2==0?Blue:Cobalt);
            }
        }

        void Pier(Vector3 p, float width, float depth, float height)
        {
            m.Case(p+Y*(height*.5f),V(width,height,depth),Pearl,.271f,.102f);
            m.Case(p+Y*.218f,V(width+.061f,.436f,depth+.061f),Slate,.284f,.072f);
            m.Case(p+Y*.488f,V(width+.062f,.117f,depth+.062f),Sun,.286f,.033f);
            m.Case(p+Y*(height-.29f),V(width+.085f,.46f,depth+.081f),Cobalt,.299f,.074f);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Case(p+V(0,1.602f,depth*.5f*s),V(width*.38f,1.785f,.099f),Blue,.047f,.021f);
                m.Case(p+V(0,1.602f,(depth*.5f+.052f)*s),V(width*.18f,1.458f,.087f),Ice,.041f,.021f);
                if (depth < 4) continue;
                for (int k = -1; k <= 1; k++)
                {
                    var inset = p + V(s*width*.5f,1.644f,k*2.33f);
                    m.Case(inset,V(.102f,1.798f,1.934f),Slate,.05f,.025f,1);
                    m.Case(inset+X*(s*.049f),V(.061f,1.512f,1.711f),SkyGlass,.028f,.014f,1);
                    m.Case(inset+X*(s*.081f)+Y*.536f,V(.041f,.114f,1.493f),Ice,.02f,.008f,1);
                }
            }
        }

        void Bridge()
        {
            using (m.At(V(0,0,-22)))
            {
                m.Case(Y*3.55f,V(38,.9f,10),Cobalt,.172f,.073f);
                m.Case(Y*3.825f,V(38.011f,.352f,10.036f),C(0xe0eaff,Tile),.178f,.049f);
                m.Case(Y*3.632f,V(38.016f,.109f,10.082f),Sun,.183f,.031f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Pier(X*(15*s),3,8,3.3f);
                    using (m.At(V(15*s,4,5.055f),s*138))
                        Pennant(Vector3.zero,4.786f,Cobalt,-s);
                    Stripe(V(0,4.011f,s*3.896f),37.96f,.205f,Blue);
                    Stripe(V(0,4.011f,s*4.161f),37.96f,.126f,Sun);
                    using (m.At(Vector3.zero,s < 0 ? 0 : 180))
                    {
                        Span(V(0,2.498f,-4.11f),29.252f,.643f);
                        for (int j = -1; j <= 1; j += 2)
                        {
                            float x = j*11.375f;
                            Railing(V(3.719f*j,4,-4.892f),V(18.95f*j,4,-4.892f),6);
                            Crest(V(x,3.46f,-5.12f),.667f);
                            m.Case(V(j*15,3.328f,-4.565f),V(2.954f,.901f,1.13f),Pearl,.138f,.078f);
                            m.Star(V(j*15,3.367f,-5.194f),.408f,.126f,Sun);
                        }
                    }

                    // FBX: a 12.65 m ramp tilted by atan(4/12) about world Z.
                    using (m.At(V(s*25,1.82f,0),Quaternion.Euler(0,0,-s*Atan(4f/12f)*Rad2Deg)))
                    {
                        m.Case(Vector3.zero,V(12.65f,.4f,10),C(0xb5cce8,Tile),.117f,.046f);
                        for (int j = -1; j <= 1; j += 2)
                        {
                            Stripe(V(0,.207f,j*3.896f),12.591f,.205f,Blue);
                            Stripe(V(0,.208f,j*4.161f),12.591f,.126f,Sun);
                            m.Case(Z*(j*4.83f),V(12.65f,.415f,.356f),Cobalt,.081f,.04f);
                            Railing(V(-6.211f,.202f,j*4.882f),V(6.211f,.202f,j*4.882f),5);
                        }
                        using (m.At(Vector3.zero,-s*90))
                        for (int k = -2; k <= 2; k++)
                            Arrow(V(0,.209f,k*2-.48f),2.441f,.584f,.22f,k==0?Lemon:Porcelain);
                    }
                }
                InsetStar(Y*4.012f,2.838f,Blue);
                InsetStar(Y*4.016f,2.31f,Porcelain);
            }
        }

        void Viaduct(int s)
        {
            using (m.At(V(10*s,0,23)))
            {
                m.Case(Y*3.4f,V(14,.7f,10),Cobalt,.271f,.105f);
                m.Case(Y*3.591f,V(14.044f,.322f,10.051f),C(0xe2e9ff,Tile),.29f,.074f);
                m.Case(Y*3.394f,V(14.052f,.102f,10.06f),Sun,.29f,.032f);
                for (int t = -1; t <= 1; t += 2)
                {
                    Pier(V(0,0,4*t),2,2,3.2f);
                    using (m.At(Vector3.zero,t < 0 ? 0 : 180))
                    {
                        Span(V(-3.557f,2.481f,-4.914f),6.232f,.618f);
                        Span(V(3.557f,2.481f,-4.914f),6.232f,.618f);
                        Railing(V(-6.681f,3.751f,-4.879f),V(6.681f,3.751f,-4.879f),6);
                        Crest(V(0,3.361f,t < 0 ? -6.18f : -5.225f),.841f);
                    }
                }
                // Suspend the planter just beyond the walkable edge.
                m.Case(V(0,3.481f,-5.38f),V(5.41f,.464f,1.441f),Pearl,.162f,.054f);
                Hedge(V(0,3.713f,-5.448f),5.183f);
                using (m.At(V(2.62f*s,3.713f,-5.427f),s*33))
                    Pennant(Vector3.zero,4.716f,Cobalt,s);
                for (int t = -1; t <= 1; t += 2)
                    Topiary(V(t*1.587f,4.016f,-5.412f),2.385f);
            }
        }

        void Kiosk(int s, Color32 accent)
        {
            using (m.At(V(20*s,0,18)))
            {
                m.Case(Y*1.785f,V(6,3.57f,6),Pearl,.388f,.101f,3);
                m.Case(Y*.328f,V(6.046f,.656f,6.063f),accent,.416f,.068f);
                m.Case(Y*3.325f,V(6.089f,.58f,6.095f),Cobalt,.431f,.116f);
                m.Case(Y*3.56f,V(6.173f,.171f,6.172f),Sun,.448f,.053f);
                for (int side = 0; side < 4; side++)
                using (m.At(Vector3.zero,side*90))
                {
                    m.Case(V(0,1.794f,-3.012f),V(4.934f,2.012f,.109f),Ink,.044f,.03f);
                    m.Case(V(0,1.811f,-3.073f),V(4.71f,1.829f,.062f),Visor,.028f,.012f);
                    for (int j = -1; j <= 1; j += 2)
                        m.Case(V(1.19f*j,1.789f,-3.114f),V(.084f,1.93f,.066f),Porcelain,.027f,.011f);
                    if (side == 2)
                    {
                        Screen(V(0,1.789f,-3.245f),4.096f,1.565f,accent);
                        continue;
                    }
                    m.Case(V(0,1.128f,-3.168f),V(4.963f,.147f,.479f),Wood,.106f,.037f);
                    for (int i = 0; i < 9; i++)
                    {
                        float x = (i-4)*.562f;
                        Color32 c = i%2==0 ? (s<0?Tangerine:accent) : Porcelain;
                        using (m.At(V(x,2.942f,-3.286f),Quaternion.Euler(-31,0,0)))
                            m.Case(Vector3.zero,V(.563f,.132f,.893f),c,.039f,.026f,1);
                        m.Dome(V(x,2.698f,-3.663f),V(.282f,.216f,.127f),Darken(c,.89f),c,8,4);
                        if (side != 0) continue;
                        Vector3 cup = V(x,1.205f,-3.252f);
                        m.Drum(cup+Y*.164f,.123f,.327f,i%2==0?Aqua:Rose,.014f,8,1.26f);
                        m.Drum(cup+Y*.338f,.167f,.064f,Pearl,.02f,8);
                        m.Rod(cup+Y*.366f,cup+V(.09f,.544f,0),.028f,Lemon,6);
                    }
                }
                Crest(V(0,3.851f,-3.13f),1.064f);
            }
        }
    }
}
