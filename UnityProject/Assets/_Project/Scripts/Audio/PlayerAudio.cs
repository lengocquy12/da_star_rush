using UnityEngine;
namespace StarRush
{
    public sealed class PlayerAudio : MonoBehaviour
    {
        ParkRunner runner;
        GameAudioManager mix;
        float lastFeedback=-1;
        void Awake()
        {
            mix=GameAudioManager.Current;
            runner=GetComponent<ParkRunner>();
            var kit=runner.Abilities;
            kit.OnAbilityActivated+=id=>{
                if(id==Ability.Dodge)mix.Play(Cue.Dodge);
                else if(runner.Unit.Id==Hero.Nova && id!=Ability.Ultimate)mix.Play(id==Ability.Rush?Cue.Rush:Cue.Barrier);
                else mix.ClassSound(runner.Unit.Id,id==Ability.Ultimate?3:(int)id+1);
            };
            kit.OnAbilityExpired+=id=>{
                if(id==Ability.Dodge)return;
                var u=runner.Unit;
                if(id==Ability.Rush && u.Id==Hero.NYX)mix.Play(Cue.ReturnVeil,.46f);
                else if(id==Ability.Barrier && u.Id==Hero.Nova && u.Shield<=0)mix.Play(Cue.ShieldCrack,.52f);
                else mix.Play(id==Ability.Rush?Cue.RushOut:Cue.Shatter,.41f);
            };
            kit.OnAbilityReady+=id=>Feedback(Cue.Ready);
            kit.OnAbilityRejected+=id=>Feedback(Cue.Reject);
            kit.OnShieldAbsorbed+=p=>mix.Play(Cue.Absorb);
            runner.OnFootstep+=Foot;
            runner.OnJump+=pad=>mix.Play(pad?Cue.Pad:Cue.Jump);
            runner.OnLand+=fall=>mix.Play(Cue.Land,Mathf.Clamp(fall*.043f,.16f,.76f),Mathf.Clamp(1.3f-fall*.03f,.8f,1.1f));
        }
        void Foot(Vector3 position,float velocity)
        {
            mix.Play(velocity>=4?Cue.Stride:Cue.Step,Mathf.Clamp(.038f*velocity,.11f,.31f),Random.Range(.93f,1.07f));
        }
        void Feedback(Cue sound)
        {
            if(Time.time-lastFeedback<.32f)return;
            mix.Play(sound,.23f);lastFeedback=Time.time;
        }
        void Update()
        {
            if(mix)mix.Speed((runner.Velocity.magnitude-6)*.37f);
        }
    }
}
