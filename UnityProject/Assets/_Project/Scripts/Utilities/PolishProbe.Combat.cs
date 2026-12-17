using System;
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace StarRush
{
    public sealed partial class PolishProbe
    {
        // Control values enter the same step, ability and emitter code as human input.
        // No target health, scores or ability clocks are written by this driver.
        TrainingBot tracked;
        void Track(TrainingBot target,float response=.38f)
        {
            Vector3 euler=Quaternion.LookRotation(target.Center-Camera.main.transform.position).eulerAngles;
            look=Vector2.ClampMagnitude(new Vector2(Mathf.DeltaAngle(view.yaw,euler.y),-Mathf.DeltaAngle(view.pitch,euler.x))*response,5.7f);
        }
        void Follow(bool strafe,int tick,int hz)
        {
            var g=runner.Gear;
            float t=tick/(float)hz;
            if(tracked==null || !tracked.Ready || tick%(3*hz)==0) {
                tracked=null;
                int start=tick/(3*hz);
                for(int i=0;i<g.Bots.Length;i++) {
                    var candidate=g.Bots[(i+start)%g.Bots.Length];
                    if(candidate.Ready && candidate.Kind!=RobotKind.Beacon){tracked=candidate;break;}
                }
            }
            if(tracked!=null) Track(tracked);
            if(strafe) {
                // Short lateral runs, deliberate changes of direction and jumps. All movement goes through the motor.
                var pos=runner.transform.position;
                float targetZ=-2.5f+2.45f*Mathf.Sin(t*.94f);
                float targetX=-19.2f-1.53f*Mathf.Cos(t*.71f);
                Vector3 v=Quaternion.Euler(0,-view.yaw,0)*new Vector3(targetX-pos.x,0,targetZ-pos.z);
                axis=Vector2.ClampMagnitude(new Vector2(v.x,v.z)*1.93f,1);
                walk=t%9<2.35f;
                sprint=t%9>6;
                aim=g.Zoom=t%8<4.7f;
                jump=tick%(hz*9)==hz*5;
                dodge=tick%(hz*11)==hz*8 && runner.Grounded;
                if(tick%(hz*15)==hz*2)runner.UseSkill(0);
                if(g.Round.NextWave<1.4f && runner.ERemaining==0)runner.UseSkill(1);
                int pick=tick/(hz*7)%3;
                if(pick!=g.Slot)g.Select=pick;
            }
            g.Trigger=tracked!=null && g.Energy>0 && (g.Locked || (strafe && tick%hz<3));
            if(g.Energy==0 && g.Reload==0)g.Refill=true;
        }
        // Extra side inspection of the live rig. Only the diagnostic camera changes,
        // outside both recordings and outside the measured trials.
        void InspectGrip(string file)
        {
            var cam=Camera.main;
            var old=cam.transform.position;var rot=cam.transform.rotation;float fov=cam.fieldOfView;
            var pivot=runner.transform.position+Vector3.up*1.13f+runner.body.transform.forward*.19f;
            try {
                cam.transform.position=pivot+runner.body.transform.right*1.62f+runner.body.transform.forward*1.12f+Vector3.up*.19f;
                cam.transform.LookAt(pivot);cam.fieldOfView=46;
                Capture(file);
            } finally { cam.transform.SetPositionAndRotation(old,rot);cam.fieldOfView=fov; }
        }
        IEnumerator CheckCombat()
        {
            var g=runner.Gear;
            var mix=GameAudioManager.Current;
            var hud=FindFirstObjectByType<LeagueUI>();
            const int hz=60;
            Time.captureFramerate=hz;
            yield return Frames(20);
            var kit=runner.Abilities;
            void Begin(Drill next)
            {
                g.Trigger=g.Zoom=walk=sprint=jump=dodge=aim=false;
                axis=look=Vector2.zero;
                TrainingRound.Choice=next;
                tracked=null;
                if(LeagueUI.Blocked)hud.ReplayRound();else runner.Course.Replay();
            }
            Begin(Drill.Ten);
            g.Trigger=true;runner.UseSkill(0);axis=F;
            yield return Frames(45);
            Expect(g.Shots==0 && g.Round.Uses==0 && g.Round.Countdown>0 && runner.Velocity.sqrMagnitude<.01f,"Countdown blocks actions");
            Capture("Countdown.png");
            g.Trigger=false;axis=Vector2.zero;
            yield return Frames(145);
            Expect(g.Round.Running && runner.body.rig.layerCount==3 && runner.body.rig.GetLayerWeight(2)>.9f,"Equipment layer ready");
            for(int slot=0;slot<3;slot++) {
                g.Select=slot;
                yield return Frames(30);
                var bot=g.Bots[0];
                for(int n=0;n<40;n++){Track(bot);yield return null;}
                InspectGrip("Grip-"+g.Spec.Model+".png");
                int before=g.Hits,energy=g.Energy;
                g.Trigger=true;
                yield return Frames(3);
                g.Trigger=false;
                Expect(g.Hits==before+1 && g.Energy==energy-1 && g.Slot==slot &&
                    g.ReachError<.022f && mix.Count(g.Spec.Sound)>0,"Emission "+g.Spec.Title+" error="+g.ReachError+"m");
                Capture(g.Spec.Model+".png");
                g.Refill=true;
                yield return Frames(29);
                Expect(g.Reload>0,"Charging "+slot);
                if(slot==0)Capture("Recharge.png");
                yield return Frames(75);
                Expect(g.Reload==0 && g.Energy==g.Spec.Capacity,"Restored energy "+slot);
                if(!bot.Ready)yield return Frames(170);
            }
            // Real mesh raycast in front of Pip, also off-axis shots and empty feedback.
            var blocker=new GameObject("QA Occluder");
            blocker.AddComponent<BoxCollider>().size=new Vector3(.4f,6,7);
            blocker.transform.position=new Vector3(-17,1,-2.5f);
            Physics.SyncTransforms();
            int safe=g.Hits;
            g.Trigger=true;yield return Frames(195);
            Expect(g.Hits==safe && g.Energy==0 && mix.Count(Cue.Dry)>0 && g.Impact.x<-17,"Cover intercept, energy exhaustion, dry cue");
            g.Trigger=false;Destroy(blocker);
            g.Refill=true;yield return Frames(75);
            Begin(Drill.Free);
            yield return Frames(42);
            float maxError=0,ankle=0;
            int directions=0;
            foreach(var input in new[]{F,F+R,R,B+R,B,B+L,L,F+L}) {
                axis=input.normalized;
                for(int j=0;j<28;j++) {
                    yield return null;
                    maxError=Mathf.Max(maxError,g.ReachError);ankle=Mathf.Max(ankle,runner.body.FootError);
                }
                if(runner.Velocity.magnitude>3)directions++;
            }
            Expect(directions==8 && maxError<.035f,"Eight equipped directions="+directions+" max arm="+maxError+" ankle="+ankle);
            axis=Vector2.zero;yield return Frames(20);
            axis=F;sprint=true;jump=true;
            int clipped=0;float minDistance=10,maxArm=0;
            for(int t=0;t<100;t++) {
                if(t==59) {axis=R;dodge=true;}
                yield return null;
                var offset=g.Socket.position-runner.transform.position;
                float clearance=Vector3.ProjectOnPlane(offset,Vector3.up).magnitude;
                minDistance=Mathf.Min(minDistance,clearance);
                maxArm=Mathf.Max(maxArm,g.ReachError);
                if(clearance<.205f || g.ReachError>.045f)clipped++;
            }
            Expect(clipped==0,$"Grip clearance sprint jump dodge min={minDistance:F3} maxArm={maxArm:F4} bad frames={clipped}");
            axis=Vector2.zero;sprint=false;yield return Frames(20);
            runner.React(84);
            yield return Frames(5);
            Expect(runner.body.rig.GetLayerWeight(1)>.25f,"Hit overlay");
            runner.React(200);
            yield return Frames(12);
            Expect(runner.IsDown && runner.body.State=="Knockout","Knockout");
            yield return Frames(90);
            Expect(!runner.IsDown && runner.Health==1 && g.ReachError<.04f,"Respawn and grip");
            foreach(var kind in new[]{Drill.Link,Drill.Ten,Drill.Slide,Drill.Stars,Drill.Score}) {
                Begin(kind);
                Time.captureFramerate=30;
                yield return Frames(95);
                var round=g.Round;
                int limit=kind==Drill.Score?1900:1500;
                bool sawReady=false,sawProtected=false,sawRecharge=false;
                for(int frame=0;frame<limit && !round.Ended;frame++) {
                    if(kind==Drill.Stars) {
                        var c=runner.Course;
                        var target=c.Next<2?new Vector3(-8,0,-2):c.Next==2?new Vector3(-6,0,3):c.Next==3?new Vector3(-5,0,10):
                            c.Next==4?new Vector3(3,0,10):new Vector3(11,0,10);
                        var d=target-runner.transform.position;
                        axis=Vector2.ClampMagnitude(new Vector2(-d.z,d.x),1);
                    } else if(kind==Drill.Link) {
                        if(frame==12)runner.UseSkill(0);
                        if(frame==46)runner.UseSkill(1);
                        dodge=frame==57;
                    } else {
                        if(kind==Drill.Score && frame==90)runner.UseSkill(1);
                        Follow(false,frame,30);
                    }
                    yield return null;
                    if(kind==Drill.Score || kind==Drill.Link) {
                        // In Player, the formatted TMP backing string is materialized
                        // only on the first read after SetText. Sample it once per frame.
                        string displayed=hud.WarningText;
                        sawReady|=displayed.StartsWith("Nhấn E",StringComparison.Ordinal);
                        sawProtected|=displayed.StartsWith("Đã có khiên",StringComparison.Ordinal);
                        sawRecharge|=displayed.StartsWith("Khiên đang hồi",StringComparison.Ordinal);
                        if(kind==Drill.Link && frame==87)Capture("Guarded.png");
                        if(kind==Drill.Score && frame==325)Capture("Recovering.png");
                        if(kind==Drill.Score && frame==570)Capture("Ready.png");
                    }
                }
                if(kind==Drill.Link)Expect(sawProtected && !sawReady,$"Barrier covers pulse protected={sawProtected} ready={sawReady}");
                if(kind==Drill.Score)Expect(sawReady && sawRecharge,$"Wave prompts ready={sawReady} charging={sawRecharge}");
                yield return Frames(10);
                Expect(round.Ended && LeagueUI.Blocked && round.Score>0 && round.Record>=round.Score &&
                    (kind!=Drill.Link || round.Guards>0 && round.Linked) &&
                    (kind!=Drill.Stars || runner.Course.Collected>=6) && (kind!=Drill.Slide || round.Sliders==6) &&
                    (kind!=Drill.Ten || g.Completed==10) && (kind!=Drill.Score || round.TimePlayed==60),
                    $"Round {kind} ended={round.Ended} score={round.Score} hits={g.Hits}/{g.Shots} targets={g.Completed} moving={round.Sliders} stars={runner.Course.Collected} peak={round.Peak} guards={round.Guards} elapsed={round.TimePlayed:F2}");
                Capture("Result-"+kind+".png");
            }
            Begin(Drill.Score);yield return Frames(12);
            Expect(!LeagueUI.Blocked && g.Shots+g.Completed+g.Round.Score==0 && g.Round.Countdown>0,"Replay from results");
        }

        // A separate short route for the feature reel. The full endurance run
        // never uses this sequence and never calls Place, Replay or Travel.
        void ShowcaseControls(int frame,int hz)
        {
            var g=runner.Gear;
            float t=frame/(float)hz;
            int index=t<5?0:t<10?1:t<15?2:t<18?3:t<24?1:0;
            int slot=t<6?0:t<12?1:t<18?2:0;
            if(g.Slot!=slot)g.Select=slot;
            var bot=g.Bots[index];
            Track(bot,.31f);
            aim=g.Zoom=t%6<3.8f;
            axis=t<1.25f?Vector2.zero:t<2.3f?R:t<4?L:t<5?R:t<6?F:t<7?B:t<9?L:t<11?R:
                 t<12.7f?F:t<14.5f?B:t<18?Vector2.zero:t<19?L:t<20?R:t<21?F:t<23?B:t<25?R:t<27?L:F;
            walk=t<12.7f || t>20;
            g.Trigger=t>.41f && t%6<4.29f && bot.Ready && g.Energy>0;
            if(frame==39 || frame==425)runner.UseSkill(0);
            if(frame==58 || frame==508)runner.UseSkill(1);
            dodge=frame==102 || frame==411 || frame==620;
            jump=frame==197 || frame==467;
        }
        IEnumerator Demo(bool continuous)
        {
            const int hz=24;
            Time.captureFramerate=hz;
            Application.targetFrameRate=-1;
            var g=runner.Gear;
            int moves=runner.MovesBetweenStations,reset=0,frame=0,active=0,ending=0,shots=0;
            runner.Abilities.OnReset+=()=>reset++;
            var start=runner.transform.position;
            float path=0,maxStep=0;
            int frequency=AudioSettings.outputSampleRate;
            int channels=AudioSettings.speakerMode==AudioSpeakerMode.Mono?1:2;
            bool recording=AudioRenderer.Start();
            Debug.Log($"FEEL AUDIO capture={recording} rate={frequency} channels={channels}");
            using var pcm=File.Create("SkyPark.f32");
            using var trace=File.CreateText("motion.csv");
            trace.WriteLine("frame,x,y,z,Q,E,dodge,slot,shots,hits,completed,points,activeSeconds");
            try {
                for(;frame<(continuous?107:34)*hz;frame++) {
                    if(g.Round.Running) {
                        if(continuous)Follow(true,active,hz);
                        else ShowcaseControls(active,hz);
                        if(active%(hz*7)==hz*5 && g.Energy<g.Spec.Capacity)g.Refill=true;
                        active++;
                    }
                    yield return null;
                    var p=runner.transform.position;
                    float d=Vector3.Distance(start,p);
                    path+=d;maxStep=Mathf.Max(d,maxStep);start=p;
                    trace.WriteLine(FormattableString.Invariant($"{frame},{p.x:F4},{p.y:F4},{p.z:F4},{runner.QRemaining:F3},{runner.ERemaining:F3},{runner.DodgeRemaining:F3},{g.Slot},{g.Shots},{g.Hits},{g.Completed},{g.Round.Score},{g.Round.TimePlayed:F4}"));
                    Capture(frame.ToString("D4")+".jpg");
                    if(recording) {
                        int count=AudioRenderer.GetSampleCountForCaptureFrame()*channels;
                        if(count>0) {
                            using var buf=new NativeArray<float>(count,Allocator.Temp);
                            if(!AudioRenderer.Render(buf))throw new InvalidOperationException("Mixer render failed");
                            var raw=buf.Reinterpret<byte>(4).ToArray();pcm.Write(raw,0,raw.Length);
                        }
                    }
                    if(frame%240==0)Debug.Log($"COMBAT frame={frame} t={g.Round.TimePlayed} hits={g.Hits} shots={g.Shots} resets={reset}");
                    shots=g.Shots;
                    if(g.Round.Ended && ++ending==42) {frame++;break;}
                }
            } finally {
                if(recording)AudioRenderer.Stop();
            }
            Expect(reset==0 && moves==runner.MovesBetweenStations && maxStep<.85f && path>8 && g.Hits>0 &&
                (!continuous || active>=90*hz && g.Round.Ended),"No reset, warp or cut. Moves="+(runner.MovesBetweenStations-moves)+" resets="+reset+
                " maxStep="+maxStep+" path="+path+" active="+active+" shots="+shots+" hits="+g.Hits+" score="+g.Round.Score);
            Debug.Log($"FEEL REEL complete frames={frame} active={active}");
        }
    }
}
