using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StarRush
{
    // Only reached with -batchmode -rushProbe. No input is injected into Windows.
    public sealed partial class PolishProbe
    {
        int failures;
        void Expect(bool passed,string detail)
        {
            if(!passed) failures++;
            Debug.Log("FEEL "+(passed?"PASS ":"FAIL ")+detail);
        }
        static IEnumerator Frames(int count)
        {
            for(int i=0;i<count;i++)yield return null;
        }
        IEnumerator CheckFeel()
        {
            const int rate=60;
            Time.captureFramerate=rate;
            var kit=runner.Abilities;
            var fx=runner.Fx;
            var hud=FindFirstObjectByType<LeagueUI>();
            var mix=GameAudioManager.Current;
            var course=runner.Course;
            Place();
            yield return Frames(20);
            int quiet=fx.Contacts;
            yield return Frames(50);
            Expect(quiet==fx.Contacts,"No idle steps");
            runner.UseSkill(0);
            yield return Frames(6);
            Expect(fx.Pool.Count>0 && kit[0].Active && hud.DurationVisible(0) && runner.Velocity.sqrMagnitude<.01f,
                "Stationary Rush with particles and HUD");
            Expect(mix.Playing(Cue.Rush),"Rush AudioSource playback");
            Capture("Rush-standing.png");
            runner.UseSkill(0);runner.UseSkill(0);
            Expect(kit[0].Uses==1 && mix.Count(Cue.Reject)==1,"Cooldown rejection / throttling");
            foreach(int modeIndex in new[]{0,1,2}) {
                Place(-22,-2);
                yield return Frames(15);
                axis=F;walk=modeIndex==0;sprint=modeIndex==2;
                yield return Frames(37);
                float normal=runner.Velocity.magnitude;
                runner.UseSkill(0);
                int steps=fx.Contacts;
                float worst=0;
                for(int i=0;i<46;i++){yield return null;worst=Mathf.Max(worst,runner.body.FootError);}
                float boosted=runner.Velocity.magnitude;
                float expected=walk?2.5f:sprint?7.5f:5.5f;
                Expect(Mathf.Abs(normal-expected)<.04f && Mathf.Abs(boosted-expected*1.24f)<.05f && fx.TrailsLive,
                    FormattableString.Invariant($"speed {normal:F3} -> {boosted:F3} m/s ankleMax={worst:F4}m cadence={runner.body.rig.GetFloat("Cadence"):F2} contacts={fx.Contacts-steps}"));
                Expect(fx.Contacts>steps && mix.Count(Cue.Step)+mix.Count(Cue.Stride)>0,"Moving contacts");
                if(sprint) {
                    Expect(Camera.main.fieldOfView>66,"Moving FOV="+Camera.main.fieldOfView);
                    Capture("Q.png");
                    aim=true;swap=true;
                    yield return Frames(23);
                    Expect(Camera.main.fieldOfView<63.4f && view.rig.CameraSide<.05f,"Aim overrides FOV during shoulder swap");
                    aim=false;swap=true;
                    yield return Frames(20);
                }
            }
            Place(-20,-2);
            yield return Frames(24);
            runner.UseSkill(1);
            yield return Frames(13);
            Expect(fx.BarrierVisible && hud.DurationVisible(1) && mix.Playing(Cue.Barrier),"Barrier at rest visible with audio");
            Expect(fx.BarrierRadius>.98f && fx.BarrierRadius<1.13f,"Barrier world radius="+fx.BarrierRadius);
            Capture("E.png");
            axis=F;
            yield return Frames(40);
            Expect(fx.BarrierVisible && runner.Velocity.magnitude>5,"Barrier follows run");
            Capture("E-moving.png");
            Place(-21,-2);
            axis=F;
            yield return Frames(36);
            runner.UseSkill(1);
            yield return Frames(11);
            Expect(fx.BarrierVisible && runner.Velocity.magnitude>5 && hud.DurationVisible(1),"Activate E during run");
            runner.UseSkill(0);
            yield return Frames(4);
            dodge=true;
            yield return Frames(8);
            Expect(kit[0].Active && kit[1].Active && kit[2].Active && fx.GhostCount>0,"Sequential inputs while moving");
            Place();
            yield return Frames(18);
            jump=true;
            yield return Frames(15);
            int airborne=fx.Contacts;
            runner.UseSkill(0);runner.UseSkill(1);
            yield return Frames(9);
            Expect(!runner.Grounded && fx.Contacts==airborne && kit[0].Active && fx.BarrierVisible,"Q and E airborne / no steps");
            runner.Revive();
            yield return Frames(5);
            Expect(!kit[0].Active && !fx.BarrierVisible && !hud.DurationVisible(1) && fx.Pool.Count==0,"Respawn resets skills and HUD");
            // Directly time both countdowns, including the final tenth.
            Place();
            yield return Frames(47);
            runner.UseSkill(0);runner.UseSkill(1);
            int q=-1,e=-1,qr=-1,er=-1;
            for(int n=1;n<=rate*14+5;n++) {
                yield return null;
                if(q<0 && !kit[0].Active)q=n;
                if(e<0 && !kit[1].Active)e=n;
                if(qr<0 && kit[0].Remaining==0)qr=n;
                if(er<0 && kit[1].Remaining==0)er=n;
                if(n==26) {
                    Expect(hud.DurationVisible(0) && hud.DurationVisible(1) && fx.BarrierVisible,"Q+E simultaneous");
                    Capture("QE.png");
                }
                if(n==rate*5) Expect(!fx.BarrierVisible && fx.Pool.Count==0 && fx.TrailsClear && !hud.DurationVisible(0)
                    && hud.HudPhase(1)==AbilityPhase.Cooldown && Mathf.Abs(Camera.main.fieldOfView-63)<.1f,$"Expired bubble={fx.BarrierVisible} particles={fx.Pool.Count} ribbonsClear={fx.TrailsClear} hud={hud.HudPhase(1)} FOV={Camera.main.fieldOfView}");
                if(n==rate*10-27)Capture("Cooldown.png");
            }
            Expect(Mathf.Abs(q-180)<=1 && Mathf.Abs(e-240)<=1 && Mathf.Abs(qr-840)<=1 && Mathf.Abs(er-720)<=1,
                $"60Hz expiration frames Q={q} E={e} ready Q={qr} E={er}");
            Expect(hud.HudPhase(0)==AbilityPhase.Ready && hud.HudPhase(1)==AbilityPhase.Ready && mix.Count(Cue.Ready)>=2,"Ready HUD and cues");
            course.Travel(1);yield return Frames(110);
            Expect(course.Misses>0 && runner.Health<1,"Unprotected wave HP="+runner.Health);
            float health=runner.Health;
            runner.UseSkill(1);
            for(int i=0;i<124 && course.Guards==0;i++) yield return null;
            yield return Frames(6);
            Expect(course.Guards>0 && fx.RippleAge<.31f && mix.Count(Cue.Absorb)>0 && runner.Health==health,"Protected wave HP unchanged and ripple");
            Capture("Absorb.png");
            Place(-28,-17);
            runner.Warp(new Vector3(-28,.44f,-17));
            yield return Frames(12);
            Capture("Launch.png");
            yield return Frames(9);
            Expect(runner.Vertical>5 && fx.PadFlight>0 && mix.Count(Cue.Pad)>0,"Pad ascent y="+runner.transform.position.y);
            Capture("JumpPad.png");
            axis=F;
            yield return Frames(90);
            Expect(mix.Count(Cue.Land)>0 && runner.Grounded,"Landing after pad");
            // Stand against a real obstacle and verify foot contacts stop.
            Place(-29,-3,270);
            yield return Frames(14);
            axis=F;yield return Frames(66);int stop=fx.Contacts;
            yield return Frames(38);
            Expect(fx.Contacts==stop && runner.Velocity.sqrMagnitude<.1f,"Wall no steps velocity="+runner.Velocity);
            foreach(int tier in new[]{0,2,1}) {
                RushDisplay.SetQuality(tier,false);
                Place(-20,-2);
                yield return Frames(24);
                axis=F;runner.UseSkill(0);runner.UseSkill(1);dodge=true;
                yield return Frames(13);
                Expect(kit[2].Active && fx.TrailsLive && fx.BarrierVisible && (tier==0?fx.GhostCount==0:fx.GhostCount>0),
                    $"Q+E+Ctrl preset={tier} ghosts={fx.GhostCount} particles={fx.Pool.Count}");
                Capture("Stack-"+tier+".png");
            }
            Place(-21,-2);
            yield return Frames(26);axis=R;dodge=true;
            yield return Frames(13);
            Capture("Ctrl.png");
            yield return Frames(29);
            Expect(fx.GhostCount==0 && fx.TrailsClear && !fx.BarrierVisible,$"Dodge fades ghosts={fx.GhostCount} trailsClear={fx.TrailsClear}");
            Place(-20,-2);yield return Frames(50);
            int objects=FindObjectsByType<GameObject>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length;
            int materials=Resources.FindObjectsOfTypeAll<Material>().Length;
            for(int repeat=0;repeat<18;repeat++) {
                Place();yield return Frames(11);runner.UseSkill(0);runner.UseSkill(1);dodge=true;axis=F;yield return Frames(15);
            }
            Place();yield return Frames(50);
            int delta=FindObjectsByType<GameObject>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length-objects;
            int deltaMat=Resources.FindObjectsOfTypeAll<Material>().Length-materials;
            Expect(delta==0 && deltaMat<=0,$"18 cycles GameObjects {objects} delta {delta}, materials {materials} delta {deltaMat}");
            course.Travel(0);yield return Frames(25);
            axis=F;yield return Frames(149);
            Expect(course.Next>=2 && course.Collected>=2,"Two course gates and stars");
            var targets=new[]{new Vector3(-6,0,3),new Vector3(-5,0,10),new Vector3(3,0,10),new Vector3(11,0,10)};
            for(int frame=0;frame<490 && !course.Finished && course.Next>=2;frame++) {
                Vector3 diff=targets[course.Next-2]-runner.transform.position;
                axis=new Vector2(-diff.z,diff.x).normalized;
                yield return null;
            }
            Expect(course.Finished && course.Best>0,$"Lap gates={course.Next} best={course.Best:F2} final={runner.transform.position}");
            axis=Vector2.zero;
            yield return Frames(3);
            Expect(hud.FinishVisible && !GameObject.Find("Team scores") && !GameObject.Find("Training gear"),"Solo finish, no arrow, team score or placeholder gear");
            Capture("Finish.png");
            int stars=course.Collected;
            course.Travel(1);
            yield return Frames(107);
            runner.UseSkill(1);
            yield return Frames(112);
            runner.UseSkill(0);
            course.Travel(2);
            Expect(course.Finished && course.Collected>=stars && course.Misses>0 && course.Guards>0 &&
                kit[0].Active && kit[1].Active,"Station transfer keeps course, hits and ability clocks");
            int played=mix.Count(Cue.Pad);
            course.Replay();yield return Frames(15);
            Expect(course.Lap==0 && !course.InZone && !course.Protected && course.Guards==0 && course.Misses==0 &&
                !hud.FinishVisible && !fx.BarrierVisible && kit[0].Uses+kit[1].Uses+kit[2].Uses==0 &&
                kit[0].Remaining+kit[1].Remaining+kit[2].Remaining==0,"Replay clears all session and skill state");
            int cues=mix.Count(Cue.Rush)+mix.Count(Cue.Barrier)+mix.Count(Cue.Dodge);
            Expect(course.Next==0 && course.Collected==0 && course.Best>0,"Replay keeps personal best");
            runner.UseSkill(0);runner.UseSkill(1);dodge=true;yield return Frames(6);
            Expect(kit[0].Active && fx.BarrierVisible && kit[2].Active &&
                mix.Count(Cue.Rush)+mix.Count(Cue.Barrier)+mix.Count(Cue.Dodge)==cues+3,"Replay skills and audio");
            course.Travel(2);yield return Frames(22);
            Expect(runner.Vertical>5 && mix.Count(Cue.Pad)>played,"Replay jump pad and audio");
            if(mode=="saveProfile") {
                for(int i=0;i<5;i++)mix.Set(i,.24f+i*.11f);
                mix.Mute(true);
                LocalProfile.SetInt("League.Motion",1);
                RushDisplay.SetQuality(0);
                LocalProfile.SetFloat("ExpectedLap",course.Best);
                Debug.Log("FEEL Saved record "+course.Best);
            }
            Debug.Log("FEEL finished failures="+failures);
        }
        IEnumerator Performance(int tier)
        {
            var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            var cam=Camera.main;
            surface=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
            surface.antiAliasing=pipe.msaaSampleCount;
            surface.Create();
            var ui=Array.Find(FindObjectsByType<Canvas>(FindObjectsSortMode.None),c=>c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay);
            ui.renderMode=RenderMode.ScreenSpaceCamera;ui.worldCamera=cam;ui.planeDistance=.5f;
            cam.targetTexture=surface;benchmarkCam=cam;
            // Real elapsed wall time, uncapped. Deterministic 60 Hz movement in both runs.
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            Time.captureFramerate=60;
            var times=new List<double>(400);
            using var alloc=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory,"GC Allocated In Frame");
            using var draws=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Draw Calls Count");
            for(int pass=0; pass<(tier==1?4:3);pass++) {
                bool stack=pass==2;
                times.Clear();
                int startGC=GC.CollectionCount(0), frames=0;
                long gcBytes=0, drawTotal=0;
                for(int j=0;j<(pass==0?5:16);j++) {
                    Place(-21,-2);
                    yield return Frames(10);
                    axis=F;sprint=true;
                    yield return Frames(12);
                    if(stack || pass==0){runner.UseSkill(0);runner.UseSkill(1);dodge=true;}
                    if(pass==3)runner.UseSkill(1);
                    yield return Frames(2);
                    int prev=rendered;
                    double last=Time.realtimeSinceStartupAsDouble;
                    for(int i=0;i<20;i++) {
                        yield return null;
                        double now=Time.realtimeSinceStartupAsDouble;
                        times.Add((now-last)*1000);last=now;
                        if(alloc.Valid)gcBytes+=alloc.LastValue;
                        if(draws.Valid)drawTotal+=draws.LastValue;
                    }
                    frames+=rendered-prev;
                }
                if(pass==0)continue;
                double sum=0;foreach(double t in times)sum+=t;
                int collections=GC.CollectionCount(0)-startGC;
                times.Sort();
                string metric=pass==3?"SHIELD":"PERF";
                Debug.Log(FormattableString.Invariant($"FEEL {metric} tier={tier} stack={stack} width={Screen.width} height={Screen.height} scale={pipe.renderScale} msaa={pipe.msaaSampleCount} n={times.Count} rendered={frames} fps={1000*times.Count/sum:F2} p50={times[times.Count/2]:F2} p95={times[(int)(times.Count*.95f)]:F2} gc={collections} alloc={(alloc.Valid?gcBytes/times.Count:-1)} draws={(draws.Valid?drawTotal/times.Count:-1)}"));
                Expect(frames>=times.Count,"Real URP frames");
            }
            // Start releases the shared benchmark surface once all runs have finished.
            ui.renderMode=RenderMode.ScreenSpaceOverlay;
        }
        IEnumerator Reel(int duration)
        {
            const int fps=24;
            Time.captureFramerate=fps;
            int frequency=AudioSettings.outputSampleRate;
            int channels=AudioSettings.speakerMode==AudioSpeakerMode.Mono?1:2;
            bool recording=AudioRenderer.Start();
            Debug.Log($"FEEL AUDIO capture={recording} rate={frequency} channels={channels}");
            double power=0; int samples=0;
            using var pcm=File.Create("SkyPark.f32");
            var mix=GameAudioManager.Current;
            int frame=0;
            using var cues=File.CreateText("cues.tsv");
            void LogCue(Cue c,float gain,float pitch) => cues.WriteLine(FormattableString.Invariant($"{frame}\t{c}\t{gain}\t{pitch}"));
            mix.Played+=LogCue;
            try {
                for(;frame<duration*fps;frame++) {
                    int shot=frame/(8*fps);
                    int j=frame%(8*fps);
                    if(j==0) {
                        Place();
                        if(shot==2)runner.Course.Travel(1);
                        if(shot==3)Place(-28,-17);
                        if(shot==4)Place(-32,-22);
                        if(shot==5)Place(-19,10);
                        if(shot==6)Place(12,-3,270);
                        if(shot==7)Place(-21,-2);
                    }
                    float u=j/(float)fps;
                    switch(shot) {
                        case 0:
                            if(j==12)runner.UseSkill(0);
                            if(j==42)runner.UseSkill(1);
                            axis=u>=1 && u<2.62f?F:u>=3 && u<4?R:u>5.3f && u<6.4f?B:Vector2.zero;
                            sprint=u<2.4f;
                            jump=j==80;dodge=j==133;
                            break;
                        case 1:
                            axis=u<.4f?Vector2.zero:u<2?F:u<3?L:u<4.3f?R:u<5.6f?B:Vector2.zero;
                            walk=u<1.3f;
                            if(j==37)runner.UseSkill(0);
                            if(j==54)runner.UseSkill(1);
                            dodge=j==65 || j==168;jump=j==97;
                            if(j==126 || j==176)swap=true;
                            break;
                        case 2:
                            if(j==61)runner.UseSkill(1);
                            if(j==133)runner.UseSkill(0);
                            if(j>148)axis=B;
                            break;
                        case 3:
                            if(j==2)runner.Warp(new Vector3(-28,.45f,-17));
                            if(j==12)runner.UseSkill(1);
                            if(j==44)runner.UseSkill(0);
                            axis=u>.7f && u<3?F:u>=3 && u<4.4f?L:u>5.5f && u<7?R:Vector2.zero;
                            dodge=j==80;jump=j==154;
                            break;
                        case 4:
                            axis=u<4.5f?F:u<5.3f?L:Vector2.zero;
                            sprint=u<2.6f;
                            if(j==16)runner.UseSkill(0);
                            if(j==79)runner.UseSkill(1);
                            jump=j==70;
                            if(j>123)look=new Vector2(90f/fps,0);
                            break;
                        case 5:
                            axis=u<5?F:u<6?B:Vector2.zero;sprint=u<4.5f;
                            if(j==20)runner.UseSkill(0);
                            jump=j==47; dodge=j==80 || j==181;
                            if(j==100)runner.UseSkill(1);
                            break;
                        case 6:
                            if(j==14)runner.UseSkill(1);
                            if(j==40)runner.UseSkill(0);
                            axis=u<1.5f?L:u<2.6f?F:u<3.8f?B:u<5?R:Vector2.zero;
                            dodge=j==34;jump=j==76;
                            if(j>122)look=new Vector2(-102f/fps,0);
                            break;
                        case 7:
                            axis=u>.5f && u<2.2f?F:u<3.4f && u>=2.2f?R:Vector2.zero;
                            if(j==20)runner.UseSkill(0);
                            if(j==49)runner.UseSkill(1);
                            dodge=j==57;
                            if(j>100)look=new Vector2(94f/fps,0);
                            break;
                    }
                    yield return null;
                    Capture(frame.ToString("D4")+".jpg");
                    if(recording) {
                        int count=AudioRenderer.GetSampleCountForCaptureFrame()*channels;
                        if(count>0) {
                            using var buffer=new NativeArray<float>(count,Allocator.Temp);
                            if(!AudioRenderer.Render(buffer)) throw new InvalidOperationException("Audio render failed");
                            for(int i=0;i<count;i++)power+=buffer[i]*buffer[i];
                            samples+=count;
                            var raw=buffer.Reinterpret<byte>(4).ToArray();
                            pcm.Write(raw,0,raw.Length);
                        }
                    }
                    if(frame%120==0)Debug.Log($"FEEL REEL frame={frame} audio={samples}");
                }
            } finally {
                if(recording)AudioRenderer.Stop();
                mix.Played-=LogCue;
            }
            Debug.Log(FormattableString.Invariant($"FEEL REEL complete frames={frame} samples={samples} rms={Math.Sqrt(power/Math.Max(1,samples)):F6}"));
        }
    }
}
