using TMPro;
using UnityEngine;
using S = StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        static S[] SkillSymbols=>Glyphs[(int)LeagueRoster.Profile.Id];
        static readonly S[][] Glyphs={
            new[]{S.Star,S.Shield,S.Next,S.Spark},new[]{S.Jump,S.Next,S.Next,S.Star},
            new[]{S.Glove,S.Spark,S.Next,S.Shield},new[]{S.Turn,S.Scope,S.Next,S.Gem},
            new[]{S.Spark,S.Heart,S.Next,S.Halo}
        };
        static readonly string[] SkillKeys = { "Q", "E", "Ctrl", "F" };
        TextMeshProUGUI challenge,practice,personal,protectedInfo;
        RectTransform compass,mark;
        void Locate(Fighter u)
        {
            Fighter target=null;
            foreach(var b in u.Field)if(u.SeesMark(b)){target=b;break;}
            bool visible=target!=null;
            if(visible) {
                var point=Camera.main.WorldToViewportPoint(target.Point+Vector3.up*.8f);
                visible=point.z>0;
                if(visible)mark.anchoredPosition=new Vector2(Mathf.Clamp(point.x,.05f,.95f)*W,-Mathf.Clamp01(1-point.y)*H);
            }
            if(mark.gameObject.activeSelf!=visible)mark.gameObject.SetActive(visible);
        }
        int lapTick=-1, shownCount=-1, shownGuards=-1, shownGate=-1, shownProtection=-1;
        public AbilityPhase HudPhase(int index)=>skills[index].phase;
        public bool DurationVisible(int index)=>skills[index].band.gameObject.activeSelf;
        const float RadarScale = 1.93f;
        ParkRunner runner;
        Transform view;
        RectTransform needle;
        TextMeshProUGUI timer;
        TextMeshProUGUI duelSummary,duelFeedback;
        Meter hp, shield, energy;
        readonly Skill[] skills = new Skill[4];
        readonly TextMeshProUGUI[] feed = new TextMeshProUGUI[2];
        readonly float[] expires = new float[2];

        sealed class Meter
        {
            public RectTransform fill;
            public TextMeshProUGUI label;
            public float width;
            public bool isHealth;
            int value = -1;
            float priorMaximum;

            public void Set(float amount,float maximum=100)
            {
                int next = Mathf.RoundToInt(Mathf.Clamp01(amount) * maximum);
                if (value == next && priorMaximum==maximum) return;
                priorMaximum=maximum;
                value = next;
                fill.gameObject.SetActive(next > 0);
                fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width * next / maximum);
                if (isHealth)
                {
                    label.SetText("{0} / {1}",next,maximum);
                    var bar = fill.GetComponent<LeaguePlate>();
                    bar.Paint(next < 30 ? Red : C(0x66F7BB), next < 30 ? C(0xE32458) : C(0x23C086), default, default);
                }
                else if (label) label.SetText("{0}", next);
            }
        }

        sealed class Skill
        {
            public LeaguePlate frame;
            public TextMeshProUGUI seconds;
            public RectTransform shade,band;
            public CooldownWheel wheel;
            public LeagueIcon icon;
            public TextMeshProUGUI time, retry;
            public AbilityPhase phase=(AbilityPhase)(-1);
            public int activeTick=-1;
            public Meter progress;
            public int uses, shown;
        }

        static Meter Bar(Transform p, string name, float x, float y, float w, float h,
            Color color, TextMeshProUGUI label = null, bool health = false)
        {
            Plate(p, name, x, y, w, h, h * .5f, C(0x081D43), C(0x0D315D));
            var fill = Plate(p, name + " fill", x + 2, y + 2, w - 4, h - 4, h * .5f,
                Color.Lerp(color, Color.white, .17f), color).rectTransform;
            fill.pivot = new Vector2(0, .5f);
            fill.anchoredPosition = new Vector2(x + 2, -y - h / 2);
            return new Meter { fill = fill, label = label, isHealth = health, width = w - 4 };
        }

        void BuildHud()
        {
            runner = FindFirstObjectByType<ParkRunner>();
            Camera cam = Camera.main;
            view = cam ? cam.transform : null;
            BuildRadar();
            var goals=Card(main,"Sky Park • Practice",36,304,348,182,22);
            courseBox=goals;
            Icon(goals,S.Star,15,15,34,Gold,C(0xFF9828));
            challenge=Label(goals,"",56,8,277,47,24,White,Left,true);
            compass=Icon(goals,S.Arrow,18,65,29,White,Cyan).rectTransform;
            practice=Label(goals,"",56,57,278,42,22,Cyan,Left);
            personal=Label(goals,"",17,95,314,36,19,Ice,Left);
            Label(goals,TrainingRound.Choice==Drill.Stars?"Nhặt 6 sao trong 60 giây":"F5  Chơi lại   T  Thử khiên   G  Đệm nhảy",12,134,324,39,18,White);
            if(TrainingRound.Choice==Drill.Match) {
                respawnCard=Card(main,"Respawn",582,667,756,109,21);
                respawnChoice=Label(respawnCard,"",10,4,736,46,29,Gold,Center,true);
                Label(respawnCard,"1  Nova       2  Pixie       3  Bolt       4  NYX       5  Lyra",10,50,736,44,25,White,Center,true);
                respawnCard.gameObject.SetActive(false);
            }
            var shieldStatus=Card(main,"Shield training",703,244,514,54,18);
            protectedInfo=Label(shieldStatus,"",12,0,490,54,25,White,Center,true);
            shieldStatus.gameObject.SetActive(false);
            var clock = Card(main, "Match time", 865, 30, 190, 79, 18);
            timer = Label(clock, "00:00", 8, 1, 174, 46, 36, White, Center, true);
            modeTitle=Label(clock, "LUYỆN TẬP", 9, 44, 172, 30, 18, Gold, Center, true);
            var player = Card(main, "Nova", 46, 872, 442, 161, 25);
            shownClass=LeagueRoster.Profile.Id;
            activePortrait=Avatar(player, portrait, 24, 23, 115);
            activeName=Label(player, LeagueRoster.Profile.Id.ToString().ToUpperInvariant(), 156, 12, 135, 46, 31, White, Left, true);
            var health = Label(player, "100 / 100", 290, 13, 126, 45, 22, White, Right);
            hp = Bar(player, "Health", 154, 62, 263, 24, Green, health, true);
            Icon(player, S.Shield, 155, 99, 30, White);
            var shieldValue = Label(player, "100", 189, 94, 47, 40, 21, White);
            shield = Bar(player, "Shield", 244, 103, 173, 21, Cyan, shieldValue);

            var board = Card(main, "Scoreboard key", 1624, 806, 252, 52, 16);
            Label(board, "Tab   /   Bảng điểm", 12, 0, 228, 52, 23, White, Center, true);
            BuildReticle();
            BuildCombat();
            mark=Box(main,"Dấu săn đêm",0,0,54,54);
            Icon(mark,S.Gem,1,1,52,White,Red,3);mark.gameObject.SetActive(false);
            duelSummary=Label(Card(main,"Class state",45,810,443,49,16),"",5,0,433,49,21,Ice);
            duelFeedback=Label(Card(main,"Contact",1430,743,446,51,16),"",4,0,438,51,21,Gold);
            var kit = Box(main, "Skills and energy", 743, 896, 434, 143);
            kit.gameObject.AddComponent<Canvas>();
            for (int i = 0; i < skills.Length; i++)
            {
                float x = 6 + 109 * i;
                var s = skills[i] = new Skill();
                s.frame = Plate(kit, LeagueRoster.Profile.Kit[i].Title, x, 0, 94, 94, 19, C(0x226BDD), Blue, White, 3, 7);
                s.icon=Icon(s.frame.transform,SkillSymbols[i],21,13,52,White,default,2.2f);
                s.shade=Plate(s.frame.transform,"Cooldown",3,3,88,88,16,C(0x0C2452,145),C(0x0A1D41,165)).rectTransform;
                s.wheel=Box(s.shade,"Remaining",3,3,82,82).gameObject.AddComponent<CooldownWheel>();
                s.wheel.raycastTarget=false;s.wheel.color=C(0x031635,202);
                s.seconds=Label(s.shade,"",3,3,82,64,35,White,Center,true);
                s.shade.gameObject.SetActive(false);
                s.band=Card(kit,"Active time",x-3,-54,100,47,13);
                s.time=Label(s.band,"",2,0,96,32,22,i==0?Gold:Cyan,Center,true);
                s.progress=Bar(s.band,"Duration",6,31,88,11,i==0?Gold:Cyan);
                s.band.gameObject.SetActive(false);
                var retry=Card(kit,"Recovery time",x-5,-96,104,36,11);
                s.retry=Label(retry,"",1,0,102,36,20,White,Center,true);
                retry.gameObject.SetActive(false);
                float keyWidth = i == 2 ? 67 : 43;
                Plate(kit, "Key", x + 47 - keyWidth / 2, 76, keyWidth, 29, 10, Color.white, White, Navy, 1);
                Label(kit, SkillKeys[i], x + 47 - keyWidth / 2, 76, keyWidth, 29, 20, Navy, Center, true);
            }
            Icon(kit, S.Spark, 1, 112, 26, Navy, Gold, 1.7f);
            energy = Bar(kit, "Energy", 31, 117, 396, 17, Gold);
            runner.Abilities.OnReset+=()=> {
                for(int i=0;i<feed.Length;i++) {
                    expires[i]=0;
                    if(feed[i])feed[i].transform.parent.gameObject.SetActive(false);
                }
            };
            runner.Abilities.OnAbilityActivated+=id=>Activity(LeagueRoster.Profile.Id+"    /    "+LeagueRoster.Profile.Kit[(int)id].Title);
            runner.Abilities.OnAbilityReady+=id=>Activity(LeagueRoster.Profile.Kit[(int)id].Title+" đã sẵn sàng");
            for (int i = 0; i < feed.Length; i++)
            {
                var row = Card(main, "Activity", 1536, 106 + i * 63, 339, 50, 16);
                Icon(row, S.Star, 15, 10, 30, Gold, C(0xFF952F));
                feed[i] = Label(row, "", 56, 0, 266, 50, 21, White, Left);
                row.gameObject.SetActive(false);
            }
        }

        static void BuildCrossArm(Transform t, float angle)
        {
            var arm = Box(t, "Arm", 0, 0, 50, 50);
            arm.localRotation = Quaternion.Euler(0, 0, angle);
            Plate(arm, "Outline", 21, 1, 8, 15, 3, Navy, Navy);
            Plate(arm, "Sight", 23, 3, 4, 11, 2, White, White);
        }

        void BuildReticle()
        {
            var center = Box(main, "Crosshair", W / 2 - 25, H / 2 - 25, 50, 50);
            for (int i = 0; i < 4; i++) BuildCrossArm(center, 90 * i);
            sight=center;
            point=Plate(center, "Point", 20, 20, 10, 10, 5, White, White, Navy, 1);
            hitMarker=Box(center,"Confirmed",0,0,50,50);
            for(int i=0;i<4;i++) {
                var slash=Box(hitMarker,"Impact",0,0,50,50);
                slash.localRotation=Quaternion.Euler(0,0,45+90*i);
                Plate(slash,"Tick",22,-1,6,17,2,Gold,Gold,Navy,1.4f);
            }
            hitMarker.gameObject.SetActive(false);
        }

        void BuildRadar()
        {
            var radar = Plate(main, "Sky Park radar", 34, 32, 244, 244, 122, C(0x0B2855), C(0x092146), White, 5, 6).rectTransform;
            Plate(radar, "Range", 13, 13, 218, 218, 109, Color.clear, Color.clear, C(0x2F6398), 1);
            Plate(radar, "North", 121, 6, 2, 232, 0, C(0x26578F), C(0x26578F));
            Plate(radar, "East", 6, 121, 232, 2, 0, C(0x26578F), C(0x26578F));
            Label(radar, "N", 102, 13, 40, 31, 18, White);
            // Dimensions and landmarks mirror design/Blockouts/SkyPark.json.
            void Site(string name, float x, float z, float w, float h, Color fill, Color rim = default, float r = 2)
            {
                Plate(radar, name, 122 + (x - w / 2) * RadarScale, 122 - (z + h / 2) * RadarScale,
                    w * RadarScale, h * RadarScale, r, fill, fill, rim, rim.a > 0 ? 1.8f : 0);
            }
            Site("Track", 0, 0, 96, 64, C(0x225A99), Ice, 19);
            Site("Plaza", 0, 0, 20, 20, C(0x17477C), Cyan, 20);
            Icon(radar, S.Star, 113, 113, 18, Ice, Cyan, 1.4f);
            for (int side = -1; side <= 1; side += 2)
            {
                Site("Spawn", side * 42, 0, 10, 22, side < 0 ? C(0x358DFC) : C(0xDD426B), White);
                Site("Gate", side * 32, 0, 2, 16, Navy);
                Site("Bridge", side * 10, -23, 14, 9, C(0x3D8CD7));
                Site("Ramp", side * 25, 22, 12, 9, C(0x3D8CD7));
                for (int lane = -1; lane <= 1; lane += 2)
                {
                    Site("Lane", side * 20, lane * 14, 31, 1, C(0x71CCF9));
                    Site("Cover", side * 26, lane * 12, 5, 4, Navy);
                    Site("Jump pad", side * 28, lane * 17, 3.6f, 3.6f, Cyan, default, 4);
                }
            }
            var live = Box(radar, "Heading", 0, 0, 244, 244);
            live.gameObject.AddComponent<Canvas>();
            needle = Icon(live, S.Arrow, 108, 108, 28, Dark, Gold, 1.7f).rectTransform;
        }

        void Activity(string text)
        {
            if (PolishProbe.Running) return;
            expires[1] = expires[0];
            feed[1].text = feed[0].text;
            feed[1].transform.parent.gameObject.SetActive(expires[1] > Time.time);
            expires[0] = Time.time + 4;
            feed[0].text = text;
            feed[0].transform.parent.gameObject.SetActive(true);
        }

        Hero shownClass;
        LeaguePlate activePortrait;
        RectTransform respawnCard;
        TextMeshProUGUI activeName,respawnChoice;
        void UpdateClass(Fighter u)
        {
            if(respawnCard) {
                if(respawnCard.gameObject.activeSelf!=runner.IsDown)respawnCard.gameObject.SetActive(runner.IsDown);
                if(runner.IsDown)respawnChoice.text=runner.RespawnHint+"     /     "+runner.RespawnTime.ToString("0.0")+" s";
            }
            if(shownClass==u.Id)return;
            shownClass=u.Id;
            activePortrait.art=runner.body.Look.Portrait;
            activePortrait.SetAllDirty();
            activeName.text=u.Id.ToString().ToUpperInvariant();
            item=-1;ammo.color=Gold;
            for(int i=0;i<skills.Length;i++) {
                var skill=skills[i];
                skill.icon.symbol=SkillSymbols[i];skill.icon.SetVerticesDirty();
                skill.phase=(AbilityPhase)(-1);
                skill.frame.name=u.Def.Kit[i].Title;
            }
        }

        int lastArmor=-1,lastShield=-1,lastTemp=-1;
        void LateUpdate()
        {
            if (!playing || !runner || Blocked) return;
            Vector3 pos = runner.transform.position;
            needle.anchoredPosition = new Vector2(122 + Mathf.Clamp(pos.x, -48, 48) * RadarScale,
                -122 + Mathf.Clamp(pos.z, -32, 32) * RadarScale);
            needle.localRotation = Quaternion.Euler(0, 0, -(view ? view.eulerAngles.y : runner.transform.eulerAngles.y));
            UpdateClass(runner.Unit);
            if(runner.Gear && runner.Gear.Round!=null)CombatHud(runner.Gear,runner.Gear.Round);
            var u=runner.Unit;
            Locate(u);
            hp.Set(runner.Health,u.MaxHP);
            float capacity=u.MaxArmor+u.Shield+u.Temporary;
            shield.Set((u.Armor+u.Shield+u.Temporary)/capacity,capacity);
            energy.Set(runner.Energy);
            int plate=Mathf.CeilToInt(u.Armor),shell=Mathf.CeilToInt(u.Shield),temp=Mathf.CeilToInt(u.Temporary);
            if(lastArmor!=plate || lastShield!=shell || lastTemp!=temp) {
                lastArmor=plate;lastShield=shell;lastTemp=temp;
                duelSummary.SetText("Giáp   {0}     Khiên   {1}     Tạm   {2}",plate,shell,temp);
            }
            var g=runner.Gear;
            if(g && g.Round!=null) {
                var v=u.Target;
                if(u.Notice>0)duelFeedback.text=u.Reason;
                else if(g.ReportLeft>0)duelFeedback.SetText("Trúng   {0:1}     /     {1:1} m",g.LastDamage,g.LastRange);
                else if(v!=null && v.Alive)duelFeedback.SetText("HP   {0}    Giáp   {1}     /     {2:1} m",Mathf.Ceil(v.HP),Mathf.Ceil(v.Armor),Vector3.Distance(u.Point,v.Point));
                else if(u.Tempo>0)duelFeedback.SetText("Nhịp chiến đấu   +10%    {0:1} s",u.Tempo);
                else duelFeedback.text=u.Def.Weapon;
            }
            for(int i=0;i<skills.Length;i++) UpdateSkill(i);
            if(runner.Course) UpdatePractice(runner.Course);
            for (int i = 0; i < expires.Length; i++)
                if (expires[i] > 0 && expires[i] <= Time.time)
                {
                    expires[i] = 0;
                    feed[i].transform.parent.gameObject.SetActive(false);
                }
        }

        void UpdateSkill(int i)
        {
            var a=runner.Abilities[i];
            var s=skills[i];
            s.uses=a.Uses;
            bool active=a.Active, shade=a.Phase==AbilityPhase.Cooldown || !a.Available;
            Color accent=i==0?Gold:i==1?Cyan:Green;
            if(a.Phase!=s.phase) {
                s.phase=a.Phase;
                s.shade.gameObject.SetActive(shade);
                s.band.gameObject.SetActive(active);
                s.shown=s.activeTick=-1;
                s.icon.color=shade?C(0x7599CA):active?accent:White;
                s.frame.stroke=active?5:3;
                s.frame.Paint(shade?C(0x16305B):active?C(0x124A88):C(0x226BDD),shade?Dark:Blue,accent,accent);
                if(!a.Available)s.seconds.text="--";
            }
            if(active) {
                int tenth=Mathf.CeilToInt(a.ActiveLeft*10);
                if(tenth!=s.activeTick) {
                    s.activeTick=tenth;
                    s.time.SetText("{0:1} s",tenth*.1f);
                    s.progress.Set(a.ActiveLeft/a.Spec.Duration);
                }
            }
            if(shade && a.Available) {
                s.wheel.Set(a.Remaining/(a.Spec.Cooldown-a.Spec.Duration));
                int digit=a.Remaining<1 ? Mathf.CeilToInt(a.Remaining*10) : Mathf.CeilToInt(a.Remaining)*10+1000;
                if(digit!=s.shown) {
                    if(digit>=1000)s.seconds.SetText("{0}",(digit-1000)*.1f);
                    else s.seconds.SetText("{0:1}",digit*.1f);
                    s.shown=digit;
                }
            }
            bool showRetry=active && a.Reject>0;
            if(s.retry.transform.parent.gameObject.activeSelf!=showRetry) {
                s.retry.transform.parent.gameObject.SetActive(showRetry);
                if(showRetry)s.retry.SetText("Hồi {0} s",Mathf.Ceil(a.Remaining));
            }
            float pulse=Mathf.Clamp01(a.Flash*4);
            s.frame.transform.localScale=Vector3.one*(1+(ReducedMotion?0:pulse*.14f-a.Reject*.3f));
            Color edge=a.Reject>0?Red:shade?C(0x7394CF):Color.Lerp(accent,White,pulse);
            if(s.frame.border!=edge){s.frame.border=edge;s.frame.SetVerticesDirty();}
        }

        public bool FinishVisible=>!compass.gameObject.activeSelf && practice.text.StartsWith("Hoàn thành");
        void UpdatePractice(TrainingCourse c)
        {
            if(shownCount!=c.Collected || shownGuards!=c.Guards) {
                shownCount=c.Collected;shownGuards=c.Guards;
                if(TrainingRound.Choice==Drill.Stars)challenge.SetText("Sao   {0}/6",c.Collected);
                else challenge.SetText("Sao {0}/{1}    /    Đỡ {2}",c.Collected,c.Total,c.Guards);
            }
            int tick=Mathf.FloorToInt(c.Lap*10);
            if(shownGate!=c.Next || lapTick!=tick) {
                shownGate=c.Next;lapTick=tick;
                compass.gameObject.SetActive(!c.Finished);
                if(c.Finished) practice.SetText("Hoàn thành   {0:2} s",c.Lap);
                else practice.SetText("Vòng {0}/{1}    /    {2:1} s",c.Next+1,c.Goal,c.Lap);
                if(c.Best>0)personal.SetText("Kỷ lục cá nhân    {0:2} s",c.Best);
                else personal.text=c.Next==0?"Qua vòng xanh để tính giờ":"Theo mũi tên đến vòng kế";
            }
            compass.localRotation=Quaternion.Euler(0,0,-c.Bearing);
            var panel=protectedInfo.transform.parent.gameObject;
            if(panel.activeSelf!=c.InZone) panel.SetActive(c.InZone);
            if(c.InZone) {
                int state=Time.time-c.LastGuard<.69f?(c.Protected?-2:-3):Mathf.CeilToInt(c.WaveIn*10);
                if(state!=shownProtection) {
                    shownProtection=state;
                    protectedInfo.color=state==-3?C(0xFFA89D):Cyan;
                    if(state==-2)protectedInfo.text="Đã chặn xung   /   HP an toàn";
                    else if(state==-3)protectedInfo.text=runner.Unit.Id==Hero.Nova?"Trúng xung   /   Nhấn E để bảo vệ":"Trúng xung   /   Né khỏi vòng đỏ";
                    else protectedInfo.SetText("Thử khiên   /   Xung tiếp theo   {0:1} s",state*.1f);
                }
            }
        }

        void ScorePage()=>Results(false);
    }
}
