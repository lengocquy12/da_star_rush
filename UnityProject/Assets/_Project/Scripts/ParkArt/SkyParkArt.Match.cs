using UnityEngine;

namespace StarRush
{
    public sealed partial class SkyParkArt
    {
        void BuildMatch()
        {
            for(int i=0;i<ArenaLayout.Count;i++) {
                Bounds b=ArenaLayout.Block(i);
                var tint=i<5?Blue:Coral;
                var trim=i<5?Ice:Lemon;
                var p=b.center;var d=b.size;
                m.Case(p,d,Ink,.17f);
                m.Case(p,d+V(.045f,-.43f,.025f),tint,.16f);
                m.Case(p+Y*(b.extents.y-.11f),V(d.x+.05f,.17f,d.z),Pearl,.07f);
                foreach(int s in new[]{-1,1}) {
                    var face=p+X*s*(b.extents.x+.042f);
                    m.Case(face,V(.04f,.21f,d.z-.48f),RubberBlue,.02f,.008f);
                    m.Case(face,V(.064f,.072f,d.z-.62f),trim,.02f,.008f);
                    m.Case(face+Z*(d.z*.32f),V(.084f,.86f,.23f),Pearl,.03f,.01f);
                    m.Case(face-Z*(d.z*.32f),V(.084f,.86f,.23f),Pearl,.03f,.01f);
                }
                var post=ArenaLayout.Post(i);
                m.Ring(V(post.x,.095f,post.z),.52f,.62f,trim,28);
            }
            foreach(int s in new[]{-1,1}) {
                foreach(int t in new[]{-1,1}) {
                    var hub=V(s*15,.105f,t*4);
                    m.Ring(hub,1.13f,1.21f,Mint,32);
                    m.Case(hub,V(.28f,.02f,1.28f),Pearl,.012f,.004f);
                    m.Case(hub,V(1.28f,.022f,.28f),Pearl,.012f,.004f);
                    for(int j=0;j<11;j++)
                        m.Case(V(s*(.7f+1.42f*j),.093f,t*14.65f),V(1,.019f,.11f),Mint,.01f,.003f);
                }
                for(int j=-22;j<=22;j++)
                    m.Case(V(j*2,.09f,s*30.8f),V(1.45f,.028f,.26f),j%2==0?Sun:Ink,.012f,.005f);
            }
            Batch("Sky Park • two wings and rally stations");
        }
    }
}
