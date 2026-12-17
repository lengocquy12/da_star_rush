using UnityEngine;
using UnityEngine.InputSystem;

namespace StarRush
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ParkRunner : MonoBehaviour
    {
        public Transform focus;
        public NovaMotion body;
        public float walk = 2.5f, speed = 5.5f, sprint = 7.5f, gravity = 24f;
        public float acceleration = 30, deceleration = 35, rotationTime = .08f;
        public float jumpHeight = 1.4f, graceTime = .1f, bufferTime = .1f;
        public Fighter Unit {get;private set;}
        public float Health=>Unit.HP/Unit.MaxHP;
        public float Shield=>Unit.Shield/60;
        public float Energy {get=>Unit.Stamina*.01f;private set=>Unit.Stamina=value*100;}
        public readonly AbilityController Abilities = new();
        public float DodgeRemaining => Abilities[2].Remaining;
        public float QRemaining => Abilities[0].Remaining;
        public float ERemaining => Abilities[1].Remaining;
        public event System.Action<bool> OnJump;
        public event System.Action<float> OnLand;
        public event System.Action<Vector3,float> OnFootstep;
        public bool Waiting=>Gear && Gear.Round!=null && !Gear.Round.Running;
        public float RespawnTime=>knocked;
        public bool IsDown => knocked>0;
        Hero? pendingClass;
        public string RespawnHint {get;private set;}
        public bool QueueClass(Hero next)
        {
            if(!IsDown || !Gear || Gear.Match==null || Waiting || LeagueUI.Blocked)return false;
            if(!Unit.CanReplace(next)) {
                RespawnHint="Đội đã đủ 2 "+next;
                return false;
            }
            pendingClass=next;
            RespawnHint="Hồi sinh với "+next;
            return true;
        }
        internal ParkRunner Source {get;set;}
        public int MovesBetweenStations {get;private set;}
        public EquipmentController Gear {get;private set;}
        public PlayerVFX Fx { get; private set; }
        public TrainingCourse Course { get; private set; }
        public float Vertical => vertical;
        public bool Grounded => grounded;
        public Vector3 Velocity { get; private set; }
        CharacterController motor;
        Vector3 spawn, velocity, dash, intent;
        float vertical, buffer, grace, compress, dodgeTime, knocked;
        bool grounded, wantDodge, winded;
        Collider lastSurface;
        bool isPad;
        void Start()
        {
            Fx=gameObject.AddComponent<PlayerVFX>();
            if(!Source)gameObject.AddComponent<PlayerAudio>();
            Gear=gameObject.AddComponent<EquipmentController>();
            if(!Source)Course=gameObject.AddComponent<TrainingCourse>();
            body.FootContact += StepSound;
        }
        void StepSound(Vector3 foot)
        {
            if(grounded && !IsDown && Velocity.sqrMagnitude>.16f && dodgeTime<=0 && Time.deltaTime>0)
                OnFootstep?.Invoke(foot,Velocity.magnitude);
        }
        void Awake() {
            var def=LeagueRoster.Profile;
            Unit=new Fighter(def.Id,0,Abilities);
            if(body)body.Combat=Unit;
            Unit.Hurt+=OnDamage;
            speed=def.Run;sprint=def.Sprint;
            motor = GetComponent<CharacterController>(); spawn = transform.position; }
        void Update()
        {
            if (LeagueUI.Blocked || PolishProbe.Running) return;
            if (SmokeCapture.Running && grounded && compress<=0 && buffer<=0) return;
            var k = SmokeCapture.Running ? null : Keyboard.current;
            Vector2 axis = k == null ? Vector2.zero : new Vector2(
                (k.dKey.isPressed?1:0) - (k.aKey.isPressed?1:0),
                (k.wKey.isPressed?1:0) - (k.sKey.isPressed?1:0));
            if (k != null) {
                if(IsDown && Gear && Gear.Match!=null) {
                    if(k.digit1Key.wasPressedThisFrame)QueueClass(Hero.Nova);
                    if(k.digit2Key.wasPressedThisFrame)QueueClass(Hero.Pixie);
                    if(k.digit3Key.wasPressedThisFrame)QueueClass(Hero.Bolt);
                    if(k.digit4Key.wasPressedThisFrame)QueueClass(Hero.NYX);
                    if(k.digit5Key.wasPressedThisFrame)QueueClass(Hero.Lyra);
                }
                if (k.qKey.wasPressedThisFrame) UseSkill(0);
                if (k.eKey.wasPressedThisFrame) UseSkill(1);
                if (k.fKey.wasPressedThisFrame) UseSkill(3);
            }
            Step(axis, k != null && k.leftShiftKey.isPressed, k != null && k.spaceKey.wasPressedThisFrame,
                k != null && k.leftCtrlKey.wasPressedThisFrame, Time.deltaTime, k != null && k.leftAltKey.isPressed);
        }
        public void UseSkill(int index)
        {
            if(Waiting || LeagueUI.Blocked || IsDown || (uint)index>3) return;
            if(index==2) { wantDodge=true; return; }
            if(Unit.Cast(index,grounded) && Unit.Id==Hero.Pixie && index==0) {
                vertical=8.4f;grounded=false;grace=0;Unit.DashDir=intent.sqrMagnitude>.1f?intent.normalized:Unit.Forward;
                body.Action("Takeoff",.13f);OnJump?.Invoke(false);
            }
        }
        public void React(float damage) => React(damage, transform.position+Vector3.up+body.transform.forward);
        public void React(float damage,Vector3 source)=>Unit.Receive(damage,source);
        void OnDamage(Fighter attacker)
        {
            if (Unit.Alive) {if(!Abilities[1].Active)body.Hit();}
            else {
                knocked=Gear && Gear.Match!=null?MatchRules.Respawn:1.05f;
                RespawnHint="Hồi sinh với "+Unit.Id;
                body.Action("Knockout",knocked);
            }
        }
        public void Warp(Vector3 point)
        {
            Unit.Reset();winded=false;
            Reposition(point);
        }
        public void Reposition(Vector3 point)
        {
            pendingClass=null;
            MovesBetweenStations++;
            motor.enabled=false; transform.position=point; motor.enabled=true;
            velocity=Velocity=Vector3.zero; grounded=wantDodge=false;
            dodgeTime=grace=compress=buffer=vertical=knocked=0;
        }
        public void Revive()
        {
            if(pendingClass.HasValue && Unit.RespawnAs(pendingClass.Value)) {
                LeagueRoster.Pick((int)Unit.Id);
                LeagueRoster.Dress(body,LeagueRoster.Current);
                speed=Unit.Def.Run;sprint=Unit.Def.Sprint;
                Gear.ReplacePrimary();
            } else Unit.Reset(false);
            winded=false;
            Unit.Point=Gear && Gear.Match!=null?ArenaLayout.Select(Gear.Match.Team,0):spawn+Vector3.up;
            if(Gear && Gear.Match!=null)Gear.Match.Ledger.Spawn(0);
            Reposition(Unit.Point-Vector3.up);
            body.Action("Respawn",.64f);
        }
        // Subdivide long frames. Animation and foot placement use measured displacement,
        // including slide along a wall, instead of the requested speed.
        public void Step(Vector2 axis, bool fast, bool jump, bool dodge, float dt, bool slow=false)
        {
            dt=Mathf.Min(dt,.2f);
            if (dt<=0 || LeagueUI.Blocked)return;
            if(Gear && Gear.Match!=null) {
                if(Gear.Round.Ended)return;
                Gear.Match.Ledger.Now=Mathf.Min(MatchRules.Duration,Gear.Round.TimePlayed+dt);
            }
            if (knocked>0) {
                knocked=Fighter.Down(knocked,dt);
                if (knocked<=0) Revive();
                return;
            }
            if(Waiting) {axis=Vector2.zero;fast=jump=dodge=false;}
            if (jump) buffer=bufferTime;
            if (dodge && Unit.Launch<=0) UseSkill(2);
            var previous=transform.position;
            intent=Quaternion.Euler(0,focus.eulerAngles.y,0)*Vector3.ClampMagnitude(new Vector3(axis.x,0,axis.y),1);
            if(Energy<=.01f) winded=true;
            if(Energy>.24f) winded=false;
            bool running=fast && !slow && axis.y>0 && !winded;
            float target=slow ? walk : running ? sprint : speed;
            bool rush=Unit.Id==Hero.Nova && Abilities[0].Active;
            if(Unit.Scoped){target=speed;running=false;}
            target*=Unit.SpeedFactor;
            var count=Mathf.Max(1,Mathf.CeilToInt(dt*90-.0001f));
            for (int i=0;i<count;i++) Integrate(intent*target,dt/count);
            Velocity=Vector3.ProjectOnPlane((transform.position-previous)/dt,Vector3.up);
            Unit.Grounded=grounded;
            Unit.Point=transform.position+Vector3.up;Unit.Forward=Quaternion.Euler(0,focus.eulerAngles.y,0)*Vector3.forward;
            if(!Waiting) {
                if(Unit.Id==Hero.Pixie)Unit.Skate(Velocity.magnitude,grounded,dt);
                Unit.Tick(dt);
            }
            if(!Unit.Block)Energy=Mathf.Clamp01(Energy+dt*(running && Velocity.sqrMagnitude>1 ? -.082f : .14f));
            body.Drive(Velocity,vertical,grounded,running,compress>0,dodgeTime>0,focus.eulerAngles.y,rotationTime,dt,rush ? AbilityDefinition.RushFactor : 1);
            if (transform.position.y < -6 || Mathf.Abs(transform.position.x)>48 || Mathf.Abs(transform.position.z)>32) {
                if(Gear && Gear.Match!=null)Gear.Match.Ledger.Fall(0);else Revive();
            }
        }
        void Integrate(Vector3 goal, float dt)
        {
            if (grounded) grace=graceTime;
            if (wantDodge && Abilities.Request(Ability.Dodge,grounded && compress<=0)) {
                Unit.Protection=0;
                dash=intent.sqrMagnitude>.01f ? intent.normalized : body.transform.forward;
                dodgeTime=Abilities[2].Spec.Duration;
                body.Action("Dodge",.37f);
            }
            wantDodge=false;
            if (buffer>0 && grace>0 && compress<=0 && dodgeTime<=0) {
                buffer=0; compress=.062f;
                body.Action("Anticipation",.065f);
            }
            buffer=Mathf.Max(0,buffer-dt); grace=Mathf.Max(0,grace-dt);
            bool launch=false;
            if (compress>0 && (compress-=dt)<=0) {
                vertical=Mathf.Sqrt(2*gravity*jumpHeight); launch=true;
            }
            bool boosted=false;
            if (grounded && !launch && Physics.Raycast(transform.position+Vector3.up*.26f,Vector3.down,out var pad,.5f,1)) {
                if(lastSurface!=pad.collider) {
                    lastSurface=pad.collider;
                    isPad=lastSurface.name.StartsWith("JumpPad",System.StringComparison.Ordinal);
                }
                if(isPad) { vertical=16; boosted=launch=true; }
            }
            if (launch) {
                OnJump?.Invoke(boosted);
                grace=compress=0; grounded=false; body.Action("Takeoff",.115f);
            }
            float rate=Vector3.Dot(goal-velocity,velocity)<0 ? deceleration : acceleration;
            var next=Vector3.MoveTowards(velocity,goal,rate*(grounded?1:.58f)*dt);
            var horizontal=(velocity+next)*.5f;
            velocity=next;
            if (dodgeTime>0) {
                horizontal=Vector3.Lerp(horizontal,dash*12,Mathf.SmoothStep(0,1,dodgeTime/.15f));
                dodgeTime-=dt;
            }
            if(Unit.Impulse>0) {
                float wall=Physics.SphereCast(transform.position+Vector3.up,.31f,Unit.Force,out var stop,1,1,QueryTriggerInteraction.Ignore)
                    ?Mathf.Max(0,stop.distance-.025f):float.PositiveInfinity;
                horizontal=Unit.RushStep(dt,wall)/dt;
                velocity=Vector3.zero;
            }
            if(Unit.Launch>0){horizontal=Vector3.zero;vertical=24*(Unit.Launch-.25f);grounded=false;}
            if(Unit.Id==Hero.Pixie && dodgeTime<=0) {
                if(Unit.AirDash>0) horizontal=Unit.DashDir*10;
                else if(Unit.OnRail(transform.position+Vector3.up)) {
                    Unit.Board(Unit);
                    horizontal=(Unit.RayEnd-Unit.RayStart).normalized*10;
                }
            }
            float dy=grounded ? -Mathf.Max(.03f,horizontal.magnitude*dt*.7f) : (vertical-.5f*gravity*dt)*dt;
            var flags=motor.Move(horizontal*dt+Vector3.up*dy);
            if ((flags & CollisionFlags.Above)!=0) vertical=Mathf.Min(0,vertical);
            bool landed=(flags & CollisionFlags.Below)!=0 && dy<=0;
            if (landed && !grounded && vertical < -2.2f) {
                OnLand?.Invoke(-vertical);
                body.TouchDown(-vertical);
                bool moving=velocity.sqrMagnitude>2;
                if(dodgeTime<=0) body.Action(moving?"RunLand":"Land",moving?.125f:.20f);
            }
            grounded=landed;
            vertical=grounded ? 0 : Mathf.Max(-35,vertical-gravity*dt);
        }
    }
}
