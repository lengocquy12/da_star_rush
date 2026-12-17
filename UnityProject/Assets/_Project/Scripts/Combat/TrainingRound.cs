using UnityEngine;

namespace StarRush
{
    public enum Drill { Free, Ten, Slide, Stars, Link, Score, Endurance, Match }

    // Statistics and rules live here, independent of the canvas. A round owns its score
    // until replay, even if Nova is knocked out or a practice target respawns.
    public sealed class TrainingRound
    {
        public static Drill Choice;
        public static readonly string[] Titles={"Tự do","Mười mục tiêu","Di động","Săn sao","Phối hợp","Bứt phá","Sức bền","Đấu 5v5"};
        public static readonly string[] Goals={"Khám phá sân và thử trang bị","Hạ 10 robot","Hạ 6 robot di chuyển","Nhặt 6 sao trong 60 giây",
            "Dùng Q, E, Ctrl trong 5 giây và đỡ 1 xung","Ghi điểm trong 60 giây","Ghi điểm trong 100 giây",MatchRules.Description};
        public Drill Mode {get;private set;}
        public string Title=>Titles[(int)Mode];
        public bool CourseMode=>Mode==Drill.Free || Mode==Drill.Stars;
        public bool Free=>Mode==Drill.Free;
        public bool Running=>!Ended && Countdown<=0;
        public float Limit=>Mode==Drill.Score || Mode==Drill.Stars?60:Mode==Drill.Endurance?100:Mode==Drill.Match?MatchRules.Duration:0;
        public float Countdown {get;private set;}
        public float TimePlayed {get;private set;}
        public int Score {get;private set;}
        public int Combo {get;private set;}
        public int Peak {get;private set;}
        public int Guards {get;private set;}
        public int Uses {get;private set;}
        public int Record {get;private set;}
        public bool Ended {get;private set;}
        public bool Linked {get;private set;}
        public int LinkMask {get;private set;}
        public int Sliders {get;private set;}
        public int Accuracy=>weapon.Shots==0?0:Mathf.RoundToInt(100f*weapon.Hits/weapon.Shots);
        public bool NewRecord {get;private set;}
        public float NextWave {get;private set;}
        public float BadgeLeft {get;private set;}
        public string Badge {get;private set;}
        readonly ParkRunner actor;
        readonly EquipmentController weapon;
        string recordKey;
        float chain,sync;
        int previousStars;
        public TrainingRound(ParkRunner runner,EquipmentController gear)
        {
            actor=runner;weapon=gear;
            actor.Abilities.OnAbilityActivated+=Used;
            actor.Abilities.OnShieldAbsorbed+=Guard;
        }
        public void Begin(Drill kind)
        {
            Mode=kind;
            recordKey="SkyPark.Score."+kind;
            Record=LocalProfile.GetInt(recordKey);
            Score=Combo=Peak=Uses=Guards=LinkMask=Sliders=previousStars=0;
            chain=sync=TimePlayed=BadgeLeft=0;
            Ended=Linked=NewRecord=false;
            Countdown=Free?0:Mode==Drill.Match?MatchRules.Countdown:3;
            NextWave=3.75f;
        }
        void Award(string text)
        {
            Badge=text;BadgeLeft=1.5f;
        }
        void Guard(Vector3 source)
        {
            if(!Running || Mode==Drill.Match)return;
            Guards++;
            Score+=60;
            Award("Đỡ hoàn hảo   +60");
        }
        void Used(Ability id)
        {
            if(!Running || Mode==Drill.Match)return;
            Uses++;
            if(id==Ability.Ultimate || Linked)return;
            if(sync<=0) {LinkMask=0;sync=5;}
            LinkMask |= 1<<(int)id;
            if(LinkMask==7) {
                Linked=true; Score+=150; Award("Liên hoàn Q + E + Ctrl   +150");
            }
        }
        public void DuelScore(bool clear)
        {
            if(!Running || Mode==Drill.Match)return;
            chain=3;Combo++;Peak=Mathf.Max(Peak,Combo);
            Score+=clear?110:10;
            if(clear)Award("Hạ mục tiêu   +110");
        }
        public void Shot(TrainingBot robot,bool clear)
        {
            if(!Running || Mode==Drill.Match)return;
            if(robot==null){Combo=0;return;}
            chain=3;Combo++;Peak=Mathf.Max(Peak,Combo);
            Score+=10+Mathf.Min(Combo-1,10)*2;
            if(clear) {
                if(robot.Kind==RobotKind.Slider)Sliders++;
                int bonus=robot.Kind==RobotKind.Slider?175:100;
                Score+=bonus;
                Award(robot.Kind==RobotKind.Slider?"Bắt kịp Pip   +175":"Hoàn thành mục tiêu   +100");
            }
        }
        public void Tick(float dt)
        {
            if(Ended)return;
            if(Countdown>0) {
                int old=Mathf.CeilToInt(Countdown);
                Countdown=Mathf.Max(0,Countdown-dt);
                if(Mathf.CeilToInt(Countdown)<old)GameAudioManager.Current.Play(Countdown==0?Cue.Gate:Cue.Click,.49f);
                return;
            }
            TimePlayed+=dt;BadgeLeft-=dt;
            if(Mode==Drill.Match){TimePlayed=Mathf.Min(Limit,TimePlayed);return;}
            if((chain-=dt)<=0)Combo=0;
            if((sync-=dt)<=0 && !Linked)LinkMask=0;
            int stars=actor.Course.Collected;
            if(stars>previousStars) {
                Score+=(stars-previousStars)*50;previousStars=stars;Award("Thu thập sao   +50");
            }
            if(Mode!=Drill.Match && !Free && Mode!=Drill.Stars && (NextWave-=dt)<=0) {
                NextWave=Mode==Drill.Link?4:8;
                weapon.EmitWave();
            }
            if((Limit>0 && TimePlayed>=Limit) || (Mode==Drill.Ten && weapon.Completed>=10) ||
               (Mode==Drill.Slide && Sliders>=6) || (Mode==Drill.Stars && stars>=6) ||
               (Mode==Drill.Link && Linked && (Guards>=1 || actor.Unit.Id!=Hero.Nova)))Finish();
        }
        public void FinishTeam()
        {
            if(Mode!=Drill.Match || Ended)return;
            Score=Mathf.RoundToInt(weapon.Match.Ledger.Value(0));
            Ended=true;
            GameAudioManager.Current.Play(Cue.Finish,.6f);
        }
        void Finish()
        {
            Ended=true;
            if(Limit>0)TimePlayed=Mathf.Min(TimePlayed,Limit);
            if(Mode==Drill.Ten || Mode==Drill.Slide || Mode==Drill.Link || (Mode==Drill.Stars && actor.Course.Collected>=6))
                Score+=Mathf.Max(0,600-Mathf.FloorToInt(TimePlayed*6));
            if(Score>Record) {
                Record=Score;NewRecord=true;
                if(LocalProfile.CanRecord)LocalProfile.SetInt(recordKey,Record);
            }
            GameAudioManager.Current.Play(Cue.Finish,.6f);
        }
    }
}
