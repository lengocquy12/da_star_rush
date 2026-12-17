using UnityEngine;
namespace StarRush
{
    public sealed partial class Fighter
    {
        public float Impulse,Launch,GroundWave,Swing;
        public int Punch;
        public bool Block,Grounded=true,Smash;
        bool exhausted,punchQueued;
        float stageTime,activeWindow;
        int landed;
        readonly Fighter[] struck=new Fighter[12];
        int touched;
        public Vector3 Force;
        static readonly int[] Fists={24,28,40};
        public void Lift(float seconds)
        {
            Launch=Mathf.Max(Launch,seconds);
            if(Id==Hero.Bolt)StopPunch();
        }
        void StopPunch(){Punch=landed=touched=0;Swing=activeWindow=stageTime=0;punchQueued=false;}
        void StartBolt(int slot)
        {
            if(slot==0){Impulse=9;Force=Forward;Block=false;StopPunch();}
            if(slot==1)Area(3.5f,35,true);
            if(slot==3)Temporary=70;
        }
        public void Area(float radius,float power,bool lift=false)
        {
            GroundWave=.44f;
            foreach(var b in Field)if(Enemy(b) && b.Protection<=0 && InCircle(Point,b.Point,radius) && Visible(b)) {
                Deal(b,power);
                if(lift && b.Alive)b.Lift(.5f);
            }
        }
        // Return the displacement allowed by both a swept wall test and the closest actor.
        public Vector3 RushStep(float dt,float wallDistance)
        {
            if(Impulse<=0)return Vector3.zero;
            float proposed=Mathf.Min(Impulse,30*dt),distance=Mathf.Min(proposed,wallDistance);
            Fighter first=null;
            if(Id==Hero.Bolt)foreach(var b in Field) {
                if(!Enemy(b) || Mathf.Abs(b.Point.y-Point.y)>1.4f || !Visible(b))continue;
                var v=b.Point-Point;v.y=0;float along=Vector3.Dot(v,Force);
                float h=.76f*.76f-(v.sqrMagnitude-along*along);
                if(h<0 || along<0)continue;
                float near=Mathf.Max(0,along-Mathf.Sqrt(h));
                if(near<=distance){distance=near;first=b;}
            }
            Impulse=first!=null || wallDistance<=proposed ? 0 : Mathf.Max(0,Impulse-distance);
            // Commit NYX's actual exit time even if cover interrupted the first movement step.
            if(Id==Hero.NYX && Impulse<=0 && Cloak>0) {
                Cloak=2+dt;
                Clock[0].Window=Cloak;
            }
            if(first!=null)Deal(first,30);
            return Force*distance;
        }
        void PunchTick(float dt)
        {
            if(!Ultimate)Temporary=0;
            Swing=Down(Swing,dt);stageTime=Down(stageTime,dt);
            if(Smash && Grounded){Smash=false;Area(TrialRules.Landing,25);}
            if(punchQueued && stageTime<=.38f) {
                punchQueued=false;activeWindow=.145f;
                Swing=.16f;Attempts++;Fired?.Invoke(null);
            }
            if(activeWindow>0) {
                foreach(var b in Field) {
                    if(!Enemy(b) || b.Protection>0 || !Visible(b))continue;
                    var d=b.Point-Point;
                    if(d.sqrMagnitude>6.2501f || Vector3.Dot(d.normalized,Forward)<.32f)continue;
                    bool previous=false;
                    for(int j=0;j<touched;j++)if(struck[j]==b)previous=true;
                    if(previous || touched>=struck.Length)continue;
                    struck[touched++]=b;
                    if(touched==1){Contacts++;landed++;}
                    Deal(b,Fists[Punch-1]*(Ultimate?1.15f:1));
                    if(landed==3 && PassiveCD<=0) {
                        Armor=Mathf.Min(Def.Armor,Armor+15);PassiveCD=4;
                    }
                }
                activeWindow=Down(activeWindow,dt);
            }
        }
        void Fist(bool held,bool aim,bool cancel,float dt)
        {
            if(!aim)exhausted=false;
            Block=aim && !exhausted && Stamina>0 && Impulse<=0;
            if(Block) {
                Protection=0;
                Stamina=Mathf.Max(0,Stamina-25*dt);
                if(Stamina<.001f){Stamina=0;exhausted=true;}
            }
            if(cancel || Block) {StopPunch();Smash=false;return;}
            if(stageTime>0 || Impulse>0)return;
            if(!held){StopPunch();return;}
            Protection=0;
            if(!Grounded){Smash=true;return;}
            if(Punch==3)StopPunch();
            Punch++;touched=0;stageTime=.5f;punchQueued=true;
        }
    }
}
