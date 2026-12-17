using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Author a masked off-hand layer without modifying Nova's imported 30 takes.
// The emitter hand is solved procedurally after the authored curves and foot IK.
public static class CombatAnimationBake
{
    const string Dir="Assets/_Project/Animations/";
    public static void Bake()
    {
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(NovaImport.Controller);
        if(controller.layers.Any(l=>l.name=="Equipment"))return;
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(NovaImport.Model);
        var bones=model.GetComponentsInChildren<Transform>();
        var upper=bones.First(b=>b.name=="UpperArmL");
        var lower=bones.First(b=>b.name=="LowerArmL");
        var palm=bones.First(b=>b.name=="HandL");
        var mask=new AvatarMask{name="Equipment arm"};
        mask.AddTransformPath(model.transform,true);
        for(int i=0;i<mask.transformCount;i++)
            mask.SetTransformActive(i,mask.GetTransformPath(i).Contains("/UpperArmL"));
        AssetDatabase.CreateAsset(mask,Dir+"Equipment.mask");
        controller.AddLayer("Equipment");
        var layers=controller.layers;
        var layer=layers[2];
        layer.avatarMask=mask;layer.defaultWeight=0;
        int count=0;
        // Authored pose in Nova local space. Offhand counters sway, braces for recoil
        // and reaches under the power cell while recharging.
        void Pose(string name,float time,float forward,float rise,float sway,float curl)
        {
            var clip=new AnimationClip{name=name,frameRate=30};
            var curves=Enumerable.Range(0,8).Select(i=>new AnimationCurve()).ToArray();
            for(int j=0;j<=8;j++) {
                float t=j/8f;
                float w=Mathf.Sin(t*Mathf.PI*2);
                float u=Mathf.Sin(t*Mathf.PI);
                var a=new Vector3(-.34f-.11f*u,-.85f+rise*.36f,forward+sway*w).normalized;
                var b=new Vector3(.28f+curl*u,rise+.12f*w,1-forward*.25f).normalized;
                var q1=Quaternion.FromToRotation(lower.position-upper.position,model.transform.rotation*a)*upper.rotation;
                var q2=Quaternion.FromToRotation(palm.position-lower.position,model.transform.rotation*b)*lower.rotation;
                var rotA=Quaternion.Inverse(upper.parent.rotation)*q1;
                var rotB=Quaternion.Inverse(q1)*q2;
                for(int k=0;k<4;k++){
                    curves[k].AddKey(t*time,rotA[k]);curves[k+4].AddKey(t*time,rotB[k]);
                }
            }
            for(int k=0;k<8;k++) {
                var path=AnimationUtility.CalculateTransformPath(k<4?upper:lower,model.transform);
                clip.SetCurve(path,typeof(Transform),"localRotation."+"xyzw"[k%4],curves[k]);
            }
            clip.EnsureQuaternionContinuity();
            var opts=AnimationUtility.GetAnimationClipSettings(clip);
            opts.loopTime=true;
            AnimationUtility.SetAnimationClipSettings(clip,opts);
            AssetDatabase.AddObjectToAsset(clip,controller);
            var state=layer.stateMachine.AddState(name,new Vector3(310+count%3*254,70*(count/3),0));
            state.motion=clip;
            if(count++==0)layer.stateMachine.defaultState=state;
        }
        Pose("Carry",2,.14f,-.67f,.08f,.12f);
        Pose("Walk",.84f,.08f,-.62f,.49f,.12f);
        Pose("Run",.55f,-.12f,-.17f,.86f,.18f);
        Pose("Sprint",.44f,-.19f,.28f,1.03f,.14f);
        Pose("Strafe",.51f,.13f,-.35f,.54f,.08f);
        Pose("Leap",.74f,-.74f,.28f,.25f,-.47f);
        Pose("Land",.24f,.57f,-.39f,.43f,.4f);
        Pose("Focus",1.6f,.61f,.32f,.04f,.29f);
        Pose("Fire",.21f,.52f,.28f,.17f,.34f);
        Pose("Charge",1.2f,.71f,.65f,.25f,.86f);
        Pose("Draw",.21f,.51f,.44f,.38f,.43f);
        Pose("Stow",.21f,.22f,.12f,.43f,.67f);
        Pose("Cast",.32f,.92f,1.25f,.35f,-.44f);
        controller.layers=layers;
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("STAR_RUSH Baked Equipment arm mask and "+count+" upper clips");
    }
}
