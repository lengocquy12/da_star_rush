using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using S = StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        public static bool Previewing { get; private set; }
        bool returnToMenu;
        int oldOutfit;
        CanvasGroup underlay;
        static readonly string[] OutfitNames = { "Xanh trời", "Hồng đào", "Ngọc bích" };

        void ClearPopup()
        {
            HideHint(hovered);
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
            for (int i = popup.childCount - 1; i >= 0; i--)
            {
                var child = popup.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
        }

        void Open(Page next)
        {
            if (page == Page.None)
            {
                lastFocus = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
                pausedAt = Time.timeScale;
                if (playing) { Time.timeScale = 0; AudioListener.pause=true; }
                FreeCursor();
                if (!underlay) underlay = main.gameObject.AddComponent<CanvasGroup>();
                underlay.interactable = underlay.blocksRaycasts = false;
                returnToMenu = false;
            }
            else if (page == Page.Pause) returnToMenu = true;
            ClearPopup();
            Blocked = true;
            page = next;
            Previewing = page == Page.Outfit;
            main.gameObject.SetActive(!Previewing);
            notice.gameObject.SetActive(false);
            if (!Previewing)
            {
                var tint = Plate(popup, "Backdrop", -W * 2, -H * 2, W * 5, H * 5, 0, C(0x091D45, 168), C(0x091D45, 200));
                tint.raycastTarget = true;
            }
            switch (page)
            {
                case Page.Pause: PausePage(); break;
                case Page.Outfit: OutfitPage(); break;
                case Page.Map: MapPage(); break;
                case Page.Help: HelpPage(); break;
                case Page.Profile: ProfilePage(); break;
                case Page.Gear: GearPage(); break;
                case Page.Skills: SkillPage(); break;
                case Page.Restart: RestartDialog(); break;
                case Page.Result: Results(true); break;
                case Page.Score: ScorePage(); break;
                case Page.Settings: SettingsPage(); break;
                case Page.Confirm: ConfirmPage(); break;
            }
        }

        void Back()
        {
            if(page==Page.Restart && runner.Gear.Round.Ended){Open(Page.Result);return;}
            if(page==Page.Result){Enter("MainLobby");return;}
            if (page == Page.Confirm) { FinishScreenChange(false); return; }
            if (page == Page.Outfit) Outfit = oldOutfit;
            if (page != Page.Pause && returnToMenu) { Open(Page.Pause); return; }
            ClearPopup();
            Blocked = Previewing = false;
            page = Page.None;
            main.gameObject.SetActive(true);
            underlay.interactable = underlay.blocksRaycasts = true;
            if (playing)
            {
                Time.timeScale = pausedAt;
                AudioListener.pause=false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else if (lastFocus && EventSystem.current)
                EventSystem.current.SetSelectedGameObject(lastFocus);
        }

        RectTransform Window(string title, S icon, int width, int height, float x = -1)
        {
            var panel = Card(popup, title, x < 0 ? (W - width) / 2f : x, (H - height) / 2f, width, height, 27);
            panel.GetComponent<LeaguePlate>().raycastTarget = true;
            Icon(panel, icon, 32, 26, 47, White, Blue);
            Label(panel, title, 96, 12, width - 210, 74, 40, White, Left, true);
            Button(panel, "", width - 83, 21, 54, 54, Theme.Blue, Back, "Đóng  /  Esc", S.Close);
            Plate(panel, "Divider", 31, 96, width - 62, 2, 1, C(0xFFFFFF, 75), C(0xFFFFFF, 75));
            if (!ReducedMotion) StartCoroutine(Appear(panel));
            return panel;
        }

        IEnumerator Appear(RectTransform panel)
        {
            var pos = panel.anchoredPosition;
            for (float t = 0; panel && t < 1; t += Time.unscaledDeltaTime / .18f)
            {
                panel.anchoredPosition = pos - Vector2.up * (16 * (1 - t) * (1 - t));
                yield return null;
            }
            if (panel) panel.anchoredPosition = pos;
        }

        void PausePage()
        {
            var p = Window(playing ? "Tạm dừng" : "Sảnh chính", S.Pause, 540, playing ? 612 : 520);
            var resume = Button(p, "Tiếp tục", 41, 128, 458, 70, Theme.Gold, Back, "Quay lại  /  Esc", S.Next, 29);
            Button(p, "Cài đặt", 41, 221, 458, 70, Theme.Frost, () => Open(Page.Settings), "Đồ họa và âm thanh", S.Settings);
            Button(p, "Hướng dẫn", 41, 314, 458, 70, Theme.Frost, () => Open(Page.Help), "Xem phím điều khiển", S.Help);
            if (playing)
            {
                Button(p, "Bảng điểm", 41, 407, 458, 70, Theme.Frost, () => Open(Page.Score), "Thống kê sân tập", S.Trophy);
                Button(p, "Về sảnh", 41, 500, 458, 70, Theme.Night, () => Enter("MainLobby"), "Quay lại sảnh  /  L", S.Home);
            }
            else Button(p, "Thoát trò chơi", 41, 407, 458, 70, Theme.Night, () => Application.Quit(), "Đóng Star Rush", S.Close);
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(resume.gameObject);
        }

        void OutfitPage()
        {
            oldOutfit = Outfit;
            var p = Window("Ngoại hình", S.Shirt, 498, 668, 1360);
            Label(p, LeagueRoster.Profile.Id.ToString().ToUpperInvariant(), 36, 111, 425, 50, 36, Gold, Left, true);
            Label(p, "Chọn màu trang phục", 37, 158, 413, 41, 25, Ice, Left);
            var colors = new[] { C(0x318BFF), Pink, C(0x13C8A0) };
            var choices = new LeagueButton[3];
            var ticks = new LeagueIcon[3];
            void Choose(int n)
            {
                Outfit = n;
                for (int i = 0; i < 3; i++)
                {
                    Skin(choices[i], i == n ? Theme.Gold : Theme.Frost);
                    ticks[i].gameObject.SetActive(i == n);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                var b = Button(p, "", 36, 226 + i * 93, 426, 74, Theme.Frost, () => Choose(index), OutfitNames[i]);
                choices[i] = b;
                Plate(b.transform, "Swatch", 17, 12, 45, 45, 12, colors[i], colors[i] * C(0xC4C6DD), Navy, 2);
                Label(b.transform, OutfitNames[i], 83, 0, 254, 69, 27, Navy, Left);
                ticks[i] = Icon(b.transform, S.Check, 367, 18, 35, Navy, default, 3);
            }
            Choose(Outfit);
            Label(p, "Kéo để xoay   /   Cuộn để thu phóng", 32, 507, 434, 42, 22, Ice);
            Button(p, "Lưu trang phục", 36, 563, 426, 70, Theme.Gold, () =>
            {
                oldOutfit = Outfit;
                LocalProfile.SetInt("League.Outfit", Outfit);
                Back();
                Notify(LeagueRoster.Profile.Id+"   /   Đã lưu màu " + OutfitNames[Outfit].ToLowerInvariant());
            }, "Lưu trên máy này", S.Check, 28);
        }

        void ProfilePage()
        {
            var p = Window("Hồ sơ tuyển thủ", S.Trophy, 690, 466);
            Avatar(p, portrait, 49, 139, 146);
            Label(p, "GióXanh", 226, 129, 380, 60, 40, White, Left, true);
            Label(p, "Sky Park    /    Cá nhân", 228, 192, 385, 42, 27, Gold, Left);
            Label(p, LeagueRoster.Profile.Id+"    /    " + OutfitNames[Outfit], 228, 241, 396, 43, 25, Ice, Left);
            Label(p, "Kỷ lục lưu trên máy này", 38, 311, 614, 39, 22, White);
            Button(p, "Đổi ngoại hình", 162, 364, 366, 66, Theme.Gold, () => Open(Page.Outfit), "Tùy chỉnh ngoại hình", S.Shirt);
        }

        void MapPage()
        {
            var p = Window("Sky Park", S.Flag, 840, 671);
            Image(p, banner, 32, 119, 776, 335, 20, new Rect(0, .12f, 1, .77f));
            Label(p, "MÙA 01    /    ĐUA CÙNG MÂY", 30, 464, 780, 57, 32, Gold, Center, true);
            Label(p, "Khám phá sân tập trên mây cùng Pip.", 30, 521, 780, 39, 23, White);
            Button(p, "Vào sân tập", 240, 576, 360, 65, Theme.Gold, () => Enter("GameplayTest"), "Bắt đầu Sky Park", S.Next);
        }

        void GearPage()
        {
            if(LeagueRoster.Profile.Id!=Hero.Nova) {
                var info=LeagueRoster.Profile;
                var card=Window(info.Weapon,S.Bag,760,432);
                Avatar(card,portrait,43,153,158);
                Label(card,info.Id+"   /   "+info.Passive,227,138,469,58,28,Gold,Left,true);
                Label(card,info.Controls,227,212,508,61,21,White,Left);
                Label(card,"Tầm hiệu quả    "+info.Range+" m",227,281,414,46,25,Cyan,Left);
                return;
            }
            var p = Window("Trang bị sân tập", S.Bag, 768, 463);
            var names=System.Array.ConvertAll(EquipmentDefinition.Kit,item=>item.Title);
            int[] tiles = { 0, 1, 2 };
            for (int i = 0; i < 3; i++)
            {
                float x = 34 + i * 236;
                Plate(p, names[i], x, 127, 224, 218, 22, White, C(0xB9E0FF), Blue, 2);
                Equipment(p, tiles[i], x + 32, 135, 160);
                Label(p, names[i], x + 8, 294, 208, 40, 24, Navy, Center, true);
            }
            Label(p, "1   /   2   /   3     Đổi trang bị        R     Nạp năng lượng", 32, 367, 704, 56, 23, Ice);
        }

        void SkillPage()
        {
            var p = Window("Kỹ năng "+LeagueRoster.Profile.Id, S.Shield, 762, 637);
            for (int i = 0; i < 4; i++)
            {
                var spec=LeagueRoster.Profile.Kit[i];
                string title=SkillKeys[i]+"    "+spec.Title;
                string benefit=spec.Hint;
                string detail=$"{benefit}  •  {spec.Duration:0.#} s  /  Hồi {spec.Cooldown:0.#} s";
                float y = 123 + i * 120;
                Plate(p, title, 34, y, 94, 94, 21, C(0x2878DC), Blue, White, 3);
                Icon(p, SkillSymbols[i], 52, y + 18, 58, White);
                Label(p, title, 161, y + 1, 556, 49, 30, Gold, Left, true);
                Label(p, detail, 161, y + 48, 553, 40, 23, White, Left);
            }
        }

        void HelpPage()
        {
            var p = Window("Điều khiển", S.Help, 976, 716);
            string[] keys = { "W A S D", "Alt trái", "Shift trái + W", "Space", "Ctrl trái", "Q", "E", "Chuột", "Chuột phải", "Chuột trái", "1   2   3", "R", "F5", "V", "Tab", "F1", "F3", "Esc" };
            string[] descriptions = { "Di chuyển", "Đi bộ", "Chạy nhanh tới trước", "Nhảy", "Né nhanh", "Nhịp sao", "Lá chắn", "Xoay góc nhìn", "Tập trung", "Phát xung", "Đổi trang bị", "Nạp năng lượng", "Chơi lại", "Đổi vai", "Bảng điểm", "Hướng dẫn", "Hiệu năng", "Trình đơn" };
            var hero=LeagueRoster.Profile;
            descriptions[5]=hero.Kit[0].Title;descriptions[6]=hero.Kit[1].Title;
            descriptions[8]=new[]{"Ngắm","Phóng gần","Đỡ mặt trước","Ngắm và tụ","Nối đồng minh"}[(int)hero.Id];
            descriptions[9]=new[]{"Phát xung","Kéo và thả","Chuỗi đấm","Bắn","Cầu phép"}[(int)hero.Id];
            keys[10]="F";descriptions[10]=hero.Kit[3].Title;
            descriptions[11]=new[]{"Nạp đạn","Hủy kéo cung","Hủy chuỗi","Nạp đạn","Ngắt liên kết"}[(int)hero.Id];
            for (int i = 0; i < keys.Length; i++)
            {
                float x = 37 + 467 * (i / 9), y = 113 + 56 * (i % 9);
                Plate(p, "Key", x, y, 153, 49, 12, White, C(0xD4ECFF), Ice, 1, 4);
                Label(p, keys[i], x + 4, y, 145, 49, 23, Navy, Center, true);
                Label(p, descriptions[i], x + 163, y, 295, 49, 21, White, Left);
            }
            Label(p, playing ? "Tự do    /    T   Thử khiên     G   Đệm nhảy     /     Esc   Trở lại" : "Trong sảnh, kéo để xoay và cuộn để thu phóng.", 36, 626, 904, 52, 23, Ice);
        }
    }
}
