using UnityEngine;
using static StarRush.Hero;

namespace StarRush
{
    public static class LeagueTactics
    {
        public static int Lineup;
        public static readonly string[] Titles={"Cân bằng","Tấn công nhanh","Cận chiến","Kiểm soát","Tầm xa","Hai Lyra"};
        static readonly Hero[][] Teams={
            new[]{Nova,Pixie,Bolt,NYX,Lyra},new[]{Nova,Nova,Pixie,Bolt,Lyra},
            new[]{Bolt,Bolt,Nova,Pixie,Lyra},new[]{Pixie,Pixie,Nova,Bolt,Lyra},
            new[]{NYX,NYX,Nova,Bolt,Lyra},new[]{Lyra,Lyra,Pixie,Nova,Bolt}
        };
        public static Hero[] Team(int choice,Hero? captain=null)
        {
            var ids=(Hero[])Teams[choice].Clone();
            if(captain.HasValue) {
                int pos=System.Array.IndexOf(ids,captain.Value);
                // Keep the two specialists and substitute the last single flex slot.
                if(pos<0)pos=ids[4]==Lyra?3:4;
                if(pos>0)ids[pos]=ids[0];
                ids[0]=captain.Value;
            }
            for(int i=0;i<5;i++)if(!LeagueRoster.Accept(ids,i,new AppearanceDefinition((int)ids[i],i%2)))
                throw new System.InvalidOperationException("Invalid lineup");
            return ids;
        }
        public static Vector3 Plan(Fighter a,int pilot,float now,float dt)
        {
            if(!a.Alive || a.Launch>0)return Vector3.zero;
            var target=Closest(a,false);
            var healer=a.Id==Lyra?Closest(a,true):null;
            if(target==null)return Vector3.zero;
            var d=target.Point-a.Point;d.y=0;
            float range=d.magnitude;
            a.Forward=d.normalized;
            bool line=a.Visible(target);
            a.Target=line?target:null;
            a.Aim=target.Point;
            float pulse=(now+.16f*pilot)%4;
            bool fast=(pilot&1)==0;
            bool held=line,scope=false,reload=false;
            float keep=fast?6:10;
            if(a.Clock[3].Remaining<=0 && line)a.Cast(3);
            if(a.Id==Nova) {
                if(a.Clock[1].Remaining==0 && line)a.Cast(1);
                if(a.Clock[0].Remaining==0)a.Cast(0);
                reload=a.Ammo<=0;scope=true;
            }
            if(a.Id==Pixie) {
                if(a.Clock[1].Remaining==0 && range>12)a.Cast(1);
                held=line && a.Charge<.998f;
                keep+=2;
            }
            if(a.Id==Bolt) {
                if(range<=10 && range>2 && line && a.Clock[0].Remaining==0)a.Cast(0);
                if(range<3.45f && a.Clock[1].Remaining==0)a.Cast(1);
                scope=range>3 && pulse<1.3f;held=range<2.49f;keep=1.18f;
            }
            if(a.Id==NYX) {
                keep+=3;
                if(a.Clock[1].Remaining==0 && line)a.Cast(1);
                if(a.Clock[0].Remaining==0 && range<4 && a.SniperWait>0){a.Force=-a.Forward;a.Cast(0);a.Force=-a.Forward;}
                scope=line && a.SniperWait<=0 && a.Cloak<=0;
                held=line && (!scope || a.AimFraction>=.998f);
                reload=a.Ammo==0 && a.Reload<=0;
            }
            if(a.Id==Lyra) {
                if(range<3.5f && a.Clock[0].Remaining==0)a.Cast(0);
                if(a.Clock[1].Remaining==0 && (healer!=null || a.HP<a.MaxHP))a.Cast(1);
                if(healer!=null && a.Mana>2 && pulse<3) {a.Target=healer;scope=true;held=false;}
            }
            a.Attack(held,scope,reload,dt);
            var side=Vector3.Cross(Vector3.up,a.Forward);
            var step=a.Forward*Mathf.Clamp(range-keep,-.68f,1)+side*(Mathf.Sin(2*now+pilot)*(line?.29f:.99f));
            if(a.Id==Bolt && range<1.5f)step=Vector3.zero;
            if(a.OnRail(a.Point))return (a.RayEnd-a.RayStart).normalized*10;
            return Vector3.ClampMagnitude(step,1)*a.Speed(false);
        }
        static Fighter Closest(Fighter a,bool heal)
        {
            float best=1e6f;Fighter found=null;
            foreach(var b in a.Field) {
                if(b==a || !b.Active || !b.Alive || (b.Team==a.Team)!=heal || !b.SeenBy(a))continue;
                float dist=(a.Point-b.Point).sqrMagnitude;
                if(heal && (b.HP>=b.MaxHP || dist>225 || !a.Visible(b)))continue;
                if(!heal && !a.Visible(b))dist+=2500;
                if(dist<best){best=dist;found=b;}
            }
            return found;
        }
    }
}
