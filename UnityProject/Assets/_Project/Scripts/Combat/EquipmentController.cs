using UnityEngine;
using UnityEngine.InputSystem;
using static StarRush.VFXPool;

namespace StarRush
{
    public readonly struct EquipmentDefinition
    {
        public readonly string Title,Model;
        public readonly int Capacity,Power;
        public readonly float Interval,Recharge,Reach;
        public readonly Vector3 Muzzle;
        public readonly Color Tint;
        public readonly Cue Sound;
        public EquipmentDefinition(string name,string model,int capacity,int power,float interval,float refill,float reach,Vector3 muzzle,Color tint,Cue sound)
        {
            Title=name;Model=model;Capacity=capacity;Power=power;Interval=interval;Recharge=refill;Reach=reach;
            Muzzle=muzzle;Tint=tint;Sound=sound;
        }
        public static readonly EquipmentDefinition[] Kit={
            new("Pulse Blaster","Pulse",30,2,1f/6,1.6f,TrialRules.TraceLimit,new(0,.113f,.36f),Aqua,Cue.Pulse),
            new("Bubble Cannon","Bubble",8,3,.45f,1.52f,34,new(0,.123f,.34f),new Color(1,.13f,.67f),Cue.Bubble),
            new("Plasma Glove","Glove",12,3,.239f,1.05f,14,new(0,.025f,.202f),Yellow,Cue.Glove)
        };
    }

    [DefaultExecutionOrder(185)]
    public sealed partial class EquipmentController : MonoBehaviour
    {
        EquipmentDefinition primary;
        public EquipmentDefinition Spec=>Slot==0?primary:EquipmentDefinition.Kit[Slot];
        public int Slot {get;private set;}
        public int Energy=>Slot==0?runner.Unit.Ammo:ammo[Slot];
        public float Reload {get;private set;}
        public float Swap {get;private set;}
        public float Focus {get;private set;}
        public float Hit {get;private set;}
        public float Flash {get;private set;}
        public float Empty {get;private set;}
        public Transform Socket=>animationRig.Grip;
        public float ReachError=>animationRig.ReachError;
        public bool Locked {get;private set;}
        public Vector3 Origin {get;private set;}
        public Vector3 Impact {get;private set;}
        public int Shots {get;private set;}
        public int Hits {get;private set;}
        public int Completed {get;private set;}
        public TrainingRound Round {get;private set;}
        internal TrainingBot[] StressBots;
        public TrainingBot[] Bots {get;private set;}
        public bool Trigger,Zoom;
        public int Select=-1;
        public bool Refill;
        readonly int[] ammo=new int[EquipmentDefinition.Kit.Length];
        readonly Transform[] models=new Transform[EquipmentDefinition.Kit.Length];
        readonly RaycastHit[] contacts=new RaycastHit[24];
        ParkRunner runner;
        EquipmentAnimation animationRig;
        Camera eye;
        float cooldown,shock;
        Vector3 source;
        TrainingBot beacon;
        public LocalMatch Match {get;private set;}
        Fighter rival;
        bool blocked;
        public bool SignalVisible=>beacon!=null && beacon.Ready;
        public float Fold=>1-Mathf.Abs(Swap/.21f-1);
        public bool BlockedEmitter=>blocked;
        public void EmitWave()
        {
            if(beacon==null || !beacon.Ready || runner.IsDown)return;
            var center=transform.position+Vector3.up;
            source=beacon.Center;
            var direction=center-source;
            if(direction.sqrMagnitude>25*25 || Physics.Raycast(source,direction,direction.magnitude-.45f,1,QueryTriggerInteraction.Ignore))return;
            shock=.34f;
            runner.React(14,source);
            runner.Fx.Pool.Wave(center,.86f,Coral,.36f);
            GameAudioManager.Current.Play(Cue.Wave,.37f);
        }
        float nextHealSound;
        int pending;
        void Start()
        {
            runner=GetComponent<ParkRunner>();
            eye=Camera.main;
            var art=runner.Source?runner.Source.GetComponent<CombatArt>():gameObject.AddComponent<CombatArt>();
            animationRig=new EquipmentAnimation(runner);
            EquipPrimary(art);
            for(int i=1;i<models.Length;i++)models[i]=art.Model(EquipmentDefinition.Kit[i].Model,animationRig.Grip);
            Bots=new TrainingBot[runner.Source?0:5];
            for(int i=0;i<Bots.Length;i++)Bots[i]=new TrainingBot(art,eye.transform);
            Round=new TrainingRound(runner,this);
            BindLeague();
            Restart();
        }
        void EquipPrimary(CombatArt art)
        {
            primary=Loadout(Unit.Id);
            models[0]=art.Model(primary.Model,animationRig.Grip);
            if(Unit.Id==Hero.NYX)sidearm=art.Model("Sidearm",animationRig.Grip);
            if(Unit.Id==Hero.Bolt)models[0].localScale=Vector3.one*.001f;
        }
        public void ReplacePrimary()
        {
            models[0].gameObject.SetActive(false);Destroy(models[0].gameObject);
            if(sidearm){sidearm.gameObject.SetActive(false);Destroy(sidearm.gameObject);sidearm=null;}
            runner.body.Veil(false);
            Slot=pending=0;
            Trigger=Zoom=Refill=Locked=blocked=false;
            Focus=Hit=Flash=Empty=cooldown=Reload=Swap=ReportLeft=0;
            EquipPrimary(GetComponent<CombatArt>());
        }
        public void Restart()
        {
            for(int i=0;i<models.Length;i++) {
                models[i].gameObject.SetActive(i==0);ammo[i]=EquipmentDefinition.Kit[i].Capacity;
            }
            Slot=pending=Shots=Hits=Completed=0;
            Reload=Focus=Hit=Flash=Empty=cooldown=0;
            Swap=.21f;
            Round.Begin(runner.Source?Drill.Free:TrainingRound.Choice);
            Trigger=Refill=Zoom=Locked=blocked=false;Select=-1;
            shock=nextHealSound=0;beacon=null;
            foreach(var bot in Bots)bot.Hide();
            ResetLeague();
            if(runner.Source || Round.Mode==Drill.Stars)return;
            if(Round.Mode==Drill.Match) {
                if(Match==null)Match=new LocalMatch(runner,runner.GetComponent<CombatArt>(),eye.transform);
                else Match.Reset();
                return;
            }
            bool moving=Round.Mode==Drill.Slide;
            Bots[0].Spawn(new Vector3(-13.3f,1.35f,Round.Free?-4.5f:-2.86f),moving?RobotKind.Slider:RobotKind.Anchor);
            Bots[1].Spawn(new Vector3(-10.6f,1.67f,.54f),RobotKind.Slider,1.3f);
            Bots[2].Spawn(new Vector3(-11.6f,1.52f,-6.48f),moving?RobotKind.Slider:RobotKind.Flicker,2);
            if(Round.Free && Unit.Id==Hero.NYX)PracticeDistance(8);
            if(Unit.Id==Hero.Lyra) {
                var ally=new Fighter(Hero.Bolt,0,null,180,0);
                ally.Field=Unit.Field;Unit.Field[3]=ally;
                Bots[2].Spawn(new Vector3(-16.83f,1.34f,-1.38f),RobotKind.Anchor,0,ally);
                ally.HP=32;
            }
            if(!Round.Free) {
                beacon=Bots[3];
                beacon.Spawn(new Vector3(-9.5f,2.49f,-3.8f),RobotKind.Beacon,3);
                Bots[4].Spawn(new Vector3(-7.8f,2.41f,1.47f),RobotKind.Flicker,1.5f);
                runner.focus.GetComponent<ShoulderView>().pitch=1;
            }
        }
        void InputTick()
        {
            if(PolishProbe.Running || SmokeCapture.Running)return;
            var k=Keyboard.current;
            var mouse=Mouse.current;
            Trigger=mouse!=null && (mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame);
            Zoom=mouse!=null && mouse.rightButton.isPressed;
            if(k==null)return;
            if(k.rKey.wasPressedThisFrame)Refill=true;
            if(k.digit1Key.wasPressedThisFrame)Select=0;
            if(k.digit2Key.wasPressedThisFrame)Select=1;
            if(k.digit3Key.wasPressedThisFrame)Select=2;
        }
        void LateUpdate()
        {
            float dt=Time.deltaTime;
            if(dt<=0 || LeagueUI.Blocked || Round==null)return;
            if(!runner.Source)Round.Tick(dt);
            shock=Mathf.Max(0,shock-dt);
            if(Round.Ended){Trigger=Zoom=false;Focus=0;return;}
            if(Match!=null && Round.Running)Match.Tick(Round.TimePlayed,dt);
            foreach(var bot in Bots)bot.Step(dt,runner.Fx.Pool);
            InputTick();
            Synchronize();
            if(!Round.Running) {Trigger=Zoom=Refill=false;Select=-1;}
            var mix=GameAudioManager.Current;
            Focus=Mathf.MoveTowards(Focus,Zoom?1:0,dt*7);
            Hit=Mathf.Max(0,Hit-dt); Flash=Mathf.Max(0,Flash-dt);
            Empty=Mathf.Max(0,Empty-dt);cooldown=Mathf.Max(0,cooldown-dt);
            if(runner.IsDown) {Trigger=Zoom=Refill=false;Select=-1;Focus=Reload=0;}
            if(Match==null && Unit.Id==Hero.Nova && Select>=0 && Select<models.Length && Select!=Slot && Swap<=0) {
                pending=Select;Reload=runner.Unit.Reload=0;Swap=.42f;mix.Play(Cue.Switch,.51f);
            }
            Select=-1;
            Swap=Mathf.Max(0,Swap-dt);
            if(Swap<.21f && Slot!=pending) {
                models[Slot].gameObject.SetActive(false);Slot=pending;
                models[Slot].gameObject.SetActive(true);
            }
            if(Slot!=0 && Refill && Reload<=0 && Swap<=0 && Energy<Spec.Capacity) {
                Reload=Spec.Recharge;mix.Play(Cue.Refill,.54f);
            }
            bool reloadInput=Refill;
            Refill=false;
            if(Slot!=0 && Reload>0 && (Reload=Mathf.Max(0,Reload-dt))==0) {
                ammo[Slot]=Spec.Capacity;mix.Play(Cue.Ready,.36f);
            }
            var ray=eye.ViewportPointToRay(new Vector3(.5f,.5f));
            var aimPoint=Trace(ray,Spec.Reach+4,out _);
            float recharge=Mathf.Sin(Mathf.PI*Reload/Spec.Recharge);
            float fold=Fold;
            animationRig.Update(aimPoint,Focus,recharge,fold,dt);
            var start=models[Slot].TransformPoint(sidearm && !Unit.Scoped?new Vector3(0,.095f,.25f):Spec.Muzzle);
            var path=aimPoint-start;
            var end=Trace(new Ray(start,path.normalized),Mathf.Min(path.magnitude+.02f,Spec.Reach),out var victim);
            // A camera over cover must never allow an emitter to reach through it.
            var hitActor=rival;
            var chest=transform.position+Vector3.up*1.02f;
            var wall=Trace(new Ray(chest,start-chest),Vector3.Distance(chest,start),out var close);
            blocked=(wall-start).sqrMagnitude>.0001f;
            if(blocked) {hitActor=rival; end=wall; victim=close; }
            if(Vector3.Dot(path,ray.direction)<0) {victim=null;hitActor=null;blocked=true;end=aimPoint;}
            Locked=victim!=null || hitActor!=null;
            runner.Unit.Target=hitActor??victim?.Unit;
            runner.Unit.Aim=end;
            if(Slot==0) {
                FireLeague(start,end,dt,reloadInput);
                if(sidearm)runner.body.Veil(Unit.Cloak>0);
                if((Unit.Id==Hero.Lyra || Match!=null) && Round.Running) {
                    float healed=Unit.EffectiveHeal;
                    Fighter.Support(Unit.Field,dt);
                    if(Unit.EffectiveHeal>healed && Round.TimePlayed>=nextHealSound) {
                        GameAudioManager.Current.Play(Cue.HealPing,.21f);
                        nextHealSound=Round.TimePlayed+.62f;
                    }
                }
                if(Match!=null && Round.Running && Match.Ledger.CloseStep())Round.FinishTeam();
                return;
            }
            if(!Trigger || Swap>0 || Reload>0 || cooldown>0 || runner.IsDown)return;
            if(Energy==0) {
                if(Empty<=0) {Empty=.55f;mix.Play(Cue.Dry,.54f);}
                return;
            }
            Origin=start;Impact=end;
            Flash=.135f;cooldown=Spec.Interval;ammo[Slot]--;Shots++;
            animationRig.Recoil(.86f);
            mix.Play(Spec.Sound,.54f,1+.025f*(Shots%3));
            runner.Fx.Pool.Burst(Origin,runner.Source?2:4,Spec.Tint,.36f);
            runner.Fx.Pool.Burst(Impact,Locked?12:5,Locked?Yellow:Spec.Tint,.74f);
            if(!Locked) {Round.Shot(null,false);return;}
            Hit=.19f;Hits++;
            bool cleared=victim.Hit(Spec.Power,runner.Fx.Pool);
            if(cleared)Completed++;
            Round.Shot(victim,cleared);
            mix.Play(cleared?Cue.Pop:Cue.Contact,.48f);
        }
        Vector3 Trace(Ray ray,float range,out TrainingBot victim)
        {
            victim=null;
            int n=Physics.RaycastNonAlloc(ray,contacts,range,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++) {
                var c=contacts[i];
                if(c.distance<range && !c.transform.IsChildOf(transform))range=c.distance;
            }
            foreach(var b in Bots) {
                if(!b.Ready)continue;
                var delta=b.Center-ray.origin;
                float a=Vector3.Dot(delta,ray.direction);
                float disc=.5f*.5f-delta.sqrMagnitude+a*a;
                if(disc<0 || a<=0)continue;
                float length=Mathf.Max(.001f,a-Mathf.Sqrt(disc));
                if(length>=range)continue;
                victim=b;range=length;
            }
            if(Match!=null)rival=Match.Trace(ray,ref range,Unit.Id==Hero.Lyra && Zoom);
            return ray.GetPoint(range);
        }
        public void Draw(VFXPool pool)
        {
            if(Bots==null)return;
            DrawClass(pool);
            Match?.Draw(pool);
            foreach(var bot in Bots)bot.Draw(pool);
            if(StressBots!=null)foreach(var bot in StressBots)bot.Draw(pool);
            if(beacon!=null && beacon.Ready && Round.NextWave<1.45f) {
                pool.Hoop(beacon.Center,eye.transform.right,eye.transform.up,.64f+Round.NextWave*.33f,.05f,Coral,Time.time*4,.85f);
                pool.Floor(transform.position+Vector3.up*.06f,.66f+Round.NextWave*.73f,.05f,Coral);
            }
            if(shock>0) {
                var end=transform.position+Vector3.up;
                pool.Stroke(source,end,.055f,Fade(Coral,shock*2.8f));
                pool.Stroke(source,end,.019f,Fade(Ice,shock*2));
            }
            if(Flash>0 && Unit.Id!=Hero.Bolt) {
                float f=Flash/.135f;
                var c=Spec.Tint;
                if(Slot!=0) {
                    var dir=(Impact-Origin).normalized;
                    var side=Vector3.Cross(dir,Vector3.up).normalized;
                    for(int i=0;i<3;i++) {
                        var point=Vector3.Lerp(Origin,Impact,Mathf.Clamp01((1-f)*1.3f+i*.19f));
                        if(Slot==1)pool.Hoop(point,eye.transform.right,eye.transform.up,.18f+i*.06f,.045f,Fade(c,f));
                        else pool.Stroke(point+side*Mathf.Sin(i*2+Time.time*75)*.14f,Impact,.026f,Fade(c,f));
                    }
                }
                pool.Stroke(Origin,Impact,.075f,Fade(c,f*.33f));
                pool.Stroke(Origin,Impact,.035f,Fade(c,f));
                pool.Stroke(Origin,Impact,.012f,Fade(Color.white,f));
                pool.Star(Origin,.19f*f,Ice,Time.time*7);
                pool.Star(Impact,.28f*f,Hit>0?Yellow:c,-Time.time*6);
            }
            if(Reload>0) {
                var t=animationRig.Grip;
                pool.Hoop(t.position+t.up*.12f,t.up,t.right,.17f,.018f,Spec.Tint,Time.time*6,.77f);
            }
        }
    }
}
