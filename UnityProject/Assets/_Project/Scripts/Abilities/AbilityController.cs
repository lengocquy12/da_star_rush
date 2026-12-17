using System;
using UnityEngine;

namespace StarRush
{
    public enum Ability { Rush, Barrier, Dodge, Ultimate }
    public enum AbilityPhase { Ready, Activated, Active, Cooldown, Disabled }

    public readonly struct AbilityDefinition
    {
        public readonly string Title, Hint;
        public readonly float Duration, Cooldown;
        public const float RushFactor = 1.24f;
        public const float FieldBoost = 4;
        public AbilityDefinition(string title, float duration, float cooldown, string hint)
        { Title=title; Duration=duration; Cooldown=cooldown; Hint=hint; }
    }

    public sealed class AbilityState
    {
        public readonly AbilityDefinition Spec;
        public float Remaining { get; internal set; }
        internal float? Window;
        public float ActiveLeft => Ended ? 0 : Window ?? Mathf.Max(0,Remaining-(Spec.Cooldown-Spec.Duration));
        public bool Active => Uses>0 && ActiveLeft>0 && !Ended;
        internal bool Ended;
        public AbilityPhase Phase => !Available ? AbilityPhase.Disabled : Remaining<=0 ? AbilityPhase.Ready :
            !Active ? AbilityPhase.Cooldown : Spec.Duration-ActiveLeft<.18f ? AbilityPhase.Activated : AbilityPhase.Active;
        public bool Available { get; internal set; }=true;
        public int Uses { get; internal set; }
        internal float feedback;
        public float Flash { get; internal set; }
        public float Reject { get; internal set; }
        internal AbilityState(AbilityDefinition spec) {Spec=spec;}
    }

    // The simulation owns this clock. Cooldown starts on the same tick as activation.
    public sealed class AbilityController
    {
        readonly AbilityState[] states=new AbilityState[4];
        public AbilityController(){Configure(Hero.Nova);}
        public void Configure(Hero hero)
        {
            var kit=ClassDefinition.Get((int)hero).Kit;
            for(int i=0;i<states.Length;i++)states[i]=new AbilityState(kit[i]);
            Reset();
        }
        public AbilityState this[int i]=>states[i];
        public AbilityState this[Ability a]=>states[(int)a];
        public event Action<Ability> OnAbilityActivated, OnAbilityExpired, OnAbilityReady, OnAbilityRejected;
        public event Action<Vector3> OnShieldAbsorbed;
        public event Action OnDodge, OnReset;

        public bool Request(Ability id, bool allowed=true)
        {
            var state=this[id];
            if(!allowed || !state.Available || state.Remaining>0) {
                if(state.feedback<=0 && state.Available) {
                    state.feedback=.48f; state.Reject=.22f;
                    OnAbilityRejected?.Invoke(id);
                }
                return false;
            }
            state.Remaining=state.Spec.Cooldown;
            state.Window=null;state.Ended=false;
            state.Uses++;
            state.Flash=.23f; state.Reject=0;
            OnAbilityActivated?.Invoke(id);
            if(id==Ability.Dodge) OnDodge?.Invoke();
            return true;
        }

        public void Refresh(Ability id)
        {
            End(id);this[id].Remaining=0;this[id].Flash=.3f;
            OnAbilityReady?.Invoke(id);
        }
        public void End(Ability id)
        {
            if(!this[id].Active)return;
            this[id].Ended=true;
            OnAbilityExpired?.Invoke(id);
        }
        public bool Protect(Vector3 source)
        {
            if(!this[Ability.Barrier].Active) return false;
            OnShieldAbsorbed?.Invoke(source);
            return true;
        }

        public void Tick(float dt)
        {
            for(int i=0;i<states.Length;i++) {
                var s=states[i];
                s.feedback=Mathf.Max(0,s.feedback-dt);
                s.Flash=Mathf.Max(0,s.Flash-dt);
                s.Reject=Mathf.Max(0,s.Reject-dt);
                if(s.Remaining<=0) continue;
                bool active=s.Active;
                s.Remaining=Mathf.Max(0,s.Remaining-dt);
                if(s.Remaining<.0005f) s.Remaining=0;
                float boundary=s.Spec.Cooldown-s.Spec.Duration;
                if(active && !s.Window.HasValue && s.Remaining<=boundary+.0001f) {
                    s.Remaining=Mathf.Min(boundary,s.Remaining);
                    OnAbilityExpired?.Invoke((Ability)i);
                }
                if(s.Remaining<=0) { s.Flash=.33f; OnAbilityReady?.Invoke((Ability)i); }
            }
        }

        public void ClearUses()
        {
            foreach(var state in states) state.Uses=0;
        }
        public void Reset(bool enabled=true)
        {
            foreach(var s in states) {
                s.Window=null;s.Ended=true; s.Available=enabled;
                s.Remaining=s.Flash=s.feedback=s.Reject=0;
            }
            states[3].Remaining=states[3].Spec.Cooldown;
            OnReset?.Invoke();
        }
    }
}
