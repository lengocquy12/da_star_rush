using UnityEngine;
using UnityEngine.Rendering;

namespace StarRush
{
    // A scene owns one palette. Imported models carry their own axis markers and vertex paint.
    public sealed class CombatArt : MonoBehaviour
    {
        public Material Enamel {get;private set;}
        void Awake()
        {
            Enamel=new Material(Resources.Load<Shader>("Effects/Enamel")) {name="Sky Park • Enamel",enableInstancing=true};
        }
        public Transform Model(string name,Transform parent)
        {
            var root=new GameObject(name+" mount").transform;
            root.SetParent(parent,false);
            var fb=Instantiate(Resources.Load<GameObject>("Combat/"+name),root,false).transform;
            var front=fb.Find("Forward");
            var up=fb.Find("Up");
            var f=fb.localRotation*Vector3.Scale(front.localPosition,fb.localScale);
            var u=fb.localRotation*Vector3.Scale(up.localPosition,fb.localScale);
            fb.localScale/=f.magnitude;
            fb.localRotation=Quaternion.Inverse(Quaternion.LookRotation(f,u))*fb.localRotation;
            foreach(var r in fb.GetComponentsInChildren<MeshRenderer>()) {
                r.sharedMaterial=Enamel;
                r.shadowCastingMode=ShadowCastingMode.Off;
            }
            return root;
        }
        void OnDestroy(){if(Enamel)Destroy(Enamel);}
    }
}
