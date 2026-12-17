using StarRush;
using UnityEngine;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Text;
using static StarRush.Hero;

// Edit-mode match harness on the shipping static colliders. Fixed-step capsule approximation,
// no rendering, player input or animation. Player runs remain separate evidence.
public static class ParkSeries
{
    const float Dt=1f/30;
    static string folder;
    static int completed,skipped;
    static bool Clear(Vector3 from,Vector3 to)=>!Physics.Linecast(from,to,1,QueryTriggerInteraction.Ignore);
    static void Step(Fighter f,ArenaPilot bot,float t) {
        f.Tick(Dt);
        Vector3 move=bot.Plan(t,Dt)*Dt;
        if(f.Impulse>0) {
            var room=Physics.SphereCast(f.Point,.32f,f.Force,out var stop,30*Dt+.03f,1,QueryTriggerInteraction.Ignore)
                ?Mathf.Max(0,stop.distance-.02f):100;
            move=f.RushStep(Dt,room);
        }
        var old=f.Point;
        move.y=0;
        if(move.sqrMagnitude>1e-7f && Physics.SphereCast(old,.31f,move.normalized,out var wall,move.magnitude+.02f,1,QueryTriggerInteraction.Ignore))
            move=Vector3.ProjectOnPlane(move,wall.normal);
        var next=old+move;
        float lift=bot.Air>0?Mathf.Max(0,7.5f*bot.Air*(.92f-bot.Air)):f.Launch>0?12*f.Launch*(.5f-f.Launch):0;
        if(!Physics.Raycast(next+Vector3.up*.28f,Vector3.down,out var floor,4,1,QueryTriggerInteraction.Ignore))next.y=-5;
        else next.y=floor.point.y+1+lift;
        f.Point=next;f.Grounded=lift<.025f;
        if(f.Id==Pixie)f.Skate(move.magnitude/Dt,f.Grounded,Dt);
    }
    static void Match(int first,int second,int range,int cover,int side,int seed,int blast,BotLevel level)
    {
        bool team=range==0;
        int n=team?10:2;
        string key=$"{(team?"team":"duel")}-{first}-{second}-{range}-{cover}-{side}-{seed}-{blast}-{level}";
        string done=Path.Combine(folder,key+".csv");
        if(File.Exists(done)){skipped++;return;}
        int part=int.Parse(Environment.GetEnvironmentVariable("STAR_PART")??"0");
        int shards=int.Parse(Environment.GetEnvironmentVariable("STAR_SHARDS")??"1");
        if(seed%shards!=part)return;
        var group=new Fighter[n];
        var bots=new ArenaPilot[n];
        var dead=new float[n];var meters=new float[n];var entry=new float[n];
        var lanes=team?new[]{LeagueTactics.Team(first),LeagueTactics.Team(0)}:new[]{new[]{(Hero)first},new[]{(Hero)second}};
        var events=new StringBuilder("time,event,id,other,mask,x,z,near\n");
        var trace=new StringBuilder("time,id,reason,visible,error,react,shots,hits,x,z\n");
        bool detailed=team || seed==101 && first==0 && second==1 && range==15;
        for(int i=0;i<n;i++){
            int color=i*2/n;
            var actor=group[i]=new Fighter(lanes[color^side][i%(n/2)],color,blast:blast);
            actor.Field=group;actor.Clear=Clear;
            actor.Point=team?ArenaLayout.Post(i):new Vector3((color-.5f)*range+ (cover==1?6:0),1,cover==1?12:-14.55f);
            actor.Forward=color==0?Vector3.right:Vector3.left;
            entry[i]=-1;
            bots[i]=new ArenaPilot(actor,i,seed,level);
            if(detailed)bots[i].Trace=line=>trace.AppendLine(line);
            events.AppendLine(FormattableString.Invariant($"0,spawn,{i},-1,0,{actor.Point.x:F2},{actor.Point.z:F2},0"));
        }
        if(!team)Test(Clear(group[0].Point,group[1].Point)==(cover==0),key+" line of sight");
        var book=new MatchLedger(group);
        int winner=-1,seen=0;
        float now=0;
        for(int frame=1;frame<=(team?9000:1350);frame++) {
            now=frame/30f;book.Now=now;
            for(int j=0;j<n;j++) {
                int i=(j+frame+seed+side)%n;
                var a=group[i];var ai=bots[i];
                if(!a.Alive) {
                    if(!team || dead[i]<=0 || now<dead[i])continue;
                    a.Point=ArenaLayout.Select(group,i);a.Reset(false);book.Spawn(i);ai.Reset();dead[i]=0;
                    a.Forward=a.Team==0?Vector3.right:Vector3.left;
                    events.AppendLine(FormattableString.Invariant($"{now:F3},spawn,{i},-1,0,{a.Point.x:F2},{a.Point.z:F2},0"));
                    continue;
                }
                var old=a.Point;
                Step(a,ai,now);
                if(a.Point.y<0){book.Fall(i);continue;}
                if(entry[i]<0) {
                    meters[i]+=Vector3.ProjectOnPlane(a.Point-old,Vector3.up).magnitude;
                    if(ai.HasSight)entry[i]=now;
                }
            }
            Fighter.Support(group,Dt);
            while(seen<book.Log.Count) {
                var e=book.Log[seen++];var p=e.Position;
                if(team)dead[e.Victim]=now+MatchRules.Respawn;
                bool near=team && Mathf.Abs(p.x-(e.Victim<5?-22.5f:22.5f))<5 && Mathf.Abs(p.z)<11;
                events.AppendLine(FormattableString.Invariant($"{now:F3},{(e.Fall?"fall":"death")},{e.Victim},{e.Killer},{e.Helpers},{p.x:F2},{p.z:F2},{(near?1:0)}"));
            }
            if(!team && seen>0){winner=group[0].Alive?0:group[1].Alive?1:-1;break;}
            if(team && book.CloseStep()){winner=book.Winner;break;}
        }
        int total=0;foreach(var e in book.Log)if(e.Killer>=0)total++;
        Test(total==book.Score(0)+book.Score(1),key+" score");
        if(team)Test(book.Ended,key+" no result");
        string prefix=Path.Combine(folder,key);
        if(detailed)File.WriteAllText(prefix+".trace",trace.ToString());
        File.WriteAllText(prefix+".events",events.ToString());
        var rows=new StringBuilder("build,map,kind,first,second,metres,cover,side,seed,blast,tier,hz,winner,seconds,downAt,blue,red,mvp,timeout,id,hero,sex,team,shots,hits,dealt,healing,controlled,k,d,a,points,q,e,f,stuck,detours,firstSight,walk,decisions,changes,lost,altShots,altHits\n");
        for(int i=0;i<n;i++){
            var a=group[i];var b=bots[i];
            float down=seen==0?-1:book.Log[0].Time;
            rows.AppendLine(FormattableString.Invariant($"{Application.version},SkyPark,{(team?"team":"duel")},{first},{second},{range},{cover},{side},{seed},{blast},{level},30,{winner},{now:F3},{down:F3},{book.Score(0)},{book.Score(1)},{book.MVP},{(!team && seen==0?1:0)},{i},{a.Id},{((seed+i)%2==0?"M":"F")},{a.Team},{a.Attempts},{a.Contacts},{book.Damage[i]:F2},{a.AllyHealing:F2},{a.Controlled:F3},{book.K[i]},{book.D[i]},{book.A[i]},{book.Value(i):F2},{a.Clock[0].Uses},{a.Clock[1].Uses},{a.Clock[3].Uses},{b.StuckSeconds:F3},{b.Detours},{entry[i]:F3},{meters[i]:F2},{b.Decisions},{b.Changes},{b.Lost},{a.AlternateShots},{a.AlternateHits}"));
        }
        string temp=prefix+".part";File.WriteAllText(temp,rows.ToString());File.Move(temp,done);
        if(++completed%60==0 || team)Debug.Log("V5 scene "+completed+" "+key+" "+book.Score(0)+"-"+book.Score(1));
    }
    static void Test(bool ok,string name){if(!ok)throw new Exception(name);}
    static void Boundaries()
    {
        using var output=File.CreateText(Path.Combine(folder,"ranges.txt"));
        output.WriteLine("class,range,base,actual");
        foreach(Hero id in new[]{Pixie,NYX})
        foreach(int dist in new[]{29,30,31,34,35,36}) {
            var a=new Fighter(id);
            var b=new Fighter(Bolt,1);
            a.Field=b.Field=new[]{a,b};
            a.Point=new Vector3(-dist*.5f,1,-14.55f);b.Point=a.Point+Vector3.right*dist;
            a.Forward=Vector3.right;
            a.Target=ArenaPilot.FireLine(a,a.Point,a.Point+.35f*Vector3.right,Vector3.right,false,out _);
            Test(a.Target==b,"trace at "+dist);
            float expected=id==Pixie?87:102;
            if(id==Pixie) {a.Momentum=100;a.Attack(true,false,false,.61f);a.Attack(false,false,false,Dt);}
            else {a.Attack(false,true,false,1);a.Attack(true,true,false,Dt);}
            Test(Mathf.Abs(a.TotalDealt-expected)<.01f,id+" at "+dist+" got "+a.TotalDealt);
            output.WriteLine(FormattableString.Invariant($"{id},{dist},{expected},{a.TotalDealt:F2}"));
        }
    }
    public static void Run()
    {
        var path=Directory.GetParent(Application.dataPath);
        while(!Directory.Exists(Path.Combine(path.FullName,".git")))path=path.Parent;
        folder=Path.Combine(path.FullName,"TestResults","Park",Environment.GetEnvironmentVariable("STAR_SAMPLE")??"Case57");
        Directory.CreateDirectory(folder);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/GameplayTest.unity");
        ArenaLayout.Install();
        Boundaries();
        int[] seeds={101,102,103,104,105};
        for(int a=0;a<5;a++)for(int b=a+1;b<5;b++)
        foreach(int blast in new[]{15,20}) {
            if(blast==20 && a!=1 && b!=1)continue;
            foreach(int d in new[]{5,15,30})for(int cover=0;cover<=1;cover++)
            for(int side=0;side<=1;side++)foreach(int seed in seeds)
                Match(a,b,d,cover,side,seed,blast,BotLevel.Normal);
        }
        for(int lineup=0;lineup<6;lineup++)for(int side=0;side<2;side++)for(int j=0;j<3;j++)
            Match(lineup,0,0,0,side,seeds[j],15,BotLevel.Normal);
        foreach(var tier in new[]{BotLevel.Easy,BotLevel.Hard})for(int side=0;side<2;side++)Match(0,0,0,0,side,101,15,tier);
        Debug.Log("V5 ParkSeries PASS new="+completed+" reused="+skipped);
    }
}
