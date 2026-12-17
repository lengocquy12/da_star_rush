using UnityEngine;
namespace StarRush
{
    public sealed partial class Fighter
    {
        public float Scope,SwapTime,Cloak,Dart,Hunt,SniperWait,PistolWait,FlashTime;
        public bool Scoped,Refund;
        public Fighter Mark;
        public float AimFraction=>Mathf.Clamp01(Scope/(Hunt>0?.5f:1));
        public float Slow,Slower;
        public float SlowFactor=>Slower>0?.75f:Slow>0?.8f:1;
        public float TraceSpeed=>Scoped?Def.Run*.45f:Def.Run;
        public bool Alone(Fighter b)
        {
            foreach(var f in Field)if(f!=b && f.Active && f.Alive && f.Team==b.Team &&
                (b.Point-f.Point).sqrMagnitude<=64)return false;
            return true;
        }
        public bool SeesMark(Fighter victim)=>victim!=null && victim.Alive &&
            ((Mark==victim && Hunt>0) || (victim.Dart>0 && victim.Team!=Team));
        public bool SeenBy(Fighter viewer)=>viewer.Team==Team || Cloak<=0 || viewer.SeesMark(this) ||
            (Point-viewer.Point).sqrMagnitude<=64;
        void CastNyx(int slot)
        {
            if(slot==0) {
                Force=Forward;Impulse=6;Cloak=2+Impulse/30f;Clock[0].Window=Cloak;Scope=0;Reload=0;
                if(Scoped)SwapTime=.35f;
                Scoped=false;
            }
            if(slot==1) {
                Deal(Target,15);if(Target.Protection<=0 && Target.Alive){Target.Slow=2;Target.Dart=3;}
            }
            if(slot==3) {Mark=Target;Refund=false;Hunt=6;}
        }
        void NyxTick(float dt)
        {
            FlashTime=Down(FlashTime,dt);
            if(Cloak>0) {
                Cloak=Down(Cloak,dt);
                if(Cloak==0)Clock.End(Ability.Rush);
                Clock[0].Window=Cloak;
            }
            SwapTime=Down(SwapTime,dt);
            SniperWait=Down(SniperWait,dt);PistolWait=Down(PistolWait,dt);
            Hunt=Down(Hunt,dt);
            if(Hunt<=0 || (Mark!=null && !Mark.Alive))Mark=null;
        }
        void Rifle(bool held,bool aim,bool cancel,float dt)
        {
            bool scope=aim && Cloak<=0;
            if(Scoped && !scope){SwapTime=.35f;Scope=0;}
            if(!Scoped && scope)FlashTime=.31f;
            Scoped=scope;
            if(cancel && Reload<=0 && Ammo<4){Reload=2.2f;Scope=0;return;}
            if(Reload>0)return;
            if(Scoped && !held && SniperWait<=0)Scope=Mathf.Min(1,Scope+dt);
            if(!held || Impulse>0)return;
            if(Scoped) {
                if(SniperWait>0)return;
                if(Ammo<=0){Reject("Hết đạn   /   R nạp");return;}
                float power=Mathf.Lerp(45,85,AimFraction);
                if(Target!=null && Alone(Target))power*=1.2f;
                Ammo--;Scope=0;SniperWait=1.4f;FlashTime=.16f;Release(Target,power);
            } else if(SwapTime<=0 && PistolWait<=0) {
                Cloak=0;Clock.End(Ability.Rush);
                Release(Target,18);PistolWait=.5f;
            }
        }
    }
}
