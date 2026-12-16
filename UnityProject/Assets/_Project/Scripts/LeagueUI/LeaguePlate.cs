using UnityEngine;
using UnityEngine.UI;

namespace StarRush
{
    // Geometry stays in canvas units. Only the outside edge gets a one-screen-pixel
    // feather, so the outline remains clean when the screen or DPI changes.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LeaguePlate : MaskableGraphic
    {
        public Color top, bottom, border, bevel;
        public float radius, stroke, lipHeight, shadow, slant;
        public Texture2D art;
        public Rect uvRect = new Rect(0, 0, 1, 1);
        public bool horizontal;
        public float highlight;

        public override Texture mainTexture => art ? art : Texture2D.whiteTexture;

        internal static float PixelSize(RectTransform t, Canvas owner)
        {
            Canvas root = owner.rootCanvas;
            float relativeScale = t.lossyScale.y / Mathf.Max(.000001f, root.transform.lossyScale.y);
            return 1f / Mathf.Max(.25f, root.scaleFactor * relativeScale);
        }

        public void Paint(Color upper, Color lower, Color edge, Color lip)
        {
            top = upper;
            bottom = lower;
            border = edge;
            bevel = lip;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var box = rectTransform.rect;
            if (box.width < .01f || box.height < .01f) return;
            float pixel = PixelSize(rectTransform, canvas);
            int segments = Mathf.Clamp(Mathf.CeilToInt(.24f * radius), 2, 16);
            if (radius < .01f) segments = 0;
            int count = (segments + 1) * 4;

            int Loop(float inset, float drop, float lip, Color high, Color low)
            {
                int start = vh.currentVertCount;
                float halfW = Mathf.Max(0, box.width / 2 - inset);
                float halfH = Mathf.Max(0, (box.height - lip) / 2 - inset);
                float r = Mathf.Clamp(radius - inset, 0, Mathf.Min(halfW, halfH));
                for (int corner = 0; corner < 4; corner++)
                {
                    float cx = (corner == 0 || corner == 3 ? 1 : -1) * (halfW - r);
                    float cy = (corner < 2 ? 1 : -1) * (halfH - r);
                    for (int j = 0; j <= segments; j++)
                    {
                        float a = (corner + (segments > 0 ? j / (float)segments : 0)) * Mathf.PI * .5f;
                        float x = cx + Mathf.Cos(a) * r;
                        float y = cy + Mathf.Sin(a) * r + lip * .5f;
                        float u = Mathf.Clamp01(x / box.width + .5f);
                        float v = Mathf.Clamp01(y / box.height + .5f);
                        var point = box.center + new Vector2(x + (v - .5f) * slant, y - drop);
                        var uv = new Vector2(uvRect.x + u * uvRect.width, uvRect.y + v * uvRect.height);
                        vh.AddVert(point, Color.Lerp(low, high, horizontal ? u : v) * color, uv);
                    }
                }
                return start;
            }

            void Band(int a, int b)
            {
                for (int i = 0; i < count; i++)
                {
                    int j = (i + 1) % count;
                    vh.AddTriangle(a + i, b + i, a + j);
                    vh.AddTriangle(a + j, b + i, b + j);
                }
            }

            void Fill(int start)
            {
                for (int i = 1; i < count - 1; i++)
                    vh.AddTriangle(start, start + i + 1, start + i);
            }

            if (shadow > 0)
            {
                var shade = new Color32(6, 27, 73, 128);
                int fade = Loop(-pixel, shadow, 0, Color.clear, Color.clear);
                int solid = Loop(.7f * pixel, shadow, 0, shade, shade);
                Band(fade, solid);
                Fill(solid);
            }

            Color tint = highlight < 0 ? new Color32(16, 68, 151, 255) : Color.white;
            Color high = Color.Lerp(top, tint, Mathf.Abs(highlight));
            Color low = Color.Lerp(bottom, tint, Mathf.Abs(highlight));
            Color edge = Color.Lerp(border, new Color32(84, 223, 255, 255), highlight * 3f);
            Color outerHigh = stroke > 0 ? edge : high;
            Color outerLow = stroke > 0 ? edge : low;
            var invisible = new Color(1, 1, 1, 0);
            int outer = Loop(-pixel * .65f, 0, 0, outerHigh * invisible, outerLow * invisible);
            int rim = Loop(pixel * .35f, 0, 0, outerHigh, outerLow);
            Band(outer, rim);
            if (stroke > 0)
            {
                int inside = Loop(stroke, 0, 0, edge, edge);
                Band(rim, inside);
                rim = inside;
            }
            if (lipHeight > 0)
            {
                int baseRing = Loop(stroke + pixel * .6f, 0, 0, bevel, bevel);
                Band(rim, baseRing);
                int bevelRing = Loop(stroke + pixel * .6f, 0, lipHeight, bevel, bevel);
                Band(baseRing, bevelRing);
                rim = bevelRing;
            }
            if (stroke > 0 || lipHeight > 0)
            {
                int face = Loop(stroke + pixel, 0, lipHeight, high, low);
                Band(rim, face);
                rim = face;
            }
            Fill(rim);
        }
    }
}
