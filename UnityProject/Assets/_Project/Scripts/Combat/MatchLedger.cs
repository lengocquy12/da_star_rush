using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarRush
{
    public static class MatchRules
    {
        public const int Countdown=3,Duration=300,Goal=30;
        public const float Respawn=3,Guard=1.5f,AssistWindow=5;
        public const string Description="5v5     /     30 mạng     /     5 phút     /     Tối đa 2 người mỗi lớp";
        public static float Value(int k,int a,float dealt,float restored)=>100*k+60*a+.2f*dealt+.25f*restored;
    }

    // One timestamp for the entire simulation step. Only CloseStep can end a game.
    public sealed class MatchLedger
    {
        public readonly struct Entry
        {
            public readonly int Killer,Victim,Helpers;
            public readonly float Time;
            public readonly Vector3 Position;
            public readonly bool Fall;
            public Entry(int k,int v,int mask,float at,Vector3 p,bool fall) {
                Killer=k;Victim=v;Helpers=mask;Time=at;Position=p;Fall=fall;
            }
        }
        public readonly List<Entry> Log=new(80);
        public readonly int[] K,D,A;
        public readonly float[] Damage;
        readonly float[,] last;
        readonly int[] cause;
        readonly bool[] down;
        readonly int[] points=new int[2];
        readonly Fighter[] team;
        public float Now;
        public string Feed {get;private set;}
        public bool Ended {get;private set;}
        public int Winner {get;private set;}
        public int MVP {get;private set;}
        public int Score(int side)=>points[side];
        public float Value(int i)=>MatchRules.Value(K[i],A[i],Damage[i],team[i].AllyHealing);
        public MatchLedger(Fighter[] group) {
            team=group;
            int n=group.Length;
            K=new int[n];D=new int[n];A=new int[n];Damage=new float[n];
            last=new float[n,n];cause=new int[n];down=new bool[n];
            for(int i=0;i<n;i++) {
                int source=i;
                team[i].Damage+=(victim,d,kill)=>Hit(source,Array.IndexOf(team,victim),d,kill);
            }
            Reset();
        }
        public void Reset() {
            Ended=false;MVP=Winner=-1;Log.Clear();Feed="";Now=0;
            points[0]=points[1]=0;
            for(int i=0;i<team.Length;i++) {
                K[i]=D[i]=A[i]=0;Damage[i]=0;
                Spawn(i,false);
            }
        }
        public void Spawn(int slot,bool protect=true) {
            down[slot]=false;cause[slot]=-1;
            for(int i=0;i<team.Length;i++)last[i,slot]=float.NegativeInfinity;
            team[slot].Protection=protect?MatchRules.Guard:0;
        }
        void Hit(int source,int v,float amount,bool kill) {
            if(Ended || v<0 || down[v] || team[source].Team==team[v].Team || amount<=0)return;
            Damage[source]+=amount;cause[v]=source;last[source,v]=Now;
            if(kill)Award(source,v,false);
        }
        bool Recent(int i,int v)=>i>=0 && Now-last[i,v]<=MatchRules.AssistWindow;
        public void Fall(int v) {
            if(Ended || down[v] || !team[v].Alive)return;
            var f=team[v];
            f.Protection=0;
            f.Receive(100000,f.Point);
            Award(Recent(cause[v],v)?cause[v]:-1,v,true);
        }
        void Award(int source,int v,bool fall) {
            if(Ended || down[v])return;
            down[v]=true;D[v]++;
            int mask=0;
            if(source>=0) {
                K[source]++;points[team[source].Team]++;
                for(int i=0;i<team.Length;i++)if(i!=source && Recent(i,v) && team[i].Team==team[source].Team) {
                    A[i]++;mask|=1<<i;
                }
            }
            Log.Add(new Entry(source,v,mask,Now,team[v].Point,fall));
            Feed=source<0?$"{team[v].Id}   rơi khỏi sân":$"{(team[source].Team==0?"Xanh":"Đỏ")}   {team[source].Id}   >   {team[v].Id}";
        }
        public bool CloseStep() {
            if(Ended)return true;
            for(int i=0;i<team.Length;i++)if(!team[i].Alive && !down[i])
                Award(Recent(cause[i],i)?cause[i]:-1,i,true);
            if(Now<MatchRules.Duration && points[0]<MatchRules.Goal && points[1]<MatchRules.Goal)return false;
            Winner=points[0]==points[1]?-1:points[0]>points[1]?0:1;
            Ended=true;
            for(int i=0;i<team.Length;i++) {
                team[i].EndCombat();
                if(Value(i)>0 && (MVP<0 || Value(i)>Value(MVP) || Value(i)==Value(MVP) && D[i]<D[MVP]))MVP=i;
            }
            return true;
        }
    }
}
