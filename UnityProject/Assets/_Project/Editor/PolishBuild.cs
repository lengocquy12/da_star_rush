using System;
using System.IO;
using System.Linq;
using StarRush;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using Object=UnityEngine.Object;

public static class PolishBuild
{
    const string A="Assets/_Project/";
    static T Get<T>(string file) where T:Object
    {
        var asset=AssetDatabase.LoadAssetAtPath<T>(A+file);
        if(!asset) throw new Exception("Missing "+file);
        return asset;
    }
    static Material Mat(string id,string shader)
    {
        string path=A+"Materials/"+id+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat) {
            mat=new Material(Get<Shader>("Shaders/"+shader+".shader")) {name=id};
            AssetDatabase.CreateAsset(mat,path);
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }
    static NovaMotion Actor(Transform parent,float angle,bool studio)
    {
        var root=new GameObject("Nova • rig");
        root.transform.SetParent(parent,false);
        root.transform.localRotation=Quaternion.Euler(0,angle,0);
        root.transform.localPosition=studio? Vector3.zero : Vector3.down*.037f;
        var body=root.AddComponent<NovaMotion>();
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(NovaImport.Model);
        var model=(GameObject)PrefabUtility.InstantiatePrefab(source,root.transform);
        model.transform.localPosition=Vector3.zero;
        body.rig=model.GetComponent<Animator>();
        body.rig.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(NovaImport.Controller);
        body.rig.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        body.rig.applyRootMotion=false;
        if(!body.rig.runtimeAnimatorController) throw new Exception("Controller missing");
        body.studio=studio;
        Transform Find(string id)=>model.GetComponentsInChildren<Transform>(true).First(t=>t.name==id);
        Transform[] Pair(string id)=>new[]{Find(id+"L"),Find(id+"R")};
        body.spine=Find("Spine"); body.upper=Pair("UpperLeg"); body.lower=Pair("LowerLeg"); body.feet=Pair("Foot");
        foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>()) {
            var mats=r.sharedMaterials;
            for(int i=0;i<mats.Length;i++) {
                var part=mats[i].name.Split('_')[0];
                mats[i]=Mat(part,"Nova");
                mats[i].SetVector("_Finish",part switch {
                    "NovaCloth"=>new Vector4(.037f,.15f,0,1),
                    "NovaArmor"=>new Vector4(.28f,.22f,0,1),
                    "NovaGlow"=>new Vector4(.18f,.16f,.52f,0),
                    "NovaFace"=>new Vector4(.016f,.1f,.14f,0),
                    "NovaHair"=>new Vector4(.095f,.19f,.045f,0),
                    _=>new Vector4(0,.004f,.09f,0)
                });
            }
            r.sharedMaterials=mats;
            r.localBounds=new Bounds(new Vector3(0,.85f,0),new Vector3(2.5f,2.5f,2.5f));
            PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
        PrefabUtility.RecordPrefabInstancePropertyModifications(body.rig);
        return body;
    }
    static void UI()
    {
        if(GameObject.Find("Screen")) Object.DestroyImmediate(GameObject.Find("Screen"));
        if(Camera.main.TryGetComponent<LeagueFlow>(out var old)) Object.DestroyImmediate(old);
        if(!Object.FindFirstObjectByType<EventSystem>()) new GameObject("UI input",typeof(EventSystem),typeof(InputSystemUIInputModule));
        var ui=new GameObject("League interface").AddComponent<LeagueUI>();
        ui.font=AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(NovaImport.Atlas);
        if(!ui.font) throw new Exception("Missing font");
        ui.logo=Get<Texture2D>("Art/UI/Logo.png");
        ui.banner=Get<Texture2D>("Art/UI/KeyVisual.png");
        ui.portrait=Get<Texture2D>("Art/Characters/Nova.png");
        ui.pixie=Get<Texture2D>("Art/Characters/Pixie.png");
        ui.bolt=Get<Texture2D>("Art/Characters/Bolt.png");
        ui.gear=Get<Texture2D>("Art/Equipment/Gear.png");
        Camera.main.allowHDR=false; Camera.main.allowMSAA=true; Camera.main.allowDynamicResolution=false;
        Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing=false;
    }
    static Transform Panel(string label,string art)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Quad); o.name=label;
        Object.DestroyImmediate(o.GetComponent<Collider>());
        var r=o.GetComponent<MeshRenderer>();
        r.shadowCastingMode=ShadowCastingMode.Off; r.receiveShadows=false;
        if(art!=null) {
            var mat=Mat(label,"Studio");
            mat.SetTexture("_Art",Get<Texture2D>("Art/"+art+".png"));
            r.sharedMaterial=mat;
        } else r.sharedMaterial=Get<Material>("Materials/Ground.mat");
        return o.transform;
    }
    static void Studio()
    {
        var cam=Camera.main;
        var studio=cam.gameObject.AddComponent<LeagueStudio>();
        studio.lens=cam; cam.fieldOfView=28;
        cam.transform.position=new Vector3(0,1.30f,-5.74f);
        cam.transform.rotation=Quaternion.Euler(5.7f,0,0);
        studio.backdrop=Panel("Sky Park terrace","Environments/Podium");
        studio.backdrop.SetParent(cam.transform,false);
        studio.backdrop.localPosition=Vector3.forward*12;
        studio.pip=Panel("Pip","Props/PipSolo"); studio.pip.localScale=Vector3.one*.53f;
        studio.model=Actor(null,160,true).transform;
        var shade=Panel("Soft foot contact",null);
        shade.rotation=Quaternion.Euler(90,0,0);
        shade.localScale=new Vector3(1.22f,.91f,1);
        shade.position=new Vector3(0,.008f,.015f);
        var light=new GameObject("Studio key").AddComponent<Light>();
        light.type=LightType.Directional; light.intensity=1;
        light.transform.rotation=Quaternion.Euler(32,32,0);
        RenderSettings.sun=light;
    }
    static void Court()
    {
        var runner=Object.FindFirstObjectByType<ParkRunner>();
        var view=runner.focus.GetComponent<ShoulderView>();
        foreach(var board in Object.FindObjectsByType<Standee>(FindObjectsSortMode.None)) Object.DestroyImmediate(board.gameObject);
        if(view.facing) Object.DestroyImmediate(view.facing.gameObject);
        foreach(var t in GameObject.Find("Park trim").GetComponentsInChildren<Transform>())
            if(t && t.name=="Contact") Object.DestroyImmediate(t.gameObject);
        runner.name="Nova";
        runner.speed=5.5f; runner.sprint=7.5f;
        var motor=runner.GetComponent<CharacterController>();
        motor.skinWidth=.038f; motor.minMoveDistance=0; motor.slopeLimit=48;
        runner.body=Actor(runner.transform,90,false);
        view.facing=runner.body.transform;
        view.shoulder=.86f;
        runner.focus.localPosition=Vector3.up*1.07f;
        var rig=view.rig;
        rig.ShoulderOffset.x=view.shoulder;
        rig.CameraDistance=view.distance=3.42f;
        rig.Damping=new Vector3(.045f,.08f,.045f);
        rig.GetComponent<CinemachineCamera>().Lens.FieldOfView=63;
        var art=new GameObject("Sky Park • Festival").AddComponent<SkyParkArt>();
        art.parkShader=Get<Shader>("Shaders/ParkArt/SkyPark.shader");
        var key=GameObject.Find("Afternoon").GetComponent<Light>();
        key.shadows=LightShadows.Soft; key.shadowStrength=.62f; RenderSettings.sun=key;
    }
    public static void Prepare()
    {
        if(!AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(NovaImport.Controller)) NovaImport.Prepare();
        foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{A+"Art"})) {
            var path=AssetDatabase.GUIDToAssetPath(guid);
            if(!path.EndsWith(".png") || path.EndsWith("Horizon.png") || path.EndsWith("MainLobby.png")) continue;
            var imp=(TextureImporter)AssetImporter.GetAtPath(path);
            bool background=path.EndsWith("Podium.png");
            if(imp.textureCompression==TextureImporterCompression.Uncompressed && !imp.mipmapEnabled && imp.npotScale==TextureImporterNPOTScale.None) continue;
            imp.mipmapEnabled=false; imp.maxTextureSize=path.EndsWith("PipSolo.png")?512:2048;
            imp.filterMode=FilterMode.Bilinear; imp.wrapMode=TextureWrapMode.Clamp;
            imp.alphaIsTransparency=!background; imp.npotScale=TextureImporterNPOTScale.None;
            imp.textureCompression=TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        for(int i=0;i<3;i++) {
            var pipe=(UniversalRenderPipelineAsset)QualitySettings.GetRenderPipelineAssetAt(i);
            pipe.renderScale=i==0?.88f:1f;
            pipe.msaaSampleCount=1<<i;
            pipe.shadowDistance=i==0?0:i==1?20:38;
            EditorUtility.SetDirty(pipe);
        }
        PlayerSettings.bundleVersion="0.2.0";
        PlayerSettings.enableFrameTimingStats=true;
        PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution=true;
        foreach(var id in new[]{"MainLobby","GameplayTest"}) {
            var scene=EditorSceneManager.OpenScene(A+"Scenes/"+id+".unity");
            if(Object.FindFirstObjectByType<LeagueUI>()) continue;
            UI();
            if(id=="MainLobby") Studio(); else Court();
            if(!EditorSceneManager.SaveScene(scene)) throw new Exception("Save failed "+id);
        }
        AssetDatabase.SaveAssets();
        RushSetup.Validate();
    }
    public static void TestBuild() { Prepare(); Build("Builds/Review02/StarRush.exe"); }
    [MenuItem("Star Rush/Build Windows v0.2")]
    public static void Windows()
    {
        RushSetup.Validate();
        var dir=new DirectoryInfo(Directory.GetCurrentDirectory());
        while(dir!=null && !Directory.Exists(Path.Combine(dir.FullName,".git"))) dir=dir.Parent;
        var output=Path.Combine(dir?.FullName??"..","Builds/Windows/StarRush_Polish_v0.2/StarRush.exe");
        if(File.Exists(output)) throw new Exception("Existing build at "+output+". Choose a new version first.");
        Build(output);
    }
    static void Build(string path)
    {
        var scenes=new[]{"Boot","MainLobby","GameplayTest"}.Select(id=>A+"Scenes/"+id+".unity").ToArray();
        var report=BuildPipeline.BuildPlayer(scenes,path,BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded || report.summary.totalErrors!=0) throw new Exception("Build failed "+report.summary.result);
        Debug.Log($"STAR_RUSH Win64 {path} bytes={report.summary.totalSize} errors={report.summary.totalErrors}");
    }
}
