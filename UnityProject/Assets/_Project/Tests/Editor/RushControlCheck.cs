// In the Editor, open a clean Boot scene and choose Star Rush > Test controls.
// Devices live inside Unity only. Never send OS input or save the Play Mode scene.
using System;
using System.Collections;
using StarRush;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class RushControlCheck
{
    const string Token = "StarRush.Controls.Requested";
    const string Prefix = "STAR_RUSH_INPUT ";
    static Keyboard keyboard;
    static Mouse mouse;
    static InputSettings original, testSettings;
    static bool wasBackground;
    static HideFlags originalFlags;
    static IEnumerator routine;
    static double deadline;
    static int frame;

    // Batchmode must stay open until the last Play Mode update. Do not pass -quit.
    public static void Batch()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Use the menu in interactive mode.");
        // Let editor startup and its search index initialization finish before the Play Mode reload.
        deadline = EditorApplication.timeSinceStartup + 2;
        EditorApplication.update += StartBatch;
    }

    static void StartBatch()
    {
        if (EditorApplication.timeSinceStartup < deadline || EditorApplication.isUpdating || EditorApplication.isCompiling) return;
        EditorApplication.update -= StartBatch;
        try {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity", OpenSceneMode.Single);
            Run();
        } catch (Exception ex) {
            Debug.LogError(Prefix + "FAIL startup " + ex.Message);
            EditorApplication.Exit(8);
        }
    }

    static RushControlCheck()
    {
        EditorApplication.playModeStateChanged += Phase;
    }

    [MenuItem("Star Rush/Test controls")]
    public static void Run()
    {
        var current = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            SceneManager.sceneCount != 1 || current.isDirty || current.path != "Assets/_Project/Scenes/Boot.unity")
            throw new InvalidOperationException("Open only the saved Boot scene in Edit Mode.");
        SessionState.SetBool(Token, true);
        EditorApplication.EnterPlaymode();
    }

    static void Phase(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.EnteredEditMode || change == PlayModeStateChange.ExitingPlayMode) {
            SessionState.EraseBool(Token);
            Cleanup();
        }
        if (change != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Token, false)) return;
        SessionState.EraseBool(Token);
        frame = -1;
        deadline = EditorApplication.timeSinceStartup + 95;
        routine = Test();
        EditorApplication.update += Tick;
    }

    static void Cleanup()
    {
        EditorApplication.update -= Tick;
        routine = null;
        if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
        if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
        keyboard = null;
        mouse = null;
        if (testSettings != null) {
            if (original != null) {
                InputSystem.settings = original;
                original.hideFlags = originalFlags;
                Object.DestroyImmediate(testSettings);
            }
            testSettings = null;
            Application.runInBackground = wasBackground;
        }
    }

    static void Tick()
    {
        if (!EditorApplication.isPlaying) { Cleanup(); return; }
        int status = 0;
        try {
            if (EditorApplication.timeSinceStartup > deadline)
                throw new TimeoutException("Timed out in " + SceneManager.GetActiveScene().name);
            if (frame == Time.frameCount) return;
            frame = Time.frameCount;
            if (routine.MoveNext()) return;
        } catch (Exception ex) {
            Debug.LogError(Prefix + "FAIL " + ex.Message);
            status = 7;
        }
        try { Cleanup(); }
        catch (Exception ex) {
            Debug.LogError(Prefix + "FAIL cleanup " + ex.Message);
            status = 9;
        }
        if (status == 0) Debug.Log(Prefix + "PASS");
        if (Application.isBatchMode) { EditorApplication.Exit(status); return; }
        EditorApplication.ExitPlaymode();
    }

    static void Check(bool ok, string result)
    {
        if (!ok) throw new Exception(result);
        Debug.Log(Prefix + result);
    }
    static void Press(params Key[] keys)
    {
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
    }

    static void Click(string id)
    {
        Canvas.ForceUpdateCanvases();
        var b=Object.FindObjectsByType<LeagueButton>(FindObjectsSortMode.None).First(btn=>btn.name==id);
        var rect=(RectTransform)b.transform;
        var p=new PointerEventData(EventSystem.current) {
            position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center)),
            button=PointerEventData.InputButton.Left
        };
        var hits=new List<RaycastResult>();
        EventSystem.current.RaycastAll(p,hits);
        Check(hits.Count>0 && hits[0].gameObject.GetComponentInParent<LeagueButton>()==b,"Hit test "+id);
        ExecuteEvents.Execute(b.gameObject,p,ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(b.gameObject,p,ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(b.gameObject,p,ExecuteEvents.pointerClickHandler);
    }
    static IEnumerator Test()
    {
        Debug.Log(Prefix + "BEGIN " + Application.unityVersion);
        if (Application.isBatchMode) {
            // A headless Editor has no focused Game View. Use a temporary settings
            // copy to route the virtual device events through the player update.
            wasBackground = Application.runInBackground;
            Application.runInBackground = true;
            original = InputSystem.settings;
            originalFlags = original.hideFlags;
            original.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            testSettings = Object.Instantiate(original);
            testSettings.hideFlags = HideFlags.HideAndDontSave;
            testSettings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            testSettings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings = testSettings;
        }
        keyboard = InputSystem.AddDevice<Keyboard>();
        mouse = InputSystem.AddDevice<Mouse>();
        while (SceneManager.GetActiveScene().name == "Boot") yield return null;
        float until = Time.unscaledTime + .55f;
        while (Time.unscaledTime < until) yield return null;
        Check(SceneManager.GetActiveScene().name == "MainLobby", "Boot -> MainLobby");
        var studio=Object.FindFirstObjectByType<LeagueStudio>();
        Check(studio && studio.model && studio.model.GetComponent<NovaMotion>().rig.isInitialized,
            "MainLobby animated Nova");
        var picker=Object.FindFirstObjectByType<LeagueUI>();
        var roster=new Hero[5];
        Check(LeagueRoster.Accept(roster,1,new AppearanceDefinition(0,1)) &&
            !LeagueRoster.Accept(roster,2,new AppearanceDefinition(0,0)) &&
            LeagueRoster.Accept(roster,2,new AppearanceDefinition(1,1)) &&
            !LeagueRoster.Accept(roster,5,new AppearanceDefinition(2,0)),"Lineup 2+3 and capacity");
        Check(new AppearanceDefinition(90,47).Key=="NovaM","Old or invalid ID");
        if(Application.isBatchMode) {
            for(int i=0;i<5;i++)for(int j=0;j<2;j++) {
                picker.ChooseLook(i,j);
                yield return null;
                LeagueRoster.Load();
                var actor=studio.model.GetComponent<NovaMotion>();
                Check(LeagueRoster.Current.Key==actor.Look.Key && actor.Look.Portrait &&
                    actor.rig.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh.vertexCount>5000 &&
                    LeagueRoster.Current.Class==ClassDefinition.Get(i) && LeagueRoster.Current.Female==(j==1),
                    "Saved and rigged "+actor.Look.Key);
            }
            picker.ChooseLook(0);yield return null;
            Check(LeagueRoster.Current.Key=="NovaF","Independent looks");
            picker.ChooseLook(0,0);yield return null;
        }
        Click("Bứt phá");
        yield return null;
        Check(TrainingRound.Choice==Drill.Score,"Round selection");
        Click("Tự do");yield return null;
        Check(TrainingRound.Choice==Drill.Free,"Free mode selected");
        int originalOutfit=LeagueUI.Outfit;
        Click("Đổi màu trang phục Nova");
        yield return null;
        Check(LeagueUI.Previewing,"Preview opened");
        Click("Hồng đào");
        yield return null;
        Check(LeagueUI.Outfit==1,"Pink preview");
        Click("Đóng  /  Esc");
        yield return null;
        Check(LeagueUI.Outfit==originalOutfit && !LeagueUI.Blocked,"Cancel restores outfit");
        Click("Cài đặt");
        yield return null;
        Check(LeagueUI.Blocked,"Settings opened");
        Click("Âm thanh và nhạc");
        yield return null;
        Check(GameObject.Find("Volume")!=null,"Mixer settings displayed");
        Click("Quay lại");
        yield return null;
        Click("Đóng  /  Esc");
        yield return null;
        Press(Key.Enter);
        yield return null;
        Press();
        until = Time.unscaledTime + 2;
        while (SceneManager.GetActiveScene().name == "MainLobby" && Time.unscaledTime < until) yield return null;
        Check(SceneManager.GetActiveScene().name == "GameplayTest", "Enter -> GameplayTest");
        until = Time.unscaledTime + .7f;
        while (Time.unscaledTime < until) yield return null;
        var runner = Object.FindFirstObjectByType<ParkRunner>();
        Check(runner && runner.body && runner.body.rig.isInitialized,"GameplayTest animated Nova");
        foreach (string id in new[]{"Match HUD","Match time","Skills and energy","Crosshair"})
            Check(GameObject.Find(id)!=null,"HUD "+id);
        Check(!GameObject.Find("Team scores") && !GameObject.Find("Training gear"),"No placeholder scores or gear");
        Check(Object.FindObjectsByType<TMPro.TextMeshProUGUI>(FindObjectsSortMode.None)
            .Any(t=>t.text=="NOVA" && t.font && t.isActiveAndEnabled),"HUD live labels");
        var gear=runner.Gear;
        until=Time.unscaledTime+2;
        while(gear.Swap>0 && Time.unscaledTime<until)yield return null;
        until=Time.unscaledTime+.8f;
        while(gear.Shots==0 && Time.unscaledTime<until) {
            mouse.MakeCurrent();
            InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));
            yield return null;
        }
        InputSystem.QueueStateEvent(mouse,new MouseState());
        yield return null;yield return null;
        Check(gear.Shots>0 && gear.Energy<gear.Spec.Capacity,$"Primary input spends energy shots={gear.Shots} swap={gear.Swap} blocked={LeagueUI.Blocked} gear={gear.isActiveAndEnabled}");
        Press(Key.R);yield return null;Press();yield return null;yield return null;
        Check(gear.Reload>0 && gear.Shots>0,"R recharges without replay");
        foreach(var key in new[]{Key.Digit2,Key.Digit3,Key.Digit1}) {
            Press(key);yield return null;Press();
            until=Time.unscaledTime+.59f;
            while(Time.unscaledTime<until)yield return null;
            Check(gear.Slot==(key==Key.Digit1?0:key==Key.Digit2?1:2),"Gear "+key);
        }
        Press(Key.F5);yield return null;Press();yield return null;yield return null;
        Check(gear.Shots==0 && gear.Energy==gear.Spec.Capacity,"F5 starts new round");
        var pivot = runner.focus;
        var rig = pivot.GetComponent<ShoulderView>().rig;
        var cam = Camera.main;
        Check(Mathf.Abs(cam.fieldOfView-63)<.1f && Mathf.Abs(rig.CameraDistance-3.42f)<.01f &&
            rig.CameraSide > .99f && rig.AvoidObstacles.Enabled, $"Start FOV={cam.fieldOfView:F1} distance={rig.CameraDistance:F2} side={rig.CameraSide:F2}");
        Press(Key.V);
        yield return null;
        Press();
        until = Time.unscaledTime + .55f;
        while (Time.unscaledTime < until) yield return null;
        var lateral = Vector3.Dot(cam.transform.position - pivot.position, pivot.right);
        Check(rig.CameraSide < .01f && lateral < -.1f, $"V side={rig.CameraSide:F2} offset={lateral:F2}m");
        until = Time.unscaledTime + .65f;
        while (Time.unscaledTime < until) {
            mouse.MakeCurrent();
            InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Right));
            yield return null;
        }
        Check(Mathf.Abs(rig.CameraDistance-2.9f)<.01f, $"Right mouse distance={rig.CameraDistance:F2}m");
        InputSystem.QueueStateEvent(mouse, new MouseState());
        until = Time.unscaledTime + .65f;
        while (Time.unscaledTime < until) yield return null;
        Check(Mathf.Abs(rig.CameraDistance-3.42f)<.01f, $"Released distance={rig.CameraDistance:F2}m");
        // Stand a temporary test wall between the camera and its target.
        var wall = new GameObject("Play Mode camera test only");
        wall.transform.position = Vector3.Lerp(pivot.position, cam.transform.position, .55f);
        wall.transform.rotation = pivot.rotation;
        wall.AddComponent<BoxCollider>().size = new Vector3(5, 6, .25f);
        Physics.SyncTransforms();
        until = Time.unscaledTime + .65f;
        while (Time.unscaledTime < until) yield return null;
        float clearance = Vector3.Dot(cam.transform.position-wall.transform.position, wall.transform.forward);
        Check(clearance>.125f && rig.CurrentObstacle != null, $"Camera stayed in front of wall, clearance from centre={clearance:F2}m");
        Object.Destroy(wall);
        until = Time.unscaledTime + .8f;
        while (Time.unscaledTime < until) yield return null;
        var range = Vector3.Distance(pivot.position,cam.transform.position);
        Check(range>3.2f, $"Camera recovered to range={range:F2}m");
        var start = runner.transform.position;
        until = Time.unscaledTime + .45f;
        while (Time.unscaledTime < until) { Press(Key.W,Key.LeftShift); yield return null; }
        Press();
        yield return null;
        float distance = Vector3.Distance(start, runner.transform.position);
        Check(distance>1.5f, $"Shift+W moved={distance:F2}m");
        start = runner.transform.position;
        Press(Key.W,Key.LeftCtrl);
        yield return null;
        Press();
        until = Time.unscaledTime + .36f;
        while (Time.unscaledTime < until) yield return null;
        distance = Vector3.Distance(start, runner.transform.position);
        Check(distance>1.2f, $"Ctrl+W dodge={distance:F2}m");
        float baseY = runner.transform.position.y, peak = baseY;
        Press(Key.Space);
        yield return null;
        Press();
        until = Time.unscaledTime + 1.25f;
        while (Time.unscaledTime < until) { peak = Mathf.Max(peak,runner.transform.position.y); yield return null; }
        Check(peak-baseY>.6f && Mathf.Abs(baseY-runner.transform.position.y)<.2f, $"Space jump={peak-baseY:F2}m, landed");
        Press(Key.Q,Key.E);
        yield return null;
        Press();
        yield return null;
        Check(runner.QRemaining>12 && runner.ERemaining>8 && runner.Shield>.99f,"Q + E and shield");
        until=Time.unscaledTime+.26f;
        while(Time.unscaledTime<until)yield return null;
        var hud=Object.FindFirstObjectByType<LeagueUI>();
        var fx=runner.Fx;
        var mix=GameAudioManager.Current;
        Check(fx.BarrierVisible && fx.Pool.Count>0 && hud.DurationVisible(0) && hud.DurationVisible(1),"Both effects and HUD timers");
        Check(mix.Count(Cue.Rush)==1 && mix.Count(Cue.Barrier)==1 && mix.Count(Cue.Dodge)==1,"Dispatched three skill sounds");
        float saved=runner.Health;
        runner.React(1);
        Check(fx.RippleAge==0 && saved==runner.Health && mix.Count(Cue.Absorb)==1,"Ripple, shield, absorb cue");
        Press(Key.Q,Key.E);yield return null;
        Press();yield return null;
        Check(runner.Abilities[0].Uses==1 && runner.Abilities[1].Uses==1 && mix.Count(Cue.Reject)==1,"Cooldown rejection throttled");
        foreach(Key key in new[]{Key.Tab,Key.F1}) {
            Press(key);
            yield return null;
            Press();
            yield return null;
            Check(LeagueUI.Blocked,key+" opens panel");
            Press(key);
            yield return null;
            Press();
            yield return null;
            Check(!LeagueUI.Blocked,key+" closes panel");
        }
        Press(Key.Escape);
        yield return null;
        Press();
        yield return null;
        Check(LeagueUI.Blocked,"Esc opens pause");
        float remaining=runner.ERemaining;
        for(int i=0;i<4;i++) yield return null;
        Check(fx.BarrierVisible && runner.ERemaining==remaining && AudioListener.pause,"Pause freezes skill and audio");
        Press(Key.L);
        yield return null;
        Press();
        until = Time.unscaledTime + 2;
        while (SceneManager.GetActiveScene().name == "GameplayTest" && Time.unscaledTime < until) yield return null;
        Check(SceneManager.GetActiveScene().name == "MainLobby", "Esc L -> MainLobby");
        yield return null;
        Check(!fx && !mix && !GameObject.Find("Star Barrier") && !GameObject.Find("Nova echo") && !AudioListener.pause,"No residual effects in lobby");
        Press(Key.Enter); yield return null;
        Press();until=Time.unscaledTime+3;
        while(SceneManager.GetActiveScene().name!="GameplayTest" && Time.unscaledTime<until)yield return null;
        yield return null;yield return null;
        runner=Object.FindFirstObjectByType<ParkRunner>();
        Check(runner && runner.Fx && !runner.Fx.BarrierVisible && runner.QRemaining==0 && runner.ERemaining==0,"Re-entry starts clean");
        if(!Application.isBatchMode)yield break;

        Press(Key.Escape);yield return null;Press();yield return null;
        Press(Key.L);yield return null;Press();
        while(SceneManager.GetActiveScene().name!="MainLobby")yield return null;
        for(int i=0;i<10;i++)yield return null;
        Click("Đấu 5v5");yield return null;
        Click("Đội hình");yield return null;
        Click("Bot   /   Vừa   >");yield return null;
        Check(TrainingRound.Choice==Drill.Match && LeagueTactics.Lineup==1 && ArenaPilot.Difficulty==BotLevel.Hard,"TDM roster / difficulty");
        int priorQuality=QualitySettings.GetQualityLevel();
        RushDisplay.SetQuality(0,false);
        Time.captureFramerate=30;
        Press(Key.Enter);yield return null;Press();
        while(SceneManager.GetActiveScene().name!="GameplayTest")yield return null;
        for(int i=0;i<8;i++)yield return null;
        runner=Object.FindFirstObjectByType<ParkRunner>();
        var g=runner.Gear;
        Check(g.Match.Team.Length==10 && !g.Round.Running && !runner.Unit.Ultimate,"TDM countdown");
        Press(Key.Q);yield return null;Press();yield return null;
        Check(runner.QRemaining==0,"Countdown rejects Q");
        while(!g.Round.Running)yield return null;
        Press(Key.W,Key.Q,Key.E);yield return null;Press();yield return null;
        Check(runner.QRemaining>0 && runner.ERemaining>0 && QualitySettings.GetQualityLevel()==0,"Low / rush and shield");
        Press(Key.F5);yield return null;Press();yield return null;
        Check(LeagueUI.Blocked && g.Round.Running,"F5 confirmation");
        Press(Key.Escape);yield return null;Press();yield return null;
        Check(!LeagueUI.Blocked && runner.QRemaining>0,"F5 cancel preserves cooldown");
        runner.Reposition(new Vector3(-49,-8,0));
        yield return null;yield return null;
        Check(runner.IsDown && g.Match.Ledger.D[0]==1 && g.Match.Score(1)==0,"Unassisted fall");
        Press(Key.Digit2);yield return null;Press();yield return null;
        Press(Key.Tab);yield return null;Press();yield return null;
        float pause=runner.RespawnTime;
        for(int i=0;i<5;i++)yield return null;
        Check(LeagueUI.Blocked && runner.RespawnTime==pause,"TDM Tab holds KO");
        Press(Key.Tab);yield return null;Press();yield return null;
        for(int i=0;i<100 && runner.IsDown;i++)yield return null;
        Check(!runner.IsDown && runner.Unit.Id==Hero.Pixie && runner.Unit.Protection>0,"Keyboard class change and protection");
        Press(Key.F5);yield return null;Press();yield return null;
        Press(Key.Enter);yield return null;Press();yield return null;
        Check(g.Round.Countdown>2 && g.Match.Ledger.Log.Count==0 && !LeagueUI.Blocked,"F5 restart");
        Press(Key.Escape);yield return null;Press();yield return null;
        Press(Key.L);yield return null;Press();
        while(SceneManager.GetActiveScene().name!="MainLobby")yield return null;
        for(int i=0;i<5;i++)yield return null;
        Check(!AudioListener.pause && !Object.FindFirstObjectByType<ParkRunner>(),"TDM to lobby");
        Object.FindFirstObjectByType<LeagueUI>().ChooseLook(0,0);
        TrainingRound.Choice=Drill.Free;ArenaPilot.Difficulty=BotLevel.Normal;LeagueTactics.Lineup=0;
        RushDisplay.SetQuality(priorQuality,false);Time.captureFramerate=0;
    }
}
