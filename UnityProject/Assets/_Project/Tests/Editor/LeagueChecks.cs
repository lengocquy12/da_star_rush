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
    public static void Run()
    {
        passed=0;
        for(int sex=0;sex<=1;sex++) {
            Shooter(sex);
        }
        Debug.Log("LEAGUE PASS checks="+passed);
    }
    public static void Play(){Run();RushControlCheck.Batch();}
}
