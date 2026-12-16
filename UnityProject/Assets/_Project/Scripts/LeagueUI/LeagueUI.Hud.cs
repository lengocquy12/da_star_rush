using TMPro;
using UnityEngine;
using S = StarRush.LeagueSymbol;

namespace StarRush
{
    public sealed partial class LeagueUI
    {
        static readonly S[] SkillSymbols = { S.Star, S.Shield, S.Next };
        static readonly string[] SkillKeys = { "Q", "E", "Ctrl" };
        static readonly string[] SkillNames = { "Nhịp sao", "Lá chắn", "Né nhanh" };
        static readonly float[] Cooldowns = { 14, 10, 4 };
        static readonly float[] Durations = { 3, 4, .4f };
        const float RadarScale = 1.93f;
        ParkRunner runner;
        Transform view;
        RectTransform needle;
        int previousSecond = -1;
        TextMeshProUGUI timer;
        Meter hp, shield, energy;
        readonly Skill[] skills = new Skill[3];
        readonly TextMeshProUGUI[] feed = new TextMeshProUGUI[2];
        readonly float[] expires = new float[2];

        sealed class Meter
        {
            public RectTransform fill;
            public TextMeshProUGUI label;
            public float width;
            public bool isHealth;
            int value = -1;

            public void Set(float amount)
            {
                int next = Mathf.RoundToInt(Mathf.Clamp01(amount) * 100f);
                if (value == next) return;
                value = next;
                fill.gameObject.SetActive(next > 0);
                fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width * next * .01f);
                if (isHealth)
                {
                    label.SetText("{0} / 100", next);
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
            public RectTransform shade;
            public Meter progress;
            public float last;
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
            var teams = Box(main, "Team scores", 701, 30, 518, 78);
            TeamScore(teams, 0, true);
            TeamScore(teams, 350, false);
            var clock = Card(teams, "Match time", 164, 0, 190, 79, 18);
            timer = Label(clock, "00:00", 8, 1, 174, 46, 36, White, Center, true);
            Label(clock, "LUYỆN TẬP", 9, 44, 172, 30, 18, Gold, Center, true);
            var player = Card(main, "Nova", 46, 872, 442, 161, 25);
            Avatar(player, portrait, 24, 23, 115);
            Label(player, "NOVA", 156, 12, 135, 46, 31, White, Left, true);
            var health = Label(player, "100 / 100", 290, 13, 126, 45, 22, White, Right);
            hp = Bar(player, "Health", 154, 62, 263, 24, Green, health, true);
            Icon(player, S.Shield, 155, 99, 30, White);
            var shieldValue = Label(player, "100", 189, 94, 47, 40, 21, White);
            shield = Bar(player, "Shield", 244, 103, 173, 21, Cyan, shieldValue);

            var loadout = Card(main, "Training gear", 1524, 891, 352, 143, 24);
            Equipment(loadout, 0, 17, 14, 111);
            Label(loadout, "Pulse Blaster", 134, 16, 198, 41, 25, White, Left, true);
            Label(loadout, "Lam băng", 135, 55, 190, 37, 22, Ice, Left);
            Label(loadout, "BỘ TẬP LUYỆN", 135, 93, 190, 32, 17, Gold, Left);
            var board = Card(main, "Scoreboard key", 1624, 817, 252, 52, 16);
            Label(board, "Tab   /   Bảng điểm", 12, 0, 228, 52, 23, White, Center, true);
            BuildReticle();
            var kit = Box(main, "Skills and energy", 798, 896, 324, 143);
            kit.gameObject.AddComponent<Canvas>();
            for (int i = 0; i < 3; i++)
            {
                float x = 6 + 109 * i;
                var s = skills[i] = new Skill();
                s.frame = Plate(kit, SkillNames[i], x, 0, 94, 94, 19, C(0x226BDD), Blue, White, 3, 7);
                Icon(kit, SkillSymbols[i], x + 21, 13, 52, White, default, 2.2f);
                s.shade = Plate(kit, "Cooldown", x + 3, 3, 88, 88, 16, C(0x142753, 192), C(0x0A1D41, 203)).rectTransform;
                s.seconds = Label(s.shade, "", 6, 4, 76, 55, 35, White, Center, true);
                s.progress = Bar(s.shade, "Ready", 10, 59, 68, 10, Cyan);
                s.shade.gameObject.SetActive(false);
                float keyWidth = i == 2 ? 67 : 43;
                Plate(kit, "Key", x + 47 - keyWidth / 2, 76, keyWidth, 29, 10, Color.white, White, Navy, 1);
                Label(kit, SkillKeys[i], x + 47 - keyWidth / 2, 76, keyWidth, 29, 20, Navy, Center, true);
            }
            Icon(kit, S.Spark, 1, 112, 26, Navy, Gold, 1.7f);
            energy = Bar(kit, "Energy", 31, 117, 287, 17, Gold);
            for (int i = 0; i < feed.Length; i++)
            {
                var row = Card(main, "Activity", 1536, 106 + i * 63, 339, 50, 16);
                Icon(row, S.Star, 15, 10, 30, Gold, C(0xFF952F));
                feed[i] = Label(row, "", 56, 0, 266, 50, 21, White, Left);
                row.gameObject.SetActive(false);
            }
        }

        void TeamScore(RectTransform p, float x, bool first)
        {
            var team = Plate(p, first ? "Azure" : "Coral", x, 0, 168, 79, 17,
                first ? C(0x2376EA) : C(0xF6416B), first ? C(0x0954BA) : C(0xD4224A), White, 3, 7);
            if (first)
            {
                var diamond = Plate(team.transform, "Diamond", 28, 31, 17, 17, 1, Cyan, Cyan, White, 2);
                diamond.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            }
            else
            {
                var triangle = Icon(team.transform, S.Arrow, 114, 24, 30, White, C(0xFF8998), 1.8f);
                triangle.rectTransform.localRotation = Quaternion.Euler(0, 0, 180);
            }
            // Solo practice has no opposing player or point-producing actions.
            Label(team.transform, "0", first ? 55 : 15, 0, 97, 78, 55, White, Center, true);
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
            Plate(center, "Point", 21, 21, 8, 8, 4, White, White, Navy, 1);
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

        void LateUpdate()
        {
            if (!playing || !runner || Blocked) return;
            Vector3 pos = runner.transform.position;
            needle.anchoredPosition = new Vector2(122 + Mathf.Clamp(pos.x, -48, 48) * RadarScale,
                -122 + Mathf.Clamp(pos.z, -32, 32) * RadarScale);
            needle.localRotation = Quaternion.Euler(0, 0, -(view ? view.eulerAngles.y : runner.transform.eulerAngles.y));
            int second = Mathf.FloorToInt(Time.timeSinceLevelLoad);
            if (previousSecond != second)
            {
                previousSecond = second;
                timer.SetText("{0:00}:{1:00}", second / 60, second % 60);
            }
            hp.Set(runner.Health);
            shield.Set(runner.Shield);
            energy.Set(runner.Energy);
            for (int i = 0; i < skills.Length; i++)
            {
                float left = Mathf.Max(0, i == 0 ? runner.QRemaining : i == 1 ? runner.ERemaining : runner.DodgeRemaining);
                var s = skills[i];
                if (left <= 0 && s.last <= 0) continue;
                if (left > s.last)
                {
                    s.uses++;
                    s.shade.gameObject.SetActive(true);
                    Activity("Nova    /    " + SkillNames[i]);
                }
                if (left <= 0)
                {
                    s.shade.gameObject.SetActive(false);
                    Activity(SkillNames[i] + " đã sẵn sàng");
                }
                int seconds = Mathf.CeilToInt(left);
                if (seconds != s.shown)
                {
                    s.seconds.SetText("{0}", seconds);
                    s.shown = seconds;
                }
                float boundary = Cooldowns[i] - Durations[i];
                if ((left > boundary) != (s.last > boundary))
                {
                    s.frame.border = s.seconds.color = left > boundary ? Gold : White;
                    s.frame.SetVerticesDirty();
                }
                s.progress.Set(1 - left / Cooldowns[i]);
                s.last = left;
            }
            for (int i = 0; i < expires.Length; i++)
                if (expires[i] > 0 && expires[i] <= Time.time)
                {
                    expires[i] = 0;
                    feed[i].transform.parent.gameObject.SetActive(false);
                }
        }

        void ScorePage()
        {
            var p = Window("Bảng điểm", S.Trophy, 880, 578);
            Label(p, "SKY PARK   /   " + timer.text, 198, 129, 484, 71, 33, Gold, Center, true);
            var team = Box(p, "Scores", 42, 124, 796, 79);
            TeamScore(team, 0, true);
            TeamScore(team, 628, false);
            var row = Plate(p, "Local player", 42, 236, 796, 106, 19, White, C(0xD6EEFF)).rectTransform;
            Avatar(row, portrait, 16, 12, 79);
            Label(row, "GióXanh", 118, 8, 208, 47, 29, Navy, Left, true);
            Label(row, "Nova", 118, 53, 208, 40, 24, Blue, Left);
            string[] names = { "HP", "Lá chắn", "Năng lượng" };
            float[] values = { runner.Health, runner.Shield, runner.Energy };
            for (int i = 0; i < 3; i++)
            {
                float x = 332 + 149 * i;
                Label(row, names[i], x, 12, 141, 36, 21, Blue);
                Label(row, Mathf.RoundToInt(values[i] * 100).ToString(), x, 47, 141, 45, 28, Navy);
                Icon(p, SkillSymbols[i], 45 + i * 272, 381, 40, Ice);
                Label(p, SkillNames[i] + "   x" + skills[i].uses, 94 + i * 272, 374, 204, 54, 24, White, Left);
            }
            Label(p, "Luyện tập cá nhân   /   Không tính điểm đội", 37, 460, 806, 44, 24, Ice);
            Label(p, "Tab    /    Đóng bảng điểm", 40, 509, 800, 37, 20, White);
        }
    }
}
