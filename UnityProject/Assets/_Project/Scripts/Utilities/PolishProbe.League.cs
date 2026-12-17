using System;
using System.IO;
using System.Collections;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace StarRush
{
    public sealed partial class PolishProbe
    {
        int reelFrame,audioRate;
        FileStream soundStream;
        void ReadFrame()
        {
            Capture((reelFrame++).ToString("D4")+".jpg");
            int count=AudioRenderer.GetSampleCountForCaptureFrame()*2;
            if(count==0)return;
            using var pcm=new NativeArray<float>(count,Allocator.Temp);
            if(!AudioRenderer.Render(pcm))throw new Exception("Mixer capture failed");
            byte[] bytes=pcm.Reinterpret<byte>(4).ToArray();
            soundStream.Write(bytes,0,bytes.Length);
        }
        IEnumerator EnterClass(int id,int sex,bool team,bool film)
        {
            axis=look=Vector2.zero;jump=swap=aim=sprint=dodge=walk=false;
            TrainingRound.Choice=team?Drill.Match:Drill.Free;
            var ui=FindFirstObjectByType<LeagueUI>();
            ui.ChooseLook(id,sex);if(team)ui.PreviewTeam();
            yield return Frames(13);
            var lookKey=LeagueRoster.Current.Key;
            Expect(LeagueRoster.Profile.Id==(Hero)id && LeagueRoster.Current.Female==(sex==1),"Preview "+lookKey);
            if(!film)Capture("Lobby-"+lookKey+".png",Screen.width,Screen.height);
            SceneManager.LoadScene("GameplayTest");
            yield return null;
            runner=FindFirstObjectByType<ParkRunner>();
            view=runner.focus.GetComponent<ShoulderView>();
            Application.targetFrameRate=-1;
            yield return Frames(26);
            Expect(runner.Unit.Id==(Hero)id && runner.body.Look.Key==lookKey && runner.Unit.Clock[3].Remaining>60 &&
                !runner.Unit.Ultimate,"Entry "+lookKey);
            while(!runner.Gear.Round.Running)yield return null;
        }
        IEnumerator Return()
        {
            runner=null;view=null;axis=look=Vector2.zero;
            SceneManager.LoadScene("MainLobby");
            yield return null;
            yield return Frames(10);
            Expect(FindFirstObjectByType<LeagueStudio>() && !FindFirstObjectByType<ParkRunner>() && !AudioListener.pause,"Back to studio");
        }
        IEnumerator ClassTrial(bool film)
        {
            const int hz=24;
            Time.captureFramerate=hz;
            if(film) {
                audioRate=AudioSettings.outputSampleRate;
                if(AudioSettings.speakerMode!=AudioSpeakerMode.Stereo || !AudioRenderer.Start())throw new Exception("Stereo");
                Debug.Log($"FEEL AUDIO capture=True rate={audioRate} channels=2");
                soundStream=File.Create("SkyPark.f32");
            }
            try {
                for(int hero=0;hero<5;hero++) {
                    string prior=null;
                    for(int sex=0;sex<(film?1:2);sex++) {
                        yield return EnterClass(hero,film?hero%2:sex,false,film);
                        var g=runner.Gear;var u=runner.Unit;
                        string key=runner.body.Look.Key;
                        if(!film) {
                            axis=F;yield return Frames(12);axis=(F+R).normalized;
                            jump=true;
                            float peak=0;
                            for(int j=0;j<24;j++) {
                                if(j==10 || j==19)swap=true;
                                aim=j>6 && j<18;
                                peak=Mathf.Max(peak,runner.transform.position.y);
                                yield return null;
                            }
                            var end=runner.transform.position;
                            var capsule=runner.GetComponent<CharacterController>();
                            string signature=$"{capsule.radius:F4}/{capsule.height:F4}/{capsule.center:F3}/{end.x:F3}/{end.y:F3}/{end.z:F3}/{peak:F3}/{u.Def.Range}/{view.yaw:F3}";
                            if(sex==0)prior=signature;
                            else Expect(prior==signature,"Same movement "+key+" "+signature+" / "+prior);
                            axis=Vector2.zero;aim=false;
                            runner.Course.Replay();yield return Frames(30);
                            Capture(key+"-Start.png",Screen.width,Screen.height);
                        }
                        // QA only. Advance F before recording the class segment. No retail cheat keys.
                        u.Clock.Tick(95);
                        float wrist=0;int first=-1;int seen=0;
                        var origin=Vector3.zero;
                        for(int i=0;i<(film?216:168);i++) {
                            var bot=g.Bots[hero==4 && i>=40 && i<117?2:hero==3 && i>95?1:0];
                            if(bot.Ready)Track(bot,.56f);
                            g.Zoom=aim=hero==4?i>=45 && i<115:hero==2?i>118 && i<155:hero==3?i<67 || i>125:i>10 && i<90;
                            g.Trigger=hero==1?(i%44<35 && i>18):hero==3?i==41 || i==84 || i==159 || i==205:
                                hero==4?i>18 && (i<40 || i>120):i>21 && i<190;
                            if(hero==1 && i==26)jump=true;
                            if(i==(hero==1?32:hero==3?74:18))runner.UseSkill(0);
                            if(i==(hero==1?62:hero==2?32:hero==4?53:24))runner.UseSkill(1);
                            if(i==(hero==3?28:hero==1?97:hero==4?78:47))runner.UseSkill(3);
                            if(i>120 && i<153 && hero!=2)axis=i<137?L:R;else axis=Vector2.zero;
                            if(i==138 && hero==0)g.Refill=true;
                            if(i==164 && hero==2)jump=true;
                            if(i==178)dodge=true;
                            yield return null;
                            if(g.Hits>0 && first<0){first=i;origin=g.Origin;}
                            if(g.Locked)seen++;
                            wrist=Mathf.Max(wrist,g.ReachError);
                            if(film)ReadFrame();
                            else if(i==36 || i==66 || i==107 || i==146)Capture(key+"-"+i+".png",Screen.width,Screen.height);
                        }
                        string result=$"{key} Q={u.Clock[0].Uses} E={u.Clock[1].Uses} F={u.Clock[3].Uses} hit={g.Hits}/{g.Shots} damage={u.TotalDealt:F2} healing={u.EffectiveHeal:F2} wrist={wrist:F4} first={first} origin={origin:F3} focus={seen}";
                        Debug.Log("FEEL CLASS "+result);
                        Expect(u.Clock[0].Uses>0 && u.Clock[1].Uses>0 && u.Clock[3].Uses>0 && u.TotalDealt>0 &&
                            (hero!=4 || u.EffectiveHeal>0),result);
                        if(!film) {
                            string signature=$"{first}/{origin:F3}/{u.TotalDealt:F1}/{u.Clock[3].Remaining:F2}/{u.Clock[0].Remaining:F2}/{u.Clock[1].Remaining:F2}/{g.Impact:F3}";
                            if(sex==0)combatSignature=signature;
                            else Expect(signature==combatSignature,"Same combat "+key+" "+signature+" / "+combatSignature);
                        }
                        yield return Return();
                    }
                }
                if(film)yield return MatchTest(true);
            } finally {
                if(film) {AudioRenderer.Stop();soundStream.Dispose();Debug.Log("FEEL REEL complete frames="+reelFrame);}
                LeagueRoster.Pick(0,0);
            }
        }
        string combatSignature;
        IEnumerator MatchTest(bool film)
        {
            Time.captureFramerate=film?24:60;
            LeagueTactics.Lineup=0;
            yield return EnterClass(0,0,true,film);
            var g=runner.Gear;
            var team=g.Match.Team;
            var cam=Camera.main;
            Expect(team.Length==10 && team[0]==runner.Unit,"Two teams");
            if(!film) {
                var pipe=(UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
                surface=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
                surface.antiAliasing=pipe.msaaSampleCount;surface.Create();
                var canvas=Array.Find(FindObjectsByType<Canvas>(FindObjectsSortMode.None),c=>c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay);
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=.5f;
                cam.targetTexture=surface;benchmarkCam=cam;
                QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
                yield return Frames(12);
            }
            int uses=0;
            if(!film) {
                g.Match.StressFormation();
                foreach(var u in team) {
                    u.Clock.Tick(100);
                    foreach(var victim in team)if(u.Enemy(victim) && u.Visible(victim)) {u.Target=victim;break;}
                    if(u.Cast(3))uses++;
                    else Debug.Log("FIVE refusal "+u.Id+" "+u.Point+" target="+u.Target?.Point);
                }
                Expect(uses==10,"Simultaneous F "+uses);
            }
            const int n=320;
            var times=new double[n];
            double last=Time.realtimeSinceStartupAsDouble,total=0;
            int drawn=rendered;
            for(int tick=0;tick<(film?264:n);tick++) {
                Fighter nearest=null;
                float min=float.MaxValue;
                foreach(var b in team)if(team[0].Enemy(b) && b.SeenBy(team[0]) && team[0].Visible(b)) {
                    float d=(b.Point-team[0].Point).sqrMagnitude;
                    if(d<min){nearest=b;min=d;}
                }
                if(nearest!=null) {
                    var angle=Quaternion.LookRotation(nearest.Point-cam.transform.position).eulerAngles;
                    look=Vector2.ClampMagnitude(new Vector2(Mathf.DeltaAngle(view.yaw,angle.y),-Mathf.DeltaAngle(view.pitch,angle.x))*.56f,6);
                }
                axis=tick<36?F:tick%96<48?L*.48f:R*.48f;
                if(tick==3)runner.UseSkill(1);
                if(tick==27)runner.UseSkill(0);
                g.Trigger=true;g.Refill=g.Energy==0;
                yield return null;
                if(film)ReadFrame();
                else {
                    double now=Time.realtimeSinceStartupAsDouble;
                    times[tick]=(now-last)*1000;total+=times[tick];last=now;
                }
            }
            axis=Vector2.zero;g.Trigger=false;
            if(!film) {
                int count=rendered-drawn;
                cam.targetTexture=null;benchmarkCam=null;
                var root=Array.Find(FindObjectsByType<Canvas>(FindObjectsSortMode.None),c=>c.isRootCanvas);
                root.renderMode=RenderMode.ScreenSpaceOverlay;surface.Release();Destroy(surface);surface=null;
                using(var file=File.CreateText("frames.csv")) {
                    file.WriteLine("frame,ms");
                    for(int i=0;i<n;i++)file.WriteLine(FormattableString.Invariant($"{i},{times[i]:F5}"));
                }
                Array.Sort(times);
                Debug.Log(FormattableString.Invariant($"FEEL MATCH F={uses} frames={count} fps={n*1000/total:F2} p95={times[303]:F2} p99={times[316]:F2}"));
                Expect(count==n,"Rendered frames "+count);
                yield return Frames(3);Capture("Match.png",Screen.width,Screen.height);
                Time.captureFramerate=30;int timeout=9200;
                while(!g.Round.Ended && timeout-->0)yield return null;
                yield return Frames(3);Capture("Result.png",Screen.width,Screen.height);
                Expect(g.Round.Ended && g.Match.Score(0)+g.Match.Score(1)>0,"Team score "+g.Match.Score(0)+" vs "+g.Match.Score(1));
                var ui=FindFirstObjectByType<LeagueUI>();
                var ledger=g.Match.Ledger;
                int blue=0,red=0;
                foreach(var e in ledger.Log)if(e.Killer>=0){if(e.Killer<5)blue++;else red++;}
                Expect(ledger.Ended && blue==ledger.Score(0) && red==ledger.Score(1),"Reconcile "+ledger.Log.Count);
                ui.ReplayRound();yield return Frames(3);
                Expect(g.Match.Score(0)+g.Match.Score(1)==0 && g.Round.Countdown>0 && !team[0].Ultimate,"Score reset");
                yield return Frames(96);
                Expect(!runner.QueueClass(Hero.Pixie),"No live switch");
                team[0].Receive(1000,Vector3.back);
                Expect(runner.QueueClass(Hero.Pixie) && !team[0].Alive,"KO selection");
                yield return Frames(4);Capture("Respawn.png",Screen.width,Screen.height);
                yield return Frames(94);
                Expect(team[0]==runner.Unit && team[0].Alive && team[0].Id==Hero.Pixie &&
                    runner.body.Look.Class.Id==Hero.Pixie && g.Spec.Model=="Starbow" && team[0].Clock[3].Remaining>79,
                    "Respawn class, rig, gear and F cooldown");
                Capture("Replace.png",Screen.width,Screen.height);
                for(int loop=0;loop<2;loop++) {
                    team[0].Protection=0;
                    team[0].Receive(1000,Vector3.back);
                    ui.TestTab();
                    float t=g.Round.TimePlayed,cd=team[0].Clock[3].Remaining,ko=runner.RespawnTime;
                    yield return Frames(12);
                    Expect(ko==runner.RespawnTime && cd==team[0].Clock[3].Remaining && g.Round.TimePlayed==t,"Paused "+loop);
                    ui.TestClose();ui.TestRestart();yield return Frames(5);
                    if(loop==0){ui.TestClose();Expect(g.Round.Countdown==0,"F5 cancel");ui.TestRestart();}
                    ui.ReplayRound();yield return Frames(96);
                    Expect(ledger.Log.Count==0 && !runner.IsDown && g.Round.Running,"Replay "+(loop+2));
                }
                yield return Return();yield return EnterClass(0,0,false,false);
                Expect(runner.Gear.Match==null && runner.Gear.Round.Free && runner.Unit.Protection==0,"No team state in practice");
                LeagueRoster.Pick(0,0);
            }
            yield return Return();
        }
    }
}
