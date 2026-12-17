using UnityEngine;

namespace StarRush
{
    // Combat-only geometry. Art and collision share bounds in world metres.
    public static class ArenaLayout
    {
        public const int Count=10;
        public static Bounds Block(int i)
        {
            int sign=i<5?-1:1, n=i%5;
            return n<3 ? new Bounds(new Vector3(sign*19,1.24f,(n-1)*8),new Vector3(1.2f,2.48f,4.8f))
                       : new Bounds(new Vector3(sign*6,.82f,n==3?-12:12),new Vector3(1.5f,1.64f,3.6f));
        }
        public static GameObject Install()
        {
            var root=new GameObject("TDM • rally gates");
            for(int i=0;i<Count;i++) {
                var b=Block(i);
                var box=root.AddComponent<BoxCollider>();box.center=b.center;box.size=b.size;
            }
            // The legacy star pickup has a solid decorative collider on the north exit.
            foreach(var prop in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
                if(prop.name=="Star" && prop.bounds.min.y<2 && !prop.isTrigger)prop.enabled=false;
            Physics.SyncTransforms();
            return root;
        }
        public static Vector3 Post(int i)
        {
            int n=i%5;
            float z=n==0?0:(n%2==0?1:-1)*(n>2?8.7f:7.3f);
            return new Vector3(i<5?-22.5f:22.5f,1.08f,z);
        }
        public static Vector3 Select(Fighter[] group,int i)
        {
            int side=group[i].Team;
            var point=Post(i);
            float best=float.PositiveInfinity;
            for(int t=0;t<10;t++) {
                var candidate=Post(side*5+(i+t)%5);
                if(t>=5)candidate.x+=side==0?-3:3;
                float danger=0;
                foreach(var f in group) {
                    if(f==group[i] || f==null || !f.Alive || !f.Active)continue;
                    var distance=(candidate-f.Point).magnitude;
                    if(distance<1.2f)danger+=10000;
                    if(f.Team==side)continue;
                    danger+=6/Mathf.Max(.2f,distance);
                    if(!Physics.Linecast(f.Point,candidate,1,QueryTriggerInteraction.Ignore))danger+=50;
                }
                if(danger<best){point=candidate;best=danger;}
            }
            return point;
        }
        public static Vector3 Patrol(Fighter f,int slot,float now)
        {
            float s=f.Team==0?-1:1;
            int lane=slot%5;
            float wing=(lane==1 || lane==3 || lane==0 && slot<5)?-1:1;
            var p=f.Point;
            if(p.x*s>18) {
                // Leave through one of the two 3.2 m openings before turning in.
                return Mathf.Abs(p.z-wing*4)>1.05f?new Vector3(s*21,1,wing*4):new Vector3(s*14,1,wing*4);
            }
            if((f.Id==Hero.NYX || lane>2) && p.x*s>10 && Mathf.Abs(p.z)<10 && now%18<8)
                return new Vector3(s*14.6f,1,wing*14.5f);
            if(now%18<8 && Mathf.Abs(p.z)>10)
                return new Vector3(-s*10,1,wing*14.8f);
            return new Vector3(-s*4,1,wing*(now%24<12?4.8f:-4.8f));
        }
    }
}
