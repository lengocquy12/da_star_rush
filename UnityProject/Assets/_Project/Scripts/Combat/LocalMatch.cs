using UnityEngine;
using static StarRush.VFXPool;

namespace StarRush
{
    // Local-only match. The host remains a normal ParkRunner. Other players have animated
    // rigs and scene sweeps, but call the very same Fighter methods as the host.
    public sealed class LocalMatch
    {
        readonly Fighter host;
        readonly Transform eye;
        readonly CombatArt art;
        readonly ParkRunner runner;
        readonly Actor[] actors=new Actor[9];
        readonly Fighter[] team=new Fighter[10];
        public Fighter[] Team=>team;
        public MatchLedger Ledger {get;}
        public int Score(int side)=>Ledger.Score(side);
        public LocalMatch(ParkRunner player,CombatArt palette,Transform camera)
        {
            runner=player;art=palette;eye=camera;host=player.Unit;
            var blue=LeagueTactics.Team(LeagueTactics.Lineup,host.Id);
            var red=LeagueTactics.Team(0);
            ArenaLayout.Install();
            team[0]=host;
            for(int slot=1;slot<10;slot++) {
                int side=slot/5,index=slot%5;
                var id=side==0?blue[index]:red[index];
                var f=team[slot]=new Fighter(id,side);
                f.Field=team;f.Clear=host.Clear;
                var home=ArenaLayout.Post(slot);
                actors[slot-1]=new Actor(this,slot,f,home);
            }
            Ledger=new MatchLedger(team);
            Reset();
        }
        public void Reset()
        {
            Ledger.Reset();host.Field=team;
            host.Point=ArenaLayout.Post(0);host.Forward=Vector3.right;
            runner.Reposition(host.Point-Vector3.up);
            foreach(var pawn in actors)pawn.Spawn(true);
        }
        public void Tick(float now,float dt)
        {
            if(Ledger.Ended)return;
            Ledger.Now=now;
            for(int j=0;j<actors.Length;j++)actors[(j+(int)(now*30))%actors.Length].Step(now,dt);
            // Resolve healing after the host input has run, including an immediate R cancel.
        }
        internal void StressFormation() {
            if(!PolishProbe.Running || !Application.isBatchMode)return;
            for(int i=0;i<team.Length;i++) {
                var p=new Vector3(i<5?-5:5,1.08f,-16.3f+(i%5)*.74f);
                if(i==0){runner.Reposition(p-Vector3.up);host.Point=p;}
                else actors[i-1].Warp(p);
            }
            Physics.SyncTransforms();
        }
        public void Draw(VFXPool pool)
        {
            foreach(var pawn in actors)pawn.Draw(pool);
        }
        public Fighter Trace(Ray ray,ref float range,bool friends)
        {
            return ArenaPilot.Intersect(host,ray,ref range,friends);
        }
        sealed class Actor
        {
            public readonly Fighter unit;
            public readonly ArenaPilot pilot;
            readonly int index;
            readonly LocalMatch arena;
            readonly NovaMotion body;
            readonly SkinnedMeshRenderer skin;
            readonly Transform hand,weapon;
            readonly Vector3 home;
            readonly CharacterController motor;
            Vector3 shotEnd;
            float revival,flash,fall;
            public Actor(LocalMatch match,int seq,Fighter f,Vector3 spawn)
            {
                arena=match;unit=f;home=spawn;index=seq;
                pilot=new ArenaPilot(f,seq,ArenaPilot.Seed,ArenaPilot.Difficulty);
                var root=new GameObject("League "+seq+" "+f.Id);
                root.layer=2;
                root.transform.SetParent(match.art.transform.parent,false);
                motor=root.AddComponent<CharacterController>();
                motor.height=1.65f;motor.center=Vector3.up*.85f;motor.radius=.31f;
                motor.stepOffset=.29f;motor.skinWidth=.04f;
                body=Object.Instantiate(match.runner.body,root.transform,false);
                body.Combat=unit;
                body.transform.localPosition=Vector3.zero;
                foreach(var t in body.GetComponentsInChildren<Transform>(true)) {
                    if(t.name=="HandR")hand=t;
                    if(t.name=="Nova • palm socket" || t.name=="Comet ribbon") {
                        t.gameObject.SetActive(false);Object.Destroy(t.gameObject);
                    }
                }
                LeagueRoster.Dress(body,new AppearanceDefinition((int)f.Id,(seq+seq/5)%2));
                skin=body.rig.GetComponentInChildren<SkinnedMeshRenderer>();
                body.rig.cullingMode=AnimatorCullingMode.CullUpdateTransforms;
                if(f.Id!=Hero.Bolt)weapon=match.art.Model(EquipmentController.Loadout(f.Id).Model,root.transform);
                f.Hurt+=owner=>{
                    if(f.Alive)body.Hit();
                    else {revival=MatchRules.Respawn;body.Action("Knockout",1.05f);}
                };
                f.Fired+=victim=>{
                    flash=.125f;shotEnd=victim!=null?victim.Point:f.Id==Hero.Bolt?f.Point+f.Forward*1.45f:f.Aim;
                    GameAudioManager.Current.ClassSound(unit.Id,0,.09f);
                };
                f.Clock.OnAbilityActivated+=skill=>{
                    match.runner.Fx.Pool.Burst(f.Point,6,f.Team==0?Aqua:Coral,.89f);
                    if(f.Id==Hero.NYX && skill==Ability.Rush)GameAudioManager.Current.Play(Cue.Dodge,.25f);
                };
            }
            public void Warp(Vector3 p) {
                motor.enabled=false;unit.Point=p;motor.transform.position=p-Vector3.up;
                motor.enabled=true;pilot.Reset();
            }
            public void Spawn(bool fresh)
            {
                unit.Reset(fresh);arena.Ledger.Spawn(index,!fresh);
                motor.enabled=false;
                unit.Point=fresh?home:ArenaLayout.Select(arena.team,index);
                motor.transform.position=unit.Point-Vector3.up;motor.enabled=true;
                unit.Forward=unit.Team==0?Vector3.right:Vector3.left;
                pilot.Reset();flash=fall=revival=0;
                skin.enabled=true;
                if(!fresh)body.Action("Respawn",.5f);
            }
            public void Step(float now,float dt)
            {
                var u=unit;
                if(!u.Alive) {
                    if(weapon)weapon.gameObject.SetActive(false);
                    skin.enabled=revival>1.5f;
                    if((revival-=dt)<=0)Spawn(false);
                    return;
                }
                u.Tick(dt);
                bool before=u.Scoped;
                Vector3 move=pilot.Plan(now,dt);
                if(!before && u.Scoped && u.SeenBy(arena.host))GameAudioManager.Current.Play(Cue.ScopeBell,.21f);
                if(u.Impulse>0) {
                    float wall=Physics.SphereCast(u.Point,.32f,u.Force,out var stop,dt*30+.03f,1,QueryTriggerInteraction.Ignore)
                        ?Mathf.Max(0,stop.distance-.02f):100;
                    move=u.RushStep(dt,wall)/dt;
                }
                var old=motor.transform.position;
                fall=pilot.Air>0?15*(pilot.Air-.44f):u.Launch>0?24*(u.Launch-.25f):motor.isGrounded?-2:Mathf.Max(-16,fall-dt*24);
                motor.Move((move+Vector3.up*fall)*dt);
                u.Point=motor.transform.position+Vector3.up;
                if(u.Point.y< -3 || Mathf.Abs(u.Point.x)>48 || Mathf.Abs(u.Point.z)>32){arena.Ledger.Fall(index);return;}
                var velocity=Vector3.ProjectOnPlane(motor.transform.position-old,Vector3.up)/dt;
                u.Grounded=motor.isGrounded;
                if(u.Id==Hero.Pixie)u.Skate(velocity.magnitude,u.Grounded,dt);
                body.Drive(velocity,fall,u.Grounded,false,false,false,Mathf.Atan2(u.Forward.x,u.Forward.z)*Mathf.Rad2Deg,.09f,dt,u.SpeedFactor);
                skin.enabled=u.SeenBy(arena.host);
                body.Veil(u.Cloak>0);
                if(body.rig.isInitialized && body.rig.layerCount>2) {
                    body.rig.SetLayerWeight(2,flash>0?.98f:.64f);
                    if(flash>.117f)body.rig.CrossFadeInFixedTime("Equipment.Fire",.05f,2,0);
                }
                if(weapon) {
                    weapon.gameObject.SetActive(skin.enabled && u.Cloak<=0);
                    weapon.SetPositionAndRotation(hand.position+u.Forward*.06f,Quaternion.LookRotation(u.Forward));
                }
                flash=Mathf.Max(0,flash-dt);
            }
            public void Draw(VFXPool p)
            {
                var u=unit;
                if(!u.Alive || !skin.enabled)return;
                var v=arena.eye.right;var t=Time.time;
                var center=u.Point;var top=center+Vector3.up*1.06f;var c=u.Team==0?Aqua:Coral;
                float ratio=(u.HP+u.Armor)/(u.MaxHP+u.MaxArmor);
                var start=top-v*.43f;
                p.Stroke(start,top+v*.43f,.071f,new Color(.02f,.03f,.13f));
                p.Stroke(start,start+v*(.86f*ratio),.046f,c);
                if(u.Team==0) {
                    p.Stroke(start-v*.24f,start-v*.06f,.041f,c);
                    p.Stroke(start-v*.15f-Vector3.up*.09f,start-v*.15f+Vector3.up*.09f,.041f,c);
                } else p.Star(start-v*.15f,.12f,c,0,true);
                if(u.Protection>0)p.Hoop(center,v,Vector3.up,1,.037f,Yellow);
                if(u.HealFlash>0)p.Star(center+Vector3.up*.8f,.18f,Aqua,t,true);
                if(flash>0)p.Stroke(hand.position,shotEnd,.031f,Fade(c,flash*7));
                if(u.Link!=null)p.Stroke(hand.position,u.Link.Point,.052f,Aqua);
                if(u.RayTime>0)p.Stroke(u.RayStart-Vector3.up*.88f,u.RayEnd-Vector3.up*.88f,.086f,c);
                if(u.Storm>0)p.Floor(new Vector3(u.RainCenter.x,.13f,u.RainCenter.z),4,.082f,Coral,t);
                if(u.Song>0)p.Floor(u.FieldE-Vector3.up*.87f,4,.07f,c,t,.82f);
                if(u.Sanctuary>0)p.Floor(u.FieldF-Vector3.up*.85f,TrialRules.Ward,.08f,Yellow,t);
                if(u.Scoped)p.Star(hand.position+u.Forward*.4f+Vector3.up*.21f,.19f,Yellow,t*5);
                if(u.Shield>0 || u.Block)p.Hoop(center,v,Vector3.up,.97f,.061f,c,t,.9f);
                if(u.Ultimate)p.Floor(center-Vector3.up*.86f,.64f,.078f,Yellow,t);
            }
        }
    }
}
