using UnityEngine;
using S = StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        void Avatar(Transform p, Texture2D sheet, float x, float y, float size)
        {
            var rim = Plate(p, "Portrait", x, y, size, size, size / 2, C(0x397FE4), Navy, White, 3, 4);
            if(sheet==portrait) {
                Image(rim.transform,LeagueRoster.Current.Portrait,4,4,size-8,size-8,size/2,new Rect(0,0,1,1));
                return;
            }
            float u = sheet == pixie ? .13f : .122f;
            const float span = .186f;
            float v = sheet ? span * sheet.width / sheet.height : .37f;
            Image(rim.transform, sheet, 4, 4, size - 8, size - 8, size / 2, new Rect(u - span * .5f, 1 - v, span, v));
        }

        void Equipment(Transform p, int index, float x, float y, float size)
        {
            Icon(p,GearMarks[index],x,y,size,Navy,index==0?Cyan:index==1?Pink:Gold,1.45f);
        }

        public void ChooseLook(int hero,int sex=-1,bool save=true)
        {
            if(playing || Blocked || leaving)return;
            LeagueRoster.Pick(hero,sex,save);
            var actor=FindFirstObjectByType<LeagueStudio>().model.GetComponent<NovaMotion>();
            LeagueRoster.Dress(actor,LeagueRoster.Current);
            actor.Action("IdleAlt",1.2f);
            sound.Play(Cue.Gate,.36f,LeagueRoster.Current.Voice);
            for(int i=main.childCount-1;i>=0;i--) {
                var child=main.GetChild(i).gameObject;
                child.SetActive(false);Destroy(child);
            }
            BuildLobby();
        }
        void BuildLobby()
        {
            var profile = Button(main, "", 53, 43, 430, 102, Theme.Night, () => Open(Page.Profile), "Hồ sơ tuyển thủ").transform;
            Avatar(profile, portrait, -8, -10, 120);
            Label(profile, "GióXanh", 133, 8, 177, 53, 35, White, Left, true);
            Label(profile, LeagueRoster.Profile.Id+"   /   "+LeagueRoster.Profile.Role,133,53,273,37,20,Ice,Left);
            Image(main, logo, 784, 2, 352, 176, 0, new Rect(0, 0, 1, 1));

            Button(main, "", 1734, 39, 62, 64, Theme.Blue, () => Open(Page.Help), "Hướng dẫn  /  F1", S.Help);
            Button(main, "", 1815, 39, 62, 64, Theme.Blue, () => Open(Page.Settings), "Cài đặt", S.Settings);

            var hero=LeagueRoster.Profile;
            var side=Card(main,"Chọn lớp",50,210,435,608,28);
            Label(side,"ĐỘI HÌNH  /  SKY PARK",25,12,382,52,30,White,Left,true);
            for(int i=0;i<5;i++) {
                int index=i;
                var info=ClassDefinition.Get(i);
                bool selected=hero==info;
                var look=new AppearanceDefinition(i,LocalProfile.GetInt("League.appearanceId."+info.Id));
                var b=Button(side,"",20,77+i*77,395,68,selected?Theme.Gold:Theme.Blue,()=>ChooseLook(index),
                    info.Weapon+"   /   "+info.Range+" m").transform;
                Image(b,selected?LeagueRoster.Current.Portrait:look.Portrait,8,4,58,58,24,new Rect(0,0,1,1));
                Label(b,info.Id.ToString().ToUpperInvariant(),78,3,123,57,28,selected?Navy:White,Left,true);
                Label(b,info.Role,183,4,193,56,21,selected?Blue:Ice,Right);
            }
            for(int i=0;i<2;i++) {
                int sex=i;
                Button(side,i==0?"Nam":"Nữ",20+i*200,477,191,55,LeagueRoster.Current.Female==(i==1)?Theme.Gold:Theme.Frost,
                    ()=>ChooseLook((int)hero.Id,sex),"Dùng chung bộ kỹ năng",S.None,25);
            }
            Label(side,$"{hero.HP} HP    +    {hero.Armor} giáp     /     {hero.Run} m/s",10,538,414,58,23,White);
            Button(main,"Thử động tác",52,840,245,61,Theme.Night,()=>{
                FindFirstObjectByType<LeagueStudio>().model.GetComponent<NovaMotion>().Action("Turn180",.55f);
                sound.Play(Cue.Jump,.55f,LeagueRoster.Current.Voice);
            },"Kéo để xoay, cuộn để thu phóng",S.Turn,22);
            Button(main,"Bản đồ",310,840,173,61,Theme.Night,()=>Open(Page.Map),"Sky Park",S.Map,22);
            if(hero.Id!=Hero.Nova && TrainingRound.Choice==Drill.Link)TrainingRound.Choice=Drill.Free;
            BuildDrills();
            var play = Button(main, "", 1419, 784, 454, 119, Theme.Gold, () => Enter("GameplayTest"), "Vào sân tập  /  Enter", S.None, 26, 13);
            play.face.lipHeight = 8;
            play.face.shadow = 11;
            Label(play.transform, "VÀO SÂN", 40, 0, 306, 111, 55, Navy, Center, true);
            Icon(play.transform, S.Next, 350, 25, 61, Navy, default, 2.7f);

            var outfit = Button(main, "", 777, 862, 366, 57, Theme.Night, () => Open(Page.Outfit), "Đổi màu trang phục Nova").transform;
            Icon(outfit, S.Turn, 24, 11, 30, Cyan);
            Label(outfit, hero.Id+"    /    Ngoại hình", 63, 0, 239, 53, 23, White);
            Icon(outfit, S.Shirt, 311, 11, 30, Cyan);

            var nav = Box(main, "Navigation", 49, 946, 1822, 93);
            Button(nav, "Sảnh", 0, 0, 290, 92, Theme.Gold, () => Notify(hero.Weapon+"   /   "+hero.Passive), "Đang ở sảnh", S.Home, 30, 9);
            Button(nav, "Ngoại hình", 306, 0, 290, 92, Theme.Frost, () => Open(Page.Outfit), "Màu trang phục", S.Shirt, 29, 9);
            Button(nav, "Trang bị", 612, 0, 290, 92, Theme.Frost, () => Open(Page.Gear), "Bộ trang bị sân tập", S.Bag, 29, 9);
            Button(nav, "Kỹ năng", 918, 0, 290, 92, Theme.Frost, () => Open(Page.Skills), "Xem bộ kỹ năng", S.Shield, 29, 9);
            Button(nav, "Điều khiển", 1224, 0, 290, 92, Theme.Frost, () => Open(Page.Help), "Hướng dẫn  /  F1", S.Help, 29, 9);
            Button(nav, "Cài đặt", 1530, 0, 290, 92, Theme.Frost, () => Open(Page.Settings), "Đồ họa, màn hình và âm thanh", S.Settings, 29, 9);
        }

    }
}
