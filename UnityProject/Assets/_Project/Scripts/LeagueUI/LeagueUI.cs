using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using S = StarRush.LeagueSymbol;

namespace StarRush
{
    [DefaultExecutionOrder(-200)]
    public sealed partial class LeagueUI : MonoBehaviour
    {
        public TMP_FontAsset font;
        public Texture2D logo, portrait, gear, banner, pixie, bolt;
        public static bool Blocked { get; private set; }
        public static int Outfit { get; private set; }
        internal static bool Gentle {get;private set;}
        internal bool ReducedMotion {get=>Gentle;private set=>Gentle=value;}

        enum Theme { Night, Frost, Gold, Blue, Quiet }
        enum Page { None, Pause, Settings, Outfit, Skills, Map, Gear, Help, Profile, Score, Result, Restart, Confirm }
        const int W = 1920, H = 1080;
        const TextAlignmentOptions Left = TextAlignmentOptions.MidlineLeft;
        const TextAlignmentOptions Right = TextAlignmentOptions.MidlineRight;
        const TextAlignmentOptions Center = TextAlignmentOptions.Midline;
        static Color C(int hex, int alpha = 255) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, (byte)alpha);
        static readonly Color White = C(0xF5FAFF), Navy = C(0x13284F), Blue = C(0x1152AE),
            Ice = C(0xA8E6FF), Cyan = C(0x54DFFF), Gold = C(0xFFD447), Pink = C(0xFF619B),
            Green = C(0x45D99A), Red = C(0xFF5266), Ink = C(0x102954), Dark = C(0x0A1D41);

        RectTransform core, main, popup, tip, notice, stats;
        TextMeshProUGUI tipText, noticeText, statsText;
        LeagueButton hovered;
        GameAudioManager sound;
        Page page;
        Rect safe;
        int screenW, screenH, frames;
        float tipAt, noticeUntil, statsTime, pausedAt;
        bool playing, leaving, metrics;
        GameObject lastFocus;

        static RectTransform Box(Transform parent, string label, float x, float y, float w, float h)
        {
            var t = (RectTransform)new GameObject(label, typeof(RectTransform)).transform;
            t.SetParent(parent, false);
            t.anchorMin = t.anchorMax = Vector2.up;
            t.sizeDelta = new Vector2(w, h);
            t.anchoredPosition = new Vector2(x + w / 2, -y - h / 2);
            return t;
        }

        static LeaguePlate Plate(Transform parent, string label, float x, float y, float w, float h,
            float radius, Color top, Color bottom, Color edge = default, float stroke = 0, float shadow = 0)
        {
            var p = Box(parent, label, x, y, w, h).gameObject.AddComponent<LeaguePlate>();
            p.raycastTarget = false;
            p.radius = radius;
            p.stroke = stroke;
            p.shadow = shadow;
            p.Paint(top, bottom, edge, edge);
            return p;
        }

        static RectTransform Card(Transform parent, string label, float x, float y, float w, float h, float r = 22)
            => Plate(parent, label, x, y, w, h, r, C(0x164C9C, 238), C(0x0C2452, 241), White, 2.6f, 7).rectTransform;

        static LeaguePlate Image(Transform parent, Texture2D art, float x, float y, float w, float h, float r, Rect crop)
        {
            var p = Plate(parent, art ? art.name : "Artwork", x, y, w, h, r, Color.white, Color.white);
            p.art = art;
            p.uvRect = crop;
            if (!art) p.enabled = false;
            return p;
        }

        static LeagueIcon Icon(Transform parent, S symbol, float x, float y, float size, Color ink, Color fill = default, float pen = 2)
        {
            var icon = Box(parent, symbol.ToString(), x, y, size, size).gameObject.AddComponent<LeagueIcon>();
            icon.raycastTarget = false;
            icon.symbol = symbol;
            icon.color = ink;
            icon.fill = fill;
            icon.pen = pen;
            return icon;
        }

        TextMeshProUGUI Label(Transform p, string text, float x, float y, float w, float h, float size,
            Color ink, TextAlignmentOptions align = Center, bool italic = false)
        {
            var label = Box(p, text, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
            label.raycastTarget = false;
            label.font = font;
            label.fontSize = size;
            label.fontSizeMax = size;
            label.fontSizeMin = size * .72f;
            label.enableAutoSizing = true;
            label.fontStyle = italic ? FontStyles.Italic : FontStyles.Normal;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Truncate;
            label.alignment = align;
            label.color = ink;
            label.text = text;
            return label;
        }

        static void Skin(LeagueButton b, Theme theme)
        {
            var p = b.face;
            p.lipHeight = Mathf.Min(5, p.rectTransform.sizeDelta.y * .07f);
            p.shadow = p.lipHeight + 2;
            p.stroke = 2.6f;
            switch (theme)
            {
                case Theme.Gold: p.Paint(C(0xFFF68A), C(0xFFBD22), Ink, C(0xFF8125)); break;
                case Theme.Frost: p.Paint(Color.white, C(0xD9EEFF), Blue, C(0x8DC5FF)); break;
                case Theme.Blue: p.Paint(C(0x2278E9), C(0x0B3F8D), White, C(0x112E64)); break;
                case Theme.Quiet: p.Paint(C(0x4A6592), C(0x314E7D), C(0xBFD8F8), Navy); break;
                default: p.Paint(C(0x1A52A5, 247), C(0x102954, 246), White, C(0x0B224D)); break;
            }
        }

        LeagueButton Button(Transform parent, string title, float x, float y, float w, float h, Theme theme,
            Action action, string hint = "", S icon = S.None, float size = 26, float slant = 0)
        {
            var face = Plate(parent, string.IsNullOrEmpty(title) ? hint : title, x, y, w, h,
                Mathf.Min(21, h * .27f), White, Ice);
            face.raycastTarget = true;
            face.slant = slant;
            var b = face.gameObject.AddComponent<LeagueButton>();
            b.targetGraphic = b.face = face;
            b.transition = Selectable.Transition.None;
            b.owner = this;
            b.hint = hint;
            b.origin = face.rectTransform.anchoredPosition;
            Skin(b, theme);
            b.interactable = action != null;
            b.onClick.AddListener(() =>
            {
                if (leaving) return;
                PlayClick();
                HideHint(b);
                action?.Invoke();
            });
            bool light = theme == Theme.Frost || theme == Theme.Gold;
            bool hasTitle = !string.IsNullOrEmpty(title);
            float symbolSize = Mathf.Min(42, h * .55f);
            float left = 12;
            if (icon != S.None)
            {
                float ix = hasTitle ? (h >= 72 ? 24 : 16) : (w - symbolSize) / 2;
                Icon(face.transform, icon, ix, (h - symbolSize - face.lipHeight) * .5f, symbolSize,
                    light ? Blue : White, light ? Ice : C(0x14458B), 2.25f);
                left = ix + symbolSize + 10;
            }
            if (hasTitle)
                Label(face.transform, title, left, 0, w - left - 14, h - face.lipHeight, size,
                    light ? Navy : White, icon == S.None ? Center : Left, true);
            return b;
        }

        void Awake()=>LeagueRoster.Load();
        void Start()
        {
            Blocked = Previewing = false;
            Outfit = Mathf.Clamp(LocalProfile.GetInt("League.Outfit"), 0, 2);
            metrics = LocalProfile.GetInt("League.Metrics") != 0;
            ReducedMotion = LocalProfile.GetInt("League.Motion") != 0;
            playing = gameObject.scene.name == "GameplayTest";
            if (!playing) FreeCursor();
            sound=gameObject.AddComponent<GameAudioManager>();
            sound.Initialize(playing);
            var canvas = new GameObject("Star Rush • Interface", typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(W, H);
            scaler.matchWidthOrHeight = .5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            core = Box(canvas.transform, "Safe area", 0, 0, W, H);
            core.anchorMin = core.anchorMax = Vector2.one * .5f;
            FitSafeArea();
            main = Box(core, playing ? "Match HUD" : "Main lobby", 0, 0, W, H);
            if (playing) BuildHud(); else BuildLobby();
            popup = Box(core, "Popup", 0, 0, W, H);
            tip = Card(core, "Tooltip", 0, 0, 378, 48, 14);
            tipText = Label(tip, "", 10, 0, 358, 48, 20, White);
            tip.gameObject.SetActive(false);
            notice = Card(core, "Notification", 645, 168, 630, 55, 24);
            Icon(notice, S.Star, 19, 11, 32, Gold, C(0xFF9329));
            noticeText = Label(notice, "", 58, 0, 550, 55, 23, White);
            notice.gameObject.SetActive(false);
            stats = Card(core, "Performance", playing ? 1562 : 51, playing ? 34 : 161, 314, 45, 14);
            statsText = Label(stats, "", 10, 0, 294, 45, 19, White);
            stats.gameObject.SetActive(metrics);

        }

        void FitSafeArea()
        {
            screenW = Mathf.Max(1, Screen.width);
            screenH = Mathf.Max(1, Screen.height);
            safe = Screen.safeArea;
            Rect usable = safe.width > 1 && safe.height > 1 ? safe : new Rect(0, 0, screenW, screenH);
            // Match the scaler's logarithmic blend and fit the full 16:9 core.
            float scale = Mathf.Sqrt((float)screenW / W * screenH / H);
            core.localScale = Vector3.one * (Mathf.Min(usable.width / W, usable.height / H) / scale);
            core.anchoredPosition = (usable.center - new Vector2(screenW, screenH) * .5f) / scale;
        }

        static void FreeCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void PlayClick()
        {
            if(sound) sound.Play(Cue.Click,.38f);
        }

        internal void ShowHint(LeagueButton b)
        {
            hovered = b;
            tipAt = Time.unscaledTime + .4f;
        }

        internal void HideHint(LeagueButton b)
        {
            if (hovered != b) return;
            hovered = null;
            if (tip) tip.gameObject.SetActive(false);
        }

        void Notify(string text)
        {
            noticeText.text = text;
            noticeUntil = Time.unscaledTime + 3.4f;
            notice.gameObject.SetActive(true);
        }

        void Enter(string scene)
        {
            if (leaving) return;
            leaving = true;
            AudioListener.pause=false;
            Time.timeScale = 1;
            FreeCursor();
            SceneManager.LoadScene(scene);
        }

        void Update()
        {
            if (leaving || !core) return;
            if (screenW != Screen.width || screenH != Screen.height || safe != Screen.safeArea) FitSafeArea();
            float now = Time.unscaledTime;
            if (notice.gameObject.activeSelf && now >= noticeUntil) notice.gameObject.SetActive(false);
            var mouse = Mouse.current;
            if (hovered && mouse != null && !string.IsNullOrEmpty(hovered.hint) && now > tipAt)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(core, mouse.position.ReadValue(), null, out var v);
                tip.anchoredPosition = new Vector2(Mathf.Clamp(v.x + W / 2 + 62, 204, W - 204),
                    Mathf.Clamp(v.y - H / 2 + (v.y > 450 ? -60 : 54), -H + 42, -42));
                if (!tip.gameObject.activeSelf)
                {
                    tipText.text = hovered.hint;
                    tip.gameObject.SetActive(true);
                }
            }
            if (metrics)
            {
                statsTime += Time.unscaledDeltaTime;
                frames++;
                if (statsTime >= .45f)
                {
                    statsText.SetText("{0:0} FPS   /   {1:1} ms", frames / statsTime, 1000 * statsTime / frames);
                    frames = 0;
                    statsTime = 0;
                }
            }
            if (page == Page.Confirm) UpdateConfirmation();
            if (playing && stats.gameObject.activeSelf!=(metrics && page!=Page.Result))stats.gameObject.SetActive(metrics && page!=Page.Result);
            if(playing && runner && runner.Gear && runner.Gear.Round!=null && runner.Gear.Round.Ended && page==Page.None)
                Open(Page.Result);
            if (PolishProbe.Running) return;
            var k = Keyboard.current;
            if (k == null) return;
            if(page==Page.Restart && k.enterKey.wasPressedThisFrame){ReplayRound();return;}
            if(playing && runner && runner.Gear && runner.Gear.Match!=null && k.f5Key.wasPressedThisFrame && (page==Page.None || page==Page.Result)){
                Open(Page.Restart);return;
            }
            if(page==Page.Result) {
                if(k.f5Key.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)ReplayRound();
                else if(k.escapeKey.wasPressedThisFrame || k.lKey.wasPressedThisFrame)Enter("MainLobby");
                return;
            }
            if (k.f3Key.wasPressedThisFrame && page == Page.None) ToggleMetrics();
            if (k.escapeKey.wasPressedThisFrame)
            {
                if (page == Page.None) Open(Page.Pause); else Back();
                return;
            }
            if (page == Page.Pause && playing && k.lKey.wasPressedThisFrame) Enter("MainLobby");
            else if (playing && k.tabKey.wasPressedThisFrame && (page == Page.None || page == Page.Score))
            {
                if (page == Page.Score) Back(); else Open(Page.Score);
            }
            else if (k.f1Key.wasPressedThisFrame && (page == Page.None || page == Page.Help))
            {
                if (page == Page.Help) Back(); else Open(Page.Help);
            }
            else if (!playing && page == Page.None && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame))
                Enter("GameplayTest");
        }

        void ToggleMetrics()
        {
            metrics = !metrics;
            LocalProfile.SetInt("League.Metrics", metrics ? 1 : 0);
            stats.gameObject.SetActive(metrics);
        }

        void OnDestroy()
        {
            if (Blocked && playing) Time.timeScale = 1;
            Blocked = Previewing = false;
            AudioListener.pause=false;
        }
    }
}
