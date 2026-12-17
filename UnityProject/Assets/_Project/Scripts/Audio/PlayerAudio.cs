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
            kit.OnAbilityActivated+=id=>mix.Play(id==Ability.Ultimate?Cue.Finish:id==Ability.Rush?Cue.Rush:id==Ability.Barrier?Cue.Barrier:Cue.Dodge);
            kit.OnAbilityExpired+=id=>{if(id!=Ability.Dodge)mix.Play(id==Ability.Rush?Cue.RushOut:Cue.Shatter,.41f);};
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
