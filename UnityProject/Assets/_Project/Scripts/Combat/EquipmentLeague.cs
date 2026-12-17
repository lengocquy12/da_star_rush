using UnityEngine;
using UnityEngine.InputSystem;
using static StarRush.VFXPool;

namespace StarRush
{
    public sealed partial class EquipmentController
    {
        public float LastDamage,LastRange,ReportLeft;
        public Fighter Unit=>runner.Unit;
        Vector3 emitter,endpoint;
        public static EquipmentDefinition Loadout(Hero id)
        {
            if(id==Hero.Lyra)return new("Echo Halo","Halo",100,22,.5f,1,TrialRules.TraceLimit,new(0,.156f,0),Aqua,Cue.LyraBasic);
            if(id==Hero.NYX)return new("Night Sight","Night",4,45,1.4f,2.2f,TrialRules.TraceLimit,new(0,.082f,.69f),Coral,Cue.Pulse);
            if(id==Hero.Bolt)return new("Titan Fist","Glove",100,24,.5f,1,2.5f,new(0,0,.105f),Yellow,Cue.Glove);
            if(id==Hero.Pixie)return new("Starbow","Starbow",100,24,.35f,1.2f,TrialRules.TraceLimit,new(0,0,.25f),new Color(1,.14f,.56f),Cue.Bubble);
            return EquipmentDefinition.Kit[0];
        }
        float lastBeam,castPulse;
        Ability lastCast;
        bool hadBeam;
        void Signal(VFXPool pool)
        {
            var u=Unit;
            var p=transform.position+Vector3.up*.115f;
            bool gentle=LeagueUI.Gentle;
            float t=Round.TimePlayed;
            if(castPulse>0) {
                float f=castPulse/.32f;
                Color c=lastCast==Ability.Ultimate?Yellow:lastCast==Ability.Barrier?Ice:Spec.Tint;
                if(!gentle)pool.Hoop(p+Vector3.up*(1-f),eye.transform.right,Vector3.up,.57f+.28f*f,.04f,Fade(c,f));
                pool.Floor(p,.4f+1.05f*(1-f),.06f,Fade(c,f),t);
            }
            if(u.Id==Hero.Nova && u.Shield>0 && u.Shield<60) {
                var front=u.Point+u.Forward*.95f;
                for(int i=0;i<(u.Shield<25?4:2);i++) {
                    var dir=Quaternion.AngleAxis(49+i*86,u.Forward)*Vector3.up;
                    Vector3 a=front+dir*.24f,b=a+dir*.14f-eye.transform.right*.09f;
                    pool.Stroke(a,b,.03f,Ice);pool.Stroke(b,b+dir*.18f,.029f,Aqua);
                }
            }
            if(u.Id==Hero.Bolt && (u.Block || u.Impulse>0 || u.Swing>0)) {
                var at=p+u.Forward*.81f;
                for(int i=-1;i<=1;i+=2)pool.Stroke(at,at-u.Forward*.37f+i*eye.transform.right*.45f,.077f,Yellow);
                if(u.Swing>0)pool.Hoop(u.Point+u.Forward*.64f,eye.transform.right,Vector3.up,
                    Mathf.Lerp(.55f,.22f,u.Swing/.16f),.058f,Fade(Yellow,u.Swing*6));
            }
            if(u.Id==Hero.Pixie && u.RayTime>0) {
                var at=Vector3.Lerp(u.RayStart,u.RayEnd,Mathf.Repeat(t*.9f,1))-Vector3.up*.85f;
                var direction=(u.RayEnd-u.RayStart).normalized;
                for(int i=-1;i<=1;i+=2)pool.Stroke(at,at-direction*.42f+Vector3.Cross(direction,Vector3.up)*(.23f*i),.078f,Ice);
            }
            if(lastBeam>0)pool.Floor(p,.65f,.06f,Fade(Coral,lastBeam*2),t);
        }
        void DrawClass(VFXPool pool)
        {
            Signal(pool);
            var u=Unit;
            float t=Time.time;
            if(u.Ultimate) {
                pool.Floor(transform.position+Vector3.up*.12f,.84f,.06f,Yellow,t*3,.81f);
                pool.Star(transform.position+Vector3.up*1.98f,.155f,Yellow,t*3,true);
            }
            if(u.GroundWave>0)pool.Floor(transform.position+Vector3.up*.12f,(1-u.GroundWave/.45f)*3.5f,.125f,Yellow,t);
            if(u.Block)pool.Hoop(u.Point+u.Forward*.4f,transform.right,Vector3.up,.59f,.072f,Yellow,t,.87f);
            if(u.Swing>0)pool.Stroke(u.Point+u.Forward*.55f,u.Point+u.Forward*1.58f,.055f,Yellow);
            if(u.Scoped) {
                var lens=animationRig.Grip.TransformPoint(new Vector3(0,.196f,.18f));
                pool.Star(lens,.10f+.12f*u.AimFraction,Coral,t*3);
            }
            if(u.Id==Hero.Lyra) {
                Color green=new(.18f,1,.55f);
                if(u.Link!=null) {
                    var a=animationRig.Grip.position+Vector3.up*.16f;
                    pool.Stroke(a,u.Link.Point,.078f,Fade(green,.5f));
                    pool.Stroke(a,u.Link.Point,.024f,Ice);
                    pool.Star(Vector3.Lerp(a,u.Link.Point,Mathf.Repeat(t*2,1)),.145f,Ice,t);
                }
                for(int j=0;j<2;j++) {
                    bool song=j==0;if((song?u.Song:u.Sanctuary)<=0)continue;
                    var center=(song?u.FieldE:u.FieldF)-Vector3.up*.9f;
                    float radius=song?4:TrialRules.Ward;
                    pool.Floor(center,radius,.1f,song?green:Yellow,t);
                    pool.Floor(center,radius-.21f,.035f,Aqua,-t,.69f);
                    for(int i=0;i<10;i++) {
                        float a=t*.6f+.6283f*i;
                        var p=center+new Vector3(radius*Mathf.Sin(a),Mathf.Repeat(t+i*.51f,1.72f),radius*Mathf.Cos(a));
                        pool.Star(p,.13f,song?Ice:Yellow,t*.92f,true);
                    }
                }
            }
            if(u.Id!=Hero.Pixie)return;
            if(u.RayTime>0) {
                Vector3 a=u.RayStart-Vector3.up*.89f,b=u.RayEnd-Vector3.up*.89f;
                var side=Vector3.Cross(Vector3.up,(b-a).normalized)*.25f;
                for(int i=-1;i<2;i+=2)pool.Stroke(a+side*i,b+side*i,.065f,Aqua);
                for(int i=0;i<12;i++)pool.Star(Vector3.Lerp(a,b,(i+t*2)%12/12),.12f,Spec.Tint,t*3);
            }
            if(u.Drawing) {
                var grip=animationRig.Grip;
                var cord=grip.position-grip.forward*(.17f+.25f*u.Charge);
                for(int i=-1;i<=1;i+=2)pool.Stroke(grip.position+grip.up*i*.47f,cord,.012f,Ice);
                pool.Star(grip.position+grip.forward*.28f,.095f+.16f*u.Charge,Yellow,t*5);
            }
            if(u.BurstTime>0)pool.Floor(u.BurstPoint,2-u.BurstTime*4,.085f,Spec.Tint,t,.92f);
            if(u.Storm>0) {
                var center=u.RainCenter;center.y=.12f;
                pool.Floor(center,4,.09f,Spec.Tint,t);
                for(int i=0;i<14;i++) {
                    var p=center+new Vector3(Mathf.Sin(13*i)*3,Mathf.Repeat(2.34f*i-t*7,5),Mathf.Cos(i*7)*2.36f);
                    pool.Stroke(p,p+Vector3.up*.84f,.049f,Spec.Tint);pool.Star(p,.16f,Yellow,t);
                }
            }
        }
        void BindLeague()
        {
            Unit.Clear=(a,b)=>!Physics.Linecast(a,b,1,QueryTriggerInteraction.Ignore);
            Unit.Fired+=ShowShot;
            Unit.Clock.OnAbilityActivated+=id=>{lastCast=id;castPulse=.32f;};
            Unit.Clock.OnReset+=()=>{castPulse=lastBeam=0;hadBeam=false;};
            Unit.Damage+=ShowDamage;
        }
        void ResetLeague()
        {
            Unit.Ammo=Unit.Id==Hero.NYX?4:30;Unit.Reload=0;Unit.Target=null;
            ReportLeft=0;
            Unit.Field=new Fighter[Bots.Length+1];
            Unit.Field[0]=Unit;
            for(int i=0;i<Bots.Length;i++) {
                var f=new Fighter(Hero.Nova,1,null,Round.Free?TrialRules.TargetHp:24,Round.Free?TrialRules.TargetArmor:12);
                f.Active=false;
                f.Field=Unit.Field;
                Unit.Field[i+1]=f;
                Bots[i].Bind(f);
            }
        }
        Transform sidearm;
        public float Gap {get;private set;}
        public void PracticeDistance(float metres)
        {
            Gap=Mathf.Clamp(metres,3,12);
            var a=new Vector3(-13.3f,1.35f,-2.86f);
            Bots[0].Spawn(a,RobotKind.Anchor);
            Bots[1].Spawn(a+Vector3.forward*Gap,RobotKind.Anchor);
            Bots[2].Hide();
        }
        void Synchronize()
        {
            if(Match==null && Unit.Id==Hero.Lyra && !runner.Source && !PolishProbe.Running && Keyboard.current!=null &&
                Keyboard.current.hKey.wasPressedThisFrame && Bots[2].Unit.Team==0)Bots[2].Unit.HP=32;
            if(sidearm) {
                var k=Keyboard.current;
                if(k!=null && Round.Free && !runner.IsDown && !PolishProbe.Running) {
                    if(k.leftBracketKey.wasPressedThisFrame)PracticeDistance(Gap-1);
                    if(k.rightBracketKey.wasPressedThisFrame)PracticeDistance(Gap+1);
                }
                models[0].gameObject.SetActive(Unit.Scoped);
                sidearm.gameObject.SetActive(!Unit.Scoped);
                sidearm.localScale=Vector3.one*(1-Unit.SwapTime*2.7f);
                runner.body.Veil(Unit.Cloak>0);
            }
            lastBeam=Fighter.Down(lastBeam,Time.deltaTime);
            castPulse=Fighter.Down(castPulse,Time.deltaTime);
            if(hadBeam && Unit.Link==null){lastBeam=.44f;GameAudioManager.Current.Play(Cue.LinkLost,.36f);}
            hadBeam=Unit.Link!=null;
            ReportLeft=Fighter.Down(ReportLeft,Time.deltaTime);
        }
        void FireLeague(Vector3 from,Vector3 to,float dt,bool reload)
        {
            if(!Round.Running || runner.IsDown || Swap>0)return;
            emitter=from;endpoint=to;
            float before=Reload;
            bool lens=Unit.Scoped;
            Unit.Attack(Trigger,Zoom,reload,dt);
            if(!lens && Unit.Scoped)GameAudioManager.Current.Play(Cue.ScopeBell,.42f);
            Reload=Unit.Reload;
            if(before==0 && Reload>0)GameAudioManager.Current.Play(Cue.Refill,.52f);
            if(before>0 && Reload==0)GameAudioManager.Current.Play(Cue.Ready,.32f);
            if(Unit.Id==Hero.Nova && Trigger && !Unit.Ultimate && Unit.Ammo==0 && Reload<=0 && Empty<=0 && Unit.Delay<=0) {
                Empty=.5f;GameAudioManager.Current.Play(Cue.Dry,.48f);
            }
        }
        void ShowShot(Fighter target)
        {
            Origin=emitter;Impact=Unit.Id==Hero.Bolt?Unit.Point+Unit.Forward*.95f:endpoint;
            Flash=.122f;Shots++;
            animationRig.Recoil(.85f);
            if(Unit.Id==Hero.Nova)GameAudioManager.Current.Play(Spec.Sound,.5f,Unit.Ultimate?1.25f:Unit.Tempo>0?1.14f:1);
            else GameAudioManager.Current.ClassSound(Unit.Id,0);
            runner.Fx.Pool.Burst(Origin,4,Spec.Tint,.38f);
            runner.Fx.Pool.Burst(Impact,4,Spec.Tint,.7f);
            if(Unit.Id==Hero.Bolt){Hits=Unit.Contacts;return;}
            if(target!=null)Hits++;
            else Round.Shot(null,false);
        }
        void ShowDamage(Fighter target,float damage,bool cleared)
        {
            if(damage<=0)return;
            if(Unit.Id==Hero.Bolt){Hits=Unit.Contacts;GameAudioManager.Current.Play(Cue.Gauntlet,.33f);}
            LastDamage=damage;LastRange=Vector3.Distance(Unit.Point,target.Point);ReportLeft=1.2f;
            Hit=.19f;
            if(cleared)Completed++;
            if(Match!=null)Round.DuelScore(cleared);
            foreach(var bot in Bots)if(bot.Unit==target) {
                bot.React(runner.Fx.Pool);
                Round.Shot(bot,cleared);
                break;
            }
            if(!runner.Source && Round.Free && damage>=1)
                Debug.Log($"DUEL {Unit.Id} hit={damage:0.##} range={LastRange:0.00} HP={target.HP:0.#} armor={target.Armor:0.#}");
            if(cleared || Unit.Id!=Hero.Bolt)GameAudioManager.Current.Play(cleared?Cue.Pop:Cue.Contact,.48f);
        }
    }
}
