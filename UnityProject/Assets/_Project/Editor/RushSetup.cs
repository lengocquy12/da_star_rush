using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using Unity.Cinemachine;
using StarRush;
using Object = UnityEngine.Object;

public static class RushSetup
{
    const string A = "Assets/_Project/";
    static readonly string[] Scenes = {"Boot","MainLobby","GameplayTest"};
    static string FileFor(string scene) => A+"Scenes/"+scene+".unity";
    static T Load<T>(string path) where T : Object
    {
        var obj = AssetDatabase.LoadAssetAtPath<T>(A+path);
        if (!obj) throw new InvalidOperationException("Missing "+path);
        return obj;
    }
    static Camera Begin()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener),typeof(UniversalAdditionalCameraData));
        go.tag="MainCamera";
        Camera cam=go.GetComponent<Camera>();
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.35f,.78f,1);
        cam.nearClipPlane=.075f;
        cam.farClipPlane=160;
        return cam;
    }
    static Transform CanvasRoot()
    {
        var o=new GameObject("Screen",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        o.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=o.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);
        scaler.matchWidthOrHeight=.5f;
        new GameObject("UI input",typeof(EventSystem),typeof(InputSystemUIInputModule));
        return o.transform;
    }
    static T UI<T>(Transform parent,string name,Vector2 min,Vector2 max) where T:Graphic
    {
        var go=new GameObject(name,typeof(RectTransform));
        var r=(RectTransform)go.transform;
        r.SetParent(parent,false);
        r.anchorMin=min; r.anchorMax=max;
        r.offsetMin=r.offsetMax=Vector2.zero;
        var item=go.AddComponent<T>();item.raycastTarget=false;
        return item;
    }
    static void Caption(Transform parent,string label,Vector2 min,Vector2 max,int size)
    {
        var bg=UI<Image>(parent,"Band",min,max);
        bg.color=new Color(.045f,.11f,.28f,.88f);
        var text=UI<Text>(bg.transform,label,Vector2.zero,Vector2.one);
        text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=size;
        text.fontStyle=FontStyle.Bold;text.text=label;text.alignment=TextAnchor.MiddleCenter;
    }
    static void Save(string name)
    {
        if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),FileFor(name)))throw new Exception("Could not save "+name);
    }
    static void Front(bool boot)
    {
        var cam=Begin();
        Transform screen=CanvasRoot();
        string image=boot?"KeyVisual":"MainLobby";
        var img=UI<RawImage>(screen,image,Vector2.zero,Vector2.one);
        img.texture=Load<Texture2D>("Art/UI/"+image+".png");
        var flow=cam.gameObject.AddComponent<LeagueFlow>();flow.title=boot;
        if (boot) {
            new GameObject("Build review").AddComponent<SmokeCapture>();
            var logo=UI<RawImage>(screen,"League logo",new Vector2(.035f,.55f),new Vector2(.445f,.915f));
            logo.texture=Load<Texture2D>("Art/UI/Logo.png");
        } else {
            var target=UI<Image>(screen,"Enter Sky Park",new Vector2(.69f,.14f),new Vector2(.998f,.32f));
            target.raycastTarget=true;target.color=Color.clear;
            UnityEventTools.AddPersistentListener(target.gameObject.AddComponent<Button>().onClick,flow.EnterPark);
            Caption(screen,"OFFLINE    /    ENTER   ·   SKY PARK     /    ESC   ·   EXIT",new Vector2(.32f,.127f),new Vector2(.68f,.19f),22);
        }
        Save(boot?"Boot":"MainLobby");
    }

    static Material GetMaterial(string name, string shader)
    {
        string path=A+"Materials/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m==null) {m=new Material(Shader.Find("Universal Render Pipeline/"+shader));AssetDatabase.CreateAsset(m,path);}
        EditorUtility.SetDirty(m);
        return m;
    }
    static Transform Cutout(string who,int pose,Vector3 where,Transform viewer)
    {
        var q=GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(q.GetComponent<MeshCollider>());
        q.name=who+" · concept";
        q.transform.position=where;
        q.transform.localScale=new Vector3(.85f,1.7f,1);
        var m=GetMaterial(who,"Unlit");
        m.SetTexture("_BaseMap",Load<Texture2D>("Art/Characters/"+who+".png"));
        m.SetTextureScale("_BaseMap",new Vector2(.247f,1));
        m.SetTextureOffset("_BaseMap",new Vector2(.25f*pose+.0015f,0));
        m.SetFloat("_AlphaClip",1); m.SetFloat("_Cutoff",.5f);
        m.EnableKeyword("_ALPHATEST_ON");m.SetFloat("_Cull",0);m.renderQueue=2450;
        q.GetComponent<Renderer>().sharedMaterial=m;
        if(viewer!=null)q.AddComponent<Standee>().viewer=viewer;
        return q.transform;
    }
    static GameObject Place(string path)
    {
        var model=Load<GameObject>(path);
        var instance=(GameObject)PrefabUtility.InstantiatePrefab(model);
        var parts=instance.GetComponentsInChildren<MeshRenderer>();
        var bounds=parts[0].bounds;
        foreach(var r in parts) {
            bounds.Encapsulate(r.bounds);
            string label=r.name.Split('.')[0];
            string hex=label switch {
                "Island" or "Wheel" or "DecorFinish" => "318BFF",
                "Gate" or "Spawn" => r.bounds.center.x<0?"318BFF":"FF5266",
                "Fountain" or "Star" or "DecorCab" or "Halo"=>"FFD447",
                "Pillar" or "Slide" or "Base" or "Underpass"=>"FF9048",
                "JumpPad" or "Top"=>"54DFFF","DecorTree"=>"45D99A",
                "Cover" or "Bumper" or "Kiosk" or "HighBumper" or "Deflector"=>"355696",
                _=>"D2ECFF"
            };
            var m=GetMaterial("Court_"+hex,"Simple Lit");
            ColorUtility.TryParseHtmlString("#"+hex,out var c);
            m.SetColor("_BaseColor",c);m.SetFloat("_Smoothness",.06f);
            r.sharedMaterial=m;
            if(label!="Wheel"&&label!="Spoke"&&label!="DecorCab"&&label!="Slide")
                r.gameObject.AddComponent<MeshCollider>();
        }
        Debug.Log("STAR_RUSH Imported "+path+" mesh count="+parts.Length+" bounds="+bounds);
        if(path.Contains("SkyPark") && (bounds.size.x<94||bounds.size.x>99))throw new Exception("Check export units");
        if(path.Contains("Beacon") && parts.Length!=5)throw new Exception("Incomplete beacon");
        return instance;
    }
    static void Park()
    {
        var cam=Begin();
        cam.gameObject.AddComponent<CinemachineBrain>();
        var sun=new GameObject("Afternoon").AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=1.15f;sun.shadows=LightShadows.Soft;
        sun.transform.rotation=Quaternion.Euler(52,-35,0);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.69f,.76f,.87f);
        Place("Art/Environments/SkyPark.fbx");
        Place("Art/Props/LeagueBeacon.fbx").transform.position=new Vector3(-21,0,4);
        var root=new GameObject("Nova · movement test");
        root.layer=2;
        root.transform.position=new Vector3(-20,.15f,-2);
        var motor=root.AddComponent<CharacterController>();
        motor.height=1.7f;motor.center=Vector3.up*.85f;motor.radius=.34f;motor.stepOffset=.32f;
        var runner=root.AddComponent<ParkRunner>();
        var pivot=new GameObject("Shoulder pivot").transform;
        pivot.SetParent(root.transform,false);pivot.localPosition=Vector3.up*1.23f;
        pivot.rotation=Quaternion.Euler(9,90,0); runner.focus=pivot;
        var cm=new GameObject("Rush TPS").AddComponent<CinemachineCamera>();
        cm.Follow=pivot;
        cm.Lens.FieldOfView=65;cm.Lens.NearClipPlane=.075f;cm.Lens.FarClipPlane=160;
        var rig=cm.gameObject.AddComponent<CinemachineThirdPersonFollow>();
        rig.ShoulderOffset=new Vector3(.68f,.33f,0);rig.VerticalArmLength=.08f;rig.CameraSide=1;
        rig.CameraDistance=3.85f;rig.Damping=new Vector3(.08f,.1f,.08f);
        rig.AvoidObstacles.Enabled=true;rig.AvoidObstacles.CollisionFilter=1;rig.AvoidObstacles.CameraRadius=.14f;
        rig.AvoidObstacles.IgnoreTag="";
        var view=pivot.gameObject.AddComponent<ShoulderView>();view.rig=rig;
        view.facing=Cutout("Nova",3,root.transform.position+Vector3.up*.86f,null);
        view.facing.SetParent(root.transform,true);
        view.facing.rotation=Quaternion.Euler(0,90,0);
        Cutout("Pixie",0,new Vector3(-7,.87f,-3.8f),cam.transform);
        Cutout("Bolt",1,new Vector3(-6,.87f,4.2f),cam.transform);
        var hud=CanvasRoot();
        Caption(hud,"SKY PARK     /     OFFLINE",new Vector2(.391f,.91f),new Vector2(.609f,.975f),27);
        Caption(hud,"WASD   Move     SHIFT   Sprint     CTRL   Dodge     SPACE   Jump     V   Shoulder     ESC   Lobby",new Vector2(.18f,.023f),new Vector2(.82f,.078f),23);
        var aim=UI<Text>(hud,"Aim",new Vector2(.46f,.46f),new Vector2(.54f,.54f));
        aim.text="+";aim.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");aim.fontSize=46;aim.alignment=TextAnchor.MiddleCenter;
        aim.gameObject.AddComponent<Outline>().effectColor=new Color(.06f,.14f,.28f);
        Save("GameplayTest");
    }
    public static void Prepare()
    {
        // Only invoked explicitly during initial provisioning.
        foreach (var name in Scenes) if(File.Exists(FileFor(name)))throw new Exception("Preserve existing scene "+name);
        foreach(string f in AssetDatabase.FindAssets("t:Texture2D",new[]{A+"Art"})) {
            string path=AssetDatabase.GUIDToAssetPath(f);
            var imp=AssetImporter.GetAtPath(path) as TextureImporter;
            if(imp==null)continue;
            imp.npotScale=TextureImporterNPOTScale.None;imp.alphaIsTransparency=true;
            imp.mipmapEnabled=path.Contains("Characters/");imp.maxTextureSize=2048;
            imp.textureCompression=TextureImporterCompression.Compressed;imp.SaveAndReimport();
        }
        Front(true);Front(false);Park();
        EditorBuildSettings.scenes=Scenes.Select(s=>new EditorBuildSettingsScene(FileFor(s),true)).ToArray();
        AssetDatabase.SaveAssets();
        Validate();
    }
    public static void Validate()
    {
        if(!QualitySettings.names.SequenceEqual(new[]{"Low","Medium","High"}))throw new Exception("Quality tiers");
        for(int i=0;i<3;i++){
            var pipe=QualitySettings.GetRenderPipelineAssetAt(i) as UniversalRenderPipelineAsset;
            if(!pipe)throw new Exception("Missing URP tier "+i);
            Debug.Log("STAR_RUSH URP "+pipe.name+" renderScale="+pipe.renderScale+" MSAA="+pipe.msaaSampleCount);
        }
        foreach(string name in Scenes){
            var scene=EditorSceneManager.OpenScene(FileFor(name),OpenSceneMode.Single);
            if(!scene.isLoaded||Camera.main==null)throw new Exception("Cannot load "+name);
            foreach(var obj in scene.GetRootGameObjects())
                foreach(var t in obj.GetComponentsInChildren<Transform>(true))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script "+t.name);
            Debug.Log("STAR_RUSH Scene OK "+name);
        }
        var park=GameObject.FindFirstObjectByType<ParkRunner>();
        if(park==null || !park.focus.GetComponent<ShoulderView>().rig)throw new Exception("Movement rig not connected");
        Physics.SyncTransforms();
        if(!Physics.Raycast(park.transform.position+Vector3.up,Vector3.down,out var hit,2,1))throw new Exception("No ground at start");
        Debug.Log("STAR_RUSH Ground="+hit.collider.name);
        EditorSceneManager.OpenScene(FileFor("Boot"));
        Unity.CodeEditor.CodeEditor.CurrentEditor.SyncAll();
        Debug.Log("STAR_RUSH Validation OK");
    }
    public static void Windows()
    {
        Validate();
        var report=BuildPipeline.BuildPlayer(Scenes.Select(FileFor).ToArray(),"Builds/Windows/StarRush.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed");
        Debug.Log("STAR_RUSH Win64 "+report.summary.totalSize+" bytes, "+report.summary.totalErrors+" errors");
    }
}
