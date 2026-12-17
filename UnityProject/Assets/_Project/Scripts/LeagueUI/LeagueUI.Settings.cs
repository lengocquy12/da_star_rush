using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using S = StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        static readonly FullScreenMode[] Modes =
            { FullScreenMode.Windowed, FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen };
        float revertTime;
        TextMeshProUGUI countdown;
        FullScreenMode oldMode;
        Vector2Int oldScreen;

        void Selector(RectTransform p, float y, string label, string[] choices, int current, Action<int> changed)
        {
            Label(p, label, 42, y, 257, 59, 25, White, Left);
            float slot = 630f / choices.Length;
            var options = new LeagueButton[choices.Length];
            for (int i = 0; i < options.Length; i++)
            {
                int n = i;
                options[n] = Button(p, choices[n], 306 + i * slot, y, slot - 12, 59,
                    current == i ? Theme.Gold : Theme.Frost, () =>
                    {
                        if (current == n) return;
                        Skin(options[current], Theme.Frost);
                        current = n;
                        Skin(options[current], Theme.Gold);
                        changed(n);
                    }, choices[n], S.None, 23);
            }
        }

        void SettingsPage()
        {
            var p = Window("Cài đặt", S.Settings, 964, 788);
            var previous = new Vector2Int(Screen.width, Screen.height);
            int mode = Mathf.Max(0, Array.IndexOf(Modes, Screen.fullScreenMode));
            Selector(p, 122, "Đồ họa", new[] { "Thấp", "Vừa", "Cao" }, Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, 2),
                index => RushDisplay.SetQuality(index));
            Selector(p, 211, "Màn hình", new[] { "Cửa sổ", "Không viền", "Toàn màn hình" }, mode, index => mode = index);
            var available = new List<Vector2Int>();
            void Add(int w, int h)
            {
                var v = new Vector2Int(w, h);
                if (!available.Contains(v)) available.Add(v);
            }
            Add(1280, 720);
            Add(1366, 768);
            Add(1920, 1080);
            if (Screen.currentResolution.width >= 2560) Add(2560, 1440);
            Add(Screen.currentResolution.width, Screen.currentResolution.height);
            Add(previous.x, previous.y);
            int res = available.IndexOf(previous);
            Label(p, "Độ phân giải", 42, 300, 257, 59, 25, White, Left);
            string Size() => available[res].x + "  x  " + available[res].y;
            var pixels = Label(p, Size(), 383, 300, 466, 59, 28, Gold);
            void Cycle(int d)
            {
                res = (res + d + available.Count) % available.Count;
                pixels.text = Size();
            }
            var prev = Button(p, "", 306, 300, 69, 59, Theme.Blue, () => Cycle(-1), "Độ phân giải trước", S.Next);
            prev.GetComponentInChildren<LeagueIcon>().rectTransform.localRotation = Quaternion.Euler(0, 0, 180);
            Button(p, "", 855, 300, 69, 59, Theme.Blue, () => Cycle(1), "Độ phân giải sau", S.Next);
            var toggle = new[] { "Tắt", "Bật" };
            Button(p,"Âm thanh và nhạc",42,389,882,59,Theme.Blue,() => {
                ClearPopup();AudioPage();
            },"Âm lượng từng kênh",S.Settings);
            Selector(p, 478, "FPS và ping", toggle, metrics ? 1 : 0, i => { if ((i == 1) != metrics) ToggleMetrics(); });
            Selector(p, 567, "Giảm chuyển động", toggle, ReducedMotion ? 1 : 0, i =>
            {
                ReducedMotion = i == 1;
                LocalProfile.SetInt("League.Motion", i);
            });
            Label(p, "Ping không khả dụng khi chơi cục bộ.", 42, 661, 476, 70, 22, Ice, Left);
            Button(p, "Áp dụng", 594, 675, 330, 74, Theme.Gold, () =>
            {
                if (available[res] == previous && Modes[mode] == Screen.fullScreenMode) { Back(); return; }
                oldScreen = previous;
                oldMode = Screen.fullScreenMode;
                RushDisplay.SetScreen(available[res].x, available[res].y, Modes[mode]);
                Open(Page.Confirm);
            }, "Áp dụng chế độ màn hình", S.Check, 28);
        }

        void AudioPage()
        {
            var p=Window("Âm thanh",S.Settings,964,788);
            string[] labels={"Tổng","Nhạc nền","Hiệu ứng và kỹ năng","Môi trường","Giao diện"};
            for(int i=0;i<labels.Length;i++) {
                int channel=i;
                float y=120+86*i;
                Label(p,labels[i],42,y,267,60,25,White,Left);
                var read=Label(p,"",823,y,98,59,25,Ice);
                var bar=Bar(p,"Volume",389,y+18,344,22,channel==1?Gold:Cyan);
                void Display() {
                    float level=sound.Level(channel);
                    read.SetText("{0}%",Mathf.RoundToInt(100*level));bar.Set(level);
                }
                void Adjust(float by) {sound.Set(channel,sound.Level(channel)+by); Display();}
                Button(p,"-",307,y,63,58,Theme.Frost,()=>Adjust(-.05f),"Giảm âm lượng");
                Button(p,"+",753,y,63,58,Theme.Frost,()=>Adjust(.05f),"Tăng âm lượng");
                Display();
            }
            Selector(p,558,"Tắt mọi âm thanh",new[]{"Không","Có"},sound.Muted?1:0,i=>sound.Mute(i==1));
            Label(p,"Tự lưu khi điều chỉnh",42,668,428,77,23,Ice,Left);
            Button(p,"Quay lại",594,673,330,72,Theme.Gold,()=>{ClearPopup();SettingsPage();},"Cài đặt",S.Turn);
        }

        void ConfirmPage()
        {
            var p = Window("Giữ chế độ màn hình?", S.Clock, 718, 342);
            revertTime = Time.unscaledTime + 15;
            countdown = Label(p, "", 30, 121, 658, 69, 26, White);
            UpdateConfirmation();
            Button(p, "Khôi phục", 37, 228, 309, 70, Theme.Frost, () => FinishScreenChange(false), "Trở lại màn hình cũ", S.Turn);
            Button(p, "Giữ thay đổi", 372, 228, 309, 70, Theme.Gold, () => FinishScreenChange(true), "Lưu thiết lập mới", S.Check);
        }

        void UpdateConfirmation()
        {
            float left = revertTime - Time.unscaledTime;
            if (left <= 0) FinishScreenChange(false);
            else countdown.SetText("Tự khôi phục sau {0} giây", Mathf.Ceil(left));
        }

        void FinishScreenChange(bool keep)
        {
            if (!keep) RushDisplay.SetScreen(oldScreen.x, oldScreen.y, oldMode);
            page = Page.Settings;
            Back();
        }
    }
}
