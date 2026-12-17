using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Unity.Profiling;

namespace StarRush
{
    public sealed partial class PolishProbe
    {
        public static bool Showcase {get;private set;}
        void Follow(int f)
        {
            var kit=runner.Gear;
            var me=runner.Unit;
            float best=float.MaxValue;
            Fighter mark=null;
            foreach(var b in kit.Match.Team) {
                if(!me.Enemy(b) || !b.SeenBy(me) || !me.Visible(b))continue;
                var d=(b.Point-me.Point).sqrMagnitude;
                if(d<best){best=d;mark=b;}
            }
            var p=me.Point;
            bool route=p.x< -18;
            var goal=route?new Vector3(p.z>-3?-22:-14,1,-4):new Vector3(4,1,-4);
            if(mark!=null && !route)goal=mark.Point;
            var head=goal-Camera.main.transform.position;
            var angles=Quaternion.LookRotation(head).eulerAngles;
            look=Vector2.ClampMagnitude(new Vector2(Mathf.DeltaAngle(view.yaw,angles.y),-Mathf.DeltaAngle(view.pitch,angles.x))*.48f,5);
            var rel=Quaternion.Euler(0,-view.yaw,0)*(goal-p);
            axis=new Vector2(rel.x,rel.z).normalized;
            if(!route && mark!=null && best<158)axis=(f/52)%2==0?L*.51f:R*.51f;
            if(f%202==177)jump=true;
            sprint=best>256 && !route;aim=kit.Zoom=mark!=null && !route;
            kit.Trigger=aim && Mathf.Abs(Mathf.DeltaAngle(view.yaw,angles.y))<10;
            kit.Refill=kit.Energy==0 || mark==null && kit.Energy<15;
            if(!runner.Waiting && me.Alive) {
                if(me.Clock[0].Remaining==0 && best>100)runner.UseSkill(0);
                if(mark!=null && me.Clock[1].Remaining==0)runner.UseSkill(1);
                if(mark!=null && me.Clock[3].Remaining==0)runner.UseSkill(3);
            }
        }
        IEnumerator FullGame() {
            Time.captureFramerate=24;
            LeagueTactics.Lineup=0;
            ArenaPilot.Difficulty=BotLevel.Normal;
            var ui=FindFirstObjectByType<LeagueUI>();
            ui.ChooseLook(0,0);ui.PreviewTeam();
            yield return Frames(15);
            audioRate=AudioSettings.outputSampleRate;
            if(AudioSettings.speakerMode!=AudioSpeakerMode.Stereo || !AudioRenderer.Start())throw new Exception("Stereo mixer");
            Debug.Log($"FEEL AUDIO capture=True rate={audioRate} channels=2");
            soundStream=File.Create("SkyPark.f32");
            try {
                for(int i=0;i<66;i++){yield return null;ReadFrame();}
                SceneManager.LoadScene("GameplayTest");yield return null;
                runner=FindFirstObjectByType<ParkRunner>();
                view=runner.focus.GetComponent<ShoulderView>();
                Application.targetFrameRate=-1;
                int frames=0;
                while(!runner.Gear || runner.Gear.Round==null)yield return null;
                var g=runner.Gear;
                while(!g.Round.Ended && frames++<7400) {
                    if(g.Round.Running)Follow(frames);
                    yield return null;ReadFrame();
                }
                axis=Vector2.zero;g.Trigger=aim=g.Zoom=false;
                var l=g.Match.Ledger;
                Expect(l.Ended && l.Log.Count>0,"TDM film ledger");
                foreach(var e in l.Log)Debug.Log(FormattableString.Invariant($"FIVE KO {e.Time:F3} {e.Killer} {e.Victim} assistMask={e.Helpers} fall={e.Fall}"));
                Debug.Log(FormattableString.Invariant($"FIVE FILM {l.Score(0)}-{l.Score(1)} MVP={l.MVP} time={l.Now:F3} KDA={l.K[0]}/{l.D[0]}/{l.A[0]}"));
                for(int i=0;i<100;i++){yield return null;ReadFrame();}
                Capture("Final.png");
            }
            finally {AudioRenderer.Stop();soundStream.Dispose();Debug.Log("FEEL REEL complete frames="+reelFrame);}
        }
        struct Sample {
            public double Ms,Cpu,Gpu;
            public long Memory,Draws,Alloc;
        }
        IEnumerator MeasureTeam() {
            Time.captureFramerate=60;LeagueTactics.Lineup=0;ArenaPilot.Difficulty=BotLevel.Normal;
            yield return EnterClass(0,0,true,false);
            var cam=Camera.main;
            var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            surface=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
            surface.antiAliasing=pipe.msaaSampleCount;surface.Create();
            var canvas=Array.Find(FindObjectsByType<Canvas>(FindObjectsSortMode.None),x=>x.isRootCanvas && x.renderMode==RenderMode.ScreenSpaceOverlay);
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=.5f;
            cam.targetTexture=surface;benchmarkCam=cam;
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            Debug.Log(FormattableString.Invariant($"FIVE hardware {SystemInfo.processorType} / {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height} quality={QualitySettings.GetQualityLevel()} scale={pipe.renderScale} msaa={pipe.msaaSampleCount} vsync=0 cap=-1"));
            var ui=FindFirstObjectByType<LeagueUI>();
            var rows=new Sample[65536];
            using var mem=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory");
            using var draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            using var alloc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            var times=new FrameTiming[1];
            bool timing=FrameTimingManager.IsFeatureEnabled();
            for(int run=1;run<=3;run++) {
                if(run>1){if(LeagueUI.Blocked)ui.ReplayRound();else runner.Course.Replay();}
                while(!runner.Gear.Round.Running)yield return null;
                for(int i=0;i<215;i++){Follow(i);yield return null;}
                var g=runner.Gear;g.Match.StressFormation();
                int casts=0;
                foreach(var a in g.Match.Team) {
                    a.Clock.Tick(100);
                    foreach(var target in g.Match.Team)if(a.Enemy(target) && a.Visible(target)){a.Target=target;break;}
                    if(a.Cast(3))casts++;
                }
                int change=GC.CollectionCount(0),n=0,prior=rendered,part=0;
                long baseline=GC.GetAllocatedBytesForCurrentThread();
                double at=Time.realtimeSinceStartupAsDouble,prev=at;
                while(prev-at<60 && n<rows.Length) {
                    if(g.Round.Ended) {if(LeagueUI.Blocked)ui.ReplayRound();else runner.Course.Replay();part=0;}
                    if(g.Round.Running)Follow(part++);
                    if(timing)FrameTimingManager.CaptureFrameTimings();
                    yield return null;
                    double now=Time.realtimeSinceStartupAsDouble;
                    bool ok=timing && FrameTimingManager.GetLatestTimings(1,times)>0;
                    rows[n++]=new Sample { Ms=(now-prev)*1000, Cpu=ok?times[0].cpuFrameTime:-1,Gpu=ok?times[0].gpuFrameTime:-1,
                        Alloc=alloc.Valid?alloc.LastValue:-1, Memory=mem.Valid?mem.LastValue:UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(), Draws=draws.Valid?draws.LastValue:-1 };
                    prev=now;
                }
                long allocated=GC.GetAllocatedBytesForCurrentThread()-baseline;
                var gc=GC.CollectionCount(0)-change;
                Debug.Log(FormattableString.Invariant($"FIVE bench {run} frames={n} draws={rendered-prior} F={casts} elapsed={prev-at:F4} gc={gc} mainAlloc={allocated} ws={System.Diagnostics.Process.GetCurrentProcess().WorkingSet64}"));
                Expect(n==rendered-prior && prev-at>=60,"One render per sample "+run);
                using var writer=File.CreateText("timing"+run+".csv");
                writer.WriteLine("ms,cpu,gpu,mem,draws,alloc");
                for(int i=0;i<n;i++){
                    var r=rows[i];
                    writer.WriteLine(FormattableString.Invariant($"{r.Ms:F5},{r.Cpu:F4},{r.Gpu:F4},{r.Memory},{r.Draws},{r.Alloc}"));
                }
            }
            cam.targetTexture=null;benchmarkCam=null;
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            surface.Release();Destroy(surface);surface=null;
        }
    }
}
