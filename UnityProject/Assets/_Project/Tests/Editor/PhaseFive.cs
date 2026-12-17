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
}
