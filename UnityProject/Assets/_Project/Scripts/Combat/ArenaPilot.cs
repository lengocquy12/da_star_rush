using System;
using UnityEngine;
using static StarRush.Hero;

namespace StarRush
{
    public enum BotLevel { Easy, Normal, Hard }

    // Intent only. The fighter owns shells, cooldowns, cover interactions and damage.
    public sealed class ArenaPilot
    {
        public static BotLevel Difficulty=BotLevel.Normal;
        public static int Seed=5137;
        readonly Fighter self;
        readonly int slot;
        readonly System.Random rng;
        readonly float latency,turn,scatter,lead,patience;
        Fighter prey,patient;
        public int Changes,Lost,Detours;
        public int VisibleTicks,Decisions;
        public float Error,BlockedFor,StuckSeconds,ReactTime,FirstFire=-1;
        public string Decision="patrol";
        public Vector3 LastSeen {get;private set;}
        public Fighter Target=>prey;
        public bool HasSight {get;private set;}
        public float Air {get;private set;}
        public float Delay=>latency;
        public int FocusChanges {get;private set;}
        Vector3 shelter,watch,estimate,steer,prior,side;
        float until,think,react,evade,coverTime,errYaw,errPitch,strafe,nextHop,time;
        bool sampled;
        public Action<string> Trace;
        public ArenaPilot(Fighter actor,int id,int seed,BotLevel level)
        {
            self=actor;slot=id;rng=new System.Random(unchecked(seed*719+id*223));
            int n=(int)level;
            latency=n==0?.46f:n==1?.25f:.14f;
            turn=n==0?97:n==1?167:275;
            scatter=n==0?7.6f:n==1?3.35f:1.6f;
            lead=n==0?.005f:n==1?.012f:.019f;
            patience=.75f+n*.45f;
            Reset();
        }
        float Signed()=>2*(float)rng.NextDouble()-1;
        public void Reset()
        {
            prey=patient=null;until=think=react=evade=Air=coverTime=BlockedFor=0;
            HasSight=sampled=false;
            prior=self.Point;
            estimate=Vector3.zero;
            strafe=Signed()>0?1:-1;
            nextHop=1+(float)rng.NextDouble();
            Decision="spawn";
        }
        void Event(string reason)
        {
            Decision=reason;
            if(Trace!=null) Trace(FormattableString.Invariant($"{time:F3},{slot},{reason},{HasSight},{Error:F2},{react:F3},{self.Attempts},{self.Contacts},{self.Point.x:F2},{self.Point.z:F2}"));
        }
        static bool Free(Vector3 a,Vector3 b)=>!Physics.Linecast(a,b,1,QueryTriggerInteraction.Ignore);
        bool Sight(Fighter f)=>self.Enemy(f) && f.SeenBy(self) && self.Visible(f);
        void Observe()
        {
            Decisions++;
            Fighter next=null;
            patient=null;
            float best=float.MaxValue,urgent=0;
            foreach(var f in self.Field) {
                if(f==null || f==self || !f.Active || !f.Alive)continue;
                if(f.Team==self.Team){
                    if(self.Id!=Lyra || self.Mana<1 || f.HP>=f.MaxHP || !self.Visible(f))continue;
                    float distance=Vector3.Distance(self.Point,f.Point);
                    if(distance>21)continue;
                    float danger=1-f.HP/f.MaxHP+.6f*f.RecentHit-.011f*distance;
                    if(danger>urgent){urgent=danger;patient=f;}
                    continue;
                }
                if(!Sight(f))continue;
                float rank=Vector3.Distance(self.Point,f.Point)+4*f.HP/f.MaxHP;
                if(f==prey)rank-=2;
                if(self.Id==NYX) {
                    bool alone=true;
                    foreach(var other in self.Field)if(other!=f && Sight(other) && (other.Point-f.Point).sqrMagnitude<=64)alone=false;
                    if(alone)rank-=7;
                }
                foreach(var friend in self.Field)if(friend!=null && friend!=self && friend.Alive && friend.Team==self.Team && friend.Target==f)rank-=1.25f;
                if(rank<best){best=rank;next=f;}
            }
            if(next!=prey) {
                if(prey!=null && next==null){Lost++;Event("lost");}
                prey=next;Changes++;sampled=false;estimate=Vector3.zero;
                if(prey!=null) {
                    react=latency*(1+.12f*Signed());ReactTime=react;FocusChanges++;
                    Event(self.Id==NYX?"sightline":"acquire");
                }
            }
            errYaw=Signed()*scatter;
            errPitch=Signed()*.65f*scatter;
            if(Signed()>.72f)strafe=-strafe;
            think=.108f+.025f*Signed();
        }
        void Sense(float dt)
        {
            think-=dt;react=Mathf.Max(0,react-dt);until=Mathf.Max(0,until-dt);
            if(think<=0)Observe();
            HasSight=prey!=null && Sight(prey);
            if(HasSight) {
                VisibleTicks++;
                var pos=prey.Point;
                if(sampled) estimate=Vector3.Lerp(estimate,Vector3.ClampMagnitude((pos-watch)/dt,10),.36f);
                LastSeen=watch=pos;sampled=true;until=patience;
            } else {
                if(prey!=null && self.SeesMark(prey)){LastSeen=prey.Point;until=.45f;}
                sampled=false;estimate=Vector3.zero;
            }
            if(patient!=null && (!patient.Alive || !self.Visible(patient)))patient=null;
        }
        public static Fighter Intersect(Fighter actor,Ray ray,ref float limit,bool healing)
        {
            Fighter victim=null;
            foreach(var f in actor.Field) {
                if(f==null || f==actor || !f.Active || !f.Alive || (!healing && f.Team==actor.Team) || !f.SeenBy(actor))continue;
                for(int i=-1;i<=1;i++){
                    var delta=f.Point+Vector3.up*(i*.43f)-ray.origin;
                    float z=Vector3.Dot(delta,ray.direction);
                    float disc=.34f*.34f-delta.sqrMagnitude+z*z;
                    if(disc<0 || z<0)continue;
                    float t=Mathf.Max(.001f,z-Mathf.Sqrt(disc));
                    if(t>=limit)continue;
                    limit=t;victim=f;
                }
            }
            return victim;
        }
        public static Fighter FireLine(Fighter actor,Vector3 eye,Vector3 barrel,Vector3 direction,bool healing,out Vector3 impact)
        {
            impact=barrel;
            if(!Free(actor.Point,barrel))return null;
            float reach=TrialRules.TraceLimit;
            if(Physics.Raycast(eye,direction,out var obstacle,reach,1,QueryTriggerInteraction.Ignore))reach=obstacle.distance;
            Intersect(actor,new Ray(eye,direction),ref reach,healing);
            var d=eye+direction*reach-barrel;
            if(Vector3.Dot(d,direction)<0)return null;
            float dist=d.magnitude+.015f;
            if(Physics.Raycast(barrel,d.normalized,out var wall,dist,1,QueryTriggerInteraction.Ignore))dist=wall.distance;
            var result=Intersect(actor,new Ray(barrel,d),ref dist,healing);
            impact=barrel+d.normalized*dist;
            return result;
        }
        bool AimAt(Vector3 aim,float dt,bool healing)
        {
            var a=self;
            Vector3 eye=a.Point+Vector3.up*.25f;
            Vector3 command=(aim-eye).normalized;
            Vector3 desired=Quaternion.Euler(errPitch,errYaw,0)*command;
            a.Forward=Vector3.RotateTowards(a.Forward,desired,turn*dt*Mathf.Deg2Rad,0).normalized;
            Error=Vector3.Angle(a.Forward,command);
            var forward=Vector3.ProjectOnPlane(a.Forward,Vector3.up).normalized;
            var muzzle=a.Point+Vector3.Cross(Vector3.up,forward)*.23f+forward*(a.Id==NYX?.6f:.42f);
            a.Target=FireLine(a,eye,muzzle,a.Forward,healing,out var impact);
            a.Aim=impact;
            return Error<Mathf.Max(8,scatter*1.9f);
        }
        void Fight(float dt,bool facing,bool medic,float range) {
            var a=self;
            if(a.Launch>0)return;
            bool shoot=HasSight && facing && react<=0;
            bool aim=false,hold=shoot,cancel=false;
            if(!shoot && !medic && !a.Drawing && a.Id!=Nova && a.Id!=NYX)hold=false;
            if(a.Clock[3].Remaining<=0 && (shoot || medic) && (a.Id!=NYX || a.Enemy(a.Target)))a.Cast(3);
            switch(a.Id) {
                case Nova:
                    cancel=a.Ammo<=0 || !HasSight && a.Ammo<15;
                    if(a.Clock[1].Remaining==0 && HasSight && (range<16 || a.RecentHit>.05f))a.Cast(1);
                    if(a.Clock[0].Remaining==0 && (!HasSight || range<6 || range>18))a.Cast(0);
                    break;
                case Pixie:
                    if(shoot && a.Clock[1].Remaining==0 && range>13 && Free(a.Point,a.Point+a.Forward*4))a.Cast(1);
                    if(HasSight && a.Clock[0].Remaining==0 && nextHop<=0 && a.Grounded) {
                        Air=.92f;nextHop=9.8f;
                    }
                    if(!a.Grounded && Air>.52f && Air<.76f && a.Clock[0].Remaining==0 && a.Cast(0,false)) {
                        a.DashDir=side;Air=.72f;
                    }
                    cancel=!HasSight && a.Drawing;
                    hold=shoot && a.Charge<.998f;
                    break;
                case Bolt:
                    if(shoot && range<10 && range>2.6f && a.Clock[0].Remaining==0 && a.Cast(0))a.Force=Vector3.ProjectOnPlane(a.Forward,Vector3.up).normalized;
                    if(shoot && range<3.45f && a.Clock[1].Remaining==0)a.Cast(1);
                    aim=HasSight && range>3 && a.Stamina>10 && (a.RecentHit>0 || range<15);
                    hold=shoot && range<2.52f;
                    break;
                case NYX:
                    if(a.Enemy(a.Target) && shoot && a.Clock[1].Remaining==0)a.Cast(1);
                    if(HasSight && range<6 && a.SniperWait>0 && a.Clock[0].Remaining==0) {
                        a.Cast(0);a.Force=-Vector3.ProjectOnPlane(a.Forward,Vector3.up).normalized;
                    }
                    aim=HasSight && range>4 && a.Cloak<=0 && a.SniperWait<=0;
                    hold=shoot && a.Cloak<=0 && (aim?a.AimFraction>.998f:range<7);
                    cancel=a.Ammo==0 && a.Reload==0;
                    break;
                case Lyra:
                    if(HasSight && range<3.45f && a.Clock[0].Remaining==0)a.Cast(0);
                    if((medic || a.HP<a.MaxHP*.66f) && a.Clock[1].Remaining==0)a.Cast(1);
                    aim=medic && (a.Link==patient || a.Target==patient) && a.Mana>.3f;
                    hold=shoot && !medic;
                    break;
            }
            int shots=a.Attempts,hits=a.Contacts;
            a.Attack(hold,aim,cancel,dt);
            if(shots!=a.Attempts) {
                if(FirstFire<0)FirstFire=time;
                if(Trace!=null)Event(hits==a.Contacts?"miss":"hit");
            }
        }
        bool Retreat(Vector3 threat,float dt,ref Vector3 dir)
        {
            coverTime-=dt;
            if(coverTime<=0) {
                coverTime=.27f;shelter=self.Point;
                float best=float.MaxValue;
                // Check reachable cover on both sides, using only the last visible threat.
                for(int i=1;i<=6;i++) {
                    var point=self.Point+side*((i%2==0?1:-1)*((i+1)/2)*1.65f);
                    if(!Free(self.Point,point) || Free(threat,point))continue;
                    var cost=(point-self.Point).sqrMagnitude;
                    if(cost<best) {best=cost;shelter=point;}
                }
                if(best<float.MaxValue)Event("take-cover");
            }
            if(shelter==self.Point)return false;
            dir=(shelter-self.Point).normalized;return true;
        }
        Vector3 Navigate(Vector3 dir,float dt)
        {
            var pos=self.Point;
            var moved=Vector3.ProjectOnPlane(pos-prior,Vector3.up).magnitude;
            prior=pos;
            if(moved<.18f*dt && dir.sqrMagnitude>.2f && self.Launch<=0 && self.Impulse<=0)BlockedFor+=dt;else BlockedFor=0;
            if(BlockedFor>.35f) {
                StuckSeconds+=BlockedFor;BlockedFor=0;Detours++;evade=.64f;strafe=-strafe;
                steer=(side*strafe-.42f*dir).normalized;Event("unstick");
            }
            if(evade>0){evade-=dt;return steer;}
            if(dir.sqrMagnitude<.01f)return dir;
            var direct=dir.normalized;
            if(Physics.SphereCast(pos,.34f,direct,out var hit,1.05f,1,QueryTriggerInteraction.Ignore)){
                var tangent=Vector3.Cross(hit.normal,Vector3.up).normalized;
                if(Vector3.Dot(direct,tangent)<0)tangent=-tangent;
                if(!Free(pos,pos+tangent*1.35f))tangent=-tangent;
                steer=(tangent+.22f*hit.normal).normalized;
                evade=.46f;Detours++;return steer;
            }
            return dir;
        }
        public Vector3 Plan(float now,float dt)
        {
            time=now;
            var a=self;
            if(!a.Alive || !a.Active || a.Launch>0)return Vector3.zero;
            Air=Fighter.Down(Air,dt);nextHop-=dt;
            Sense(dt);
            var roam=new Vector3(a.Team==0?4:-4,1,(slot%3-1)*6);
            bool medic=a.Id==Lyra && patient!=null && a.Mana>1;
            Vector3 goal=medic?patient.Point:HasSight?watch+estimate*lead:until>0?LastSeen:roam;
            Vector3 d=Vector3.ProjectOnPlane(goal-a.Point,Vector3.up);
            float range=d.magnitude;
            side=Vector3.Cross(Vector3.up,d.normalized)*strafe;
            bool facing=AimAt(goal,dt,medic);
            if(!HasSight && !medic)a.Target=null;
            Fight(dt,facing,medic,HasSight?Vector3.Distance(watch,a.Point):100);
            float keep=medic?3:a.Id==Bolt?1.35f:a.Id==NYX?22:a.Id==Pixie?11:a.Id==Nova?13:9;
            bool back=a.Reload>0 || a.HP<a.MaxHP*.25f;
            if(back && !medic)keep+=6;
            bool seek=!HasSight && !medic;
            var dir=d.normalized*Mathf.Clamp(range-(seek?.3f:keep),-.88f,1);
            if(!seek && !medic && (a.Id!=Bolt || range>4))
                dir+=side*(a.Id==Pixie?.97f:a.Id==NYX && a.Scoped?.12f:.44f);
            if(!HasSight && !medic && until<=0 && range<1.2f)dir=side;
            if(a.Id==Bolt && range<1.6f && !seek)dir=Vector3.zero;
            if(HasSight && !medic && (back || a.Id==NYX && a.SniperWait>.6f))Retreat(watch,dt,ref dir);
            else coverTime=0;
            dir=Navigate(Vector3.ClampMagnitude(dir,1),dt);
            if(a.AirDash>0)return 10*a.DashDir;
            if(a.OnRail(a.Point))return (a.RayEnd-a.RayStart).normalized*10;
            return dir*a.Speed(false);
        }
    }
}
