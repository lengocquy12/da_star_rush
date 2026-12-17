using UnityEngine;
using S=StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        internal void TestTab()=>Open(Page.Score);
        internal void TestClose()=>Back();
        internal void TestRestart()=>Open(Page.Restart);
        void RestartDialog() {
            var p=Window("Chơi lại từ đầu?",S.Turn,720,350);
            Label(p,"Điểm và tiến độ trận này sẽ được đặt lại.",15,113,690,86,26,White);
            Button(p,"Quay lại",36,225,306,78,Theme.Blue,Back,"Tiếp tục   /   Esc",S.Turn,26);
            Button(p,"Chơi lại",365,225,317,78,Theme.Gold,ReplayRound,"Xác nhận   /   Enter",S.Flag,26);
        }
        void TeamBoard(LocalMatch match,bool final)
        {
            var l=match.Ledger;
            if(final){main.gameObject.SetActive(false);AudioListener.pause=false;}
            string title=!final?"Bảng điểm":l.Winner<0?"Hòa":l.Winner==0?"Chiến thắng":"Thất bại";
            var p=Window(title+"    /    Sky Park",S.Trophy,1570,842);
            Label(p,MatchRules.Description,442,16,1024,69,24,Ice);
            for(int side=0;side<2;side++) {
                int x=32+side*765;
                Color accent=side==0?Cyan:C(0xFF92A4);
                Label(p,side==0?"ĐỘI XANH":"ĐỘI ĐỎ",x+4,107,500,67,32,accent,Left,true);
                Label(p,l.Score(side).ToString(),x+590,100,130,77,50,White,Center,true);
                string[] header={"VỊ TRÍ","K / D / A","SÁT THƯƠNG","HỒI HP","ĐIỂM"};
                int[] start={12,217,359,497,602},width={205,135,133,100,107};
                for(int k=0;k<5;k++)Label(p,header[k],x+start[k],180,width[k],43,18,Ice,k==0?Left:Center,true);
                for(int row=0;row<5;row++) {
                    int i=5*side+row;
                    bool star=final && l.MVP==i;
                    var cell=Card(p,"Slot "+i,x,228+row*76,735,69,14);
                    Plate(cell,"Ribbon",0,8,6,53,3,star?Gold:accent,star?Gold:accent);
                    string player=(i==0?"Bạn":(row+1).ToString("00"))+"  "+match.Team[i].Id;
                    Label(cell,player,18,0,179,68,23,i==0 || star?Gold:White,Left,true);
                    if(star)Icon(cell,S.Trophy,173,16,36,Gold);
                    Label(cell,$"{l.K[i]} / {l.D[i]} / {l.A[i]}",217,0,135,68,22,White);
                    Label(cell,l.Damage[i].ToString("0"),359,0,133,68,24,White);
                    Label(cell,match.Team[i].AllyHealing.ToString("0"),497,0,100,68,24,Green);
                    Label(cell,l.Value(i).ToString("0"),602,0,107,68,26,Gold,Center,true);
                }
            }
            var time=runner.Gear.Round.TimePlayed;
            string award=final && l.MVP>=0?"MVP    /    "+(l.MVP<5?"Xanh":"Đỏ")+" 0"+(l.MVP%5+1)+"   "+match.Team[l.MVP].Id:"";
            Label(p,$"{LeagueTactics.Titles[LeagueTactics.Lineup]}     /     {DifficultyTitle.TrimEnd('>')}   /    {(int)time/60:00}:{(int)time%60:00}      {award}",31,620,1506,65,27,Ice);
            Button(p,"Về sảnh",320,718,438,82,Theme.Blue,()=>Enter("MainLobby"),"Kết thúc",S.Home,28);
            Button(p,final?"Chơi lại":"Tiếp tục",811,718,438,82,Theme.Gold,()=>{if(final)ReplayRound();else Back();},"Trở lại Sky Park",S.Turn,28);
        }
    }
}
