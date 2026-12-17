using System;
using StarRush;
using UnityEngine;
using static StarRush.Hero;

// Test time advances only through the same combat clock as the player.
public static partial class LeagueChecks
{
    static int passed;
    static void Check(bool condition,string what)
    {
        if(!condition)throw new Exception("LEAGUE FAIL "+what);
        passed++;
    }
    static void Near(float actual,float wanted,string what,float eps=.012f)=>
        Check(Mathf.Abs(actual-wanted)<eps,what+" got "+actual+" expected "+wanted);
    static Fighter Dummy(float hp=5000,int team=1)=>new Fighter(Nova,team,null,hp,0);
    static void Wait(Fighter a,float seconds)
    {
        while(seconds>.0001f) {a.Tick(Mathf.Min(seconds,1f/60));seconds-=1f/60;}
    }
    static Fighter Make(Hero id,int gender)
    {
        var look=new AppearanceDefinition((int)id,gender);
        Check(look.Portrait && Resources.Load<GameObject>("League/"+look.Key),"assets "+look.Key);
        var f=new Fighter(look.Class.Id);
        Check(!f.Cast(3) && f.Clock[3].Remaining==f.Def.Kit[3].Cooldown,"F locked");
        return f;
    }
    static void Shooter(int gender)
    {
        var a=Make(Nova,gender);
        a.Stamina=12;a.Cast(0);a.Cast(1);a.Receive(85,Vector3.zero);
        Check(a.Shield==0 && a.Armor==15 && a.HP==120 && !a.Clock[1].Active && a.Stamina==100,"shield overflow");
        Near(a.Speed(true),9.3f,"sprint Q");Near(a.Speed(false),6.82f,"run Q");
        Check(!a.Cast(1),"cooldown");
        a.Reset();a.Cast(1);a.Receive(102,Vector3.zero);Near(a.HP,118,"isolated vs shield");
        foreach(int fps in new[]{30,60,120}) {
            a.Reset();a.Target=Dummy();float dt=1f/fps;
            for(int i=0;i<fps*4/5;i++){a.Tick(dt);a.Attack(true,false,false,dt);}
            Check(a.Attempts==5 && a.Tempo>0 && a.PassiveCD>0,"5 hits / "+fps);
            a.Reset();a.Target=Dummy();a.PassiveCD=3;
            for(int i=0;i<fps;i++){a.Tick(dt);a.Attack(true,false,false,dt);}
            Check(a.Attempts==6,"base rate / "+fps+" count="+a.Attempts);
            Near(a.TotalDealt,72,"damage 1s");
            a.Attack(false,false,true,dt);Wait(a,1.5f);Check(a.Ammo==24,"still loading");
            Wait(a,.11f);Check(a.Ammo==30,"full");
        }
        Wait(a,73);Check(a.Cast(3),"F available");
        Near(a.Rate,7.2f,"F rate");a.Attack(true,false,false,.01f);
        Check(a.Ammo==30,"F ammo");a.Reset();Check(!a.Cast(3),"replay");
    }
    static void Archer(int gender)
    {
        foreach(int hz in new[]{30,60,120}) {
            var a=Make(Pixie,gender);var b=Dummy();var peer=Make(Pixie,1-gender);var c=Dummy();
            a.Field=new[]{a,b,c,peer};a.Target=b;
            float dt=1f/hz;
            for(int i=0;i<2*hz;i++)a.Skate(4,true,dt);
            Near(a.Momentum,100,"moving");
            a.Attack(true,false,false,dt);a.Attack(true,false,true,dt);a.Attack(false,false,false,dt);
            Check(a.Momentum==100 && a.Attempts==0,"cancel");
            for(int i=0;i<hz*3/5;i++)a.Attack(true,false,false,dt);
            a.Attack(false,false,false,dt);
            Near(5000-b.HP,87,"charged hit");Near(5000-c.HP,15,"splash");
            Check(!a.Cast(0,true) && a.Cast(0,false),"air");
            a.Cast(1);peer.Cast(1);
            a.Momentum=0;
            Check(a.OnRail(a.Point) && !a.Board(a) && !a.Board(peer) && a.Momentum==0,"crossing / no duplicate");
            for(int i=0;i<hz;i++)a.Skate(0,true,dt);
            Near(a.Momentum,0,"wall");
            Wait(a,81);a.Target=Dummy(20);a.Field=new[]{a,a.Target};a.Cast(3);Wait(a,4);
            Check(!a.Target.Alive && a.Momentum==100,"rain");
        }
    }
    static void Brawler(int gender)
    {
        foreach(int hz in new[]{30,60,120}) {
            var a=Make(Bolt,gender);var b=Dummy();var c=Dummy();float dt=1f/hz;
            a.Field=new[]{a,c,b};b.Point=Vector3.forward*6;c.Point=Vector3.forward*10;
            a.Cast(0);
            for(int i=0;i<hz;i++)a.Point+=a.RushStep(dt,20);
            Near(a.Point.z,5.24f,"first foe");Near(b.HP,4970,"dash");
            a.Cast(1);a.Armor=61;Check(b.Launch==.5f,"lift");
            a.Field=new[]{b,b};
            for(int i=0;i<hz*3/2;i++) {a.Attack(true,false,false,dt);a.Tick(dt);}
            Near(a.TotalDealt,157,"combo");Near(a.Armor,70,"armor cap");
            a.Reset();a.Point=Vector3.zero;a.Cast(0);a.Point+=a.RushStep(.3f,2);
            Near(a.Point.z,2,"wall");
            a.Attack(false,true,false,dt);a.Receive(20,a.Point+Vector3.forward);Near(a.Armor,60,"front");
            a.Receive(20,a.Point+Vector3.back);Near(a.Armor,40,"rear");
            for(int j=1;j<hz*4;j++)a.Attack(false,true,false,dt);
            Near(a.Stamina,0,"exhaust");a.Attack(false,true,false,dt);Check(!a.Block,"block ends");
            a.Reset();a.Field=new[]{b};b.Point=Vector3.forward;a.Grounded=false;
            a.Attack(true,false,false,dt);a.Grounded=true;a.Tick(dt);
            Near(a.TotalDealt,25,"landing");
            Wait(a,86);a.Cast(3);a.Receive(40,Vector3.forward);
            Near(a.Temporary,30,"temp");Near(a.Armor,70,"base");Near(a.Speed(true),8.51f,"F sprint");
            Wait(a,7.1f);Near(a.Temporary,0,"expired");
        }
    }
    static void Scout(int gender)
    {
        var a=Make(NYX,gender);
        var b=Dummy();var ally=Dummy();
        b.Point=Vector3.forward*9;ally.Point=b.Point+Vector3.right*8;
        a.Field=new[]{a,b,ally};a.Target=b;
        foreach(int n in new[]{0,30,60,61}) {
            if(n>60)ally.Point+=Vector3.right*.1f;
            a.Reset();a.Target=b;
            for(int j=0;j<n;j++)a.Attack(false,true,false,1f/60);
            a.Attack(true,true,false,1f/60);
            Near(a.Speed(true),2.61f,"scope speed");
            Near(a.TotalDealt,n==0?45:n==30?65:n==60?85:102,"scope");
        }
        a.Attack(true,false,false,.01f);a.Tick(.34f);a.Attack(true,false,false,.01f);
        Near(a.TotalDealt,102,"swap locked");
        a.Tick(.01f);a.Attack(true,false,false,.01f);Near(a.TotalDealt,120,"secondary");
        a.Reset();a.Attack(false,true,false,.78f);a.Cast(0);a.Attack(false,true,false,.1f);
        Check(!a.Scoped && a.Scope==0 && !a.SeenBy(b),"stealth");
        b.Point=Vector3.forward*7;Check(a.SeenBy(b),"silhouette");
        Wait(a,81);a.Target=b;
        Check(a.Cast(3) && a.SeesMark(b) && !ally.SeesMark(b),"private hunt");
        a.Attack(false,true,false,.5f);Near(a.AimFraction,1,"quick");
        a.Cast(0);a.Deal(ally,6000);Check(a.Clock[0].Remaining>0,"wrong kill");
        a.Deal(b,6000);Check(a.Cast(0) && a.Refund,"refund");
        b.Reset();a.Deal(b,6000);Check(!a.Cast(0),"once");
        a.Reset();Check(!a.Cast(3) && a.Mark==null,"class reset");
        a.Ammo=0;a.Attack(false,false,true,.01f);Wait(a,2.22f);Check(a.Ammo==4,"magazine");
    }
    static void Medic(int gender)
    {
        foreach(int hz in new[]{30,60,120}) {
            var a=Make(Lyra,gender);var b=Dummy(350,0);var c=Make(Lyra,1-gender);
            float dt=1f/hz;
            var group=new[]{a,b,c};
            foreach(var f in group)f.Field=group;
            b.HP=1;a.Target=b;
            for(int j=0;j<5*hz;j++){a.Tick(dt);a.Attack(true,true,false,dt);Fighter.Support(group,dt);}
            Near(a.Mana,25,"beam mana");Near(b.HP,91,"beam healing");Near(a.Attempts,0,"exclusive");
            a.Clear=(x,y)=>false;a.Tick(dt);Check(a.Link==null,"occlusion");
            a.Clear=null;a.Attack(false,true,false,dt);Check(a.Link==null,"release after break");
            a.Attack(false,false,false,dt);a.Attack(false,true,false,dt);b.Point=Vector3.right*16;
            a.Tick(dt);Check(a.Link==null,"range");
            b.Point=Vector3.zero;a.Reset();a.Target=a;a.Attack(false,true,false,dt);Check(a.Link==null,"self");
            a.Reset();a.Cast(1);c.Cast(1);
            for(int j=0;j<4*hz;j++)Fighter.Support(group,dt);
            Near(b.HP,139,"two E");Near(b.Armor,0,"no armor");
            a.Reset();c.Reset();Wait(a,91);Wait(c,91);
            a.Target=b;a.Cast(1);a.Cast(3);c.Cast(3);
            for(int j=0;j<hz;j++){a.Tick(dt);a.Attack(false,true,false,dt);Fighter.Support(group,dt);}
            Near(b.HP,179,"40/s");b.Receive(72,Vector3.back);Near(b.HP,121.4f,"20% only");
            b.HP=349;Near(b.Heal(40,a),1,"overheal");a.Attack(false,true,true,dt);Check(a.Link==null,"R disconnect");
            a.Reset();a.Mana=60;a.Target=Dummy();a.Attack(true,false,false,dt);
            Near(a.Mana,64,"on hit");
            a.Reset();a.Mana=.1f;a.Target=b;a.Attack(false,true,false,dt);Fighter.Support(group,dt);
            Check(a.Link==null && a.Mana==0,"empty");
        }
    }
    static void Safety(int gender)
    {
        var a=Make(Nova,gender);
        a.Clock.Tick(100);a.Tempo=1;a.Cast(3);Near(a.Rate,7.8f,"additive fire rate");
        a.Cast(1);a.Receive(60,Vector3.back);
        Near(a.Clock[1].ActiveLeft,0,"no shield time after break");
        var p=Make(Pixie,gender);
        var q=new Fighter(Pixie,blast:20);
        Check(!p.Cast(0,true) && p.Clock[0].Remaining==0,"grounded Q cost");
        p.Point=Vector3.left*6;p.Forward=Vector3.right;
        q.Point=Vector3.back*6;
        p.Cast(1);q.Cast(1);
        Check(p.OnRail(Vector3.zero) && q.OnRail(Vector3.zero),"two crossing rails");
        q.Target=Dummy();q.Attack(true,false,false,.6f);q.Attack(false,false,false,.01f);
        Near(q.TotalDealt,92,"+20 test branch");
        Check(!q.Board(p) && !q.Board(q) && q.Momentum==0,"crossing cannot refill");
        a.Field=new[]{a,p,q};
        Check(!a.RespawnAs(Bolt),"live class change");
        a.Kills=4;a.Receive(999,Vector3.back);
        Check(!a.RespawnAs(Pixie) && !a.RespawnAs((Hero)99),"third slot or invalid");
        Check(a.RespawnAs(NYX) && a.Kills==4 && a.Ammo==4 && !a.Cast(3) &&
            a.Clock[3].Remaining==80 && a.HP==90 && a.Armor==30,"new kit starts cold");
        Check(!a.Ultimate && a.Shield==0 && a.Tempo==0,"previous kit cleared");
    }
    public static void Run()
    {
        passed=0;
        for(int sex=0;sex<=1;sex++) {
            Shooter(sex);
            Safety(sex);
            Medic(sex);
            Scout(sex);
            Brawler(sex);
            Archer(sex);
        }
        Debug.Log("LEAGUE PASS checks="+passed);
    }
    public static void Play(){Run();RushControlCheck.Batch();}
}
