using UnityEngine;
namespace StarRush
{
    public sealed partial class Fighter
    {
        public float Mana,Song,Sanctuary,HealFlash;
        public Fighter Link;
        public Vector3 FieldE,FieldF;
        bool holdAgain;
        float hitClock;
        public bool InWard {get;private set;}
        public float Healed;
        void Silence()
        {
            Link=null;Song=Sanctuary=0;holdAgain=false;hitClock=0;
        }
        void Break(string why)
        {
            Link=null;holdAgain=true;Reject(why);
        }
        void CastLyra(int slot)
        {
            if(slot==0) {
                Area(3.5f,30);
                foreach(var b in Field)if(Enemy(b) && b.Protection<=0 && InCircle(b.Point,Point,3.5f) && Visible(b))b.Slower=2.5f;
            }
            if(slot==1){Song=4;FieldE=Point;}
            if(slot==3){Sanctuary=6;FieldF=Point;}
        }
        void LyraTick(float dt)
        {
            hitClock=Down(hitClock,dt);
            if(Link==null)Mana=Mathf.Min(100,Mana+8*dt);
            if(Link!=null) {
                if(!Link.Alive || !Link.Active || Link.Team!=Team || Link==this)Break("Mất đồng minh");
                else if(Vector3.Distance(Point,Link.Point)>15)Break("Đứt nối   /   Ngoài 15 m");
                else if(!Visible(Link))Break("Đứt nối   /   Vật cản");
            }
        }
        void Orb(bool held,bool aim,bool cancel,float dt)
        {
            if(!aim){Link=null;holdAgain=false;}
            if(cancel){Break("Đã ngắt liên kết");return;}
            if(aim && !holdAgain && Link==null) {
                if(Target==null || Target.Team!=Team || Target==this || !Target.Active || !Target.Alive)
                    Break("Cần ngắm đồng minh");
                else if(!Visible(Target) || Vector3.Distance(Point,Target.Point)>15)
                    Break("Ngoài tầm hoặc bị chắn");
                else if(Mana<=0)Break("Thiếu mana");
                else {Protection=0;Link=Target;}
            }
            if(Link!=null || !held || Delay>.00002f)return;
            Delay=.5f;
            var victim=Enemy(Target)?Target:null;
            if(victim!=null && hitClock==0){Mana=Mathf.Min(100,Mana+4);hitClock=.5f;}
            Release(victim,22);
        }
        public float Heal(float amount,Fighter source)
        {
            if(!Active || !Alive || amount<=0)return 0;
            float actual=Mathf.Min(MaxHP-HP,amount);
            if(actual<=0)return 0;
            if(this!=source && Team==source.Team)source.AllyHealing+=actual;
            HP+=actual;Healed+=actual;source.EffectiveHeal+=actual;HealFlash=.3f;
            return actual;
        }
        // Resolve once after all decisions. Same-source ties are stable in roster order.
        public static void Support(Fighter[] units,float dt)
        {
            foreach(var b in units) {
                b.HealFlash=Down(b.HealFlash,dt);b.InWard=false;
                if(!b.Active || !b.Alive)continue;
                Fighter beam=null,song=null,ward=null;
                float ts=0,tw=0,tb=0;
                foreach(var a in units) {
                    if(!a.Active || !a.Alive || a.Id!=Hero.Lyra || a.Team!=b.Team)continue;
                    if(a.Song>ts && InCircle(b.Point,a.FieldE,4)){song=a;ts=a.Song;}
                    if(a.Sanctuary>tw && InCircle(b.Point,a.FieldF,TrialRules.Ward)){ward=a;tw=a.Sanctuary;}
                    if(a.Link==b && a.Mana>tb && a.Visible(b) && (a.Point-b.Point).sqrMagnitude<=225){beam=a;tb=a.Mana;}
                }
                if(beam!=null)b.Heal(18*Mathf.Min(dt,tb/15),beam);
                if(song!=null)b.Heal(12*Mathf.Min(dt,ts),song);
                if(ward!=null){b.Heal(10*Mathf.Min(dt,tw),ward);b.InWard=true;}
            }
            foreach(var a in units)if(a.Id==Hero.Lyra && a.Active && a.Alive) {
                a.Song=Down(a.Song,dt);a.Sanctuary=Down(a.Sanctuary,dt);
                if(a.Link!=null) {
                    a.Mana=Mathf.Max(0,a.Mana-15*dt);
                    if(a.Mana<.0001f){a.Mana=0;a.Break("Hết mana");}
                }
            }
        }
    }
}
