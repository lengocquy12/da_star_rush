using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.Profiling;
using Unity.Cinemachine;
using System.Collections.Generic;

namespace StarRush
{
    // Windows player instrumentation. No scenes or capture buffers are touched in normal play.
    [DefaultExecutionOrder(-70)]
    public sealed partial class PolishProbe : MonoBehaviour
    {
        public static bool Running { get; private set; }
        ParkRunner runner;
        ShoulderView view;
        string mode;
        [RuntimeInitializeOnLoadMethod]
        static void Init()
        {
            var args=Environment.GetCommandLineArgs();
            int arg=Array.IndexOf(args,"-rushProbe");
            Running=arg>=0 && arg+1<args.Length && (Application.isBatchMode || args[arg+1]=="perf" || args[arg+1]=="low" || args[arg+1]=="high");
            if(!Running) return;
            var go=new GameObject("Build validation");
            DontDestroyOnLoad(go);
            go.AddComponent<PolishProbe>().mode=args[arg+1];
            Application.runInBackground=true;
        }
        public static void Capture(string file,int w=1280,int h=720)
        {
            Camera cam=Camera.main;
            var canvas=Array.Find(FindObjectsByType<Canvas>(FindObjectsSortMode.None),c=>c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay);
            var old=RenderTexture.active;
            var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,pipe.msaaSampleCount);
            var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
            try {
                cam.targetTexture=rt;
                if(canvas) {
                    canvas.renderMode=RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera=cam; canvas.planeDistance=.5f;
                    Canvas.ForceUpdateCanvases();
                }
                cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,w,h),0,0);
                tex.Apply();
                File.WriteAllBytes(file,file.EndsWith(".png")?tex.EncodeToPNG():tex.EncodeToJPG(93));
            }
            finally {
                Destroy(tex);
                if(canvas) canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                cam.targetTexture=null; RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(rt);
            }
        }
        IEnumerator Start()
        {
            int tier=mode=="low" || mode=="stack0"?0:mode=="high" || mode=="stack2"?2:1;
            if(mode=="saveProfile") LocalProfile.BeginTest();
            if(mode!="loadProfile") RushDisplay.SetQuality(tier,false);
            yield return new WaitForSecondsRealtime(2.55f);
            if(SceneManager.GetActiveScene().name!="MainLobby") { Application.Quit(14); yield break; }
            Debug.Log("PROBE lobby");
            if(Application.isBatchMode && (mode=="feet" || mode=="league" || mode=="classFilm" || mode=="teams" || mode=="matchFilm" || mode=="bench")) {
                Showcase=mode=="classFilm";
                if(mode=="bench")yield return MeasureTeam();
                else if(mode=="matchFilm")yield return FullGame();
                else if(mode=="feet")yield return Footwork();
                else if(mode=="teams")yield return MatchTest(false);
                else yield return ClassTrial(mode=="classFilm");
                Debug.Log("PROBE finished "+mode);
                Application.Quit(failures==0?0:15);yield break;
            }
            Capture("Lobby.png",Screen.width,Screen.height);
            if(mode=="first")TrainingRound.Choice=Drill.Ten;
            bool filming=mode=="showcase" || mode=="continuous";
            if(filming) {
                TrainingRound.Choice=mode=="continuous"?Drill.Endurance:Drill.Score;
                Time.captureFramerate=24;
            }
            SceneManager.LoadScene("GameplayTest");
            yield return null;
            runner=FindFirstObjectByType<ParkRunner>();
            view=runner.focus.GetComponent<ShoulderView>();
            if(filming)yield return Frames(3);else yield return new WaitForSecondsRealtime(1.5f);
            if(mode=="saveProfile" || mode=="feel" || mode=="first" || mode=="combat")Application.targetFrameRate=-1;
            var cam=Camera.main;
            var a=runner.body;
            float Height(float y)=>cam.WorldToViewportPoint(a.transform.position+Vector3.up*y).y;
            Debug.Log($"PROBE spawn {runner.transform.position} camera {cam.transform.position} FOV {cam.fieldOfView} height={(Height(1.7f)-Height(0))*100:F1}% foot={a.feet[0].position} IK={a.FootError:F3} model={a.rig.runtimeAnimatorController}");
            Capture("Spawn.png",Screen.width,Screen.height);
            if(mode=="combat")yield return CheckCombat();
            if(mode=="stress04")yield return Stress();
            if(filming)yield return Demo(mode=="continuous");
            if(mode=="first") {
                var tool=runner.Gear;
                var bot=tool.Bots[0];
                Time.captureFramerate=60;
                while(!tool.Round.Running)yield return null;
                for(int n=0;n<45;n++) {
                    var euler=Quaternion.LookRotation(bot.Center-cam.transform.position).eulerAngles;
                    look=new Vector2(Mathf.DeltaAngle(view.yaw,euler.y),-Mathf.DeltaAngle(view.pitch,euler.x))*.34f;
                    yield return null;
                }
                Expect(tool.Locked && bot.Ready,"Pulse sees Pip at reticle "+bot.Center+" cam "+cam.transform.rotation.eulerAngles);
                Capture("Pip.png");
                tool.Trigger=true;
                yield return Frames(4);
                Expect(bot.Life==4 && tool.Hits==1 && tool.Energy==29,"Impact on Pip, grip error "+tool.ReachError+" emitter "+tool.Origin+" impact "+tool.Impact);
                Capture("Pulse.png");
                yield return Frames(21);
                tool.Trigger=false;
                Expect(tool.Completed==1 && bot.Life==0 && GameAudioManager.Current.Count(Cue.Pop)==1,"Pip cleared, audio");
                yield return Frames(175);
                Expect(bot.Ready && bot.Life==6,"Pip respawn");
                Capture("Returned.png");
            }
            if(mode=="feel" || mode=="saveProfile")yield return CheckFeel();
            if(mode=="loadProfile") {
                var sound=GameAudioManager.Current;
                bool match=sound.Muted && QualitySettings.GetQualityLevel()==0 && FindFirstObjectByType<LeagueUI>().ReducedMotion;
                for(int i=0;i<5;i++)match&=Mathf.Abs(sound.Level(i)-(.24f+i*.11f))<.0001f;
                Expect(match,"Restored mute, five channels, motion and quality");
                float lap=runner.Course.Best;
                Expect(lap>0 && Mathf.Approximately(lap,LocalProfile.GetFloat("ExpectedLap")),"Restored record "+lap);
                sound.Mute(false);
                LocalProfile.SetInt("League.Motion",0);
                for(int i=0;i<5;i++)sound.Set(i,new[]{.85f,.53f,.89f,.57f,.68f}[i]);
            }
            if(mode=="reel" || mode=="short")yield return Reel(mode=="reel"?64:3);
            if(mode.StartsWith("stack",StringComparison.Ordinal))yield return Performance(tier);
            if(mode=="aa") yield return Compare();
            if(mode=="movie") yield return Film();
            if(mode=="motion") yield return Terrain();
            if(Application.isBatchMode && (mode=="perf" || mode=="low" || mode=="high")) {
                // Unity skips rendering the swap chain in batch mode. Keep the URP camera and HUD
                // rendering on D3D11 without screenshot readback or image compression in the samples.
                var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
                surface=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
                surface.antiAliasing=pipe.msaaSampleCount;
                surface.Create();
                var ui=Array.Find(FindObjectsByType<Canvas>(FindObjectsSortMode.None),c=>c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay);
                ui.renderMode=RenderMode.ScreenSpaceCamera;
                ui.worldCamera=cam; ui.planeDistance=.5f;
                cam.targetTexture=surface;
                benchmarkCam=cam;
            }
            if(mode=="perf") {
                foreach(int fps in new[]{30,60,120}) yield return Bench(fps);
            }
            if(mode=="low" || mode=="high") yield return Bench(60);
            if(surface) {
                if(benchmarkCam)benchmarkCam.targetTexture=null;
                surface.Release();
                Destroy(surface);
                surface=null;
                benchmarkCam=null;
            }
            Debug.Log("PROBE finished "+mode);
            Application.Quit(failures==0?0:15);
        }
        Vector2 axis, look;
        bool sprint,walk,jump,dodge,aim,swap;
        int rendered;
        Camera benchmarkCam;
        RenderTexture surface;
        void LateUpdate() { if(benchmarkCam && surface) benchmarkCam.Render(); }
        void OnEnable() => RenderPipelineManager.endCameraRendering+=Rendered;
        void OnDisable() => RenderPipelineManager.endCameraRendering-=Rendered;
        void Rendered(ScriptableRenderContext context,Camera c) { if(c.cameraType==CameraType.Game) rendered++; }
        void Update()
        {
            if(!runner || LeagueUI.Blocked) return;
            float dt=Time.deltaTime;
            view.Look(look,aim,swap,dt);
            runner.Step(axis,sprint,jump,dodge,dt,walk);
            jump=dodge=swap=false;
            look=Vector2.zero;
        }
        void Place(float x=-20,float z=-2,float heading=90)
        {
            runner.Warp(new Vector3(x,.15f,z));
            axis=look=Vector2.zero;
            walk=sprint=aim=swap=jump=dodge=false;
            view.yaw=heading;
            runner.body.transform.rotation=Quaternion.Euler(0,heading,0);
            view.rig.GetComponent<CinemachineCamera>().PreviousStateIsValid=false;
        }
        IEnumerator Compare()
        {
            view.distance=3.85f;
            view.shoulder=.68f;
            runner.focus.localPosition=Vector3.up*1.23f;
            view.rig.GetComponent<CinemachineCamera>().Lens.FieldOfView=65;
            yield return new WaitForSecondsRealtime(.6f);
            var cam=Camera.main;
            var data=cam.GetUniversalAdditionalCameraData();
            var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            var oldScale=pipe.renderScale; var oldSamples=pipe.msaaSampleCount;
            Debug.Log($"PROBE comparison cam={cam.transform.position} FOV={cam.fieldOfView} light={RenderSettings.sun.transform.rotation.eulerAngles} intensity={RenderSettings.sun.intensity}");
            runner.body.rig.speed=0;
            for(int j=0;j<5;j++) {
                string id=new[]{"Low75","MSAA2","MSAA4","FXAA","SMAA"}[j];
                pipe.renderScale=j==0?.75f:1;
                pipe.msaaSampleCount=j==1?2:j==2?4:1;
                data.antialiasing=j==3?AntialiasingMode.FastApproximateAntialiasing:j==4?AntialiasingMode.SubpixelMorphologicalAntiAliasing:AntialiasingMode.None;
                data.renderPostProcessing=j>=3;
                for(int i=0;i<6;i++) yield return null;
                Debug.Log($"PROBE {id} scale={pipe.renderScale} msaa={pipe.msaaSampleCount} post={data.antialiasing}");
                Capture(id+".png");
            }
            pipe.renderScale=oldScale; pipe.msaaSampleCount=oldSamples; data.renderPostProcessing=false;
            data.antialiasing=AntialiasingMode.None;
            runner.body.rig.speed=1;
        }
        static readonly Vector2 F=Vector2.up,L=Vector2.left,R=Vector2.right,B=Vector2.down;
        void Route(float t,float dt)
        {
            bool Cross(float mark)=>t>=mark && t-dt<mark;
            walk=t<1.4f; sprint=t>=2.7f && t<3.35f;
            axis=t<3.35f?F:t<4.65f?R:t<6.5f?B:t<7.7f?F+L:t<9.1f?B+L:
                t<10.8f?((int)(t*5)%2==0?L:R):t<12?F:t<14.4f?Vector2.zero:t<15.7f?B:Vector2.zero;
            if(Cross(3.6f)) runner.UseSkill(1);
            if(Cross(4.8f) || Cross(10.9f)) jump=true;
            if(Cross(7.8f) || Cross(15.25f)) dodge=true;
            if(Cross(6) || Cross(8.75f)) swap=true;
            if(Cross(9.6f)) runner.UseSkill(0);
            aim=t>=4.1f && t<5.25f;
            if(t>=12 && t<14.4f) look=new Vector2(150*dt,0);
        }
        IEnumerator Film()
        {
            const int rate=24;
            Time.captureFramerate=rate;
            int frame=0;
            for(int i=0;i<rate*3;i++) {
                yield return null;
                Capture((frame++).ToString("D4")+".jpg");
            }
            for(int i=0;i<rate*17;i++) {
                Route(i/(float)rate,1f/rate);
                yield return null;
                Capture((frame++).ToString("D4")+".jpg");
            }
            Place(-32,-22);
            for(int i=0;i<12;i++) yield return null;
            for(int i=0;i<rate*6;i++) {
                axis=i<rate*3.6f?F:Vector2.zero;
                sprint=i<rate*1.7f;
                if(i==55)jump=true;
                if(i>=rate*4)look=new Vector2(75f/rate,0);
                yield return null;
                Capture((frame++).ToString("D4")+".jpg");
            }
            Place(-17,-2);
            for(int i=0;i<14;i++)yield return null;
            for(int i=0;i<rate*6;i++) {
                axis=i<54?F:i<83?L:Vector2.zero;
                if(i==10)runner.React(15);
                if(i==29)jump=true;
                if(i==58)dodge=true;
                if(i==96)runner.React(200);
                yield return null;
                Capture((frame++).ToString("D4")+".jpg");
            }
            Debug.Log("PROBE movie frames="+frame);
        }
        IEnumerator Terrain()
        {
            foreach(int rate in new[]{30,60,120}) {
                Time.captureFramerate=rate;
                foreach(var dir in new[]{F,R,B,L,F+R,F+L,B+R,B+L}) {
                    Place();
                    for(int i=0;i<rate/3;i++)yield return null;
                    var start=runner.transform.position;
                    axis=dir;
                    float worst=0;
                    for(int i=0;i<rate;i++) {
                        yield return null;
                        worst=Mathf.Max(worst,runner.body.FootError);
                    }
                    Debug.Log($"PROBE dt=1/{rate} axis={dir} distance={Vector3.Distance(start,runner.transform.position):F3} v={runner.Velocity.magnitude:F2} ankleMax={worst:F3}");
                    axis=Vector2.zero;
                }
            }
            Time.captureFramerate=60;
            Place();
            for(int i=0;i<23;i++)yield return null;
            float y=runner.transform.position.y, peak=0;
            jump=true;
            for(int i=0;i<76;i++) {yield return null;peak=Mathf.Max(peak,runner.transform.position.y-y);}
            Debug.Log($"PROBE jump height={peak:F3} landed={runner.Grounded} drift={runner.transform.position.y-y:F4}");
            Place(-32,-22);
            for(int i=0;i<21;i++)yield return null;
            axis=F;
            for(int i=0;i<175;i++) {
                yield return null;
                if(i==90 || i==174) {
                    Debug.Log($"PROBE ramp {i} pos={runner.transform.position} grounded={runner.Grounded} ankle={runner.body.FootError:F3}");
                    Capture("Ramp"+i+".png");
                }
            }
            Place(-29,-3);
            for(int i=0;i<33;i++)yield return null;
            Debug.Log($"PROBE wall {view.rig.CurrentObstacle} range={Vector3.Distance(Camera.main.transform.position,runner.focus.position):F2}");
            Capture("Wall.png");
            Place(-20,-2);
            for(int i=0;i<16;i++)yield return null;
            // Physics-only step fixture on an empty part of the track.
            var steps=new GameObject("Probe steps");
            for(int j=0;j<4;j++) {
                var col=steps.AddComponent<BoxCollider>();
                col.center=new Vector3(-18+j*.83f,(j+1)*.069f,-2);
                col.size=new Vector3(.83f,(j+1)*.138f,3);
            }
            Physics.SyncTransforms();
            walk=true; axis=F;
            for(int i=0;i<176;i++){
                yield return null;
                if(i==98 || i==112 || i==121 || i==175)Debug.Log($"PROBE stair/edge {i} {runner.transform.position} grounded={runner.Grounded} ankle={runner.body.FootError:F3}");
            }
            Destroy(steps);
            axis=Vector2.zero;
            for(int i=0;i<120;i++) { look=new Vector2(3,0);yield return null; }
            swap=true;
            for(int i=0;i<24;i++)yield return null;
            Capture("ShoulderL.png");
            Debug.Log($"PROBE orbit yaw={view.yaw} range={Vector3.Distance(Camera.main.transform.position,runner.focus.position):F2}");
        }
        IEnumerator Bench(int fps)
        {
            Time.captureFramerate=0;
            Application.targetFrameRate=fps;
            Place();
            yield return new WaitForSecondsRealtime(1.25f);
            var times=new List<double>(4096);
            using var mem=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory");
            using var draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            using var alloc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            var ft=new FrameTiming[1];
            for(int part=0;part<2;part++) {
                int count=rendered, collections=GC.CollectionCount(0);
                double t0=Time.realtimeSinceStartupAsDouble,last=t0,gpu=0,cpu=0,ms=0;
                int measured=0;
                times.Clear();
                var duration=part==0?10:16;
                while(last-t0<duration) {
                    if(part==1) Route((float)(last-t0),Time.deltaTime);
                    if(FrameTimingManager.IsFeatureEnabled()) FrameTimingManager.CaptureFrameTimings();
                    yield return null;
                    var now=Time.realtimeSinceStartupAsDouble;
                    ms=1000*(now-last); times.Add(ms); last=now;
                    if(FrameTimingManager.IsFeatureEnabled() && FrameTimingManager.GetLatestTimings(1,ft)>0){
                        measured++; gpu+=ft[0].gpuFrameTime; cpu+=ft[0].cpuFrameTime;
                    }
                }
                int gc=GC.CollectionCount(0)-collections;
                times.Sort();
                double Q(float p)=>times[(int)(p*(times.Count-1))];
                Debug.Log(FormattableString.Invariant($"PROBE PERF cap={fps} part={part} duration={last-t0:F2} n={times.Count} renders={rendered-count} fps={times.Count/(last-t0):F2} ms={1000*(last-t0)/times.Count:F2} p50={Q(.5f):F2} p95={Q(.95f):F2} p99={Q(.99f):F2} gpu={gpu/Math.Max(1,measured):F2} cpu={cpu/Math.Max(1,measured):F2} gc={gc} alloc={(alloc.Valid?alloc.LastValue:-1)} draws={(draws.Valid?draws.LastValue:-1)} mem={(mem.Valid?mem.LastValue:-1)}"));
            }
        }
    }
}
