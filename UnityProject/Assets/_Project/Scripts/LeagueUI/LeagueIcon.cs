using UnityEngine;
using UnityEngine.UI;

namespace StarRush
{
    public enum LeagueSymbol
    {
        None, Home, Shirt, Bag, Shield, Trophy, Friends, Tasks, Bell, Flag,
        Mail, Settings, Star, Gem, Next, Close, Check, Turn, Map, Spark,
        Arrow, Help, Jump, Cross, Heart, Info, Chart, Clock, Pause, Lock, Pulse, Bubble, Glove, Bow, Scope, Halo
    }

    // The same 24-unit construction grid as the project's icon sheet. Each
    // icon is one UGUI mesh, including its fill, outline and round line caps.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LeagueIcon : MaskableGraphic
    {
        public LeagueSymbol symbol;
        public Color fill;
        public float pen = 2.1f;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = rectTransform.rect;
            float scale = Mathf.Min(rect.width, rect.height) / 24f;
            Vector2 Point(float x, float y) => rect.center + new Vector2(x - 12, 12 - y) * scale;
            float feather = .82f * LeaguePlate.PixelSize(rectTransform, canvas);
            var fade = color;
            fade.a = 0;

            void Dot(float x, float y, float radius, Color ink)
            {
                var center = Point(x, y);
                int start = vh.currentVertCount;
                vh.AddVert(center, ink, Vector2.zero);
                int n = radius < 1.5f ? 8 : 20;
                Color clear = ink;
                clear.a = 0;
                for (int i = 0; i <= n; i++)
                {
                    float a = i * Mathf.PI * 2 / n;
                    var d = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    int v = vh.currentVertCount;
                    vh.AddVert(center + d * (radius * scale), ink, Vector2.zero);
                    vh.AddVert(center + d * (radius * scale + feather), clear, Vector2.zero);
                    if (i == 0) continue;
                    vh.AddTriangle(start, v - 2, v);
                    vh.AddTriangle(v - 2, v - 1, v);
                    vh.AddTriangle(v - 1, v + 1, v);
                }
            }

            void Stroke(params float[] p)
            {
                float core = pen * scale * .5f;
                for (int i = 0; i < p.Length; i += 2)
                {
                    Dot(p[i], p[i + 1], pen / 2, color);
                    if (i == 0) continue;
                    var a = Point(p[i - 2], p[i - 1]);
                    var b = Point(p[i], p[i + 1]);
                    Vector2 n = Vector2.Perpendicular((b - a).normalized);
                    for (int j = 0; j < 4; j++)
                    {
                        float offset = j == 0 ? -core - feather : j == 1 ? -core : j == 2 ? core : core + feather;
                        Color ink = j == 0 || j == 3 ? fade : color;
                        int v = vh.currentVertCount;
                        vh.AddVert(a + n * offset, ink, Vector2.zero);
                        vh.AddVert(b + n * offset, ink, Vector2.zero);
                        if (j == 0) continue;
                        vh.AddTriangle(v - 2, v, v - 1);
                        vh.AddTriangle(v - 1, v, v + 1);
                    }
                }
            }

            void Badge(float x, float y, params float[] p)
            {
                if (fill.a > 0)
                {
                    int start = vh.currentVertCount;
                    vh.AddVert(Point(x, y), fill, Vector2.zero);
                    for (int i = 0; i < p.Length; i += 2)
                    {
                        int v = vh.currentVertCount;
                        vh.AddVert(Point(p[i], p[i + 1]), fill, Vector2.zero);
                        if (i != 0) vh.AddTriangle(start, v - 1, v);
                    }
                }
                Stroke(p);
            }

            switch (symbol)
            {
                case LeagueSymbol.Pulse:
                    Badge(11,11,2,8,7,6,15,7,16,14,11,15,9,20,5,20,6,14,2,13,2,8);
                    Badge(19,10,16,6,21,6,22,14,16,14,16,6);
                    Stroke(7,10,11,10); break;
                case LeagueSymbol.Bubble:
                    Dot(10,11,7,color); Dot(10,11,5,fill); Dot(8,9,1.6f,color);
                    Stroke(10,17,8,21,5,21,6,16);Dot(19,6,2.2f,color);Dot(20,13,2.7f,color);break;
                case LeagueSymbol.Glove:
                    Badge(12,13,4,10,7,10,6,5,9,4,11,8,11,3,14,3,15,8,17,5,20,6,20,14,16,19,7,19,3,13,4,10);
                    Stroke(7,22,16,22);Dot(12,13,2,color);break;
                case LeagueSymbol.Home:
                    Badge(12, 12, 2, 11, 12, 2, 22, 11, 20, 11, 20, 22, 14, 22, 14, 15, 10, 15, 10, 22, 4, 22, 4, 11, 2, 11); break;
                case LeagueSymbol.Shirt:
                    Badge(12, 10, 8, 3, 2, 6, 4, 12, 7, 11, 7, 21, 17, 21, 17, 11, 20, 12, 22, 6, 16, 3, 14, 5, 12, 6, 10, 5, 8, 3); break;
                case LeagueSymbol.Bag:
                    Stroke(8, 7, 8, 4, 16, 4, 16, 7);
                    Badge(12, 15, 4, 11, 4, 21, 20, 21, 20, 11, 4, 11);
                    Badge(12, 9, 2, 7, 22, 7, 22, 12, 2, 12, 2, 7);
                    Stroke(12, 11, 12, 15); break;
                case LeagueSymbol.Bow:
                    Stroke(3,4,10,5,15,9,19,14,20,21,3,4);
                    Stroke(4,20,21,3);Stroke(15,3,21,3,21,9);break;
                case LeagueSymbol.Scope:
                    Dot(12,12,9,color);Dot(12,12,7,fill);Dot(12,12,1.6f,color);
                    Stroke(1,12,7,12);Stroke(17,12,23,12);
                    Stroke(12,1,12,7);Stroke(12,17,12,23);break;
                case LeagueSymbol.Halo:
                    Dot(12,12,9,color);Dot(12,12,7,fill);
                    Stroke(7,12,17,12);Stroke(12,7,12,17);
                    Dot(12,3,2.5f,color);Dot(4.2f,16.5f,2.5f,color);Dot(19.8f,16.5f,2.5f,color);break;
                case LeagueSymbol.Shield:
                    Badge(12, 11, 12, 2, 21, 5, 20, 14, 17, 18, 12, 22, 7, 18, 4, 14, 3, 5, 12, 2);
                    Stroke(13, 6, 9, 12, 14, 12, 11, 17); break;
                case LeagueSymbol.Trophy:
                    Stroke(6, 6, 2, 6, 3, 10, 7, 12);
                    Stroke(18, 6, 22, 6, 21, 10, 17, 12);
                    Badge(12, 8, 6, 3, 18, 3, 18, 9, 17, 13, 14, 15, 12, 16, 10, 15, 7, 13, 6, 9, 6, 3);
                    Stroke(12, 16, 12, 21);
                    Stroke(7, 21, 17, 21); break;
                case LeagueSymbol.Friends:
                    Dot(9, 8, 4.7f, color);
                    Dot(9, 8, 2.9f, fill);
                    Badge(9, 18, 2, 21, 2, 18, 4, 16, 9, 15, 14, 16, 16, 18, 16, 21, 2, 21);
                    Stroke(16, 5, 19, 7, 19, 10, 16, 12);
                    Stroke(18, 15, 21, 17, 22, 20); break;
                case LeagueSymbol.Tasks:
                    Badge(12, 14, 8, 5, 4, 5, 4, 22, 20, 22, 20, 5, 8, 5);
                    Badge(12, 5, 8, 3, 16, 3, 16, 7, 8, 7, 8, 3);
                    Stroke(8, 14, 11, 17, 16, 11); break;
                case LeagueSymbol.Bell:
                    Badge(12, 11, 5, 10, 6, 6, 9, 4, 12, 3, 15, 4, 18, 6, 19, 10, 19, 14, 21, 17, 3, 17, 5, 14, 5, 10);
                    Stroke(10, 20, 12, 21, 14, 20); break;
                case LeagueSymbol.Flag:
                    Stroke(5, 22, 5, 3);
                    Badge(12, 9, 5, 4, 9, 3, 17, 5, 21, 4, 21, 14, 17, 15, 9, 13, 5, 14, 5, 4); break;
                case LeagueSymbol.Mail:
                    Badge(12, 12, 2, 5, 22, 5, 22, 19, 2, 19, 2, 5);
                    Stroke(3, 6, 12, 13, 21, 6); break;
                case LeagueSymbol.Settings:
                    Stroke(10, 2, 14, 2, 15, 5, 18, 4, 21, 7, 20, 10, 22, 11, 22, 14,
                        20, 15, 21, 18, 18, 21, 15, 20, 14, 22, 10, 22, 9, 20, 6, 21, 3, 18,
                        4, 15, 2, 14, 2, 11, 4, 10, 3, 7, 6, 4, 9, 5, 10, 2);
                    Stroke(12, 8, 15, 9, 16, 12, 15, 15, 12, 16, 9, 15, 8, 12, 9, 9, 12, 8); break;
                case LeagueSymbol.Star:
                    Badge(12, 12, 12, 2, 15, 8, 22, 9, 17, 14, 18, 21, 12, 18, 6, 21, 7, 14, 2, 9, 9, 8, 12, 2); break;
                case LeagueSymbol.Gem:
                    Badge(12, 10, 2, 9, 7, 3, 17, 3, 22, 9, 12, 21, 2, 9);
                    Stroke(2, 9, 22, 9);
                    Stroke(12, 21, 8, 9, 12, 3, 16, 9, 12, 21); break;
                case LeagueSymbol.Next:
                    Stroke(5, 5, 11, 12, 5, 19);
                    Stroke(13, 5, 19, 12, 13, 19); break;
                case LeagueSymbol.Close:
                    Stroke(5, 5, 19, 19);
                    Stroke(5, 19, 19, 5); break;
                case LeagueSymbol.Check:
                    Stroke(3, 12, 9, 18, 21, 5); break;
                case LeagueSymbol.Turn:
                    Stroke(19, 7, 16, 4, 12, 3, 7, 4, 4, 7, 3, 12, 5, 17, 10, 20, 15, 20, 19, 17, 21, 14);
                    Stroke(20, 2, 20, 8, 14, 8); break;
                case LeagueSymbol.Map:
                    Badge(12, 12, 2, 5, 8, 2, 16, 5, 22, 2, 22, 19, 16, 22, 8, 19, 2, 22, 2, 5);
                    Stroke(8, 2, 8, 19);
                    Stroke(16, 5, 16, 22); break;
                case LeagueSymbol.Spark:
                    Badge(12, 12, 13, 2, 4, 14, 11, 14, 10, 22, 20, 9, 13, 9, 13, 2); break;
                case LeagueSymbol.Arrow:
                    Badge(12, 12, 12, 1, 21, 22, 12, 17, 3, 22, 12, 1); break;
                case LeagueSymbol.Help:
                case LeagueSymbol.Info:
                case LeagueSymbol.Clock:
                    Dot(12, 12, 10.5f, color);
                    Dot(12, 12, 8.4f, fill);
                    if (symbol == LeagueSymbol.Help)
                    {
                        Stroke(9, 9, 10, 7, 13, 7, 15, 9, 15, 11, 12, 13, 12, 14);
                        Dot(12, 17, 1, color);
                    }
                    else if (symbol == LeagueSymbol.Info)
                    {
                        Dot(12, 8, 1, color);
                        Stroke(12, 11, 12, 17);
                    }
                    else Stroke(12, 6, 12, 12, 16, 15);
                    break;
                case LeagueSymbol.Jump:
                    Stroke(4, 12, 12, 4, 20, 12);
                    Stroke(12, 4, 12, 17);
                    Stroke(5, 21, 19, 21); break;
                case LeagueSymbol.Cross:
                    Stroke(4, 12, 20, 12);
                    Stroke(12, 4, 12, 20); break;
                case LeagueSymbol.Heart:
                    Badge(12, 11, 12, 21, 3, 12, 2, 8, 4, 4, 8, 3, 12, 6, 16, 3, 20, 4, 22, 8, 21, 12, 12, 21); break;
                case LeagueSymbol.Chart:
                    Badge(5, 15, 2, 21, 2, 12, 7, 12, 7, 21, 2, 21);
                    Badge(12, 13, 10, 21, 10, 7, 14, 7, 14, 21, 10, 21);
                    Badge(19, 10, 17, 21, 17, 3, 22, 3, 22, 21, 17, 21); break;
                case LeagueSymbol.Lock:
                    Stroke(8, 11, 8, 7, 9, 4, 12, 3, 15, 4, 16, 7, 16, 11);
                    Badge(12, 16, 5, 10, 19, 10, 19, 21, 5, 21, 5, 10);
                    Stroke(12, 14, 12, 17); break;
                case LeagueSymbol.Pause:
                    Stroke(8, 5, 8, 19);
                    Stroke(16, 5, 16, 19); break;
            }
        }
    }
}
