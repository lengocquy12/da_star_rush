using UnityEngine;
using static StarRush.VFXPool;

namespace StarRush
{
    public sealed partial class EquipmentController
    {
        public float LastDamage,LastRange,ReportLeft;
        public Fighter Unit=>runner.Unit;
        Vector3 emitter,endpoint;
        void BindLeague()
        {
            Unit.Clear=(a,b)=>!Physics.Linecast(a,b,1,QueryTriggerInteraction.Ignore);
            Unit.Fired+=ShowShot;
            Unit.Damage+=ShowDamage;
        }
        void ResetLeague()
        {
            Unit.Ammo=30;Unit.Reload=0;Unit.Target=null;
            ReportLeft=0;
            Unit.Field=new Fighter[Bots.Length+1];
            Unit.Field[0]=Unit;
            for(int i=0;i<Bots.Length;i++) {
                var f=new Fighter(Hero.Nova,1,null,Round.Free?TrialRules.TargetHp:24,Round.Free?TrialRules.TargetArmor:12);
                f.Active=false;
                f.Field=Unit.Field;
                Unit.Field[i+1]=f;
                Bots[i].Bind(f);
            }
        }
        void Synchronize()
        {
            ReportLeft=Fighter.Down(ReportLeft,Time.deltaTime);
        }
        void FireLeague(Vector3 from,Vector3 to,float dt,bool reload)
        {
            if(!Round.Running || runner.IsDown || Swap>0)return;
            emitter=from;endpoint=to;
            float before=Reload;
            Unit.Attack(Trigger,Zoom,reload,dt);
            Reload=Unit.Reload;
            if(before==0 && Reload>0)GameAudioManager.Current.Play(Cue.Refill,.52f);
            if(before>0 && Reload==0)GameAudioManager.Current.Play(Cue.Ready,.32f);
            if(Trigger && !Unit.Ultimate && Unit.Ammo==0 && Reload<=0 && Empty<=0 && Unit.Delay<=0) {
                Empty=.5f;GameAudioManager.Current.Play(Cue.Dry,.48f);
            }
        }
        void ShowShot(Fighter target)
        {
            Origin=emitter;Impact=endpoint;
            Flash=.122f;Shots++;
            animationRig.Recoil(.85f);
            GameAudioManager.Current.Play(Spec.Sound,.5f,Unit.Ultimate?1.25f:Unit.Tempo>0?1.14f:1);
            runner.Fx.Pool.Burst(Origin,4,Spec.Tint,.38f);
            runner.Fx.Pool.Burst(Impact,target!=null?10:4,target!=null?Yellow:Spec.Tint,.7f);
            if(target!=null)Hits++;
            else Round.Shot(null,false);
        }
        void ShowDamage(Fighter target,float damage,bool cleared)
        {
            LastDamage=damage;LastRange=Vector3.Distance(Unit.Point,target.Point);ReportLeft=1.2f;
            Hit=.19f;
            if(cleared)Completed++;
            foreach(var bot in Bots)if(bot.Unit==target) {
                bot.React(runner.Fx.Pool);
                Round.Shot(bot,cleared);
                break;
            }
            if(!runner.Source && Round.Free)
                Debug.Log($"DUEL {Unit.Id} hit={damage:0.##} range={LastRange:0.00} HP={target.HP:0.#} armor={target.Armor:0.#}");
            GameAudioManager.Current.Play(cleared?Cue.Pop:Cue.Contact,.48f);
        }
    }
}
