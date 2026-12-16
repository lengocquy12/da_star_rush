using UnityEngine;
using static UnityEngine.Mathf;

namespace StarRush
{
    public sealed partial class SkyParkArt
    {
        partial void BuildAttractions()
        {
            FerrisWheel();
            using (m.At(V(-23,0,-40),180)) Slide();
            Batch("Splash • spiral flume and observation deck",false);
            for (int i = -1; i <= 1; i += 2)
            {
                using (m.At(Vector3.zero,i*43f)) Mascot(i<0?Blue:Coral);
                var mascot = Batch(i<0?"Orbit • west market":"Orbit • east market");
                Drift(mascot,V(i*20,4.012f,18),V(0,.166f,0),i*1.74f);
            }
        }

        void FerrisWheel()
        {
            const float radius = 12.614f;
            const int count = 12;
            var site = new GameObject("Sunwheel • station").transform;
            site.SetParent(transform,false);
            site.localPosition = V(20,16,-31);
            site.localRotation = Quaternion.Euler(0,154,0);
            // The two original wheel strut colliders meet the deck at these
            // world positions. Separate them above the deck for the cabin axle.
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 foot = Quaternion.Inverse(site.localRotation)*V(6*sign,-16,0);
                Vector3 hub = Z * (1.54f * sign);
                m.Drum(foot+Y*.51f,1.569f,1.04f,Cobalt,.084f,16,.76f);
                m.Drum(foot+Y*1.052f,1.217f,.188f,Sun,.04f,16);
                m.Rod(foot+Y*.936f,hub,.817f,Pearl,12,.72f);
                m.Rod(foot+Y*.936f + Z*.583f,hub+Z*.52f,.124f,Blue,8);
                for (int j = 1; j < 4; j++)
                {
                    float f = j * .18f;
                    m.Rod(Vector3.Lerp(foot+Y*.936f,hub,f),Vector3.Lerp(foot+Y*.936f,hub,f+.012f),
                        .902f-.26f*f,j==1?Sun:Blue,12,1,true);
                }
            }
            m.Rod(-Z*2.53f,Z*2.53f,.86f,Slate,16);
            for (int s = 0; s <= 1; s++)
            using (m.At(Vector3.zero,s*180))
            {
                m.Rod(-Z*1.32f,-Z*1.89f,3.491f,Pearl,36,.97f,true);
                m.Rod(-Z*1.91f,-Z*2.08f,3.173f,Cobalt,36,1,true);
                m.Arc(-Z*2.044f,3.13f,3.13f,.186f,Sun,44,0,Turn);
                m.Arc(-Z*2.112f,2.751f,2.751f,.076f,Ice,44,0,Turn);
                Comet(V(.247f,.256f,-2.574f),2.318f);
            }
            Batch("Wheelhouse • enamel hubs and piers",false,site);

            int circleSteps = detailed ? 72 : 48;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 rim = Z * (sign*.764f);
                m.Arc(rim,radius,radius,.196f,Pearl,circleSteps,0,Turn);
                m.Arc(rim,radius-.389f,radius-.389f,.085f,Blue,circleSteps,0,Turn,6);
                m.Arc(rim,6.441f,6.441f,.105f,Porcelain,48,0,Turn,6);
                for (int i = 0; i < count; i++)
                {
                    float a = Turn*i/count;
                    Vector3 n = V(Cos(a),Sin(a),0);
                    Vector3 m0 = V(Cos(a+.2618f),Sin(a+.2618f),0);
                    m.Rod(rim+n*1.819f,rim+n*radius,.132f,Pearl,8,.764f);
                    m.Rod(rim+m0*6.441f,rim+n*radius,.058f,Silver,6);
                    m.Dome(rim+n*6.441f,Vector3.one*.216f,Amber,Sun,7,4);
                    m.Dome(rim+n*radius,Vector3.one*.292f,Blue,Aqua,8,5);
                    if (sign < 0) m.Rod(rim+n*radius,-rim+n*radius,.128f,Sun,8);
                }
            }
            rotor = Batch("Sunwheel • moving rim and spokes",false,site);

            var colours = new[] { Lemon, Rose, Aqua, Purple, Tangerine, Mint };
            cabins = new Transform[count];
            for (int i = 0; i < count; i++)
            {
                float a = Turn*i/count;
                Gondola(colours[i%colours.Length]);
                var cabin = Batch("Cabin " + (i+1),false,rotor);
                cabin.localPosition = V(radius*Cos(a),radius*Sin(a),0);
                cabins[i] = cabin;
            }
        }

        void Gondola(Color32 colour)
        {
            m.Rod(Vector3.zero,Y*-.551f,.187f,Slate,8);
            m.Drum(Y*-.293f,.323f,.172f,Sun,.036f,10,.82f);
            m.Dome(Y*-.784f,V(1.372f,.476f,1.372f),Darken(colour,.83f),colour,14,6);
            m.Drum(Y*-.826f,1.409f,.134f,Pearl,.044f,14);
            m.Drum(Y*-1.351f,1.182f,1.031f,Visor,.035f,14);
            for (int i = 0; i < 7; i++)
            {
                Vector3 side = RingPoint(i*Turn/7)*1.187f;
                m.Rod(side-Y*.864f,side-Y*1.831f,.079f,Porcelain,6);
            }
            m.Drum(Y*-1.819f,1.314f,.153f,Porcelain,.036f,14);
            m.Drum(Y*-2.101f,1.048f,.497f,colour,.087f,14,1.232f);
            m.Drum(Y*-2.364f,.944f,.117f,Cobalt,.043f,14);
            m.Star(V(0,-2.033f,-1.236f),.278f,.086f,Sun);
        }

        // A continuous open channel with rails on both lips. Its tower and
        // exit pool are beyond the collision perimeter, clear of both ramps.
        void Slide()
        {
            const int count = 91;
            const float arc = Turn * 1.72f;
            const float radius = 7.21f;
            var left = new Vector3[count];
            var right = new Vector3[count];
            var center = new Vector3[count];
            var radial = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i/(count-1);
                radial[i] = RingPoint(-.91f + arc*t);
                center[i] = radial[i]*radius + Y*(15.74f - 14.26f*t);
                left[i] = center[i] - radial[i]*1.208f + Y*.994f;
                right[i] = center[i] + radial[i]*1.208f + Y*.994f;
                if (i == 0) continue;
                int j = i-1;
                m.Face(center[j]-radial[j]*1.123f,center[j]+radial[j]*1.123f,
                    center[i]+radial[i]*1.123f,center[i]-radial[i]*1.123f,Pool);
                m.Face(center[j]-radial[j]*1.107f-Y*.147f,center[i]-radial[i]*1.107f-Y*.147f,
                    center[i]+radial[i]*1.107f-Y*.147f,center[j]+radial[j]*1.107f-Y*.147f,Tangerine);
                for (int s = -1; s <= 1; s += 2)
                {
                    var rail = s < 0 ? left : right;
                    Vector3 a = center[j]+radial[j]*s*1.107f-Y*.147f;
                    Vector3 b = center[i]+radial[i]*s*1.107f-Y*.147f;
                    if (i % 8 == 0)
                        m.Rod(a+radial[j]*s*.048f,rail[j],.069f,Sun,6);
                    m.Face(a,b,rail[i],rail[j],i%8==0?Lemon:Tangerine);
                    m.Face(a,rail[j],rail[i],b,Tangerine);
                }
                if (i%15==0)
                {
                    m.Rod(center[i]-radial[i]*(radius-1.018f)-Y*.239f,center[i]-Y*.239f,
                        .226f,Pearl,9);
                }
            }
            m.Tube(left,.156f,Sun,8);
            m.Tube(right,.156f,Sun,8);
            // Concave track underside and open pool at the runout.
            var low = new Vector3[count];
            for (int i = 0; i < count; i++) low[i] = center[i]-Y*.189f;
            m.Tube(low,.311f,Amber,8);
            m.Drum(Y*-.646f,10.96f,2.476f,Pearl,.211f,32,.974f);
            m.Drum(Y*.573f,10.638f,.262f,Moss,.091f,32);
            m.Drum(radial[count-1]*radius + Y*.834f,2.961f,.459f,Cobalt,.155f,24);
            m.Drum(radial[count-1]*radius + Y*1.081f,2.779f,.15f,Pool,.044f,24);
            m.Drum(Y*8.374f,4.934f,15.411f,Pearl,.341f,26,.767f);
            for (int floor = 0; floor < 3; floor++)
            {
                float h = floor * 5.08f + 4.026f;
                float r = 4.851f - floor*.391f;
                m.Drum(Y*h,r,2.896f,SkyGlass,.141f,26,.961f);
                m.Drum(Y*(h+1.447f),r+.146f,.173f,Sun,.05f,26);
                m.Drum(Y*(h-1.454f),r+.258f,.579f,Cobalt,.112f,26);
                for (int j = 0; j < 10; j++)
                {
                    var n = RingPoint(Turn*j/10);
                    m.Rod(n*(r+.026f)+Y*(h-1.462f),n*(r-.127f)+Y*(h+1.462f),.264f,Porcelain,9);
                }
            }
            m.Drum(Y*16.052f,4.72f,.737f,Porcelain,.113f,32);
            m.Drum(Y*16.477f,4.337f,.277f,Sun,.061f,32);
            m.Drum(Y*16.912f,3.776f,.621f,Cobalt,.089f,32);
            using (m.At(Y*17.189f,24)) Mascot(Blue,1.55f);
        }

        void Mascot(Color32 paint, float scale = 1)
        {
            // A ceramic sign robot with separate visor, eyes, antenna, boots,
            // gloves and the park's winged emblem.
            m.Dome(Y*(1.136f*scale),V(.753f,.845f,.64f)*scale,Silver,Porcelain,14,8);
            m.Drum(Y*(1.501f*scale),.698f*scale,.167f*scale,paint,.041f*scale,16);
            m.Star(V(0,1.021f,-.69f)*scale,.397f*scale,.14f*scale,Sun);
            m.Dome(Y*(2.398f*scale),V(1.294f,1.038f,.969f)*scale,Silver,Porcelain,18,10);
            m.Dome(V(0,2.298f,-.624f)*scale,V(1.068f,.682f,.551f)*scale,Ink,Visor,18,9);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                m.Arc(V(.396f*sign,2.289f,-1.144f)*scale,.187f*scale,.218f*scale,.061f*scale,Ice,9);
                m.Dome(V(1.202f*sign,2.392f,0)*scale,V(.264f,.461f,.409f)*scale,Ink,paint,10,6);
                m.Dome(V(.377f*sign,.267f,-.097f)*scale,V(.397f,.276f,.535f)*scale,Cobalt,paint,10,5);
                Vector3 elbow = V(.886f*sign,1.008f,0)*scale;
                Vector3 hand = V(1.322f*sign,sign<0 ? 1.719f : .773f,-.394f)*scale;
                m.Rod(V(.461f*sign,1.308f,0)*scale,elbow,.211f*scale,Ink);
                m.Rod(elbow,hand,.256f*scale,Porcelain,10,1.136f);
                m.Dome(hand,V(.378f,.348f,.381f)*scale,Ink,paint,10,6);
            }
            m.Arc(V(0,2.136f,-1.144f)*scale,.183f*scale,.104f*scale,.034f*scale,Ice,8,PI,Turn);
            m.Rod(Y*(3.348f*scale),Y*(3.821f*scale),.055f*scale,Blue,6);
            m.Dome(Y*(3.826f*scale),Vector3.one*(.177f*scale),Amber,Lemon,8,5);
            Wings(V(0,2.381f,.037f)*scale,1.212f*scale,Lemon,Amber);
        }
    }
}
