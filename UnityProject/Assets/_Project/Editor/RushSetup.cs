using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StarRush;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// Read-only verification shared by CI and the Windows build. No provisioning.
public static class RushSetup
{
    const string Root = "Assets/_Project/";
    internal static string[] ScenePaths => new[] {"Boot", "MainLobby", "GameplayTest"}
        .Select(id => Root + "Scenes/" + id + ".unity").ToArray();

    public static void Prepare() => Validate();
    public static void Windows() => PolishBuild.Windows();

    static void Require(bool ok, string description)
    {
        if (!ok) throw new InvalidOperationException(description);
    }

    static T Load<T>(string path) where T : Object
    {
        var obj = AssetDatabase.LoadAssetAtPath<T>(path);
        Require(obj, "Unresolved " + typeof(T).Name + " " + path);
        return obj;
    }

    static void References(Object owner, string path)
    {
        using var src = new SerializedObject(owner);
        var prop = src.GetIterator();
        while (prop.Next(true))
        {
            if (prop.propertyType != SerializedPropertyType.ObjectReference) continue;
            if (!prop.objectReferenceValue && prop.objectReferenceInstanceIDValue != 0)
                throw new InvalidOperationException($"Missing reference {path}/{owner.name} {prop.propertyPath}");
        }
    }

    static void Hierarchy(GameObject root, string where)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            Require(!PrefabUtility.IsPrefabAssetMissing(t.gameObject), "Missing prefab " + t.name);
            Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,
                "Missing script " + where + " " + t.name);
            foreach (var c in t.GetComponents<Component>())
            {
                Require(c, "Null component " + t.name);
                References(c, where);
                if (c is Renderer renderer)
                    foreach (var m in renderer.sharedMaterials)
                        Require(m && m.shader && m.shader.name!="Hidden/InternalErrorShader", "Material " + t.name);
            }
        }
    }

    static void Animation()
    {
        var model = Load<GameObject>(NovaImport.Model);
        var skin = model.GetComponentInChildren<SkinnedMeshRenderer>();
        var avatar = model.GetComponent<Animator>();
        Require(avatar && avatar.avatar && avatar.avatar.isValid && skin && skin.sharedMesh &&
            skin.bones.Length==31 && skin.bones.All(b=>b) && skin.sharedMaterials.Length==6, "Nova import / skin");
        foreach (string id in new[]{"Hips","Spine","Chest","Neck","Head","HandL","HandR","FootL","FootR","ToeL","ToeR"})
            Require(skin.bones.Any(b=>b.name==id), "Missing bone "+id);
        var expected = ("Idle IdleAlt WalkF WalkB WalkL WalkR RunF RunB RunL RunR RunFL RunFR RunBL RunBR Sprint "+
            "Start Stop TurnL TurnR Turn180 Anticipation Takeoff Air Fall Land RunLand Dodge Hit Knockout Respawn").Split(' ');
        var clips = AssetDatabase.LoadAllAssetsAtPath(NovaImport.Model).OfType<AnimationClip>()
            .Where(c=>!c.name.StartsWith("__preview__")).ToArray();
        var ctrl = Load<AnimatorController>(NovaImport.Controller);
        Require(clips.Length==expected.Length && clips.All(c=>c.length>0 && !c.empty)
            && new HashSet<string>(clips.Select(c=>c.name)).SetEquals(expected), "Invalid Nova clips");
        Require(clips.All(c=>ctrl.animationClips.Contains(c)), "Animator omits an FBX clip");
        var layers=ctrl.layers;
        Require(layers.Length>=2 && layers[1].avatarMask && layers[1].avatarMask.transformCount>0, "Upper layer mask");
        foreach (var layer in layers)
            foreach (var child in layer.stateMachine.states)
                Require(child.state && child.state.motion, "Missing animation state motion");
        var tree=layers[0].stateMachine.states.First(s=>s.state.name=="Locomotion").state.motion as BlendTree;
        Require(tree && tree.blendType==BlendTreeType.FreeformDirectional2D && tree.children.Length==14 &&
            tree.children.All(c=>c.motion) && tree.blendParameter=="MoveX" && tree.blendParameterY=="MoveY","Locomotion tree");
        foreach (string id in "MoveX MoveY Speed IsGrounded IsSprinting IsJumping IsFalling IsDodging TurnAngle VerticalVelocity Cadence".Split(' '))
            Require(ctrl.parameters.Any(p=>p.name==id),"Missing animator parameter "+id);
        Debug.Log("STAR_RUSH Nova 31 bones, 6 slots, 30 clips, 14 blend children, upper mask OK");
    }

    static void Art()
    {
        var mixer=Load<UnityEngine.Audio.AudioMixer>(Root+"Resources/StarRush.mixer");
        foreach(string bus in new[]{"Master","Music","Environment","Character","Skills","UI"}) {
            Require(mixer.FindMatchingGroups(bus).Count(g=>g.name==bus)==1,"Audio group "+bus);
            Require(mixer.GetFloat(bus+"Level",out _),"Missing exposed volume "+bus);
        }
        foreach(Cue cue in Enum.GetValues(typeof(Cue))) {
            var clip=Load<AudioClip>(Root+"Resources/Arcade/"+cue+".wav");
            Require(clip.samples>0 && clip.channels>=1,"Missing audio "+cue);
        }
        Debug.Log("STAR_RUSH Mixer 6 groups and "+Enum.GetValues(typeof(Cue)).Length+" WAV clips OK");
        int textures=0, mats=0, shaders=0;
        foreach (string p in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith(Root)))
        {
            switch (Path.GetExtension(p).ToLowerInvariant())
            {
                case ".shader":
                    var shader=Load<Shader>(p);
                    Require(!ShaderUtil.ShaderHasError(shader), "Shader failed " + p);
                    shaders++; break;
                case ".mat":
                    var mat=Load<Material>(p);
                    Require(mat.shader && mat.shader.name!="Hidden/InternalErrorShader","Shader missing "+p);
                    References(mat,p);
                    mats++; break;
                case ".png":
                    var tex=Load<Texture2D>(p);
                    Require(tex.width>0 && tex.height>0,"Texture "+p);
                    textures++; break;
                case ".fbx":
                    Require(Load<GameObject>(p).GetComponentsInChildren<Renderer>(true).Length>0, "No mesh "+p);
                    break;
                case ".prefab": Hierarchy(Load<GameObject>(p),p); break;
            }
        }
        Debug.Log($"STAR_RUSH Assets OK textures={textures} materials={mats} shaders={shaders}");
    }

    static void Inspect(string path)
    {
        var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Require(scene.isLoaded && Camera.main && Object.FindFirstObjectByType<EventSystem>(), "Scene incomplete "+path);
        foreach(var go in scene.GetRootGameObjects()) Hierarchy(go,path);
        if (scene.name=="Boot") {
            Require(Object.FindFirstObjectByType<LeagueFlow>()?.title==true && Object.FindFirstObjectByType<SmokeCapture>(), "Boot flow");
        } else {
            var ui=Object.FindFirstObjectByType<LeagueUI>();
            Require(ui && ui.font && ui.font.atlasTexture && ui.logo && ui.portrait && ui.gear && ui.banner && ui.pixie && ui.bolt,"UI assets "+path);
            Require("Đường đua luyện tập".All(ch=>ui.font.HasCharacter(ch)), "Font coverage");
            var actor=Object.FindFirstObjectByType<NovaMotion>();
            Require(actor && actor.rig && actor.rig.runtimeAnimatorController==Load<AnimatorController>(NovaImport.Controller)
                && actor.rig.avatar && actor.spine && actor.feet.Length==2 && actor.feet.All(t=>t), "Animated Nova "+path);
            if(scene.name=="MainLobby") {
                var studio=Object.FindFirstObjectByType<LeagueStudio>();
                Require(studio && actor.studio && studio.model==actor.transform && studio.backdrop && studio.pip && studio.lens, "Studio references");
            } else {
                var park=Object.FindFirstObjectByType<ParkRunner>();
                var art=Object.FindFirstObjectByType<SkyParkArt>();
                Require(park && park.body==actor && !actor.studio && park.focus && park.focus.GetComponent<ShoulderView>().rig
                    && art && art.parkShader && GameObject.Find("SkyPark") && GameObject.Find("LeagueBeacon"),"Gameplay bindings");
                Physics.SyncTransforms();
                Require(Physics.Raycast(park.transform.position+Vector3.up,Vector3.down,out var hit,2,1),"No ground at spawn");
                Debug.Log("STAR_RUSH Ground="+hit.collider.name);
            }
        }
        Debug.Log("STAR_RUSH Scene OK "+scene.name);
    }

    [MenuItem("Star Rush/Validate Windows")]
    public static void Validate()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Exit play mode before validation");
        var setup=EditorSceneManager.GetSceneManagerSetup();
        for(int i=0;i<SceneManager.sceneCount;i++) {
            var s=SceneManager.GetSceneAt(i);
            Require(!s.isDirty && (Application.isBatchMode || s.path.Length>0), "Save open scenes before validation");
        }
        Require(EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).SequenceEqual(ScenePaths),"Build scene order");
        Require(QualitySettings.names.SequenceEqual(new[]{"Low","Medium","High"}),"Quality tiers");
        for(int i=0;i<3;i++) {
            var pipe=QualitySettings.GetRenderPipelineAssetAt(i) as UniversalRenderPipelineAsset;
            Require(pipe && Mathf.Approximately(pipe.renderScale,i==0?.88f:1f) && pipe.msaaSampleCount==(1<<i),"URP tier "+i);
        }
        Animation();
        Art();
        try {
            foreach(string path in ScenePaths) Inspect(path);
        } finally {
            if(setup.Length>0 && setup.All(s=>!string.IsNullOrEmpty(s.path))) EditorSceneManager.RestoreSceneManagerSetup(setup);
            else EditorSceneManager.OpenScene(ScenePaths[0]);
        }
        Debug.Log("STAR_RUSH Validation OK, missing scripts=0 missing references=0");
    }
}
