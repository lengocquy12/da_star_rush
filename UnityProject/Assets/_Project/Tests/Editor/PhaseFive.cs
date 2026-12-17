using System;
using UnityEngine;
using StarRush;
using static StarRush.Hero;

public static partial class PhaseFive
{
    static int count;
    static void Test(bool ok,string name) {
        if(!ok)throw new Exception("V5 FAIL "+name);
        count++;
    }
    static void Scenarios(bool strict)
    {
        foreach(int hz in new[]{30,60,120})
        foreach(float obstacle in new[]{10f,1.5f,0f}) {
            var a=new Fighter(NYX);
            var rival=new Fighter(Nova,1);
            float ended=-1,dt=1f/hz,now=0;
            a.Cast(0);
            while(a.Cloak>0 && now<3) {
                if(a.Impulse>0) {
                    a.Point+=a.RushStep(dt,Mathf.Max(0,obstacle-a.Point.z));
                    if(a.Impulse==0)ended=now+dt;
                }
                a.Tick(dt);now+=dt;
            }
            Debug.Log(FormattableString.Invariant($"V5 NYX hz={hz} wall={obstacle} Q=0 end={ended:F4} reveal={now:F4} hidden={now-ended:F4}"));
            if(strict)Test(ended>0 && Math.Abs(now-ended-2)<dt+.0002f && !a.Clock[0].Active,"2s after dash");
            a.Reset();a.Point=Vector3.zero;a.Target=rival;
            a.Attack(false,true,false,.55f);a.Cast(0);
            a.Point+=a.RushStep(.2f,obstacle);a.Tick(.2f);
            a.Attack(false,true,false,.2f);
            Test(!a.Scoped && a.Scope==0,"no charge");
            foreach(var d in new[]{7.99f,8,8.01f}) {
                rival.Point=a.Point+Vector3.right*d;
                Test(a.SeenBy(rival)==(d<=8),"silhouette "+d);
            }
            a.Dart=1;Test(a.SeenBy(rival),"revealed by dart");a.Dart=0;
            a.Tick(.2f);a.Attack(true,false,false,dt);
            Test(a.Cloak==0 && a.Attempts==1,"pistol reveals immediately");
            Debug.Log($"V5 pistol t=0.4 cloak={a.Cloak}");
        }
        for(int i=0;i<6;i++)for(int j=0;j<5;j++) {
            var ids=LeagueTactics.Team(i,(Hero)j);
            var template=LeagueTactics.Team(i);
            Test(ids[0]==(Hero)j,"captain");
            for(int k=0;k<5;k++){
                int n=Array.FindAll(ids,h=>(int)h==k).Length;
                Test(n<=2,"max 2");
                if(Array.FindAll(template,h=>(int)h==k).Length==2 && n<2) {
                    Debug.Log($"V5 lost pair {i}/{(Hero)j} {string.Join(",",ids)}");
                    if(strict)Test(false,"lost pair");
                }
            }
        }
    }
    public static void Before(){Scenarios(false);}
    public static void After(){
        count=0;Scenarios(true);
        var a=new Fighter(NYX);var target=new Fighter(Bolt,1);var peer=new Fighter(Nova);
        a.Clear=(x,y)=>false;
        a.Clock.Tick(99);a.Target=target;
        Test(!a.Cast(3) && a.Clock[3].Remaining==0,"cannot mark through wall");
        a.Clear=null;Test(a.Cast(3),"mark");
        a.Clear=(x,y)=>false;
        Test(a.SeesMark(target) && !peer.SeesMark(target) && !target.SeesMark(target),"owner only over wall");
        foreach(Hero role in Enum.GetValues(typeof(Hero))) {
            var f=new Fighter(role);
            Test(!f.Cast(3),"initial cooldown");f.Clock.Tick(5);var pending=f.Clock[3].Remaining;
            f.Lift(.5f);Test(!f.Cast(1) && f.Clock[1].Remaining==0,"launch");
            f.Tick(.5f);f.Target=target;f.Cast(1);
            f.Receive(600,Vector3.forward);
            Test(!f.Cast(0) && !f.Cast(1) && !f.Cast(3) && f.RayTime==0 && f.Song==0 && f.Mark==null && f.Temporary==0 && f.Shield==0,"death cleanup");
            f.Reset(false);Test(f.Clock[3].Remaining==pending-.5f,"death clock");
            f.Active=false;Test(!f.Cast(0) && !f.Cast(1),"disabled");
        }
        Debug.Log("V5 CONTRACT PASS "+count);
        LeagueChecks.Run();
    }
    public static void Models()
    {
        count=0;
        for(int i=0;i<5;i++)for(int k=0;k<2;k++){
            var key=new AppearanceDefinition(i,k).Key;
            var m=Resources.Load<GameObject>("League/"+key).GetComponentInChildren<SkinnedMeshRenderer>();
            Test(m && m.sharedMesh.vertexCount>5000 && m.sharedMesh.subMeshCount==6,key);
            Test(m.bones.Length>=20 && !Array.Exists(m.bones,t=>!t),key+" weights");
        }
        Debug.Log("V5 Models PASS "+count);
        PolishBuild.TestBuild();
    }
    public static void Feedback()
    {
        count=0;
        foreach(var id in new[]{"HealPing","LinkLost","Gauntlet","ShieldCrack","ScopeBell","ReturnVeil"}) {
            var clip=Resources.Load<AudioClip>("Arcade/"+id);
            Test(clip && clip.length>.2f && clip.channels==1,id);
        }
        foreach(Hero id in Enum.GetValues(typeof(Hero))) {
            var f=new Fighter(id);var b=new Fighter(Bolt,1);
            f.Target=b;f.Clock.Tick(99);
            int cast=0,expire=0,ready=0,reject=0;
            f.Clock.OnAbilityActivated+=x=>cast++;
            f.Clock.OnAbilityExpired+=x=>expire++;
            f.Clock.OnAbilityReady+=x=>ready++;
            f.Clock.OnAbilityRejected+=x=>reject++;
            foreach(int slot in new[]{0,1,3}) {
                Test(f.Cast(slot,false),"cast "+id+slot);
                Test(!f.Cast(slot,false),"refused "+id+slot);
                Test(f.Clock[slot].Active,"HUD "+id+slot);
            }
            for(int i=0;i<2800;i++)f.Tick(1f/30);
            Test(cast==3 && ready==3 && expire==3,"lifecycle "+id+" "+cast+"/"+expire+"/"+ready);
            Test(reject>=2 && reject<=3,"reject");
        }
        Debug.Log("V5 Feedback PASS "+count);
        After();
    }
    public static void Pilots()
    {
        count=0;
        bool Clear(Vector3 a,Vector3 b)=>!Physics.Linecast(a,b,1,QueryTriggerInteraction.Ignore);
        var start=Vector3.up*520;
        var a=new Fighter(Nova);var b=new Fighter(Pixie,1);
        a.Field=b.Field=new[]{a,b};a.Clear=b.Clear=Clear;
        void Setup() {
            a.Reset();b.Reset();a.Point=start;a.Forward=Vector3.forward;
            b.Point=start+Vector3.forward*15;
        }
        Setup();
        var wall=new GameObject("Sight break");
        try {
            var obstacle=wall.AddComponent<BoxCollider>();obstacle.size=new Vector3(6,4,1);
            wall.transform.position=start+Vector3.forward*5;
            Physics.SyncTransforms();
            var ai=new ArenaPilot(a,0,18,BotLevel.Normal);
            for(int i=0;i<30;i++)ai.Plan(i/30f,1f/30);
            Test(!ai.HasSight && a.Attempts==0 && ai.Detours>0,"blind corner");
            wall.transform.position=start+new Vector3(.4f,0,.3f);
            obstacle.size=new Vector3(.25f,1,.21f);Physics.SyncTransforms();
            Test(ArenaPilot.FireLine(a,a.Point+Vector3.up*.94f,a.Point+Vector3.right*.8f+Vector3.forward*.6f,Vector3.forward,false,out _)==null,"muzzle caught");
            obstacle.enabled=false;Physics.SyncTransforms();
            float last=100;
            foreach(BotLevel tier in Enum.GetValues(typeof(BotLevel))) {
                int hits=0,shots=0;
                for(int seed=88;seed<98;seed++){
                Setup();
                ai=new ArenaPilot(a,0,seed,tier);
                for(int i=0;i<120;i++) {
                    b.Point=start+Vector3.forward*15+Vector3.right*Mathf.Sin(i*.17f)*3;
                    a.Tick(1f/30);ai.Plan(i/30f,1f/30);
                    if(!b.Alive)b.Reset(false);
                }
                hits+=a.Contacts;shots+=a.Attempts;
                }
                Debug.Log($"V5 ten seeds {tier} result={hits}/{shots}");
                Debug.Log($"V5 moving {tier} fire={ai.FirstFire} hits={a.Contacts}/{a.Attempts} error={ai.Error}");
                Test(ai.FirstFire>0 && ai.FirstFire<last && a.Attempts>0 && a.Contacts<a.Attempts,"latency and true misses");
                last=ai.FirstFire;
                var seen=ai.LastSeen;b.Cloak=2;b.Point+=Vector3.right*7;
                ai.Plan(5,.1f);Test(!ai.HasSight && ai.LastSeen==seen,"hidden position");
            }
            var lyra=new Fighter(Lyra);lyra.Point=start;
            a.Point=start+Vector3.forward*3;a.HP=4;
            lyra.Field=new[]{lyra,a};
            ai=new ArenaPilot(lyra,4,9,BotLevel.Normal);
            for(int j=0;j<45;j++){lyra.Tick(1f/30);ai.Plan(j/30f,1f/30);Fighter.Support(lyra.Field,1f/30);}
            Test(a.HP>4 && lyra.EffectiveHeal>0,"heal without foe");
        } finally {UnityEngine.Object.DestroyImmediate(wall);}
        Debug.Log("V5 Pilots PASS "+count);

    }
    public static void Layout()
    {
        count=0;
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/GameplayTest.unity");
        var root=ArenaLayout.Install();
        for(float z=-16;z<=16;z+=.5f){
            if(Mathf.Abs(z)<3 || Mathf.Abs(z)>6 && Mathf.Abs(z)<13)continue;
            string blockers="";
            foreach(var hit in Physics.RaycastAll(new Vector3(-22.5f,1,z),Vector3.right,45,1,QueryTriggerInteraction.Ignore))
                blockers+=hit.collider.name+" x="+hit.point.x+" ";
            Debug.Log("V5 line "+z+" "+blockers);
        }
        bool Solid(Vector3 a,Vector3 b)=>Physics.Linecast(a,b,1,QueryTriggerInteraction.Ignore);
        var roster=new Fighter[10];
        for(int i=0;i<10;i++) {
            var p=ArenaLayout.Post(i);
            var actor=roster[i]=new Fighter((Hero)(i%5),i/5);
            actor.Point=p;actor.Field=roster;
            Test(!Physics.CheckSphere(p,.36f,1,QueryTriggerInteraction.Ignore),"inside "+i);
            Test(Physics.Raycast(p,Vector3.down,1.4f,1,QueryTriggerInteraction.Ignore),"floor "+i);
            Test(Solid(p,ArenaLayout.Post((i+5)%10)),"mirror "+i);
            Test(!Solid(p,p+new Vector3(i<5?-2:2,.84f,0)),"chase camera "+i);
        }
        for(int s=-1;s<=1;s+=2) {
            var a=new Vector3(s*22.5f,1,0);
            foreach(int t in new[]{-1,1}) {
                var b=new Vector3(0,1,4*t);
                Test(!Physics.SphereCast(a+b-Vector3.up,.31f,-s*Vector3.right,out _,22.5f,1,QueryTriggerInteraction.Ignore),"main "+s+" "+t);
                Test(!Solid(new Vector3(s*15,1,14.7f*t),new Vector3(-s*15,1,14.7f*t)),"wing "+t);
            }
            var pixie=roster[s<0?1:6];pixie.Point=a;pixie.Forward=Vector3.left*s;
            pixie.Clear=(p,q)=>!Solid(p,q);
            Test(pixie.Cast(1) && !Solid(a,pixie.RayEnd) && (pixie.RayEnd-a).magnitude<3,"rail");
            var safe=ArenaLayout.Select(roster,s<0?0:5);
            Test(!Physics.CheckSphere(safe,.31f,1,QueryTriggerInteraction.Ignore),"fallback");
        }
        for(int i=0;i<5;i++)for(int j=5;j<10;j++)
            Test(Solid(ArenaLayout.Post(i),ArenaLayout.Post(j)),"crossfire "+i+" vs "+j);
        UnityEngine.Object.DestroyImmediate(root);
        Test(!Solid(new Vector3(-22.5f,1,0),new Vector3(-15,1,0)),"training");
        Debug.Log("V5 Layout PASS "+count);

    }
    public static void Scores()
    {
        count=0;
        var p=new Fighter(Nova);var medic=new Fighter(Lyra);
        var red=new Fighter(Pixie,1);var b=new Fighter(Bolt,1);
        Fighter[] all={p,medic,red,b};foreach(var f in all)f.Field=all;
        var l=new MatchLedger(all);
        void Begin(){foreach(var f in all)f.Reset();l.Reset();}
        void Spawn(int i){all[i].Reset(false);l.Spawn(i);}
        void ShortHit(Fighter from,Fighter to){from.Deal(to,800);}
        foreach(float offset in new[]{4.99f,5,5.01f}) {
            Begin();
            p.Deal(medic,100);Test(medic.HP==medic.MaxHP && l.Damage[0]==0,"friendly fire");
            medic.Deal(red,4);medic.Deal(red,2);l.Now=offset;
            ShortHit(p,red);ShortHit(p,red);
            Test(l.Score(0)==1 && l.K[0]==1 && l.D[2]==1 && l.A[1]==(offset<=5?1:0),"assist edge");
            Test(l.Damage[0]==red.MaxHP+red.MaxArmor-6,"overflow");
            Spawn(2);
            float hp=red.HP;p.Deal(red,30);Test(hp==red.HP && red.Protection==1.5f,"safe spawn");
            Test(!red.Cast(0,true) && red.Protection>0 && red.Cast(1) && red.Protection==0,"guard cast");
            l.Fall(2);Test(l.Score(0)==1 && l.D[2]==2,"fresh fall");
            Spawn(2);red.Tick(1.5f);Test(red.Protection==0,"protection timeout");
            p.Deal(red,13);medic.Deal(red,4);l.Now+=offset;l.Fall(2);
            Test(l.K[1]==(offset<=5?1:0) && l.A[0]==l.K[1],"last hit fall");
        }
        Begin();
        l.Now=MatchRules.Duration;
        Test(l.CloseStep() && l.MVP==-1 && l.Winner==-1,"zero draw");
        Begin();
        medic.HP-=6;medic.Heal(90,medic);Test(l.Value(1)==0,"exclude self");
        p.HP-=5;p.Heal(90,medic);Test(l.Value(1)==1.25f,"effective only");
        ShortHit(red,medic);
        l.Now=300;
        Test(l.CloseStep() && l.Winner==1 && l.MVP==2 && !medic.Active,"time during KO");
        foreach(int extra in new[]{0,1}){
            Begin();
            for(int i=0;i<30;i++) {
                ShortHit(p,red);ShortHit(b,medic);
                if(i<29) {
                    Test(!l.CloseStep(),"not early");
                    Spawn(2);Spawn(1);red.Tick(1.5f);medic.Tick(1.5f);
                }
            }
            if(extra==1)ShortHit(b,p);
            Test(l.CloseStep() && l.Winner==(extra==0?-1:1) && l.Log.Count==60+extra,"same-step threshold");
            ShortHit(p,b);l.Fall(3);
            Test(l.CloseStep() && l.Log.Count==60+extra && !b.Cast(1),"sealed");
        }
        Begin();
        red.Storm=2;red.RainCenter=p.Point;b.Point=Vector3.right*40;medic.Point=b.Point;
        p.HP=1;p.Armor=0;red.Tick(1);
        Test(l.K[2]==1 && l.Log[0].Victim==0,"delayed storm");
        Spawn(0);p.Attack(true,false,false,.05f);Test(p.Protection==0,"guard shot");
        Begin();
        l.Now=300;p.Deal(red,15);medic.Deal(red,15);
        Test(l.CloseStep() && l.MVP==0,"tie ID");
        Begin();p.Deal(red,15);medic.Deal(red,15);l.Fall(0);l.Now=300;
        Test(l.CloseStep() && l.MVP==1,"tie death");
        Debug.Log("V5 Scores PASS "+count);

    }
    public static void VerifyRound()
    {
        count=0;
        Scores();
        Debug.Log("V5 VerifyRound PASS "+count);
        PolishBuild.TestBuild();
    }
    public static void VerifyAndShip()
    {
        Pilots();
        Scores();
        Feedback();
        Layout();
        LeagueMatrix.Release();
    }
}
