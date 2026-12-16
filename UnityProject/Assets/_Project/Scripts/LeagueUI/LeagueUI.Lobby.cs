using UnityEngine;
using S = StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        void Avatar(Transform p, Texture2D sheet, float x, float y, float size)
        {
            var rim = Plate(p, "Portrait", x, y, size, size, size / 2, C(0x397FE4), Navy, White, 3, 4);
            float u = sheet == pixie ? .13f : .122f;
            const float span = .186f;
            float v = sheet ? span * sheet.width / sheet.height : .37f;
            Image(rim.transform, sheet, 4, 4, size - 8, size - 8, size / 2, new Rect(u - span * .5f, 1 - v, span, v));
        }

        void Equipment(Transform p, int index, float x, float y, float size)
        {
            Image(p, gear, x, y, size, size, 0, new Rect((index % 4) * .25f, index < 4 ? .5f : 0, .25f, .5f));
        }

        void BuildLobby()
        {
            var profile = Button(main, "", 53, 43, 430, 102, Theme.Night, () => Open(Page.Profile), "Hồ sơ tuyển thủ").transform;
            Avatar(profile, portrait, -8, -10, 120);
            Label(profile, "GióXanh", 133, 8, 177, 53, 35, White, Left, true);
            Label(profile, "Gold II", 305, 10, 99, 50, 26, Gold, Right, true);
            Label(profile, "Lv.18", 135, 57, 55, 32, 20, White, Left);
            Plate(profile, "Experience", 200, 64, 144, 15, 8, Dark, Dark);
            Plate(profile, "Progress", 201, 65, 114, 13, 7, Cyan, C(0x25BCEF));
            Label(profile, "80%", 351, 57, 56, 32, 20, White, Right);
            Image(main, logo, 784, 2, 352, 176, 0, new Rect(0, 0, 1, 1));

            // Read-only sample profile from the existing local design. No wallet,
            // reward logic, simulated network presence or matchmaking.
            var currency = Box(main, "Currency", 1386, 42, 320, 62);
            var stars = Card(currency, "Gold", 0, 4, 168, 51, 26);
            Icon(stars, S.Star, 17, 9, 32, Gold, C(0xFF9B1F));
            Label(stars, "12.840", 51, 0, 100, 51, 26, White, Center, true);
            var gems = Card(currency, "Gems", 184, 4, 129, 51, 26);
            Icon(gems, S.Gem, 14, 9, 32, C(0xFFCFFF), C(0xB957F5));
            Label(gems, "620", 51, 0, 62, 51, 26, White, Center, true);
            Button(main, "", 1734, 39, 62, 64, Theme.Blue, () => Open(Page.Help), "Hướng dẫn  /  F1", S.Help);
            Button(main, "", 1815, 39, 62, 64, Theme.Blue, () => Open(Page.Settings), "Cài đặt", S.Settings);

            var side = Box(main, "Quick links", 52, 222, 295, 442);
            Button(side, "Hồ sơ", 0, 0, 284, 84, Theme.Frost, () => Open(Page.Profile), "Xem hồ sơ GióXanh", S.Trophy, 30, 8);
            Button(side, "Sự kiện", 0, 106, 284, 84, Theme.Frost, () => Open(Page.Map), "Mùa 01  /  Đua cùng mây", S.Flag, 30, 8);
            Button(side, "Bản đồ", 0, 212, 284, 84, Theme.Frost, () => Open(Page.Map), "Khám phá Sky Park", S.Map, 30, 8);
            Button(side, "Hướng dẫn", 0, 318, 284, 84, Theme.Frost, () => Open(Page.Help), "Điều khiển  /  F1", S.Help, 30, 8);

            var season = Button(main, "", 1465, 143, 410, 168, Theme.Night, () => Open(Page.Map), "Xem sân Sky Park").transform;
            Image(season, banner, 4, 4, 402, 158, 18, new Rect(.06f, .235f, .94f, .66f));
            Plate(season, "Title shade", 4, 4, 402, 158, 18, C(0x17398E, 20), C(0x0A205A, 255)).horizontal = true;
            Label(season, "MÙA 01", 23, 14, 164, 37, 22, White, Left);
            Label(season, "ĐUA CÙNG", 21, 46, 232, 52, 39, Gold, Left, true);
            Label(season, "MÂY", 21, 92, 184, 52, 43, Gold, Left, true);
            Icon(season, S.Next, 352, 108, 38, White);

            var friends = Plate(main, "Friends", 1465, 339, 410, 276, 24, C(0x164EA5), C(0x12326D), White, 4, 8).rectTransform;
            Icon(friends, S.Friends, 24, 16, 35, White, C(0x2956A4));
            Label(friends, "Bạn bè", 76, 7, 188, 51, 29, White, Left, true);
            Label(friends, "0 / 2", 287, 7, 95, 51, 23, Ice, Right);
            Plate(friends, "Contacts", 5, 64, 400, 207, 18, White, C(0xDCEFFF));
            Plate(friends, "Divider", 30, 166, 350, 2, 1, C(0xC1DBF5), C(0xC1DBF5));
            Contact(friends, 80, "MâyHồng", pixie);
            Contact(friends, 180, "KemCam", bolt);
            var stage = Button(main, "", 1419, 691, 454, 69, Theme.Night, () => Open(Page.Map), "Xem bản đồ sân tập").transform;
            Icon(stage, S.Map, 31, 15, 35, Ice);
            Label(stage, "Luyện tập   /   Sky Park", 78, 0, 302, 65, 26, White, Center, true);
            Icon(stage, S.Next, 388, 15, 35, White);
            var play = Button(main, "", 1419, 784, 454, 119, Theme.Gold, () => Enter("GameplayTest"), "Vào sân tập  /  Enter", S.None, 26, 13);
            play.face.lipHeight = 8;
            play.face.shadow = 11;
            Label(play.transform, "VÀO SÂN", 40, 0, 306, 111, 55, Navy, Center, true);
            Icon(play.transform, S.Next, 350, 25, 61, Navy, default, 2.7f);

            var status = Card(main, "Local session", 48, 850, 316, 53, 19);
            Icon(status, S.Check, 19, 11, 31, Green, default, 3);
            Label(status, "Chơi trên máy này", 62, 0, 234, 53, 23, White, Left);
            var outfit = Button(main, "", 777, 862, 366, 57, Theme.Night, () => Open(Page.Outfit), "Đổi màu trang phục Nova").transform;
            Icon(outfit, S.Turn, 24, 11, 30, Cyan);
            Label(outfit, "NOVA    /    Ngoại hình", 63, 0, 239, 53, 23, White);
            Icon(outfit, S.Shirt, 311, 11, 30, Cyan);

            var nav = Box(main, "Navigation", 49, 946, 1822, 93);
            Button(nav, "Sảnh", 0, 0, 290, 92, Theme.Gold, () => Notify("Sảnh Sky Park   /   Nova đã sẵn sàng"), "Đang ở sảnh", S.Home, 30, 9);
            Button(nav, "Ngoại hình", 306, 0, 290, 92, Theme.Frost, () => Open(Page.Outfit), "Màu áo của Nova", S.Shirt, 29, 9);
            Button(nav, "Trang bị", 612, 0, 290, 92, Theme.Frost, () => Open(Page.Gear), "Bộ trang bị sân tập", S.Bag, 29, 9);
            Button(nav, "Kỹ năng", 918, 0, 290, 92, Theme.Frost, () => Open(Page.Skills), "Xem bộ kỹ năng Nova", S.Shield, 29, 9);
            Button(nav, "Điều khiển", 1224, 0, 290, 92, Theme.Frost, () => Open(Page.Help), "Hướng dẫn  /  F1", S.Help, 29, 9);
            Button(nav, "Cài đặt", 1530, 0, 290, 92, Theme.Frost, () => Open(Page.Settings), "Đồ họa, màn hình và âm thanh", S.Settings, 29, 9);
        }

        void Contact(Transform p, float y, string name, Texture2D sheet)
        {
            Avatar(p, sheet, 25, y, 72);
            Label(p, name, 112, y, 192, 40, 26, Navy, Left);
            Label(p, "Ngoại tuyến", 112, y + 39, 192, 30, 20, C(0x476187), Left);
            Button(p, "", 330, y + 8, 54, 54, Theme.Quiet, null, "Không thể mời khi chơi cục bộ", S.Lock);
        }
    }
}
