using System;
using UnityEngine;

namespace StarRush
{
    // Experimental numbers are deliberately separate from the approved class data.
    public static class TrialRules
    {
        public const float Ward=5;
        public const float Landing=3;
        public const float PixieBlast=15;
        public const float TraceLimit=96;
        public const float NovaExtra=.10f; // additional speed when passive and ultimate overlap
        public const float TargetHp=80,TargetArmor=20;
        public const float Wave=55;
    }

    // One copy per participant. This simulation is shared by the Player, Pip and the match runner.
    public sealed partial class Fighter
    {
        public ClassDefinition Def {get;private set;}
        public readonly AbilityController Clock;
        public readonly int Team;
        public float MaxHP {get;private set;}
        public float MaxArmor {get;private set;}
        public Hero Id=>Def.Id;
        public float HP,Armor,Shield,Temporary,Stamina;
        public bool Alive=>HP>0;
        public float Protection,AllyHealing;
        public void EndCombat() {
            Active=false;Target=Mark=Link=null;
            Clock.Reset(false);
            Shield=Temporary=Storm=RayTime=GroundWave=Impulse=AirDash=BurstTime=Hunt=Scope=Cloak=Dart=Protection=0;
            Scoped=Block=Smash=Drawing=false;StopPunch();Silence();
        }
        public bool Active=true;
        public Vector3 Point,Forward=Vector3.forward,Aim;
        public Fighter Target;
        public Fighter[] Field=Array.Empty<Fighter>();
        public Func<Vector3,Vector3,bool> Clear;
        public bool Visible(Fighter b)=>Clear==null || Clear(Point,b.Point);
        public bool Enemy(Fighter b)=>b!=null && b.Team!=Team && b.Active && b.Alive;
        public event Action<Fighter,float,bool> Damage;
        public event Action<Fighter> Hurt;
        public event Action<Fighter> Fired;
        public int Ammo,Streak,Attempts,Contacts,Kills,AlternateShots,AlternateHits;
        public float RecentHit;
        public float Reload,Delay,Tempo,PassiveCD,TotalDealt,EffectiveHeal,Controlled;
        public string Reason;
        public float Notice;
        public bool Ultimate=>Clock[3].Active;
        public float Blast {get;}
        public float Rate=>6*(1+(Ultimate?.2f:0)+(Tempo>0?(Ultimate?TrialRules.NovaExtra:.10f):0));
        public float Speed(bool sprint)=> (sprint && !Scoped?Def.Sprint:Def.Run)*SpeedFactor;
        public float SpeedFactor=>SlowFactor*(Id==Hero.Nova && Clock[0].Active?1.24f:Id==Hero.Bolt && Ultimate?1.15f:Scoped?.45f:1);
        public Fighter(Hero hero,int team=0,AbilityController clock=null,float hp=0,float armor=-1,float blast=TrialRules.PixieBlast)
        {
            Blast=blast;
            Team=team;Def=ClassDefinition.Get((int)hero);
            Clock=clock??new AbilityController();Clock.Configure(hero);
            MaxHP=hp>0?hp:Def.HP;MaxArmor=armor>=0?armor:Def.Armor;
            Reset();
        }
        public bool CanReplace(Hero next)
        {
            if(Alive || (uint)next>(uint)Hero.Lyra)return false;
            int count=0;
            foreach(var f in Field)
                if(f!=null && f!=this && f.Team==Team && f.Id==next && ++count==2)return false;
            return true;
        }
        // Preserve references held by the match and its counters. A new kit pays its full F cost.
        public bool RespawnAs(Hero next)
        {
            if(next==Id || !CanReplace(next))return false;
            Def=ClassDefinition.Get((int)next);
            MaxHP=Def.HP;MaxArmor=Def.Armor;
            Clock.Configure(next);
            Reset(false);
            return true;
        }
        public void Reset(bool newRound=true)
        {
            float pending=Clock[3].Remaining;
            Clock.Reset();
            if(!newRound)Clock[3].Remaining=pending;
            else {Clock.ClearUses();Attempts=Contacts=Kills=AlternateShots=AlternateHits=0;TotalDealt=EffectiveHeal=AllyHealing=Controlled=0;}
            Active=true;Protection=0;
            HP=MaxHP;Armor=MaxArmor;RecentHit=Shield=Temporary=Tempo=PassiveCD=Delay=Reload=Notice=0;
            Silence();Mana=100;HealFlash=Healed=0;InWard=false;
            Scope=SwapTime=Cloak=Dart=Hunt=SniperWait=PistolWait=FlashTime=Slow=Slower=0;
            Scoped=Refund=false;Mark=null;
            Impulse=GroundWave=Launch=0;Block=Smash=exhausted=false;StopPunch();
            Momentum=DrawTime=RayTime=Storm=AirDash=BurstTime=FromRain=FromRail=FromSpeed=stopped=0;
            DoubleJump=Drawing=bowBlock=false;
            Target=null;Grounded=true;Stamina=100;Streak=0;Ammo=Id==Hero.NYX?4:30;
        }
        public static float Down(float value,float dt)=>value<=dt+.000025f?0:value-dt;
        public void Tick(float dt)
        {
            if(!Alive || !Active || dt<=0)return;
            Protection=Down(Protection,dt);RecentHit=Down(RecentHit,dt);
            Controlled+=Mathf.Min(dt,Mathf.Max(Launch,Mathf.Max(Slow,Slower)));
            Slow=Down(Slow,dt);Slower=Down(Slower,dt);Dart=Down(Dart,dt);
            if(Id==Hero.Lyra)LyraTick(dt);
            if(Id==Hero.NYX)NyxTick(dt);
            GroundWave=Down(GroundWave,dt);
            if(Launch>0)Launch=Down(Launch,dt);
            if(Id==Hero.Pixie)PixieTick(dt);
            Clock.Tick(dt);Notice=Down(Notice,dt);
            Delay=Mathf.Max(-dt,Delay-dt);
            PassiveCD=Down(PassiveCD,dt);Tempo=Down(Tempo,dt);
            if(Reload>0 && (Reload=Down(Reload,dt))==0)Ammo=Id==Hero.NYX?4:30;
            if(Id==Hero.Bolt)PunchTick(dt);
            if(!Clock[1].Active)Shield=0;
        }
        public bool Reject(string why)
        {
            Reason=why;Notice=.8f;return false;
        }
        public bool Cast(int slot,bool grounded=true)
        {
            if(!Alive || !Active || (uint)slot>3)return false;
            if(Id==Hero.NYX && (slot==1 || slot==3) && (!Enemy(Target) || !Visible(Target)))return Reject("Cần ngắm trúng địch");
            if(Launch>0)return Reject("Đang bị hất tung");
            if(Id==Hero.Pixie && slot==0 && (grounded || DoubleJump))return Reject("Q cần ở trên không");
            if(!Clock.Request((Ability)slot,slot!=2 || grounded))return Reject(slot==2 && !grounded?"Chạm đất để né":"Đang hồi chiêu");
            Protection=Notice=0;
            if(Id==Hero.Lyra)CastLyra(slot);
            if(Id==Hero.NYX)CastNyx(slot);
            if(Id==Hero.Bolt)StartBolt(slot);
            if(Id==Hero.Pixie)CastPixie(slot);
            if(Id==Hero.Nova) {
                if(slot==0)Stamina=100;
                if(slot==1)Shield=60;
                if(slot==3)Reload=0;
            }
            return true;
        }
        public float Receive(float amount,Vector3 from,Fighter owner=null)
        {
            if(!Alive || !Active || Protection>0 || amount<=0 || owner!=null && owner.Team==Team)return 0;
            if(InWard)amount*=.8f;
            if(Block && Vector3.Dot(from-Point,Forward)>0)amount*=.5f;
            float before=HP+Armor+Shield+Temporary;
            if(Shield>0) {
                Clock.Protect(from);
                float take=Mathf.Min(amount,Shield);
                Shield-=take;amount-=take;
                if(Shield<=0)Clock.End(Ability.Barrier);
            }
            float temp=Mathf.Min(Temporary,amount);
            Temporary-=temp;amount-=temp;
            float plate=Mathf.Min(Armor,amount);
            Armor-=plate;amount-=plate;
            HP=Mathf.Max(0,HP-amount);
            if(!Alive) {
                float pending=Clock[3].Remaining;
                Clock.Reset(false);Clock[3].Remaining=pending;
                Reload=Tempo=Storm=RayTime=Impulse=GroundWave=AirDash=BurstTime=0;
                Silence();Mark=null;Cloak=Scope=Hunt=Dart=Slow=Slower=Launch=0;Scoped=false;
                Drawing=Block=Smash=false;StopPunch();
            }
            RecentHit=1;
            Hurt?.Invoke(owner);
            return before-HP-Armor-Shield-Temporary;
        }
        public void Deal(Fighter victim,float power)
        {
            if(!Alive || !Active || !Enemy(victim))return;
            float actual=victim.Receive(power,Point,this);
            if(actual<=0)return;
            TotalDealt+=actual;
            if(!victim.Alive) {
                Kills++;
                if(Hunt>0 && !Refund && Mark==victim) {
                    Refund=true;Clock.Refresh(Ability.Rush);Mark=null;
                }
            }
            Damage?.Invoke(victim,actual,!victim.Alive);
        }
        void Release(Fighter b,float damage)
        {
            Protection=0;Attempts++;
            if(Id==Hero.NYX && !Scoped || Id==Hero.Pixie && damage>72) {
                AlternateShots++;if(Enemy(b) && b.Protection<=0)AlternateHits++;
            }
            if(Enemy(b) && b.Protection<=0)Contacts++;
            Fired?.Invoke(b);
            Deal(b,damage);
        }
        public void Attack(bool held,bool aim,bool cancel,float dt)
        {
            if(!Alive || !Active)return;
            if(Launch>0)return;
            if(Id==Hero.Lyra){Orb(held,aim,cancel,dt);return;}
            if(Id==Hero.NYX){Rifle(held,aim,cancel,dt);return;}
            if(Id==Hero.Bolt){Fist(held,aim,cancel,dt);return;}
            if(Id==Hero.Pixie){Bow(held,cancel,dt);return;}
            if(cancel && Ammo<30 && !Ultimate && Reload==0) {Reload=1.6f;return;}
            if(!held || Reload>0 || Delay>.00002f)return;
            if(!Ultimate && Ammo==0){Reject("Hết đạn   /   R nạp");return;}
            if(!Ultimate)Ammo--;
            Delay=(Delay<=-dt+.00001f?0:Delay)+1/Rate;
            Streak=Enemy(Target)?Streak+1:0;
            Release(Target,12);
            if(Streak>=5 && PassiveCD==0) {Tempo=2;PassiveCD=5;Streak=0;}
        }
    }
}
