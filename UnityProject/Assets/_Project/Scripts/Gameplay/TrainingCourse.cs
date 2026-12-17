using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using static StarRush.VFXPool;

namespace StarRush
{
    public sealed class TrainingCourse : MonoBehaviour
    {
        static readonly Vector3[] Gates={
            new(-14,1.14f,-2), new(-8,1.14f,-2), new(-6,1.14f,3), new(-5,1.14f,10),
            new(3,1.14f,10), new(11,1.14f,10)
        };
        static readonly Vector3[] Stars={
            new(-16,.95f,-2),new(-11,.95f,-2),new(-7,.95f,.5f),new(-5.5f,.95f,6.5f),
            new(-1,1.7f,10),new(7,.95f,10),new(-28,5.35f,-17),new(-16,.95f,-7)
        };
        public static readonly Vector3 Zone=new(-16,.09f,-7);
        const string Record="SkyPark.Lap1";
        public int Collected {get;private set;}
        public int Guards {get;private set;}
        public int Misses {get;private set;}
        public int Next {get;private set;}
        public int Total=>Stars.Length;
        public int Goal=>Gates.Length;
        public bool InZone {get;private set;}
        public bool Finished=>Next==Goal;
        public float Lap {get;private set;}
        public float Best {get;private set;}
        public float WaveIn {get;private set;}
        public float Distance {get;private set;}
        public float Bearing {get;private set;}
        public float LastGuard {get;private set;}=-10;
        public bool Protected {get;private set;}
        readonly bool[] taken=new bool[Stars.Length];
        ParkRunner runner;
        ShoulderView cameraRig;
        float started;
        void Awake()
        {
            runner=GetComponent<ParkRunner>();
            cameraRig=runner.focus.GetComponent<ShoulderView>();
            Best=LocalProfile.GetFloat(Record,0);
            RoundStart=Time.time;
            ClearZone();
        }
        void ClearZone()
        {
            InZone=Protected=false;
            WaveIn=1.65f; LastGuard=-10;
        }
        public float RoundStart {get;private set;}
        public void Replay()
        {
            runner.Revive();
            runner.Unit.Reset();
            System.Array.Clear(taken,0,taken.Length);
            Collected=Guards=Misses=Next=0;
            started=Lap=Distance=Bearing=0;
            RoundStart=Time.time;
            ClearZone();
            FaceCourse();
            if(runner.Gear && runner.Gear.Round!=null)runner.Gear.Restart();
        }
        // Moving between practice stations must never grant a free ability reset.
        public void Travel(int location)
        {
            if(location==0) { Replay();return; }
            if(location!=1 && location!=2)return;
            runner.Reposition(location==1?Zone+Vector3.up*.12f:new Vector3(-28,.44f,-17));
            ClearZone();
            FaceCourse();
        }
        void FaceCourse()
        {
            cameraRig.yaw=90;cameraRig.pitch=10;
            runner.body.transform.rotation=Quaternion.Euler(0,90,0);
            cameraRig.rig.GetComponent<CinemachineCamera>().PreviousStateIsValid=false;
        }
        static float Flat(Vector3 a,Vector3 b) {a.y=b.y;return (a-b).sqrMagnitude;}
        void Update()
        {
            if(runner.IsDown) {ClearZone();return;}
            if(LeagueUI.Blocked || Time.deltaTime<=0)return;
            var round=runner.Gear?runner.Gear.Round:null;
            var k=Keyboard.current;
            if(k!=null && !PolishProbe.Running && !SmokeCapture.Running) {
                if(k.f5Key.wasPressedThisFrame && (round==null || round.Mode!=Drill.Match)) { Replay();return; }
                if(round!=null && !round.Free)k=null;
                if(k!=null && k.tKey.wasPressedThisFrame) Travel(1);
                if(k!=null && k.gKey.wasPressedThisFrame) Travel(2);
            }
            if(round!=null && (!round.CourseMode || !round.Running))return;
            var p=transform.position;
            var mix=GameAudioManager.Current;
            for(int i=0;i<Stars.Length;i++) {
                if(taken[i] || (Stars[i]-p-Vector3.up*.84f).sqrMagnitude>1.04f)continue;
                taken[i]=true;
                Collected++;
                mix.Play(Collected==Total?Cue.Finish:Cue.Star,.5f,1+.028f*Collected);
                runner.Fx.Pool.Burst(Stars[i],13,Yellow,.85f);
            }
            if(!Finished) {
                if(Next>0)Lap=Time.time-started;
                var d=Gates[Next]-p;
                float flat=Flat(p,Gates[Next]);
                Distance=Mathf.Sqrt(flat);
                Bearing=Mathf.DeltaAngle(cameraRig.yaw,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg);
                if(flat<1.49f && p.y<2.4f) {
                    if(Next==0)started=Time.time;
                    runner.Fx.Pool.Burst(Gates[Next],17,Aqua);
                    Next++;mix.Play(Finished?Cue.Finish:Cue.Gate,.48f);
                    if(Finished && (Best<=0 || Lap<Best)) {
                        Best=Lap;
                        if(LocalProfile.CanRecord) {
                            LocalProfile.SetFloat(Record,Lap);
                        }
                    }
                }
            }
            if(round!=null && !round.Free)return;
            bool inside=Flat(p,Zone)<5.4f && p.y<1.8f;
            if(!inside || !InZone)WaveIn=1.65f;
            InZone=inside;
            if(InZone && (WaveIn-=Time.deltaTime)<=0) {
                WaveIn=1.9f;
                Protected=runner.Unit.Shield>0;
                LastGuard=Time.time;
                if(Protected)Guards++;else Misses++;
                runner.React(TrialRules.Wave,p+Vector3.up*.92f-cameraRig.transform.forward+cameraRig.transform.right*.52f);
                runner.Fx.Pool.Wave(Zone,2.45f,Protected?Aqua:Coral);
                mix.Play(Cue.Wave,.42f);
            }
        }
        public void Draw(VFXPool pool)
        {
            var round=runner.Gear?runner.Gear.Round:null;
            if(round!=null && !round.CourseMode)return;
            float t=Time.time;
            for(int i=0;i<Stars.Length;i++)if(!taken[i] && (Stars[i]-transform.position).sqrMagnitude<760) {
                var p=Stars[i]+Vector3.up*(.089f*Mathf.Cos(t*3+i));
                pool.Star(p,.235f,Yellow,.18f*Mathf.Sin(t*3+i),true);
                pool.Floor(new Vector3(p.x,.074f,p.z),.36f,.04f,Fade(Yellow,.72f),t,.85f);
            }
            for(int i=Next;i<Mathf.Min(Next+2,Goal);i++) {
                Vector3 p=Gates[i], right=Vector3.Cross((p-(i==0?new Vector3(-20,1.14f,-2):Gates[i-1])).normalized,Vector3.up);
                var c=i==Next?(i==Goal-1?Yellow:Aqua):Fade(Blue,.42f);
                pool.Hoop(p,right,Vector3.up,1.16f,.069f,c);
                pool.Hoop(p,right,Vector3.up,1.27f,.035f,Fade(Yellow,c.a),t*2,.33f);
                pool.Hoop(p,right,Vector3.up,1.27f,.035f,Fade(Yellow,c.a),t*2+Mathf.PI,.33f);
            }
            if(round!=null && !round.Free)return;
            if((Zone-transform.position).sqrMagnitude<640) {
                var c=InZone && runner.Unit.Shield>0?Aqua:Coral;
                pool.Floor(Zone,2.32f,.092f,c);
                float r=InZone?Mathf.Lerp(.4f,2.31f,WaveIn/1.9f):1.1f+.9f*Mathf.Sin(t*2);
                pool.Floor(Zone+Vector3.up*.045f,r,.06f,Fade(c,.85f));
                if(InZone) pool.Floor(Zone+Vector3.up*.78f,r,.037f,Fade(c,.7f));
            }
        }
    }
}
