using System;
using UnityEngine;

namespace StarRush
{
    public enum Hero { Nova, Pixie, Bolt, NYX, Lyra }
    public sealed class ClassDefinition
    {
        public readonly Hero Id;
        public readonly int HP, Armor;
        public readonly float Run, Sprint, Range;
        public readonly string Weapon, Passive, Role, Controls;
        public readonly System.Collections.ObjectModel.ReadOnlyCollection<AbilityDefinition> Kit;
        ClassDefinition(Hero id,string role,int hp,int armor,float run,float sprint,float range,string weapon,
                       string passive,string controls,AbilityDefinition q,AbilityDefinition e,AbilityDefinition f)
        {
            Id=id;Role=role;HP=hp;Armor=armor;Run=run;Sprint=sprint;Range=range;Weapon=weapon;
            Passive=passive;Controls=controls;
            Kit=Array.AsReadOnly(new[]{q,e,new AbilityDefinition("Né nhanh",.4f,4,"Lướt trên mặt đất"),f});
        }
        static readonly ClassDefinition[] All={
            new(Hero.Nova,"Xạ thủ",120,40,5.5f,7.5f,25,"Pulse Blaster","Nhịp chiến đấu",
                "Giữ trái bắn   /   Phải ngắm   /   R nạp",
                new("Nhịp sao",3,14,"Hồi thể lực, tốc độ +24%"),new("Khiên tinh tú",4,12,"Đỡ 60 sát thương"),new("Siêu tân tinh",6,75,"Bắn nhanh 20%, không tốn đạn")),
            new(Hero.Pixie,"Cung thủ trượt",95,25,6.2f,8.2f,30,"Starbow","Đà trượt",
                "Kéo và thả trái   /   Phải zoom   /   R hủy",
                new("Vũ điệu không trung",.32f,9,"Nhảy thêm và lướt trên không"),new("Đường ray sao",5,12,"Trượt 12 m, nhận đầy đà một lần"),new("Mưa sao băng",4,80,"Mưa sao gây 25 sát thương/giây")),
            new(Hero.Bolt,"Đấu sĩ",180,70,5,7.4f,2.5f,"Titan Fist","Lõi phản lực",
                "Giữ trái đấm   /   Phải đỡ   /   R hủy",
                new("Thiết quyền xung kích",.3f,8,"Lao 9 m tới đối thủ đầu tiên"),new("Địa chấn",.5f,14,"Hất tung trong bán kính 3,5 m"),new("Titan thức tỉnh",7,85,"70 giáp tạm, chạy và đấm +15%")),
            new(Hero.NYX,"Sát thủ bắn tỉa",90,30,5.8f,7.8f,35,"Súng tỉa năng lượng","Con mồi đơn độc",
                "Giữ phải tụ   /   Trái bắn   /   R nạp",
                new("Bước bóng",2.2f,12,"Lướt 6 m rồi ẩn thân 2 giây"),new("Phi tiêu định vị",3,12,"Đánh dấu và làm chậm 20%"),new("Săn đêm",6,80,"Soi mục tiêu, rút ngắn tụ lực")),
            new(Hero.Lyra,"Pháp sư hỗ trợ",110,35,5.2f,7.2f,22,"Echo Halo","Hòa âm",
                "Trái đánh   /   Giữ phải hồi   /   R ngắt",
                new("Sóng cộng hưởng",.5f,10,"Làm chậm địch trong 3,5 m"),new("Khúc ca chữa lành",4,16,"Hồi 12 HP/giây trong 4 m"),new("Thánh ca tinh tú",6,90,"Giảm sát thương 20% và hồi máu"))
        };
        public static ClassDefinition Get(int i)=>All[(uint)i<All.Length?i:0];
    }

    public readonly struct AppearanceDefinition
    {
        public readonly ClassDefinition Class;
        public readonly bool Female;
        public readonly string Key;
        public AppearanceDefinition(int id,int sex)
        {
            Class=ClassDefinition.Get(id); Female=sex==1;
            Key=Class.Id.ToString()+(Female?"F":"M");
        }
        public Texture2D Portrait=>Resources.Load<Texture2D>("League/"+Key);
        public float Voice=>.81f+.043f*(int)Class.Id+(Female?.26f:0);
    }
    public static class LeagueRoster
    {
        public static AppearanceDefinition Current {get;private set;}=new(0,0);
        public static ClassDefinition Profile=>Current.Class;
        public static void Load()=>Pick(LocalProfile.GetInt("League.classId"),-1,false);
        public static void Pick(int id,int sex=-1,bool save=true)
        {
            var def=ClassDefinition.Get(id);
            string key="League.appearanceId."+def.Id;
            Current=new((int)def.Id,sex<0?LocalProfile.GetInt(key):sex);
            if(save) {
                LocalProfile.SetInt("League.classId",(int)def.Id);
                LocalProfile.SetInt(key,Current.Female?1:0);
            }
        }
        public static bool Accept(Hero[] line,int occupied,AppearanceDefinition next)
        {
            if(occupied>=5 || occupied<0 || occupied>line.Length)return false;
            int seen=0;
            for(int i=0;i<occupied;i++)if(line[i]==next.Class.Id && ++seen>=2)return false;
            return true;
        }
        public static void Dress(NovaMotion actor,AppearanceDefinition look)
        {
            var src=Resources.Load<GameObject>("League/"+look.Key).GetComponentInChildren<SkinnedMeshRenderer>();
            var dst=actor.rig.GetComponentInChildren<SkinnedMeshRenderer>();
            var all=actor.rig.GetComponentsInChildren<Transform>(true);
            var bones=Array.ConvertAll(src.bones,b=>Array.Find(all,t=>t.name==b.name));
            if(Array.Exists(bones,b=>!b))throw new InvalidOperationException("Missing bone "+look.Key);
            dst.sharedMesh=src.sharedMesh;
            dst.bones=bones;
            dst.localBounds=src.localBounds;
            actor.Look=look;
        }
    }
}
