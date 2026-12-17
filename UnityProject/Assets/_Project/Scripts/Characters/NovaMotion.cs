using UnityEngine;

namespace StarRush
{
    // In-place rig. Only the controller moves the capsule. Both scenes share this driver.
    public sealed class NovaMotion : MonoBehaviour
    {
        public Animator rig;
        public AppearanceDefinition Look { get; internal set; }
        void Start() { if(Look.Class==null) LeagueRoster.Dress(this,LeagueRoster.Current); }
        public bool studio;
        public Transform spine;
        public Transform[] upper, lower, feet;
        public string State { get; private set; }="Idle";
        readonly Vector3[] plantedAt=new Vector3[2];
        public float Slip { get; private set; }
        public int Supports { get; private set; }
        public int Unsupported { get; private set; }
        public float FootError { get; private set; }
        public float Phase { get; private set; }
        float support, yawSpeed, lean, stateLeft, idleTime, lastSpeed, hitTime;
        int outfit=-1;
        readonly bool[] planted=new bool[2];
        readonly Vector3[] lockPoint=new Vector3[2], offsets=new Vector3[2];
        bool canPlant;
        public event System.Action<Vector3> FootContact;
        float rushLight, dive, impact;
        public void TouchDown(float speed) => impact=Mathf.Clamp(speed*.32f,1,6);
        bool veiled;
        public void Veil(bool value) {
            if(value==veiled)return;
            veiled=value;tint.SetFloat("_Veil",value?1:0);skin.SetPropertyBlock(tint);
        }
        public void Glow(float amount)
        {
            if(!skin || Mathf.Abs(rushLight-amount)<.001f) return;
            rushLight=amount;
            tint.SetFloat("_Rush",amount);
            skin.SetPropertyBlock(tint);
        }
        SkinnedMeshRenderer skin;
        MaterialPropertyBlock tint;
        static readonly int Dye=Shader.PropertyToID("_Dye");
        static readonly int X=Animator.StringToHash("MoveX"), Y=Animator.StringToHash("MoveY"),
            Speed=Animator.StringToHash("Speed"), Vertical=Animator.StringToHash("VerticalVelocity"),
            Grounded=Animator.StringToHash("IsGrounded"), Fast=Animator.StringToHash("IsSprinting"),
            Jump=Animator.StringToHash("IsJumping"), Fall=Animator.StringToHash("IsFalling"),
            Dodge=Animator.StringToHash("IsDodging"), Turn=Animator.StringToHash("TurnAngle"),
            Cadence=Animator.StringToHash("Cadence");
        void Awake()
        {
            tint=new MaterialPropertyBlock();
            rig.applyRootMotion=false;
            if(!Application.isBatchMode)rig.cullingMode=AnimatorCullingMode.CullUpdateTransforms;
            skin=rig.GetComponentInChildren<SkinnedMeshRenderer>();
        }
        void Update()
        {
            if(outfit!=LeagueUI.Outfit) {
                outfit=LeagueUI.Outfit;
                var c=outfit==1 ? new Color32(255,97,155,255) : outfit==2 ? new Color32(19,200,160,255) : new Color32(49,139,255,0);
                tint.SetColor(Dye,c);
                foreach(var r in rig.GetComponentsInChildren<SkinnedMeshRenderer>()) r.SetPropertyBlock(tint);
            }
            if(hitTime>0) {
                hitTime=Mathf.Max(0,hitTime-Time.deltaTime);
                rig.SetLayerWeight(1,Mathf.Min(1,hitTime/.12f));
            }
            if(studio) Drive(Vector3.zero,0,true,false,false,false,transform.eulerAngles.y,.08f,Time.deltaTime);
        }
        public void Hit()
        {
            hitTime=.31f;
            rig.SetLayerWeight(1,1);
            rig.CrossFadeInFixedTime("Upper.Hit",.045f,1,0);
        }
        public void Action(string name,float duration)
        {
            stateLeft=duration;
            Switch(name,name=="Anticipation" || name=="Takeoff" ? .038f : .073f);
        }
        void Switch(string name,float ease)
        {
            if(State==name) return;
            State=name;
            rig.CrossFadeInFixedTime("Base Layer."+name,ease,0,0);
        }
        public void Drive(Vector3 velocity,float vertical,bool grounded,bool fast,bool compress,bool dodge,float desired,float smooth,float dt,float stride=1)
        {
            float angle=Mathf.DeltaAngle(transform.eulerAngles.y,desired);
            float yaw=Mathf.SmoothDampAngle(transform.eulerAngles.y,desired,ref yawSpeed,smooth,980,dt);
            transform.rotation=Quaternion.Euler(0,yaw,0);
            float speed=velocity.magnitude;
            Vector3 v=Quaternion.Euler(0,-yaw,0)*velocity;
            lean=Mathf.Lerp(lean,Mathf.Clamp(-yawSpeed*.011f-v.x*.64f,-8,8),1-Mathf.Exp(-dt*12));
            support=lastSpeed<3.2f ? Mathf.Abs(v.x)>1.5f?.15f:.215f :
                Mathf.Abs(v.x)>1.6f ? .108f : .131f;
            dive=Mathf.Lerp(dive,dodge?Mathf.Clamp(v.z,-11,11):0,1-Mathf.Exp(-dt*19));
            if(dodge) lean=Mathf.Clamp(lean-v.x*dt*30,-17,17);
            // Match the authored stride in the tree. Cadence carries the speed multiplier.
            rig.SetFloat(X,v.x/stride,.043f,dt); rig.SetFloat(Y,v.z/stride,.043f,dt);
            rig.SetFloat(Speed,speed); rig.SetFloat(Turn,angle); rig.SetFloat(Vertical,vertical);
            rig.SetBool(Grounded,grounded); rig.SetBool(Fast,fast);
            rig.SetBool(Jump,compress || vertical>0); rig.SetBool(Fall,!grounded && vertical<0); rig.SetBool(Dodge,dodge);
            // Running diagonally blends the cardinal and diagonal clips at equal stride.
            float gait=speed/stride<3.15f ? 2.5f : fast && v.z/stride>6 ? 7.5f : 5.5f;
            rig.SetFloat(Cadence,Mathf.Clamp(speed/gait,.58f,1.38f),.048f,dt);
            canPlant=grounded && !dodge && !compress && !studio;
            stateLeft-=dt;
            bool moving=speed>.18f;
            idleTime=grounded && !moving && Mathf.Abs(angle)<8 ? idleTime+dt : 0;
            if(!grounded && State!="Takeoff" && State!="Dodge") stateLeft=0;
            if(moving && (State=="Stop" || State.StartsWith("Turn",System.StringComparison.Ordinal))) stateLeft=0;
            if(stateLeft<=0) {
                if(!grounded) Switch(vertical>0?"Air":"Fall",.105f);
                else if(moving && lastSpeed<=.18f && State!="Land" && State!="RunLand") Action("Start",.108f);
                else if(moving) Switch("Locomotion",.112f);
                else if(lastSpeed>.18f) Action("Stop",.195f);
                else if(Mathf.Abs(angle)>22) Action(Mathf.Abs(angle)>125?"Turn180":angle<0?"TurnL":"TurnR",.285f);
                else Switch(idleTime%11>7?"IdleAlt":"Idle",.18f);
            }
            lastSpeed=speed;
        }
        void LateUpdate()
        {
            if(studio && Look.Class!=null) {
                float sign=Look.Female?-1:1;
                var id=(int)Look.Class.Id;
                float beat=Mathf.Sin(Time.time*(1.6f+id*.24f));
                spine.rotation=Quaternion.AngleAxis(sign*(3+beat*2),transform.forward)*
                    Quaternion.AngleAxis(beat*2+(id==1?10:id==2?6:-3),transform.right)*spine.rotation;
            }
            if(studio || !skin || !rig.isInitialized || Time.deltaTime<=0) return;
            spine.rotation=Quaternion.AngleAxis(dive+impact,transform.right)*Quaternion.AngleAxis(lean,transform.forward)*spine.rotation;
            impact=Mathf.MoveTowards(impact,0,Time.deltaTime*32);
            var state=rig.GetCurrentAnimatorStateInfo(0);
            Phase=state.normalizedTime%1;
            FootError=Slip=0;Supports=Unsupported=0;
            for(int i=0;i<2;i++) {
                Transform ankle=feet[i];
                float distance=Mathf.Abs(Mathf.Repeat(Phase+.5f-.5f*i,1)-.5f);
                float half=support;
                bool stance=State=="Idle" || State=="IdleAlt" || (State=="Locomotion" && distance<half);
                Vector3 target=ankle.position;
                bool valid=Physics.Raycast(target+Vector3.up*.29f,Vector3.down,out RaycastHit ground,.67f,1,QueryTriggerInteraction.Ignore)
                    && ground.normal.y>.62f && canPlant;
                bool priorContact=planted[i];
                if(!valid && stance && canPlant && !rig.IsInTransition(0))Unsupported++;
                if(!valid || !stance || rig.IsInTransition(0)) planted[i]=false;
                else if(!planted[i]) {
                    planted[i]=true; lockPoint[i]=target;
                    if(State=="Locomotion" && lastSpeed>.4f) FootContact?.Invoke(ground.point);
                }
                Vector3 correction=Vector3.zero;
                if(valid) {
                    if(planted[i]) correction=Vector3.ClampMagnitude(Vector3.ProjectOnPlane(lockPoint[i]-target,Vector3.up),.075f);
                    correction.y=Mathf.Clamp(ground.point.y+.14f-target.y,stance?-.09f:0,.11f);
                }
                offsets[i]=Vector3.Lerp(offsets[i],correction,1-Mathf.Exp(-Time.deltaTime*32));
                if(offsets[i].sqrMagnitude>.000001f) {
                    var rot=ankle.rotation;
                    Solve(upper[i],lower[i],ankle,target+offsets[i]);
                    ankle.rotation=valid && stance ? Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(Vector3.up,ground.normal),.65f)*rot : rot;
                }
                if(planted[i]) {
                    Supports++;
                    if(!priorContact)plantedAt[i]=ankle.position;
                    else Slip=Mathf.Max(Slip,Vector3.ProjectOnPlane(ankle.position-plantedAt[i],Vector3.up).magnitude);
                }
                if(valid && stance && !rig.IsInTransition(0)) FootError=Mathf.Max(FootError,Mathf.Abs(ankle.position.y-ground.point.y-.14f));
            }
        }
        // Analytic two-bone solution. Keep the baked knee plane as the pole.
        void Solve(Transform thigh,Transform knee,Transform foot,Vector3 goal)
        {
            Vector3 a=knee.position-thigh.position, b=foot.position-knee.position, d=goal-thigh.position;
            float r=Mathf.Clamp(d.magnitude,Mathf.Abs(a.magnitude-b.magnitude)+.001f,a.magnitude+b.magnitude-.0001f);
            d.Normalize();
            float x=(a.sqrMagnitude-b.sqrMagnitude+r*r)/(2*r);
            var pole=Vector3.ProjectOnPlane(a,(a+b).normalized);
            if(pole.sqrMagnitude<.0001f) pole=transform.forward;
            var bend=Vector3.ProjectOnPlane(pole,d).normalized*Mathf.Sqrt(Mathf.Max(0,a.sqrMagnitude-x*x));
            thigh.rotation=Quaternion.FromToRotation(a,d*x+bend)*thigh.rotation;
            knee.rotation=Quaternion.FromToRotation(foot.position-knee.position,goal-knee.position)*knee.rotation;
        }
    }
}
