using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace StarRush
{
    // One world-space stream for all particles, stars, rings and practice markers.
    public sealed class VFXPool
    {
        struct Motif
        {
            public int kind;
            public Vector3 p, v;
            public float left, span, size;
            public Color color;
        }
        public static readonly Color Aqua=new(.018f,.88f,1), Yellow=new(1,.68f,.015f), Coral=new(1,.105f,.21f);
        public static readonly Color Blue=new(.015f,.32f,1), Ice=new(.74f,1,1);
        readonly Motif[] live=new Motif[128];
        readonly List<Vector3> points=new(18000);
        readonly List<Color32> colors=new(18000);
        readonly List<int> indices=new(30000);
        readonly Mesh mesh;
        readonly Transform camera;
        int cursor;
        public int Count {get;private set;}
        public int Triangles=>indices.Count/3;
        public static int Quality => QualitySettings.GetQualityLevel();
        public static Color Fade(Color c,float f) { c.a*=Mathf.Clamp01(f); return c; }

        public VFXPool(Material mat,Transform cam)
        {
            camera=cam;
            var stream=new GameObject("Sky Park • Energy");
            var r=stream.AddComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off; r.receiveShadows=false;
            r.sharedMaterial=mat;
            mesh=stream.AddComponent<MeshFilter>().sharedMesh=new Mesh{name="Practice energy"};
            mesh.MarkDynamic();
        }
        public void Dispose() => Object.Destroy(mesh);
        public void Reset() { System.Array.Clear(live,0,live.Length); mesh.Clear(); Count=0; }
        void Add(int kind,Vector3 p, Vector3 v,float size,float life,Color c)
        {
            live[cursor]=new Motif{kind=kind,p=p,v=v,size=size,left=life,span=life,color=c};
            cursor=(cursor+1)%live.Length;
        }

        public void Wave(Vector3 p,float reach,Color tint,float duration=.47f)
        {
            Add(1,p+Vector3.up*.075f,Vector3.zero,reach,duration,tint);
        }
        public void Spark(Vector3 at,Vector3 speed,Color color,float size=.081f)
            => Add(0,at,speed,size,Random.Range(.32f,.67f),color);
        public void Burst(Vector3 at,int count,Color tint,float strength=1)
        {
            count=count*(Quality+1)/2;
            for(int i=0;i<count;i++) {
                float a=i*2.40f;
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                Spark(at+radial*.31f, (radial*Random.Range(.32f,1.56f)+Vector3.up*Random.Range(.7f,3.1f))*strength,
                    i%3==0?Ice:i%3==1?tint:Yellow,Random.Range(.045f,.118f));
            }
        }
        public void Dust(Vector3 p,int count,float speed)
        {
            for(int i=0;i<count*(Quality+1)/2;i++) {
                var d=Random.insideUnitCircle;
                Add(2,p+Vector3.up*.055f,new Vector3(d.x*speed,.27f+Random.value*.4f,d.y*speed),
                    Random.Range(.06f,.16f),.22f+Random.value*.22f,new Color(.9f,.87f,.75f,.5f));
            }
        }
        public void Wind(Vector3 p,Vector3 v,Color tint)
        {
            Add(3,p,-v,.013f,.19f,tint);
        }
        int Point(Vector3 v,Color c)
        {
            points.Add(v); colors.Add(c);return points.Count-1;
        }
        void Tri(int a,int b,int c) {indices.Add(a);indices.Add(b);indices.Add(c);}
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color i,Color j)
        {
            int f=Point(a,i); Point(b,i); Point(c,j); Point(d,j);
            Tri(f,f+1,f+2); Tri(f,f+2,f+3);
        }
        public void Hoop(Vector3 p, Vector3 x, Vector3 y,float radius,float width,Color c,float turn=0,float part=1)
        {
            int n=Quality==0?32:56;
            var prev=x*Mathf.Cos(turn)+y*Mathf.Sin(turn);
            for(int i=1;i<=n;i++) {
                float theta=turn+6.283185f*i/n*part;
                var dir=x*Mathf.Cos(theta)+y*Mathf.Sin(theta);
                Quad(p+prev*(radius-width),p+dir*(radius-width),p+dir*radius,p+prev*radius,Fade(c,.35f),c);
                Quad(p+prev*radius,p+dir*radius,p+dir*(radius+width*.33f),p+prev*(radius+width*.33f),c,Fade(Color.white,c.a));
                if(Quality!=0) Quad(p+prev*(radius+width*.3f),p+dir*(radius+width*.3f),
                    p+dir*(radius+width*1.7f),p+prev*(radius+width*1.7f),Fade(c,.6f),Fade(c,0));
                prev=dir;
            }
        }
        public void Floor(Vector3 p,float radius,float width,Color c,float turn=0,float part=1)
            => Hoop(p,Vector3.right,Vector3.forward,radius,width,c,turn,part);
        public void Star(Vector3 p,float size,Color c,float rot,bool gem=false)
        {
            var right=camera.right; var up=camera.up;
            var center=Point(p-camera.forward*size*.2f,Fade(Color.white,c.a));
            int prev=0;
            for(int i=0;i<=10;i++) {
                float a=i*.6283185f+rot;
                Vector3 dir=(right*Mathf.Sin(a)+up*Mathf.Cos(a))*size*(i%2==0?1:.49f);
                var k=Point(p+dir,i%2==0?c:Fade(Color.Lerp(c,Color.white,.23f),c.a));
                if(i>0) Tri(center,prev,k);
                if(gem && i>0) Quad(points[prev],p+dir,p+1.15f*dir,p+(points[prev]-p)*1.15f,new Color(1,.45f,0),new Color(.97f,.23f,0));
                prev=k;
            }
        }

        public void Begin(float dt)
        {
            points.Clear(); colors.Clear(); indices.Clear(); Count=0;
            var x=camera.right; var y=camera.up;
            for(int i=0;i<live.Length;i++) {
                ref var a=ref live[i];
                if(a.left<=0 || (a.left-=dt)<=0) continue;
                Count++;
                float u=a.left/a.span, t=1-u;
                var c=Fade(a.color,Mathf.Min(1,u*2));
                a.p+=a.v*dt;
                switch(a.kind) {
                    case 0:
                        Star(a.p,a.size*Mathf.Sqrt(u),c,t*2+i); break;
                    case 1:
                        Floor(a.p,a.size*(1-.93f*u*u),a.size*(.02f+.05f*u),Fade(c,u*1.5f)); break;
                    case 2:
                        float r=a.size*(1+t*.45f);
                        int center=Point(a.p,Fade(c,u));
                        for(int j=0;j<9;j++){
                            float angle=j*.785398f;
                            int k=Point(a.p+x*(Mathf.Sin(angle)*r)+y*(Mathf.Cos(angle)*r*.75f),Fade(c,0));
                            if(j>0)Tri(center,k-1,k);
                        }
                        break;
                    case 3:
                        var start=a.p-a.v*.075f;
                        var w=Vector3.Cross(a.v,camera.forward).normalized*a.size*u;
                        if(w.sqrMagnitude<.00001f) w=y*a.size*u;
                        Quad(start-w,start+w,a.p+w,a.p-w,c,Fade(c,0));break;
                }
            }
        }
        public void Stroke(Vector3 a,Vector3 b,float radius,Color tint)
        {
            var side=Vector3.Cross(b-a,camera.position-a);
            if(side.sqrMagnitude<1e-8f)side=camera.right;
            side=side.normalized*radius;
            Quad(a-side,a+side,b+side,b-side,tint,tint);
        }
        public void End()
        {
            mesh.Clear(false);
            mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetTriangles(indices,0,true);
        }
    }
}
