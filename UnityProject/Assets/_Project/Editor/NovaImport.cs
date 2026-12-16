using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using TMPro;
using UnityEngine.TextCore.LowLevel;

public static class NovaImport
{
    const string A="Assets/_Project/";
    public const string Model=A+"Art/Characters/Nova.fbx";
    public const string Atlas=A+"Art/UI/Fonts/Nunito SDF.asset";
    public const string Controller=A+"Animations/Nova.controller";
    public static void Prepare()
    {
        // Initial import is for a fresh asset only. The production rig is versioned.
        if(AssetDatabase.LoadMainAssetAtPath(Controller) || AssetDatabase.LoadMainAssetAtPath(Atlas)
            || AssetDatabase.LoadMainAssetAtPath(A+"Animations/Upper.mask"))
            throw new InvalidOperationException("Nova already has authored assets. Run RushSetup.Validate instead.");
        var importer=(ModelImporter)AssetImporter.GetAtPath(Model);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation=true;
        importer.importBlendShapes=false;
        importer.importCameras=false;
        importer.importLights=false;
        importer.importNormals=ModelImporterNormals.Import;
        importer.animationCompression=ModelImporterAnimationCompression.KeyframeReduction;
        importer.animationRotationError=.12f;
        importer.animationPositionError=.1f;
        importer.optimizeGameObjects=false;
        importer.SaveAndReimport();
        var definitions=importer.defaultClipAnimations;
        foreach(var clip in definitions) {
            string id=clip.name.Split('|').Last();
            clip.name=id;
            clip.loopTime=id.StartsWith("Walk") || id.StartsWith("Run") && id!="RunLand" ||
                id=="Idle" || id=="IdleAlt" || id=="Air" || id=="Fall" || id=="Sprint";
            clip.lockRootRotation=clip.lockRootPositionXZ=clip.lockRootHeightY=true;
            clip.keepOriginalOrientation=clip.keepOriginalPositionXZ=clip.keepOriginalPositionY=true;
        }
        importer.clipAnimations=definitions;
        importer.SaveAndReimport();
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(Model);
        var rig=model.GetComponent<Animator>();
        var clips=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToDictionary(c=>c.name);
        Debug.Log("NOVA CLIPS "+clips.Count+" "+string.Join(" ",clips.Select(p=>p.Key+":"+p.Value.length.ToString("F2"))));
        if(clips.Count<30 || rig==null || !rig.avatar || !rig.avatar.isValid) throw new Exception("Invalid Nova import");
        foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>()) {
            var mesh=r.sharedMesh;
            Debug.Log($"NOVA MESH {mesh.vertexCount} vertices. Bones={r.bones.Length} bounds={r.bounds} materials={string.Join(",", r.sharedMaterials.Select(m=>m.name))}");
        }
        Debug.Log("NOVA BONES "+string.Join(" ",model.GetComponentsInChildren<Transform>().Where(t=>t.name=="ToeL" || t.name=="FootL" || t.name=="Head").Select(t=>t.name+t.position)));
        BuildController(model,clips);
        FontAtlas();
        AssetDatabase.SaveAssets();
    }
    static void BuildController(GameObject model,Dictionary<string,AnimationClip> clips)
    {
        if(AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller)) return;
        if(!AssetDatabase.IsValidFolder(A+"Animations")) AssetDatabase.CreateFolder("Assets/_Project","Animations");
        var ctrl=AnimatorController.CreateAnimatorControllerAtPath(Controller);
        foreach(string p in new[]{"MoveX","MoveY","Speed","VerticalVelocity","TurnAngle","Cadence"})
            ctrl.AddParameter(p,AnimatorControllerParameterType.Float);
        foreach(string p in new[]{"IsGrounded","IsSprinting","IsJumping","IsFalling","IsDodging"})
            ctrl.AddParameter(p,AnimatorControllerParameterType.Bool);
        var sm=ctrl.layers[0].stateMachine;
        int i=0;
        foreach(var name in new[]{"Idle","IdleAlt","Start","Stop","TurnL","TurnR","Turn180","Anticipation","Takeoff","Air","Fall","Land","RunLand","Dodge","Knockout","Respawn"}) {
            var state=sm.AddState(name,new Vector3(320+250*(i%4),70*(i/4),0));
            state.motion=clips[name]; i++;
            if(name=="Idle") sm.defaultState=state;
        }
        var tree=new BlendTree {name="Velocity (m per second)",blendType=BlendTreeType.FreeformDirectional2D,
            blendParameter="MoveX",blendParameterY="MoveY",useAutomaticThresholds=false};
        AssetDatabase.AddObjectToAsset(tree,ctrl);
        tree.AddChild(clips["Idle"],Vector2.zero);
        foreach(string suffix in new[]{"F","B","L","R","FL","FR","BL","BR"}) {
            var v=new Vector2(suffix.Contains("L")?-1:suffix.Contains("R")?1:0,suffix.Contains("F")?1:suffix.Contains("B")?-1:0).normalized;
            if(suffix.Length==1) tree.AddChild(clips["Walk"+suffix],v*2.5f);
            tree.AddChild(clips["Run"+suffix],v*5.5f);
        }
        tree.AddChild(clips["Sprint"],Vector2.up*7.5f);
        var loco=sm.AddState("Locomotion",new Vector3(320,360,0));
        loco.motion=tree; loco.speedParameter="Cadence"; loco.speedParameterActive=true;
        var mask=new AvatarMask{name="Chest and arms"};
        mask.AddTransformPath(model.transform,true);
        for(int j=0;j<mask.transformCount;j++) {
            var path=mask.GetTransformPath(j);
            mask.SetTransformActive(j,path.Contains("/Chest"));
        }
        AssetDatabase.CreateAsset(mask,A+"Animations/Upper.mask");
        ctrl.AddLayer("Upper");
        var layers=ctrl.layers;
        layers[1].avatarMask=mask; layers[1].defaultWeight=0;
        layers[1].stateMachine.AddState("Hit").motion=clips["Hit"];
        ctrl.layers=layers;
        EditorUtility.SetDirty(ctrl);
    }
    static void FontAtlas()
    {
        if(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Atlas)) return;
        var font=AssetDatabase.LoadAssetAtPath<Font>(A+"Art/UI/Fonts/NunitoExtraBold.ttf");
        var sdf=TMP_FontAsset.CreateFontAsset(font,78,9,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,false);
        sdf.name="Nunito SDF";
        var chars=Enumerable.Range(32,95).Concat(Enumerable.Range(160,96)).Concat(Enumerable.Range(0x1EA0,90))
            .Concat("ĐđƠơƯưĂăĨĩŨũ–—‘’“”•…↔×÷↑↓←→−".Select(c=>(int)c)).Distinct().Select(c=>(uint)c).ToArray();
        sdf.TryAddCharacters(chars,out uint[] missing);
        Debug.Log("NOVA FONT "+sdf.characterTable.Count+" glyphs, unavailable "+string.Join(",",missing??Array.Empty<uint>()));
        sdf.atlasPopulationMode=AtlasPopulationMode.Static;
        sdf.atlasTexture.name="Nunito 2048";
        sdf.material.name="Nunito SDF Material";
        AssetDatabase.CreateAsset(sdf,Atlas);
        AssetDatabase.AddObjectToAsset(sdf.atlasTexture,sdf);
        AssetDatabase.AddObjectToAsset(sdf.material,sdf);
        EditorUtility.SetDirty(sdf);
    }
}
