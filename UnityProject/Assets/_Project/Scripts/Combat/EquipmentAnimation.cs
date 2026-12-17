using UnityEngine;

namespace StarRush
{
    // Solved after NovaMotion places the feet and before the equipment emits.
    // Offsets are measured in metres from the right shoulder and the wrist joints.
    public sealed class EquipmentAnimation
    {
        readonly Transform leftShoulder,shoulder,elbow,hand,root;
        readonly ParkRunner runner;
        float linkPose,kick,skill,landing,pose;
        public Transform Grip {get;}
        public EquipmentAnimation(ParkRunner actor)
        {
            runner=actor;
            root=actor.body.transform;
            foreach(var t in actor.body.rig.GetComponentsInChildren<Transform>()) {
                if(t.name=="UpperArmL")leftShoulder=t;
                if(t.name=="UpperArmR")shoulder=t;
                if(t.name=="LowerArmR")elbow=t;
                if(t.name=="HandR")hand=t;
            }
            Grip=new GameObject("Nova • palm socket").transform;
            Grip.SetParent(hand,false);
            actor.Abilities.OnAbilityActivated+=id=>skill=.32f;
            actor.OnLand+=speed=>landing=.24f;
            actor.Abilities.OnReset+=()=>kick=landing=skill=0;
        }
        static readonly int Carry=Animator.StringToHash("Equipment.Carry"),Walk=Animator.StringToHash("Equipment.Walk"),
            Run=Animator.StringToHash("Equipment.Run"),Sprint=Animator.StringToHash("Equipment.Sprint"),
            Strafe=Animator.StringToHash("Equipment.Strafe"),Leap=Animator.StringToHash("Equipment.Leap"),
            Land=Animator.StringToHash("Equipment.Land"),Focus=Animator.StringToHash("Equipment.Focus"),
            Fire=Animator.StringToHash("Equipment.Fire"),Charge=Animator.StringToHash("Equipment.Charge"),
            Draw=Animator.StringToHash("Equipment.Draw"),Stow=Animator.StringToHash("Equipment.Stow"),
            Cast=Animator.StringToHash("Equipment.Cast");
        int current;
        void UpperLayer(float focus,float charge,float fold)
        {
            var rig=runner.body.rig;
            if(rig.layerCount<3)return;
            bool pass=runner.IsDown || runner.body.State=="Dodge" || runner.body.State=="Respawn" || rig.GetLayerWeight(1)>.01f;
            rig.SetLayerWeight(2,Mathf.MoveTowards(rig.GetLayerWeight(2),pass?0:1,Time.deltaTime*14));
            var v=runner.Velocity;
            float side=Mathf.Abs(Vector3.Dot(root.right,v));
            int next=fold>.01f?(runner.Gear.Swap>.21f?Stow:Draw):charge>.01f?Charge:
                kick>.01f?Fire:skill>0?Cast:landing>0?Land:!runner.Grounded?Leap:
                focus>.35f?Focus:v.sqrMagnitude<.15f?Carry:side>2?Strafe:
                v.magnitude>6.9f?Sprint:v.magnitude>3.2f?Run:Walk;
            if(next==current)return;
            current=next;
            rig.CrossFadeInFixedTime(next,.064f,2,0);
        }
        public void Recoil(float amount) => kick=amount;
        public float ReachError {get; private set;}
        public void Update(Vector3 target,float focus,float charge,float holster,float dt)
        {
            UpperLayer(focus,charge,holster);
            kick=Mathf.MoveTowards(kick,0,dt*6);
            skill=Mathf.MoveTowards(skill,0,dt);landing=Mathf.MoveTowards(landing,0,dt);
            pose=Mathf.MoveTowards(pose,runner.IsDown?0:1,dt*6);
            if(pose<=0)return;
            var right=root.right;
            var up=Vector3.up;
            var forward=root.forward;
            float speed=runner.Velocity.magnitude;
            float sprint=Mathf.InverseLerp(5.6f,7,speed);
            float cadence=Mathf.Sin(runner.body.Phase*Mathf.PI*2);
            float bounce=(1-focus)*(.013f*Mathf.Sin(runner.Gear.Round.TimePlayed*3)+.023f*cadence*Mathf.Clamp01(speed*.23f));
            float tuck=Mathf.Max(charge,holster,runner.Abilities[2].Active?1:0);
            // Do not stack the full sprint dip on the dodge and landing poses.
            // Leave enough wrist travel for the shortened forearm on a bent elbow.
            float lower=(1-focus)*(.059f+.029f*sprint)+.067f*tuck+landing*.11f;
            var wrist=shoulder.position+right*(.073f+tuck*.10f)+forward*(.296f-.105f*tuck-kick*.05f)
                    +up*(-.093f-lower+bounce+skill*.065f);
            if(runner.Unit.Id==Hero.Pixie && runner.Unit.Drawing) {
                // Drop the bow hand on release. Torso motion remains independent from the legs.
                float draw=runner.Unit.Charge;
                wrist=shoulder.position+right*.058f+forward*(.26f+.075f*draw)-up*(.073f-.044f*draw);
                leftShoulder.rotation=Quaternion.AngleAxis(-44-17*draw,root.right)*leftShoulder.rotation;
            }
            if(runner.Unit.Id==Hero.Lyra && runner.Unit.Link!=null)
                wrist=shoulder.position+forward*.285f+right*.115f+up*(.05f+.036f*cadence);
            if(runner.Unit.Id==Hero.Bolt) {
                var f=runner.Unit;
                wrist=shoulder.position+forward*(.195f+.146f*Mathf.Clamp01(f.Swing*12))+
                      right*(f.Block?-.065f:.08f)+up*(f.Block?.138f:-.112f+.036f*cadence);
                if(f.Block || f.Punch==2) {
                    var left=leftShoulder;
                    if(left)left.rotation=Quaternion.AngleAxis(f.Block?-58:-23,root.right)*left.rotation;
                }
            }
            var u=runner.Unit;
            var time=runner.Gear.Round.TimePlayed;
            if(u.Id==Hero.Nova) {
                wrist+=up*(.034f*focus+.027f*kick)-right*.031f*focus;
                leftShoulder.rotation=Quaternion.AngleAxis(-23*focus+charge*42,root.right)*leftShoulder.rotation;
            } else if(u.Id==Hero.Pixie) {
                wrist+=forward*kick*.036f+up*.028f*kick;
                leftShoulder.rotation=Quaternion.AngleAxis(18*kick,root.right)*leftShoulder.rotation;
            } else if(u.Id==Hero.NYX) {
                wrist+=up*(u.Scoped?.066f:-u.SwapTime*.29f)+right*(u.Scoped?-.02f:.023f);
                leftShoulder.rotation=Quaternion.AngleAxis(u.Scoped?-41:15*u.SwapTime,root.right)*leftShoulder.rotation;
            } else if(u.Id==Hero.Lyra) {
                linkPose=Mathf.MoveTowards(linkPose,u.Link!=null?1:0,dt*5);
                wrist+=up*(.039f*Mathf.Sin(time*4)+kick*.072f)+forward*.021f*kick;
                leftShoulder.rotation=Quaternion.AngleAxis(-64*linkPose-10*Mathf.Sin(time*4),root.right)*leftShoulder.rotation;
            } else if(u.Id==Hero.Bolt) {
                float power=Mathf.Clamp01(u.Swing*9);
                wrist+=right*(u.Punch==3?-.126f*power:.01f)+up*(u.Punch==3?.13f*power:0);
                if(u.Punch==2)wrist-=forward*.104f*power;
                if(u.Impulse>0)wrist+=up*.15f;
            }
            // Gently constrain the target inside the arm's reach during crossfades.
            float span=(elbow.position-shoulder.position).magnitude+(hand.position-elbow.position).magnitude;
            wrist=shoulder.position+Vector3.ClampMagnitude(wrist-shoulder.position,span-.002f);
            wrist=Vector3.Lerp(hand.position,wrist,pose);
            var a=elbow.position-shoulder.position;
            var b=hand.position-elbow.position;
            var d=wrist-shoulder.position;
            float r=Mathf.Clamp(d.magnitude,Mathf.Abs(a.magnitude-b.magnitude)+.001f,a.magnitude+b.magnitude-.0005f);
            d.Normalize();
            float x=(a.sqrMagnitude-b.sqrMagnitude+r*r)/(2*r);
            var pole=Vector3.ProjectOnPlane(right*.9f-up,d).normalized;
            shoulder.rotation=Quaternion.FromToRotation(a,d*x+pole*Mathf.Sqrt(Mathf.Max(0,a.sqrMagnitude-x*x)))*shoulder.rotation;
            elbow.rotation=Quaternion.FromToRotation(hand.position-elbow.position,wrist-elbow.position)*elbow.rotation;
            ReachError=Vector3.Distance(hand.position,wrist);
            var dir=Quaternion.LookRotation(target-hand.position,up);
            dir=Quaternion.RotateTowards(Quaternion.LookRotation(forward),dir,58);
            if(runner.Unit.Id==Hero.Lyra)dir*=Quaternion.Euler(0,runner.Gear.Round.TimePlayed*65,0);
            if(runner.Unit.Id==Hero.Pixie)dir*=Quaternion.Euler(0,0,12+runner.Unit.Charge*12);
            dir*=Quaternion.Euler(holster*59-charge*36-11*kick,9*tuck,-charge*52-14*holster);
            // Nova's hand bone uses its local +Y for the length of the palm.
            hand.rotation=Quaternion.FromToRotation(hand.up,dir*Vector3.forward)*hand.rotation;
            Grip.SetPositionAndRotation(hand.position+hand.up*.062f,dir);
            Grip.localScale=Vector3.one*(Mathf.Max(.001f,(1-holster)*pose)/Mathf.Max(.00001f,hand.lossyScale.x));
        }
    }
}
