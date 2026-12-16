using UnityEngine;
using static UnityEngine.Mathf;

namespace StarRush
{
    public sealed partial class SkyParkArt
    {
        partial void BuildPlaza()
        {
            // Match Track, Spawn and Plaza exactly, including the small steps.
            m.Case(Y * -1.95f, V(96,3.1f,64), Cobalt, .88f,.26f,5);
            m.Case(Y * -.84f, V(96.14f,.33f,64.14f), Sun,.93f,.08f,5);
            m.Case(Y * -.28f, V(95.6f,.56f,63.6f), C(0xd8dff2, Tile),.52f,.16f,4);
            for (int s = -1; s <= 1; s += 2)
            {
                Color32 team = s < 0 ? Blue : Coral;
                using (m.At(V(s*42,0,0),-s*90))
                {
                    m.Case(Y*.028f,V(22,.064f,10),team,.5f,.018f,4);
                    Stripe(Y*.066f,20.5f,9,C(0xeff2ff,Tile));
                    m.Ring(Y*.073f,3.04f,3.31f,team);
                    m.Ring(Y*.074f,2.86f,2.96f,Sun);
                    InsetStar(Y*.074f,2.56f,team);
                }
                // Split the broad central lane into narrow competition lines
                // and directional ticks. Leave the player silhouette clear.
                using (m.At(Vector3.zero,-s*90))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Stripe(V(side * 2.02f,.005f,-23.46f),.265f,27.08f,team);
                        Stripe(V(side * 2.25f,.006f,-23.43f),.098f,27.14f,Sun);
                        Stripe(V(side * 1.80f,.007f,-23.45f),.078f,27.12f,Porcelain);
                        Stripe(V(side * 14.14f,.006f,-21),.19f,32,Blue);
                        Stripe(V(side * 14.35f,.006f,-21),.07f,32,Sun);
                        for (int i = 0; i < 8; i++)
                            Stripe(V(side * 2.49f,.007f,-11-i*3.05f),.16f,.56f,Porcelain);
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        var p = V(0,.009f,-14 - i*5.6f);
                        Arrow(p,1.66f,.45f,.22f,team);
                        Arrow(p+Z*.40f,1.66f,.45f,.11f,Porcelain);
                    }
                }
                using (m.At(Vector3.zero, s > 0 ? 180 : 0))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Stripe(V(side * 2.12f,.005f,-20.2f),.22f,20.8f,Cobalt);
                        Stripe(V(side * 2.34f,.005f,-20.2f),.08f,20.8f,Sun);
                    }
                    Stripe(V(0,.008f,30.6f),92,.35f,Cobalt);
                    Stripe(V(0,.008f,30.25f),92,.105f,Sun);
                }
            }
            m.Drum(Y*.059f,10,.122f,C(0xf2effa,Tile),.04f,80);
            m.Ring(Y*.125f,8.83f,9.85f,Cobalt,96);
            m.Ring(Y*.126f,9.82f,9.97f,Sun,96);
            m.Ring(Y*.126f,8.62f,8.79f,Sun,96);
            m.Ring(Y*.127f,8.83f,9.51f,Blue,96);
            for (int i = 0; i < 40; i++)
            {
                float a = i * Turn/40;
                if (i % 5 == 0) InsetStar(RingPoint(a)*9.32f + Y*.132f,.39f,Porcelain);
                else m.Ring(Y*.132f,9.24f,9.32f,Ice,3,a-.055f,.11f);
            }
            InsetStar(Y*.125f,8.44f,Blue,8,.62f);
            InsetStar(Y*.128f,7.88f,Porcelain,8,.61f);
            InsetStar(Y*.131f,7.32f,Sun,8,.61f);
            m.Ring(Y*.134f,3.22f,4.32f,Cobalt,64);
            m.Ring(Y*.136f,3.37f,4.03f,SkyGlass,64);
            m.Ring(Y*.138f,4.12f,4.23f,Sun,64);
            Batch("Court • glazed paving and route inlays",false);

            Fountain();
            Batch("Sunburst • comet fountain");
            for (int s = -1; s <= 1; s += 2)
            {
                for (int j = -1; j <= 1; j += 2)
                using (m.At(V(28*s,0,17*j),s*90))
                {
                    m.Drum(Y*.065f,1.80f,.13f,RubberBlue,.04f,36);
                    m.Drum(Y*.147f,1.72f,.052f,Ice,.015f,36);
                    m.Drum(Y*.178f,1.6f,.078f,Cobalt,.035f,36);
                    m.Ring(Y*.221f,1.18f,1.39f,Ice);
                    m.Ring(Y*.224f,.01f,1.15f,SkyGlass);
                    Arrow(V(0,.228f,-.49f),1.36f,.38f,.24f,Ice);
                    Arrow(V(0,.228f,.04f),1.36f,.38f,.24f,Lit);
                    for (int k = 0; k < 8; k++)
                        m.Ring(Y*.225f,1.44f,1.55f,4 == k ? Sun : Aqua,4, k*PI*.25f, .49f);
                }
                Batch(s < 0 ? "West • launch discs" : "East • launch discs",false);
            }
            using (m.At(V(-21,0,4)))
            {
                m.Drum(Y*.079f,.62f,.158f,Ink,.048f);
                m.Drum(Y*.169f,.54f,.052f,Ice,.018f);
                m.Drum(Y*.224f,.47f,.055f,Pearl,.025f);
                m.Drum(Y*.402f,.16f,.33f,Sun,.016f,12,.45f);
                m.Star(Y*1.01f,.52f,.28f,Sun);
            }
            Batch("Training route • league beacon");
        }

        void Fountain()
        {
            m.Drum(Y*.241f,3.43f,.232f,Slate,.059f,64);
            m.Drum(Y*.34f,3.38f,.19f,Porcelain,.069f,64);
            m.Drum(Y*.484f,3.30f,.13f,Sun,.034f,64);
            m.Drum(Y*.58f,3.23f,.139f,Moss,.03f,64);
            m.Drum(Y*.94f,2.84f,.82f,Pearl,.08f,64,.935f);
            m.Drum(Y*1.09f,2.775f,.31f,Cobalt,.035f,64);
            m.Drum(Y*1.16f,2.795f,.065f,Ice,.019f,64);
            m.Drum(Y*1.36f,2.86f,.19f,Sun,.041f,64);
            m.Drum(Y*1.493f,2.85f,.13f,Pool,.018f,64);
            for (int i = 0; i < 32; i++)
            using (m.At(Vector3.zero,i * (360f/32)))
            {
                // Individual capstones carry the grout line around the basin.
                m.Case(V(0,1.562f,-2.81f),V(.543f,.23f,.36f),Porcelain,.047f,.03f,1);
                m.Case(V(0,.36f,-3.306f),V(.642f,.215f,.274f),Pearl,.04f,.025f,1);
                if (i % 8 == 0)
                {
                    m.Case(V(0,.846f,-3.01f),V(1.04f,.83f,.59f),Pearl,.11f,.053f);
                    m.Case(V(0,.852f,-3.275f),V(.86f,.69f,.13f),Blue,.048f,.026f);
                    m.Star(V(0,.89f,-3.388f),.366f,.117f,Sun);
                    continue;
                }
                var bush = V(0,.67f,-3.044f);
                m.Dome(bush,V(.47f,.329f,.342f),Moss,i%3 == 0 ? Lime : Grass,8,4,.122f,i);
                Daisy(bush + V(-.14f,.309f,-.14f),.179f,i%3==0 ? Lemon : Porcelain);
                if (detailed) Daisy(bush + V(.16f,.224f,-.238f),.118f,i%4==0 ? Coral : Porcelain);
            }
            // A low tier of water, with separate arcing streams. The streams
            // use a travelling highlight instead of particle emitters.
            m.Drum(Y*1.643f,1.24f,.172f,Amber,.037f,36,.87f);
            m.Drum(Y*1.727f,1.039f,.086f,Sun,.025f,36);
            for (int i = 0; i < 12; i++)
            using (m.At(Vector3.zero,30*i))
            {
                var jet = new Vector3[13];
                for (int j = 0; j <= 12; j++)
                {
                    float t = j/12f;
                    jet[j] = V(0,1.592f + t*(1-t)*(i%2==0?4.37f:2.62f),-1.09f - 1.36f*t);
                }
                m.Tube(jet,.057f,Pool,6,.54f);
                m.Dome(V(0,1.568f,-2.46f),V(.152f,.075f,.14f),Pool,Ice,7,4);
                m.Drum(V(0,1.63f,-1.19f),.112f,.148f,Amber,.028f,10);
            }

            using (m.At(Vector3.zero,75))
            {
                // Three curved trails taper up from the plinth into a deeply
                // faceted star. The silhouette stays within the old star bounds.
                for (int i = 0; i < 3; i++)
                {
                    var trail = new Vector3[18];
                    for (int j = 0; j < trail.Length; j++)
                    {
                        float t = j / 17f;
                        trail[j] = V(-.59f + .58f*i - Sin(PI*t) * (1.26f-.29f*i) + t*.49f,
                            1.722f + t * 2.387f, -.386f + i*.39f + Sin(PI*t) * .24f);
                    }
                    m.Tube(trail,i == 1 ? .41f : .247f,i == 1 ? Amber : Sun,12,.51f,true);
                }
                var p = V(.035f,4.16f,0);
                m.Star(p,2.746f,.535f,Amber,.083f,.514f);
                m.Star(p,2.606f,.797f,Sun,.083f,.507f);
                // Off-axis highlights resemble the satellites in the park logo.
                m.Star(V(-2.18f,5.47f,-.15f),.291f,.119f,Sun,.21f);
                m.Star(V(2.074f,3.589f,.02f),.204f,.115f,Sun,-.22f);
            }
        }
    }
}
