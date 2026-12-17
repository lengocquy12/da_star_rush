using StarRush;
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using static StarRush.Hero;

public static class LeagueMatrix
{
    const float Dt=1f/60;
    static string Summary(Fighter f,int sex,int pilot)
    {
        return FormattableString.Invariant($"{f.Id},{(sex==0?"M":"F")},{pilot},{f.Team},{f.Attempts},{f.Contacts},{f.TotalDealt:F2},{f.EffectiveHeal:F2},{f.Controlled:F3},{f.Kills},{f.HP:F2},{f.FromSpeed:F1},{f.FromRail:F1},{f.FromRain:F1}");
    }
    // No scene rendering or physics. The open-lane model keeps combat rules and orders
    // deterministic. Flip both handedness and execution order to expose turn bias.
    static void Bout(TextWriter log,string id,Hero[] left,Hero[] right,int swap,float blast)
    {
        int size=left.Length;
        Fighter[] grid=new Fighter[size*2];
        var tag=new int[grid.Length];
        var pilot=new int[grid.Length];
        float[] first=new float[grid.Length];
        for(int i=0;i<grid.Length;i++) {
            int side=i/size,k=i%size;
            bool mirror=(swap&1)!=0;
            Hero hero=side==0?left[k]:right[k];
            tag[i]=(i+swap/2)%2;
            var f=grid[i]=new Fighter(hero,side,null,0,-1,blast);
            f.Field=grid;
            f.Point=new Vector3((side==0?-7.5f:7.5f)*(mirror?-1:1),1,(k-size/2)*2.24f);
            pilot[i]=i^(swap/2);
        }
        int winner=-1,frame=0;
        for(;frame<1800;frame++) {
            for(int i=0;i<grid.Length;i++) {
                int j=(swap&1)==1?grid.Length-i-1:i;
                var f=grid[j];
                if(!f.Alive)continue;
                f.Tick(Dt);
                var v=LeagueTactics.Plan(f,pilot[j],frame*Dt,Dt);
                var d=f.Impulse>0?f.RushStep(Dt,100):v*Dt;
                f.Point+=d;
                if(f.Id==Pixie)f.Skate(d.magnitude/Dt,true,Dt);
            }
            Fighter.Support(grid,Dt);
            int teams=0;
            for(int i=0;i<grid.Length;i++) {
                if(grid[i].Alive)teams|=1<<grid[i].Team;
                else if(first[i]==0)first[i]=(frame+1)*Dt;
            }
            if(teams!=3){winner=teams==1?0:teams==2?1:-1;break;}
        }
        for(int i=0;i<grid.Length;i++) {
            string data=Summary(grid[i],tag[i],pilot[i]);
            log.WriteLine(FormattableString.Invariant($"{Application.version},SkyPark-open,{id},{swap},{(swap%2==0?"west":"east")},15,60,{blast},{winner},{Mathf.Min(1800,frame+1)*Dt:F3},{first[i]:F3},{data}"));
        }
    }
    static void MeasureApproach(string folder)
    {
        using var log=File.CreateText(Path.Combine(folder,"approach.csv"));
        log.WriteLine("hero,look,hz,lane,distance,travel,left,damage,inReach");
        var fixture=new GameObject("League approach fixture");
        var start=new Vector3(0,500,0);
        try {
            void Wall(Vector3 position,Vector3 size)
            {
                var wall=new GameObject("League test collider");
                wall.transform.SetParent(fixture.transform);
                wall.transform.position=start+position;
                wall.AddComponent<BoxCollider>().size=size;
            }
            // Wall across the second lane at 3 m. Third lane leaves 1.2 m between walls.
            Wall(new Vector3(10,0,3.1f),new Vector3(4,3,.2f));
            foreach(float x in new[]{19.3f,20.7f})Wall(new Vector3(x,0,5),new Vector3(.2f,3,12));
            Physics.SyncTransforms();
            int passed=0;
            foreach(int sex in new[]{0,1})
            foreach(int hz in new[]{30,60,120})
            foreach(int lane in new[]{0,1,2})
            foreach(int range in new[]{6,9,11,15}) {
                var look=new AppearanceDefinition((int)Bolt,sex);
                var a=new Fighter(look.Class.Id);
                var b=new Fighter(Pixie,1);
                a.Point=start+Vector3.right*(10*lane);
                b.Point=a.Point+Vector3.forward*range;
                a.Clear=(from,to)=>!Physics.Linecast(from,to,1,QueryTriggerInteraction.Ignore);
                a.Field=new[]{a,b};
                a.Cast(0);
                for(int i=0;i<hz && a.Impulse>0;i++) {
                    float dt=1f/hz;
                    float wall=Physics.SphereCast(a.Point,.31f,a.Force,out var hit,1,1,QueryTriggerInteraction.Ignore)
                        ?Mathf.Max(0,hit.distance-.025f):float.PositiveInfinity;
                    a.Point+=a.RushStep(dt,wall);
                    a.Tick(dt);
                }
                float gap=Vector3.Distance(a.Point,b.Point);
                bool close=gap<=a.Def.Range && a.Visible(b);
                if(close!=(range<=11 && lane!=1) || (lane==1 && Mathf.Abs(a.Point.z-2.665f)>.015f) ||
                    (range==15 && lane!=1 && Mathf.Abs(gap-6)>.01f) ||
                    a.TotalDealt!=(range<=9 && lane!=1?30:0))
                    throw new Exception($"Approach {look.Key} {hz} {lane} {range} gap {gap} damage {a.TotalDealt}");
                string kind=lane==0?"open":lane==1?"blocked":"narrow";
                log.WriteLine(FormattableString.Invariant($"Bolt,{(sex==0?"M":"F")},{hz},{kind},{range},{a.Point.z:F3},{gap:F3},{a.TotalDealt:F1},{(close?1:0)}"));
                passed++;
            }
            Debug.Log("LEAGUE APPROACH PASS "+passed);
        } finally {UnityEngine.Object.DestroyImmediate(fixture);}
    }

    static void MeasureRates(string folder)
    {
        using var log=File.CreateText(Path.Combine(folder,"rates.csv"));
        log.WriteLine("hero,look,hz,condition,seconds,contacts,damage,dps");
        int passed=0;
        foreach(int hz in new[]{30,60,120})
        foreach(var id in new[]{Nova,Pixie,Bolt,NYX,Lyra})
        foreach(bool ultimate in new[]{false,true}) {
            if(ultimate && id!=Nova && id!=Bolt)continue;
            float seconds=id==Pixie?3.1f:id==NYX?4.8f:id==Bolt?3:5;
            float prior=0;
            for(int sex=0;sex<=1;sex++) {
                var look=new AppearanceDefinition((int)id,sex);
                var a=new Fighter(look.Class.Id);
                var b=new Fighter(Nova,1,null,5000,0);
                var peer=new Fighter(Pixie,1);
                a.Field=new[]{a,b,peer};
                b.Point=Vector3.forward*2;
                peer.Point=b.Point+Vector3.right*4;
                a.Target=b;
                if(ultimate){a.Clock.Tick(100);a.Cast(3);}
                // Isolate base rate and F as specified. Keep NYX's target accompanied.
                if(id==Nova)a.PassiveCD=10;
                float dt=1f/hz;
                for(int i=0;i<Mathf.RoundToInt(seconds*hz);i++) {
                    a.Tick(dt);
                    bool held=id==Pixie?a.Charge<.9999f:id!=NYX || a.AimFraction>=.9999f;
                    a.Attack(held,id==NYX,false,dt);
                }
                float intended=id==Nova?(ultimate?432:360):id==Pixie?144:id==Bolt?(ultimate?211.6f:184):id==NYX?170:220;
                if(Mathf.Abs(a.TotalDealt-intended)>.05f || (sex==1 && prior!=a.TotalDealt))
                    throw new Exception($"Rate {look.Key} {hz} ultimate={ultimate} actual={a.TotalDealt} expected={intended}");
                prior=a.TotalDealt;
                log.WriteLine(FormattableString.Invariant($"{id},{(sex==0?"M":"F")},{hz},{(ultimate?"F":"base")},{seconds:F1},{a.Contacts},{a.TotalDealt:F3},{a.TotalDealt/seconds:F3}"));
                passed++;
            }
        }
        Debug.Log("LEAGUE RATES PASS "+passed);
    }
    public static void CheckPlayer(){Run();PolishBuild.TestBuild();}
    public static void Release(){Run();PolishBuild.Windows();}
    [MenuItem("Star Rush/Check league and export matrix")]
    public static void Run()
    {
        LeagueChecks.Run();
        string dir=Directory.GetParent(Application.dataPath).Parent.FullName;
        while(!Directory.Exists(Path.Combine(dir,".git")))dir=Directory.GetParent(dir).FullName;
        string folder=Path.Combine(dir,"TestResults","League",DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(folder);
        MeasureApproach(folder);
        MeasureRates(folder);
        string path=Path.Combine(folder,"matrix.csv");
        using var log=File.CreateText(path);
        log.WriteLine("build,map,case,swap,blueStart,distance,hz,blast,winner,elapsed,downAt,hero,look,pilot,team,shots,hits,damage,healing,ccSeconds,kills,hp,speedGain,railGain,rainGain");
        int rounds=0;
        foreach(float blast in new float[]{15,20})
            for(int swap=0;swap<4;swap++) {
                for(int a=0;a<5;a++)for(int b=a+1;b<5;b++) {
                    Bout(log,((Hero)a)+"-"+((Hero)b),new[]{(Hero)a},new[]{(Hero)b},swap,blast);rounds++;
                }
                for(int i=0;i<6;i++) {
                    Bout(log,"squad-"+i,LeagueTactics.Team(i),LeagueTactics.Team(0),swap,blast);rounds++;
                }
            }
        if(rounds!=128)throw new Exception("Incomplete matrix");
        Debug.Log("LEAGUE MATRIX "+rounds+" "+path);
    }
}
