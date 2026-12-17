using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StarRush
{
    public sealed partial class PolishProbe
    {
        ParkRunner Replica(int i)
        {
            var root=new GameObject("Stress Nova "+i);
            root.layer=2; // Test actors are teammates, outside camera and emitter ray masks.
            var motor=root.AddComponent<CharacterController>();
            var original=runner.GetComponent<CharacterController>();
            motor.height=original.height; motor.radius=original.radius;motor.center=original.center;
            motor.stepOffset=original.stepOffset; motor.skinWidth=original.skinWidth;
            var copy=root.AddComponent<ParkRunner>();
            copy.Source=runner;copy.focus=runner.focus;
            copy.body=Instantiate(runner.body,root.transform,false);
            // Runtime children are rebound by the clone's own PlayerVFX and palm solver.
            foreach(var child in copy.body.GetComponentsInChildren<Transform>(true))
                if(child.name=="Nova • palm socket" || child.name=="Comet ribbon") {
                    child.gameObject.SetActive(false);Destroy(child.gameObject);
                }
            copy.body.rig.cullingMode=AnimatorCullingMode.CullUpdateTransforms;
            return copy;
        }
        static Vector3 Mark(int i)
        {
            if(i==0)return new Vector3(-20,.09f,-2);
            int j=i-1;
            return new Vector3(-17.5f+(j/3)*2.6f,.09f,-2.6f+(j%3-1)*2.46f);
        }
        IEnumerator Stress()
        {
            var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            var cam=Camera.main;
            surface=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32);
            surface.antiAliasing=pipe.msaaSampleCount;surface.Create();
            var ui=Array.Find(FindObjectsByType<Canvas>(FindObjectsSortMode.None),c=>c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay);
            ui.renderMode=RenderMode.ScreenSpaceCamera;ui.worldCamera=cam;ui.planeDistance=.5f;
            cam.targetTexture=surface;benchmarkCam=cam;
            Application.targetFrameRate=-1;Time.captureFramerate=60;
            QualitySettings.vSyncCount=0;
            view.pitch=4;
            var performers=new List<ParkRunner>{runner};
            var swarm=new TrainingBot[16];
            for(int i=0;i<swarm.Length;i++)swarm[i]=new TrainingBot(runner.GetComponent<CombatArt>(),cam.transform);
            foreach(var b in runner.Gear.Bots)b.Hide();
            runner.Gear.StressBots=swarm;
            const int N=160;
            var frames=new double[N];
            using var alloc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            using var draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            using var tris=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
            using var memory=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory");
            using var csv=File.CreateText("stress.csv");
            csv.WriteLine("actors,case,frames,fps,one_percent_low,p95_ms,p99_ms,draws,triangles,managed_bytes,unity_mib,collections");
            using var raw=File.CreateText("frames.csv");
            raw.WriteLine("actors,case,frame,ms");
            foreach(int count in new[]{1,4,6,10}) {
                while(performers.Count<count)performers.Add(Replica(performers.Count));
                yield return Frames(8);
                foreach(string activity in new[]{"idle","move","skills","emit","robots"}) {
                    bool motion=activity=="move" || activity=="skills";
                    bool cast=activity=="skills";
                    bool emit=activity=="emit" || activity=="robots";
                    for(int i=0;i<swarm.Length;i++) {
                        if(activity=="robots")swarm[i].Spawn(new Vector3(-10+(i/6)*3,1.25f+(i/6)*.85f,-9+i%6*2.36f),
                            i%2==0?RobotKind.Slider:RobotKind.Anchor,i*.64f);
                        else swarm[i].Hide();
                    }
                    for(int i=0;i<count;i++) {
                        var unit=performers[i];
                        unit.Warp(Mark(i));
                        unit.Gear.Restart();
                        foreach(var b in unit.Gear.Bots)b.Hide();
                    }
                    axis=Vector2.zero;
                    for(int warm=0;warm<34;warm++) {
                        for(int i=1;i<count;i++)performers[i].Step(Vector2.zero,false,false,false,Time.deltaTime);
                        foreach(var b in swarm)b.Step(Time.deltaTime,runner.Fx.Pool);
                        yield return null;
                    }
                    for(int i=0;i<count;i++) {
                        var a=performers[i];a.Gear.Trigger=emit;
                        if(cast){a.UseSkill(0);a.UseSkill(1);a.UseSkill(2);}
                    }
                    double last=Time.realtimeSinceStartupAsDouble,sum=0;
                    int before=rendered,gc=GC.CollectionCount(0);
                    long drawCount=0,triangleCount=0,bytes=0;
                    for(int k=0;k<N;k++) {
                        for(int i=0;i<count;i++) {
                            float phase=(k+i*.9f)*.106f;
                            var move=motion?new Vector2(Mathf.Cos(phase),Mathf.Sin(phase))*.72f:Vector2.zero;
                            if(i==0)axis=move;
                            else performers[i].Step(move,false,false,false,Time.deltaTime);
                        }
                        if(activity=="robots")foreach(var b in swarm)b.Step(Time.deltaTime,runner.Fx.Pool);
                        yield return null;
                        double now=Time.realtimeSinceStartupAsDouble;
                        frames[k]=(now-last)*1000;last=now;sum+=frames[k];
                        if(draws.Valid)drawCount+=draws.LastValue;
                        if(tris.Valid)triangleCount+=tris.LastValue;
                        if(alloc.Valid)bytes+=alloc.LastValue;
                    }
                    int collections=GC.CollectionCount(0)-gc;
                    int cameraFrames=rendered-before;
                    long used=memory.Valid && memory.LastValue>0?memory.LastValue:UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
                    for(int i=0;i<N;i++)raw.WriteLine(FormattableString.Invariant($"{count},{activity},{i},{frames[i]:F4}"));
                    Array.Sort(frames);
                    double low=2000/(frames[N-1]+frames[N-2]);
                    string line=FormattableString.Invariant($"{count},{activity},{N},{1000*N/sum:F2},{low:F2},{frames[151]:F2},{frames[158]:F2},{(draws.Valid?drawCount/N:-1)},{(tris.Valid?triangleCount/N:-1)},{(alloc.Valid?bytes/N:-1)},{used/1048576.0:F1},{collections}");
                    csv.WriteLine(line);csv.Flush();Debug.Log("STRESS "+line);
                    bool correct=cameraFrames==N;
                    foreach(var a in performers) {
                        correct&=a.body.rig.isInitialized && (!cast || a.Fx.BarrierVisible) && (!emit || a.Gear.Shots>0);
                        a.Gear.Trigger=false;
                    }
                    Expect(correct,$"{count} actors {activity} camera={cameraFrames} independent states");
                    if(count==10 && (cast || activity=="robots")) {
                        var old=RenderTexture.active;RenderTexture.active=surface;
                        var tex=new Texture2D(surface.width,surface.height,TextureFormat.RGB24,false);
                        tex.ReadPixels(new Rect(0,0,surface.width,surface.height),0,0);tex.Apply();
                        File.WriteAllBytes(activity+".png",tex.EncodeToPNG());Destroy(tex);RenderTexture.active=old;
                    }
                }
            }
            ui.renderMode=RenderMode.ScreenSpaceOverlay;
        }
    }
}
