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
        public float Health { get; private set; } = 1;
        public float Shield { get; private set; } = .7f;
        public float Energy { get; private set; } = 1;
        public float DodgeRemaining { get; private set; }
        public float QRemaining { get; private set; }
        public float ERemaining { get; private set; }
        public float Vertical => vertical;
        public bool Grounded => grounded;
        public Vector3 Velocity { get; private set; }
        CharacterController motor;
        Vector3 spawn, velocity, dash, intent;
        float vertical, buffer, grace, compress, dodgeTime, knocked;
        bool grounded, wantDodge, winded;
        void Awake() { motor = GetComponent<CharacterController>(); spawn = transform.position; }
        void Update()
        {
            if (LeagueUI.Blocked || PolishProbe.Running) return;
            if (SmokeCapture.Running && grounded && compress<=0 && buffer<=0) return;
            var k = SmokeCapture.Running ? null : Keyboard.current;
            Vector2 axis = k == null ? Vector2.zero : new Vector2(
                (k.dKey.isPressed?1:0) - (k.aKey.isPressed?1:0),
                (k.wKey.isPressed?1:0) - (k.sKey.isPressed?1:0));
            if (k != null) {
                if (k.qKey.wasPressedThisFrame) UseSkill(0);
                if (k.eKey.wasPressedThisFrame) UseSkill(1);
            }
            Step(axis, k != null && k.leftShiftKey.isPressed, k != null && k.spaceKey.wasPressedThisFrame,
                k != null && k.leftCtrlKey.wasPressedThisFrame, Time.deltaTime, k != null && k.leftAltKey.isPressed);
        }
        public void UseSkill(int index)
        {
            if (knocked > 0) return;
            if (index == 0 && QRemaining <= 0) { QRemaining=14; Energy=1; }
            if (index == 1 && ERemaining <= 0) { ERemaining=10; Shield=1; }
            if (index == 2 && DodgeRemaining <= 0) wantDodge=true;
        }
        public void React(float damage)
        {
            if (knocked > 0 || ERemaining > 6) return;
            float lost=Mathf.Max(0, damage-Shield);
            Shield=Mathf.Max(0, Shield-damage);
            Health=Mathf.Max(0, Health-lost);
            if (Health>0) body.Hit();
            else { knocked=1.05f; body.Action("Knockout",1.05f); }
        }
        public void Warp(Vector3 point)
        {
            motor.enabled=false; transform.position=point; motor.enabled=true;
            velocity=Velocity=Vector3.zero; grounded=wantDodge=false;
            dodgeTime=grace=compress=buffer=vertical=knocked=0;
        }
        void Revive()
        {
            Warp(spawn); Health=Energy=1; Shield=.7f;
            body.Action("Respawn",.64f);
        }
        // Subdivide long frames. Animation and foot placement use measured displacement,
        // including slide along a wall, instead of the requested speed.
        public void Step(Vector2 axis, bool fast, bool jump, bool dodge, float dt, bool slow=false)
        {
            dt=Mathf.Min(dt,.2f);
            if (dt<=0) return;
            if (knocked>0) {
                knocked-=dt;
                if (knocked<=0) Revive();
                return;
            }
            if (jump) buffer=bufferTime;
            if (dodge) UseSkill(2);
            var previous=transform.position;
            intent=Quaternion.Euler(0,focus.eulerAngles.y,0)*Vector3.ClampMagnitude(new Vector3(axis.x,0,axis.y),1);
            if(Energy<=.01f) winded=true;
            if(Energy>.24f) winded=false;
            bool running=fast && !slow && axis.y>0 && !winded;
            float target=slow ? walk : running ? sprint : speed;
            if (QRemaining>11) target=Mathf.Min(sprint,target*1.24f);
            var count=Mathf.Max(1,Mathf.CeilToInt(dt*90-.0001f));
            for (int i=0;i<count;i++) Integrate(intent*target,dt/count);
            Velocity=Vector3.ProjectOnPlane((transform.position-previous)/dt,Vector3.up);
            DodgeRemaining=Mathf.Max(0,DodgeRemaining-dt);
            QRemaining=Mathf.Max(0,QRemaining-dt);
            ERemaining=Mathf.Max(0,ERemaining-dt);
            if (ERemaining<=6) Shield=Mathf.Min(Shield,.7f);
            Energy=Mathf.Clamp01(Energy+dt*(running && Velocity.sqrMagnitude>1 ? -.082f : .14f));
            body.Drive(Velocity,vertical,grounded,running,compress>0,dodgeTime>0,focus.eulerAngles.y,rotationTime,dt);
            if (transform.position.y < -6 || Mathf.Abs(transform.position.x)>48 || Mathf.Abs(transform.position.z)>32) Revive();
        }
        void Integrate(Vector3 goal, float dt)
        {
            if (grounded) grace=graceTime;
            if (wantDodge && grounded && compress<=0 && DodgeRemaining<=0) {
                dash=intent.sqrMagnitude>.01f ? intent.normalized : body.transform.forward;
                dodgeTime=.4f; DodgeRemaining=4;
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
            if (grounded && !launch && Physics.Raycast(transform.position+Vector3.up*.26f,Vector3.down,out var pad,.5f,1)
                && pad.collider.name.StartsWith("JumpPad",System.StringComparison.Ordinal)) {
                vertical=16; launch=true;
            }
            if (launch) {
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
            float dy=grounded ? -Mathf.Max(.03f,horizontal.magnitude*dt*.7f) : (vertical-.5f*gravity*dt)*dt;
            var flags=motor.Move(horizontal*dt+Vector3.up*dy);
            if ((flags & CollisionFlags.Above)!=0) vertical=Mathf.Min(0,vertical);
            bool landed=(flags & CollisionFlags.Below)!=0 && dy<=0;
            if (landed && !grounded && vertical < -2.2f && dodgeTime<=0) {
                bool moving=velocity.sqrMagnitude>2;
                body.Action(moving?"RunLand":"Land",moving?.125f:.20f);
            }
            grounded=landed;
            vertical=grounded ? 0 : Mathf.Max(-35,vertical-gravity*dt);
        }
    }
}
