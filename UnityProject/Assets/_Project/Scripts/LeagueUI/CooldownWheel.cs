using UnityEngine;
using UnityEngine.UI;

namespace StarRush
{
    // A radial remaining-time sector, no texture or per-frame sprite allocation.
    public sealed class CooldownWheel : MaskableGraphic
    {
        int slices;
        public void Set(float t)
        {
            int n=Mathf.Clamp(Mathf.CeilToInt(t*80),0,80);
            if(n==slices)return;
            slices=n;SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper writer)
        {
            writer.Clear();
            writer.AddVert(Vector3.zero,color,Vector2.zero);
            for(int i=0;i<=slices;i++) {
                float a=i*Mathf.PI/40;
                writer.AddVert(new Vector3(Mathf.Sin(a),Mathf.Cos(a),0)*rectTransform.rect.width*.5f,color,Vector2.zero);
                if(i>0)writer.AddTriangle(0,i,i+1);
            }
        }
    }
}
