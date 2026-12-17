using UnityEngine;
using UnityEngine.Rendering;
using static StarRush.VFXPool;

namespace StarRush
{
    [DefaultExecutionOrder(230)]
    public sealed class PlayerVFX : MonoBehaviour
    {
        int Detail=>player.Source && (eye.position-Center).sqrMagnitude>81?0:Quality;
        public VFXPool Pool {get;private set;}
        public bool BarrierVisible => bubble && bubble.enabled;
        public int GhostCount {get;private set;}
        public bool TrailsLive => trails[0].emitting;
        public bool TrailsClear => !trails[0].enabled && !trails[1].enabled && !trails[2].enabled;
        public float BarrierRadius => bubble.bounds.extents.y;
        float bubbleScale;
        readonly float[] tails=new float[3];
        public float RippleAge => ripple.w;
        public float PadFlight => flight;
        public int Contacts {get;private set;}
        ParkRunner player;
        AbilityController kit;
        Transform eye;
        SkinnedMeshRenderer skin;
        Material arcade,barrier,echo;
        bool ownsMaterials;
        MeshRenderer bubble;
        readonly TrailRenderer[] trails=new TrailRenderer[3];
        sealed class Ghost
        {
            public Mesh mesh;
            public MeshRenderer image;
            public float age;
        }
        readonly Ghost[] ghosts=new Ghost[3];
        MaterialPropertyBlock data;
        static readonly int Power=Shader.PropertyToID("_Power"),Impact=Shader.PropertyToID("_Impact"),Tint=Shader.PropertyToID("_Tint");
        Vector4 ripple=new(0,0,-1,1);
        float nextEcho,nextSpark,flight,fade;
        int current;
        Vector3 Center => transform.position+Vector3.up*.91f;
        static MeshRenderer Surface(string title, Mesh mesh, Material material)
        {
            var obj=new GameObject(title);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=obj.AddComponent<MeshRenderer>();
            r.sharedMaterial=material;
            r.receiveShadows=false;r.shadowCastingMode=ShadowCastingMode.Off;
            r.enabled=false;
            return r;
        }
        void Awake()
        {
            data=new MaterialPropertyBlock();
            player=GetComponent<ParkRunner>();kit=player.Abilities;
            eye=Camera.main.transform;
            skin=player.body.rig.GetComponentInChildren<SkinnedMeshRenderer>();
            ownsMaterials=!player.Source;
            arcade=player.Source?player.Source.Fx.arcade:new Material(Resources.Load<Shader>("Effects/Arcade"));
            barrier=player.Source?player.Source.Fx.barrier:new Material(Resources.Load<Shader>("Effects/StarBarrier"));
            echo=player.Source?player.Source.Fx.echo:new Material(Resources.Load<Shader>("Effects/Echo"));
            Pool=new VFXPool(arcade,eye);
            var sphere=Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            bubbleScale=1.055f/sphere.bounds.extents.y;
            bubble=Surface("Star Barrier",sphere,barrier);
            bubble.transform.SetParent(transform,false);
            var mats=new Material[skin.sharedMaterials.Length];
            for(int i=0;i<mats.Length;i++)mats[i]=echo;
            for(int i=0;i<ghosts.Length;i++) {
                var g=ghosts[i]=new Ghost {mesh=new Mesh{name="Dodge silhouette"}};
                g.mesh.MarkDynamic();
                g.image=Surface("Nova echo",g.mesh,echo);
                g.image.sharedMaterials=mats;
            }
            for(int i=0;i<trails.Length;i++) {
                var root=new GameObject("Comet ribbon").transform;
                root.SetParent(i==2?transform:player.body.feet[i],false);
                if(i==2)root.localPosition=Vector3.up*.78f;
                var ribbon=trails[i]=root.gameObject.AddComponent<TrailRenderer>();
                ribbon.sharedMaterial=arcade;
                ribbon.shadowCastingMode=ShadowCastingMode.Off; ribbon.receiveShadows=false;
                ribbon.emitting=false;ribbon.autodestruct=false;ribbon.enabled=false;
                ribbon.time=i==2?.145f:.23f;
                ribbon.widthMultiplier=i==2?.095f:.112f;
                ribbon.widthCurve=AnimationCurve.Linear(0,1,1,0);
                ribbon.minVertexDistance=.06f;
                ribbon.startColor=i==2?Ice:Yellow;
                ribbon.endColor=Fade(Aqua,0);
            }
            kit.OnAbilityActivated+=Activate;
            kit.OnAbilityExpired+=Expire;
            kit.OnShieldAbsorbed+=Hit;
            kit.OnReset+=Clear;
            player.OnJump+=Jump;
            player.OnFootstep+=Step;
            player.OnLand+=Land;
        }
        void Jump(bool pad)
        {
            var p=transform.position;
            Pool.Dust(p,pad?10:6,1.45f);
            Pool.Wave(p,pad?2.05f:.64f,pad?Aqua:Yellow);
            if(pad) {Pool.Burst(p,30,Aqua,2);flight=.96f;}
        }
        void Land(float speed)
        {
            float scale=Mathf.Clamp(speed/9,.42f,1.8f);
            Pool.Dust(transform.position,(int)(10*scale),scale*2.6f);
            Pool.Wave(transform.position,.84f*scale,Fade(Ice,.55f),.29f);
            flight=0;
        }
        void Step(Vector3 foot,float speed)
        {
            Contacts++;
            Pool.Dust(foot,speed>4?4:2,speed*.12f);
            if(kit[0].Active) Pool.Spark(foot,Vector3.up*1.3f,Yellow);
        }
        void Activate(Ability id)
        {
            var p=transform.position;
            if(id==Ability.Ultimate) {
                Pool.Wave(p,3.7f,Yellow,.55f);Pool.Burst(Center,LeagueUI.Gentle?8:30,Yellow,1.45f);
            } else if(id==Ability.Rush) {
                Pool.Wave(p,1.65f,Yellow);Pool.Wave(p,1.31f,Aqua,.61f);
                Pool.Burst(p,LeagueUI.Gentle?6:26,Aqua);player.body.Glow(LeagueUI.Gentle?.24f:1);
            } else if(id==Ability.Barrier) {
                ripple.w=1;fade=0;
                Pool.Wave(p,1.97f,Aqua);Pool.Burst(p,14,Blue);
            } else {
                nextEcho=0;
                Pool.Dust(p,12,3);Pool.Wave(p,.96f,Ice,.27f);
            }
        }
        void Hit(Vector3 from)
        {
            Vector3 d=(from-Center).normalized;
            ripple=new Vector4(d.x,d.y,d.z,0);
            Pool.Burst(Center+d*.94f,13,Aqua,.64f);
        }
        void Expire(Ability a)
        {
            if(a==Ability.Barrier) {
                fade=.19f;
                Pool.Burst(Center,24,Aqua,1.3f);
            } else if(a==Ability.Dodge) {
                Pool.Wave(transform.position,.68f,Aqua,.22f);Pool.Dust(transform.position,7,1.7f);
            } else player.body.Glow(0);
        }
        void DrawBarrier(float dt)
        {
            if(player.Unit.Id!=Hero.Nova){bubble.enabled=false;return;}
            var state=kit[1];
            fade=Mathf.Max(0,fade-dt);
            ripple.w+=dt;
            float close=Mathf.SmoothStep(0,1,(Vector3.Distance(eye.position,Center)-1.03f)/.8f);
            bubble.enabled=close>.01f && (state.Active || fade>0);
            if(!bubble.enabled)return;
            float grow=state.Active?Mathf.SmoothStep(0,1,(state.Spec.Duration-state.ActiveLeft)/.15f):1+.12f*(1-fade/.19f);
            bubble.transform.position=Center;
            bubble.transform.rotation=Quaternion.identity;
            bubble.transform.localScale=Vector3.one*(bubbleScale*grow);
            float warn=!LeagueUI.Gentle && state.ActiveLeft<.5f?.5f+.5f*Mathf.Cos(state.ActiveLeft*26):0;
            data.Clear();
            data.SetVector(Power,new Vector4(close*(state.Active?1:fade/.19f),warn,Detail,Time.time));
            data.SetVector(Impact,ripple);
            bubble.SetPropertyBlock(data);
        }
        void Echoes(bool dash,float dt)
        {
            int limit=Detail==0?0:Detail+1;
            if(limit!=0 && dash && (nextEcho-=dt)<=0 && player.Velocity.sqrMagnitude>4) {
                var g=ghosts[current++%limit];
                skin.BakeMesh(g.mesh);
                g.image.transform.SetPositionAndRotation(skin.transform.position,skin.transform.rotation);
                g.image.transform.localScale=skin.transform.lossyScale;
                g.age=.215f; nextEcho=.23f/limit;
            }
            GhostCount=0;
            foreach(var g in ghosts) {
                if(!g.image) continue;
                g.age=Mathf.Max(0,g.age-dt);
                g.image.enabled=limit>0 && g.age>0;
                if(!g.image.enabled)continue;
                GhostCount++;
                data.Clear();data.SetColor(Tint,new Color(.025f,.68f,1,g.age*2.8f));
                g.image.SetPropertyBlock(data);
            }
        }
        void LateUpdate()
        {
            float dt=Time.deltaTime;
            if(dt<=0 || !eye)return;
            var p=transform.position;
            bool q=kit[0].Active, dash=kit[2].Active;
            var v=player.Velocity;
            float speed=v.magnitude;
            flight=Mathf.Max(0,flight-dt);
            DrawBarrier(dt); Echoes(dash,dt);
            for(int i=0;i<trails.Length;i++) {
                var trail=trails[i];
                bool emit=(q || dash || flight>.3f) && (speed>.5f || flight>.3f) && (i!=2 || Detail>0);
                if(emit) {
                    if(!trail.enabled){ trail.enabled=true;trail.Clear(); }
                    trail.emitting=true;
                    tails[i]=trail.time;
                } else if(trail.enabled) {
                    trail.emitting=false;
                    // In a headless player a culled ribbon can retain its last point indefinitely.
                    if((tails[i]-=dt)<=0) { trail.Clear();trail.enabled=false; }
                }
            }
            if((nextSpark-=dt)<=0) {
                nextSpark=Detail==0?.10f:Detail==1?.05f:.032f;
                var d=Random.insideUnitCircle.normalized;
                var side=new Vector3(d.x,0,d.y);
                if(q || flight>0) Pool.Spark(p+side*.46f+Vector3.up*Random.Range(.1f,1.25f),
                    Vector3.up*1.22f-side*.2f,Random.value<.5f?Aqua:Yellow);
                if(dash || speed>7 || (q && speed>2) || flight>.3f) {
                    var dir=flight>.3f?Vector3.up*player.Vertical:v;
                    for(int j=0;j<(dash?5:2);j++)
                        Pool.Wind(Center+Random.onUnitSphere*.63f,dir,Fade(j%2==0?Ice:Aqua,dash?.96f:.59f));
                }
            }
            Pool.Begin(dt);
            if(q) {
                float t=Time.time*3.8f;
                var ground=p+Vector3.up*.059f;
                Pool.Floor(ground,.55f,.036f,Yellow,t,.42f);
                Pool.Floor(ground,.55f,.036f,Aqua,t+Mathf.PI,.42f);
                for(int j=0;j<3;j++) {
                    float angle=t+j*2.0944f;
                    Pool.Star(p+new Vector3(.65f*Mathf.Cos(angle),.53f+.28f*Mathf.Sin(angle+t*.3f),.65f*Mathf.Sin(angle)),.087f,Yellow,t,true);
                }
            }
            if(flight>0) Pool.Floor(p+Vector3.up*.06f,.6f,.063f,Fade(Aqua,flight*2));
            if(player.Course)player.Course.Draw(Pool);
            if(player.Gear)player.Gear.Draw(Pool);
            Pool.End();
        }
        void Clear()
        {
            Pool.Reset();player.body.Glow(0);bubble.enabled=false;
            fade=flight=0;ripple.w=1;GhostCount=0;
            foreach(var t in trails){t.emitting=false;t.Clear();t.enabled=false;}
            foreach(var g in ghosts){g.age=0;g.image.enabled=false;}
        }
        void OnDestroy()
        {
            Pool?.Dispose();
            foreach(var g in ghosts) if(g!=null) Destroy(g.mesh);
            if(ownsMaterials) {Destroy(arcade);Destroy(barrier);Destroy(echo);}
        }
    }
}
