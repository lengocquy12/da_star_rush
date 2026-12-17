using UnityEngine;
namespace StarRush
{
    public sealed partial class Fighter
    {
        public float Momentum,DrawTime,AirDash,RayTime,Storm,FromSpeed,FromRail,FromRain;
        public int RailSerial,LastRail;
        public Vector3 RayStart,RayEnd,RainCenter,DashDir;
        public bool Drawing,DoubleJump;
        bool bowBlock;
        float stopped,rainBeat;
        public float Pull=>Momentum>=99.999f?.6f:1.2f;
        public float Charge=>Mathf.Clamp01(DrawTime/Pull);
        public void Skate(float speed,bool ground,float dt)
        {
            if(ground)DoubleJump=false;
            if(speed>=3.9999f) {
                stopped=0;
                float added=Mathf.Min(50*dt,100-Momentum);
                Momentum+=added;FromSpeed+=added;
            } else if(speed>.02f)stopped=0;
            else {
                stopped+=dt;
                Momentum=Mathf.Max(0,Momentum-100*Mathf.Min(dt,Mathf.Max(0,stopped-.5f)));
            }
            if(Momentum>99.998f)Momentum=100;
        }
        public bool OnRail(Vector3 p)
        {
            if(RayTime<=0)return false;
            var v=RayEnd-RayStart;
            if(v.sqrMagnitude<.01f)return false;
            var k=Vector3.Dot(p-RayStart,v)/v.sqrMagnitude;
            return k>=-.02f && k<.999f && (p-RayStart-Mathf.Clamp01(k)*v).sqrMagnitude<.8f;
        }
        public bool Board(Fighter track)
        {
            if(track!=this || RayTime<=0 || LastRail==RailSerial)return false;
            LastRail=RailSerial;FromRail+=100-Momentum;Momentum=100;
            return true;
        }
        void CastPixie(int s)
        {
            if(s==0){DoubleJump=true;AirDash=.32f;DashDir=Forward;}
            if(s==1){RayStart=Point;
                Vector3 dir=Vector3.ProjectOnPlane(Forward,Vector3.up).normalized;
                float length=12;
                if(Clear!=null && Physics.SphereCast(Point,.31f,dir,out var wall,length,1,QueryTriggerInteraction.Ignore))
                    length=Mathf.Max(0,wall.distance-.05f);
                RayEnd=Point+dir*length;
                if(length>.1f){RayTime=5;RailSerial++;Board(this);}}
            if(s==3){RainCenter=Target!=null?Target.Point:Aim;Storm=4;rainBeat=0;}
        }
        void PixieTick(float dt)
        {
            BurstTime=Down(BurstTime,dt);RayTime=Down(RayTime,dt);AirDash=Down(AirDash,dt);
            if(Storm<=0)return;
            rainBeat+=Mathf.Min(Storm,dt);
            Storm=Down(Storm,dt);
            if(rainBeat<.9999f && Storm>0)return;
            rainBeat-=1;
            foreach(var b in Field)if(Enemy(b) && InCircle(b.Point,RainCenter,4)) {
                Deal(b,25);
                if(!b.Alive){FromRain+=100-Momentum;Momentum=100;}
            }
        }
        void Bow(bool held,bool cancel,float dt)
        {
            if(cancel){Drawing=false;DrawTime=0;bowBlock=held;}
            if(!held)bowBlock=false;
            if(cancel || bowBlock || Delay>.00002f)return;
            if(held){Protection=0;Drawing=true;DrawTime=Mathf.Min(1.2f,DrawTime+dt);return;}
            if(!Drawing)return;
            bool full=Momentum>=99.999f;
            float hit=Mathf.Lerp(24,72,Charge);
            DrawTime=0;Drawing=false;Delay=.35f;
            if(full)Momentum=0;
            var center=Target!=null?Target.Point:Aim;
            Release(Target,hit+(full?Blast:0));
            if(full)foreach(var b in Field)if(b!=Target && Enemy(b) &&
                Vector3.Distance(b.Point,center)<=2 && (Clear==null || Clear(center,b.Point)))Deal(b,Blast);
            BurstTime=full?.33f:0;BurstPoint=center;
        }
        public float BurstTime;
        public Vector3 BurstPoint;
        public static bool InCircle(Vector3 a,Vector3 b,float r) {
            var d=a-b;return Mathf.Abs(d.y)<3.5f && d.x*d.x+d.z*d.z<=r*r;
        }
    }
}
