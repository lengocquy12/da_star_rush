using UnityEngine;
using static StarRush.VFXPool;

namespace StarRush
{
    public enum RobotKind { Anchor, Slider, Flicker, Beacon }
    // Pip lives in the scene's fixed pool. Its hit volume is evaluated at the same
    // centre used by the renderer, so a moving target cannot leave a stale collider.
    public sealed class TrainingBot
    {
        readonly Transform art;
        readonly Renderer enamel;
        readonly MeshFilter filter;
        readonly Mesh nearMesh, farMesh;
        readonly MaterialPropertyBlock paint=new();
        readonly Transform camera;
        public RobotKind Kind {get;private set;}
        public Vector3 Home {get;private set;}
        public Vector3 Center=>art.position;
        public bool Visible=>art.gameObject.activeSelf;
        public bool Ready=>Visible && stun<=0 && size>.82f && Life>0;
        public Fighter Unit {get;private set;}=new Fighter(Hero.Nova,1,null,24,12);
        public int Life=>Mathf.CeilToInt((Unit.HP+Unit.Armor)*Capacity/(Unit.MaxHP+Unit.MaxArmor));
        public const int Capacity=6;
        float age,stun,blink,size,react;
        public TrainingBot(CombatArt kit,Transform view)
        {
            art=kit.Model("Pip",kit.transform);
            enamel=art.GetComponentInChildren<MeshRenderer>();
            filter=enamel.GetComponent<MeshFilter>();
            nearMesh=filter.sharedMesh;
            farMesh=Resources.Load<GameObject>("Combat/PipFar").GetComponentInChildren<MeshFilter>().sharedMesh;
            camera=view;
            art.gameObject.SetActive(false);
        }
        internal void Bind(Fighter f)=>Unit=f;
        public void Spawn(Vector3 point,RobotKind role,float phase=0,Fighter unit=null)
        {
            Home=point;Kind=role;
            if(unit!=null)Unit=unit;
            Unit.Point=point;Unit.Active=true;Unit.Reset();stun=react=0;size=.01f;age=phase;
            art.gameObject.SetActive(true);
            art.position=point;
            art.localScale=Vector3.one*.01f;
        }
        public void Hide(){Unit.Active=false;art.gameObject.SetActive(false);}
        public bool Hit(int amount,VFXPool pool)
        {
            Unit.Receive(amount*6,Center);
            return React(pool);
        }
        public bool React(VFXPool pool)
        {
            react=.23f;
            if(Life>0)return false;
            stun=2.4f;
            pool.Wave(Center,.94f,Yellow,.42f);
            pool.Burst(Center,25,Yellow,1.55f);
            return true;
        }
        public void Step(float dt,VFXPool pool)
        {
            if(!Visible)return;
            age+=dt;
            if(stun>0 && (stun-=dt)<=0) {
                Unit.Reset(false);
                pool.Wave(Home,.63f,Aqua,.32f);
            }
            bool hide=stun>0 || (Kind==RobotKind.Flicker && age%5>3.35f);
            size=Mathf.MoveTowards(size,hide?0:1,dt*(hide?4.6f:3.4f));
            float wave=Mathf.Sin(age*2.8f);
            float side=Kind==RobotKind.Slider?Mathf.Sin(age*1.14f)*2.22f:0;
            Unit.Tick(dt);
            var pos=Home+Vector3.up*(Unit.Launch*(.5f-Unit.Launch)*12)+Vector3.up*(.086f*wave)+Vector3.forward*side;
            var direction=Vector3.ProjectOnPlane(camera.position-pos,Vector3.up).normalized;
            float kick=Mathf.Sin(react/.23f*Mathf.PI);
            var rot=Quaternion.LookRotation(direction)*Quaternion.Euler(-13*kick,0,4*wave+kick*12);
            art.SetPositionAndRotation(pos-direction*(.124f*kick),rot);
            Unit.Point=art.position;Unit.Active=Ready;
            art.localScale=new Vector3(1+.08f*kick,1-.13f*kick,1)*size;
            var desired=(camera.position-pos).sqrMagnitude>324?farMesh:nearMesh;
            if(filter.sharedMesh!=desired)filter.sharedMesh=desired;
            paint.SetFloat("_Flash",Mathf.Clamp01((react-.127f)*5));
            enamel.SetPropertyBlock(paint);
            react=Mathf.Max(0,react-dt);
            blink=age%3.9f<.13f?.15f:1;
        }
        public void Draw(VFXPool pool)
        {
            if(!Visible || size<=0)return;
            var color=Unit.Team==0?new Color(.12f,1,.42f):Kind==RobotKind.Beacon?Coral:Kind==RobotKind.Slider?Yellow:Aqua;
            for(int i=-1;i<=1;i+=2) {
                var eye=art.TransformPoint(new Vector3(.156f*i,.024f,.479f));
                var spread=art.right*.036f*i*size;
                var tilt=react>0?spread:Vector3.zero;
                var height=art.up*(.091f*blink*size);
                pool.Stroke(eye-height+tilt,eye+height+tilt,.039f*size,react>0?Yellow:Aqua);
            }
            if(!Ready)return;
            if(Unit.Team==0) {
                var cross=Center+Vector3.up*.99f;
                pool.Stroke(cross-camera.right*.115f,cross+camera.right*.115f,.045f,color);
                pool.Stroke(cross-Vector3.up*.115f,cross+Vector3.up*.115f,.045f,color);
                if(Unit.HealFlash>0)pool.Hoop(Center,camera.right,camera.up,.66f,.043f,color,age*4,.68f);
            }
            var a=Center+Vector3.up*.78f-camera.right*.55f;
            pool.Stroke(a-camera.right*.03f,a+camera.right*1.13f,.077f,new Color(.012f,.029f,.122f));
            pool.Stroke(a,a+camera.right*(1.1f*(Unit.HP+Unit.Armor)/(Unit.MaxHP+Unit.MaxArmor)),.044f,color);
            if((Center-camera.position).sqrMagnitude>324)return;
            pool.Floor(new Vector3(Center.x,.083f,Center.z),.56f,.038f,Fade(color,.7f),age, .79f);
            pool.Hoop(Center-Vector3.up*.54f,Vector3.right,Vector3.forward,.18f+.045f*Mathf.Sin(age*7),.024f,Fade(Aqua,.59f));
        }
    }
}
