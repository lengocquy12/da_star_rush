using TMPro;
using UnityEngine;
using S=StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        readonly LeagueButton[] choices=new LeagueButton[TrainingRound.Titles.Length];
        TextMeshProUGUI brief;
        void BuildDrills()
        {
            var menu=Card(main,"Sky Park • Drills",1398,135,475,623,27);
            Icon(menu,S.Flag,23,21,39,Gold);
            Label(menu,"CHỌN THỬ THÁCH",77,12,368,58,31,White,Left,true);
            for(int i=0;i<choices.Length;i++) {
                int n=i;
                var theme=i==(int)TrainingRound.Choice?Theme.Gold:Theme.Blue;
                var b=Button(menu,TrainingRound.Titles[i],20,79+i*64,435,56,theme,()=>Choose(n),
                    TrainingRound.Goals[i],i==3?S.Star:i==4?S.Shield:i>4?S.Clock:i==0?S.Map:S.Gem,25);
                choices[i]=b;
                string tag=i==0?"Sky Park":i==1?"x 10":i==2?"x 6":i==4?"Q + E + Ctrl":i==6?"100 s":"60 s";
                var label=Card(b.transform,"Rule",273,7,147,37,12);
                Label(label,tag,0,0,147,37,20,White);
            }
            brief=Label(menu,TrainingRound.Goals[(int)TrainingRound.Choice],18,530,439,70,22,Ice);
            brief.textWrappingMode=TextWrappingModes.Normal;
        }
        void Choose(int index)
        {
            void Highlight(LeagueButton b,bool on) {
                Skin(b,on?Theme.Gold:Theme.Blue);
                b.GetComponentInChildren<TextMeshProUGUI>().color=on?Navy:White;
                var icon=b.GetComponentInChildren<LeagueIcon>();
                icon.color=on?Blue:White;
                icon.fill=on?Ice:C(0x14458B);
            }
            Highlight(choices[(int)TrainingRound.Choice],false);
            TrainingRound.Choice=(Drill)index;
            Highlight(choices[index],true);
            brief.text=TrainingRound.Goals[index];
            if(UnityEngine.EventSystems.EventSystem.current)
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }
        TextMeshProUGUI gearName,ammo,actionHint,score,streak,taskName,taskValue,taskHint,modeTitle,startText,badge;
        RectTransform sight,hitMarker,courseBox,taskBox;
        LeagueIcon gearIcon;
        LeaguePlate point;
        Meter chargeBar;
        int item=-1,ammoValue=-1,points=-1,multiplier=-1,progress=-1,shownSecond=-1;
        Drill shownDrill=(Drill)(-1);
        static readonly S[] GearMarks={S.Pulse,S.Bubble,S.Glove};
        void BuildCombat()
        {
            var left=Card(main,"Solo points",669,38,188,64,16);
            Icon(left,S.Star,13,14,36,Gold,C(0xFF8F17));
            score=Label(left,"",53,2,120,58,31,White,Center,true);
            var right=Card(main,"Chain",1063,38,188,64,16);
            streak=Label(right,"",4,2,180,58,25,Cyan,Center,true);
            var panel=Card(main,"Equipped energy",1481,877,395,157);
            Plate(panel,"Slot",17,20,104,105,24,C(0x1E71DC),C(0x0B387D),Cyan,2);
            gearIcon=Icon(panel,S.Pulse,29,32,80,White,Blue,1.6f);
            gearName=Label(panel,"",139,6,241,46,27,White,Left,true);
            ammo=Label(panel,"",139,45,228,51,36,Gold,Left,true);
            chargeBar=Bar(panel,"Charge",139,96,230,15,Cyan);
            actionHint=Label(panel,"",12,111,369,42,20,White);
            taskBox=Card(main,"Target challenge",36,301,351,149);
            taskName=Label(taskBox,"",18,6,315,47,25,Gold,Left,true);
            taskValue=Label(taskBox,"",18,49,315,45,25,White,Left);
            taskHint=Label(taskBox,"",18,92,315,44,19,Ice,Left);
            taskBox.gameObject.SetActive(false);
            var count=Card(main,"Ready",770,241,380,99,29);
            startText=Label(count,"",5,2,370,91,44,Gold,Center,true);
            count.gameObject.SetActive(false);
            var ribbon=Card(main,"Bonus",754,146,412,55,18);
            badge=Label(ribbon,"",5,0,402,55,24,Gold,Center,true);
            ribbon.gameObject.SetActive(false);
        }
        // Tell the player whether the current barrier will last through the pulse.
        internal string WarningText=>badge.isActiveAndEnabled?badge.text:string.Empty;
        void CombatHud(EquipmentController gear,TrainingRound round)
        {
            if(item!=gear.Slot) {
                item=gear.Slot;ammoValue=-1;
                gearIcon.symbol=GearMarks[item];gearIcon.fill=item==0?C(0x30B6FF):item==1?Pink:Gold;
                gearIcon.SetVerticesDirty();
                gearName.text=gear.Spec.Title;
            }
            var unit=runner.Unit;
            if(unit.Id==Hero.Lyra) {
                ammo.SetText("Mana   {0}",Mathf.Floor(unit.Mana));
                chargeBar.Set(unit.Mana*.01f);
                if(unit.Link!=null)actionHint.SetText("Hồi máu   {0} / {1}     R ngắt",Mathf.Ceil(unit.Link.HP),unit.Link.MaxHP);
                else actionHint.text="Phải hồi   /   H thử lại trên Pip";
            } else if(unit.Id==Hero.NYX) {
                gearName.text=unit.Scoped?"Súng tỉa":"Súng ngắn";
                if(unit.Scoped)ammo.SetText("{0} / 4",unit.Ammo);
                else ammo.text=unit.SwapTime>0?"Đổi súng":"Vô hạn";
                chargeBar.Set(unit.Reload>0?1-unit.Reload/2.2f:unit.AimFraction);
                if(unit.Cloak>0)actionHint.SetText("Ẩn thân   {0:1} s",unit.Cloak);
                else if(round.Free)actionHint.SetText("[  ]   Cự ly hai Pip     {0} m",gear.Gap);
                else actionHint.text=unit.Def.Controls;
            } else if(unit.Id==Hero.Bolt) {
                ammo.SetText("Chuỗi    {0} / 3",unit.Punch);
                chargeBar.Set(unit.Stamina/100);
                actionHint.text=unit.Block?"Đang đỡ   /   Giảm 50% phía trước":"Giữ trái đấm   /   Phải đỡ";
            } else if(unit.Id==Hero.Pixie) {
                ammo.SetText("Đà    {0} / 100",Mathf.Floor(unit.Momentum));
                chargeBar.Set(unit.Drawing?unit.Charge:unit.Momentum*.01f);
                actionHint.text=unit.Drawing?"Thả để bắn    /    R hủy":"Giữ chuột trái để kéo cung";
            } else {
            if(ammoValue!=gear.Energy) {
                ammoValue=gear.Energy;
                ammo.SetText("{0} / {1}",ammoValue,gear.Spec.Capacity);
                ammo.color=ammoValue==0?Red:Gold;
            }
            chargeBar.Set(gear.Reload>0?1-gear.Reload/gear.Spec.Recharge:(float)ammoValue/gear.Spec.Capacity);
            string hint=gear.Swap>0?"Đổi trang bị":gear.Reload>0?"Đang nạp năng lượng":ammoValue==0?
                "Hết năng lượng   /   R để nạp":"1   2   3   Đổi      /      R   Nạp";
            if(actionHint.text!=hint)actionHint.text=hint;
            }
            actionHint.color=gear.Empty>0?Red:Ice;
            sight.localScale=Vector3.one*(1-gear.Focus*.21f+gear.Flash*2.25f+Mathf.Min(.17f,runner.Velocity.magnitude*.022f));
            if(hitMarker.gameObject.activeSelf!=(gear.Hit>0))hitMarker.gameObject.SetActive(gear.Hit>0);
            Color tint=gear.BlockedEmitter || gear.Empty>0?Red:gear.Locked?Gold:White;
            if(point.top!=tint)point.Paint(tint,tint,Navy,Navy);
            if(points!=round.Score){points=round.Score;score.SetText("{0}",points);}
            if(multiplier!=round.Combo){multiplier=round.Combo;streak.SetText("Combo  x{0}",multiplier);}
            if(shownDrill!=round.Mode) {
                shownDrill=round.Mode;
                courseBox.gameObject.SetActive(round.CourseMode);
                taskBox.gameObject.SetActive(!round.CourseMode);
                modeTitle.text=round.Title;
                taskName.text=round.Mode==Drill.Link?"Nhịp kỹ năng":"Robot luyện tập";
                taskHint.text=round.Mode==Drill.Link?"Q + E + Ctrl trong 5 s, đỡ 1 xung":round.Mode==Drill.Slide?"Theo thanh vàng trên Pip":"Giữ chuột phải để tập trung";
                progress=-1;
            }
            int now=round.Mode==Drill.Link?round.LinkMask+8*round.Guards:gear.Completed*1000+round.Sliders;
            if(progress!=now) {
                progress=now;
                if(round.Mode==Drill.Link)taskValue.SetText("Kỹ năng  {0}/3     Đỡ  {1}/1",Bits(round.LinkMask),Mathf.Min(1,round.Guards));
                else if(round.Mode==Drill.Slide)taskValue.SetText("Di động   {0}/6",round.Sliders);
                else if(round.Mode==Drill.Ten)taskValue.SetText("Mục tiêu   {0}/10",gear.Completed);
                else taskValue.SetText("Mục tiêu    {0}",gear.Completed);
            }
            int second=round.Limit>0?Mathf.CeilToInt(round.Limit-round.TimePlayed):Mathf.FloorToInt(round.TimePlayed);
            if(shownSecond!=second) {
                shownSecond=second;timer.SetText("{0:00}:{1:00}",second/60,second%60);
            }
            ToggleLabel(startText,round.Countdown>0);
            if(round.Countdown>0)startText.SetText("Sẵn sàng    {0}",Mathf.CeilToInt(round.Countdown));
            bool warning=round.NextWave<1.5f && gear.SignalVisible;
            ToggleLabel(badge,round.BadgeLeft>0 || warning);
            if(warning && unit.Id!=Hero.Nova)badge.SetText("Né xung   /   {0:1} s",round.NextWave);
            else if(warning) {
                var barrier=runner.Abilities[Ability.Barrier];
                string status=barrier.ActiveLeft>round.NextWave ? "Đã có khiên   /   Xung sau {0:1} s" :
                    barrier.Active ? "Khiên sắp hết   /   Xung sau {0:1} s" :
                    !barrier.Available || barrier.Remaining>0 ? "Khiên đang hồi   /   Xung sau {0:1} s" :
                    "Nhấn E   /   Xung sau {0:1} s";
                badge.SetText(status,round.NextWave);
            }
            else if(round.BadgeLeft>0 && badge.text!=round.Badge)badge.text=round.Badge;
        }
        static int Bits(int v)=>(v&1)+((v>>1)&1)+((v>>2)&1);
        static void ToggleLabel(TextMeshProUGUI label,bool visible)
        {
            var box=label.transform.parent.gameObject;
            if(box.activeSelf!=visible)box.SetActive(visible);
        }
        void Results(bool final)
        {
            var g=runner.Gear;
            var r=g.Round;
            var p=Window(final?"Kết quả   /   "+r.Title:"Thống kê   /   "+r.Title,S.Trophy,934,700);
            if(final) {
                main.gameObject.SetActive(false);
                AudioListener.pause=false;
            }
            Label(p,r.NewRecord?"KỶ LỤC MỚI":"ĐIỂM CÁ NHÂN",33,110,872,43,26,Ice);
            Label(p,r.Score.ToString(),35,144,868,88,68,Gold,Center,true);
            void Tile(int i,string title,string value)
            {
                float x=32+220*(i%4),y=250+i/4*133;
                var cell=Plate(p,title,x,y,208,119,19,White,C(0xC9E6FF)).rectTransform;
                Label(cell,title,7,9,194,42,22,Blue);
                Label(cell,value,7,44,194,63,33,Navy,Center,true);
            }
            Tile(0,"Thời gian",r.TimePlayed.ToString("0.0")+" s");
            Tile(1,"Mục tiêu",g.Completed.ToString());
            Tile(2,"Chính xác",g.Shots==0?"—":r.Accuracy+"%");
            Tile(3,"Combo cao nhất","x"+r.Peak);
            Tile(4,"Dùng kỹ năng",r.Uses.ToString());
            Tile(5,"Đỡ xung",r.Guards.ToString());
            Tile(6,"Kỷ lục điểm",r.Record.ToString());
            Tile(7,r.CourseMode?"Nhặt sao":"Trúng / phát",r.CourseMode?runner.Course.Collected.ToString():g.Hits+" / "+g.Shots);
            Label(p,r.Mode==Drill.Stars?(runner.Course.Collected>=6?"Đã thu đủ sao":"Nhặt 6 sao trước khi hết giờ"):
                "Sky Park    /    "+TrainingRound.Goals[(int)r.Mode],22,513,890,51,23,Ice);
            Button(p,"Về sảnh",37,579,408,81,Theme.Blue,()=>Enter("MainLobby"),"Về sảnh",S.Home,30);
            Button(p,final?"Chơi lại   /   F5":"Tiếp tục",465,579,432,81,Theme.Gold,()=>{if(final)ReplayRound();else Back();},"Vào sân",S.Turn,30);
        }
        internal void ReplayRound()
        {
            page=Page.Score;returnToMenu=false;
            Back();
            runner.Course.Replay();
        }
    }
}
